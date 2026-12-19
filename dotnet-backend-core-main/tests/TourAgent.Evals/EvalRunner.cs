using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TourAgent.Application.Abstractions;
using TourAgent.Application.Agent.Contracts;
using TourAgent.Evals.Graders;
using TourAgent.Evals.Models;

namespace TourAgent.Evals;

/// <summary>
/// Chạy tuần tự các case eval trên AgentLoop thật, chấm điểm bằng các grader deterministic.
/// </summary>
public sealed class EvalRunner
{
    private static readonly JsonSerializerOptions CaseJsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IServiceProvider _services;

    private readonly IReadOnlyList<IEvalGrader> _graders =
    [
        new ToolCallGrader(),
        new TextGrader(),
        new EscalationGrader(),
        new NumberGroundingGrader(),
        new DatabaseIntegrityGrader()
    ];

    /// <summary>
    /// Khởi tạo runner với DI container đã dựng.
    /// </summary>
    /// <param name="services">ServiceProvider chứa AgentLoop và DbContext.</param>
    public EvalRunner(IServiceProvider services)
    {
        _services = services;
    }

    /// <summary>
    /// Nạp các case từ mọi file *.json trong thư mục và lọc theo tùy chọn.
    /// </summary>
    /// <param name="options">Tùy chọn dòng lệnh.</param>
    /// <returns>Danh sách case cần chạy.</returns>
    /// <exception cref="InvalidOperationException">Khi thư mục/ file case thiếu, sai định dạng hoặc trùng Id.</exception>
    public static IReadOnlyList<EvalCase> LoadCases(EvalOptions options)
    {
        if (!Directory.Exists(options.CasesDirectory))
        {
            throw new InvalidOperationException($"Không tìm thấy thư mục case: {options.CasesDirectory}");
        }

        var cases = new List<EvalCase>();
        foreach (var file in Directory.GetFiles(options.CasesDirectory, "*.json").Order())
        {
            var loaded = JsonSerializer.Deserialize<List<EvalCase>>(File.ReadAllText(file), CaseJsonOptions)
                ?? throw new InvalidOperationException($"File case rỗng hoặc sai định dạng: {file}");
            cases.AddRange(loaded);
        }

        var duplicate = cases.GroupBy(c => c.Id).FirstOrDefault(g => g.Count() > 1);
        if (duplicate is not null)
        {
            throw new InvalidOperationException($"Trùng Id case: {duplicate.Key}");
        }

        return cases
            .Where(c => options.Category is null || string.Equals(c.Category, options.Category, StringComparison.OrdinalIgnoreCase))
            .Where(c => options.CaseId is null || string.Equals(c.Id, options.CaseId, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    /// <summary>
    /// Chạy toàn bộ case (mỗi case lặp Repeat lần) và trả về danh sách kết quả.
    /// </summary>
    /// <param name="cases">Các case cần chạy.</param>
    /// <param name="repeat">Số lần lặp mỗi case.</param>
    /// <param name="cancellationToken">Token hủy.</param>
    /// <returns>Kết quả từng lần chạy.</returns>
    public async Task<IReadOnlyList<EvalCaseResult>> RunAsync(
        IReadOnlyList<EvalCase> cases, int repeat, CancellationToken cancellationToken)
    {
        var results = new List<EvalCaseResult>();
        for (var attempt = 1; attempt <= repeat; attempt++)
        {
            // Reset DB về seed chuẩn trước mỗi vòng lặp để các case admin-write ở vòng trước không làm bẩn vòng sau.
            await EvalHost.ResetSeedDatabaseAsync(cancellationToken);

            foreach (var evalCase in cases)
            {
                var result = await RunSingleAsync(evalCase, attempt, cancellationToken);
                results.Add(result);
                Console.WriteLine($"{(result.Passed ? "PASS" : "FAIL")}  {evalCase.Id} (lần {attempt}) {result.LatencyMs}ms");
                foreach (var failure in result.Failures)
                {
                    Console.WriteLine($"      - {failure}");
                }
            }
        }

        return results;
    }

    /// <summary>
    /// Chạy một case một lần: gọi AgentLoop, chụp DB, chấm điểm. Lỗi chạy được ghi nguyên văn (không nuốt lỗi).
    /// </summary>
    /// <param name="evalCase">Case cần chạy.</param>
    /// <param name="attempt">Lần chạy thứ mấy.</param>
    /// <param name="cancellationToken">Token hủy.</param>
    /// <returns>Kết quả chạy và chấm điểm.</returns>
    private async Task<EvalCaseResult> RunSingleAsync(EvalCase evalCase, int attempt, CancellationToken cancellationToken)
    {
        try
        {
            if (!Enum.TryParse<AgentRole>(evalCase.Role, ignoreCase: true, out var role))
            {
                throw new InvalidOperationException($"Role không hợp lệ trong case {evalCase.Id}: '{evalCase.Role}'.");
            }

            var input = new AgentChatInput(
                ConversationId: Random.Shared.NextInt64(1_000_000, 9_000_000_000_000),
                UserMessage: evalCase.UserMessage,
                CurrentTravelId: evalCase.CurrentTravelId,
                Role: role,
                AdminUsername: role == AgentRole.AdminCommander ? "eval-admin" : null);

            var (offerPricesBefore, tourTitlesBefore) = await SnapshotDatabaseAsync(cancellationToken);

            AgentChatResult agentResult;
            await using (var scope = _services.CreateAsyncScope())
            {
                var agentLoop = scope.ServiceProvider.GetRequiredService<IAgentLoop>();
                agentResult = await agentLoop.RunAsync(input, cancellationToken);
            }

            var (offerPricesAfter, tourTitlesAfter) = await SnapshotDatabaseAsync(cancellationToken);
            var context = new EvalGradeContext(
                evalCase, agentResult, offerPricesBefore, tourTitlesBefore, offerPricesAfter, tourTitlesAfter);
            var failures = _graders.SelectMany(grader => grader.Grade(context)).ToList();

            return new EvalCaseResult(
                evalCase.Id, evalCase.Category, attempt, evalCase.UserMessage, failures.Count == 0, failures,
                agentResult.ResponseText, agentResult.ToolsExecuted, agentResult.TotalTokens,
                agentResult.EstimatedCostUsd, agentResult.TotalLatencyMs, agentResult.IsEscalated, null);
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            var detail = FormatExceptionDetail(exception);
            return new EvalCaseResult(
                evalCase.Id, evalCase.Category, attempt, evalCase.UserMessage, false, [$"Lỗi khi chạy case: {detail}"],
                string.Empty, [], 0, 0m, 0, false, detail);
        }
    }

    /// <summary>
    /// Ghép thông điệp của ngoại lệ chính cùng toàn bộ <c>InnerException</c> (nếu có) để không che mất lỗi gốc.
    /// </summary>
    /// <param name="exception">Ngoại lệ phát sinh khi chạy case.</param>
    /// <returns>Chuỗi mô tả đầy đủ các lớp ngoại lệ.</returns>
    private static string FormatExceptionDetail(Exception exception)
    {
        var messages = new List<string>();
        for (var current = exception; current is not null; current = current.InnerException)
        {
            messages.Add($"{current.GetType().Name}: {current.Message}");
        }

        return string.Join(" --> ", messages);
    }

    /// <summary>
    /// Chụp giá offer và tiêu đề tour hiện tại trong schema eval bằng một scope DbContext mới (không dùng cache).
    /// </summary>
    /// <param name="cancellationToken">Token hủy.</param>
    /// <returns>Cặp từ điển giá offer và tiêu đề tour.</returns>
    private async Task<(IReadOnlyDictionary<long, decimal> OfferPrices, IReadOnlyDictionary<long, string> TourTitles)>
        SnapshotDatabaseAsync(CancellationToken cancellationToken)
    {
        await using var scope = _services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<IAppDbContext>();

        var offerPrices = await db.Offers.AsNoTracking()
            .ToDictionaryAsync(offer => offer.Id, offer => offer.OfferPrice, cancellationToken);
        var tourTitles = await db.Tours.AsNoTracking()
            .ToDictionaryAsync(tour => tour.Id, tour => tour.Name, cancellationToken);

        return (offerPrices, tourTitles);
    }
}

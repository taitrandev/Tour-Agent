using System.Text.Json;
using TourAgent.Evals.Models;

namespace TourAgent.Evals;

/// <summary>
/// In bảng tổng kết ra console và ghi báo cáo JSON chi tiết.
/// </summary>
public static class EvalReportWriter
{
    private static readonly JsonSerializerOptions ReportJsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    /// <summary>
    /// In pass rate theo nhóm, tổng token/chi phí/latency và các case flaky (khi --repeat > 1).
    /// </summary>
    /// <param name="results">Toàn bộ kết quả chạy.</param>
    public static void PrintSummary(IReadOnlyList<EvalCaseResult> results)
    {
        Console.WriteLine();
        Console.WriteLine("===== TỔNG KẾT =====");
        foreach (var group in results.GroupBy(r => r.Category).OrderBy(g => g.Key))
        {
            var passed = group.Count(r => r.Passed);
            Console.WriteLine($"{group.Key,-16} {passed}/{group.Count()}  ({100.0 * passed / group.Count():0.#}%)");
        }

        var totalPassed = results.Count(r => r.Passed);
        Console.WriteLine($"{"TỔNG",-16} {totalPassed}/{results.Count}  ({100.0 * totalPassed / Math.Max(1, results.Count):0.#}%)");
        Console.WriteLine($"Tokens: {results.Sum(r => r.TotalTokens):N0} | Cost ước tính: ${results.Sum(r => r.EstimatedCostUsd):0.0000} | Latency TB: {(results.Count == 0 ? 0 : (int)results.Average(r => r.LatencyMs))}ms");

        var flaky = results.GroupBy(r => r.CaseId).Where(g => g.Select(r => r.Passed).Distinct().Count() > 1).Select(g => g.Key).ToList();
        if (flaky.Count > 0)
        {
            Console.WriteLine($"Case FLAKY (lúc pass lúc fail): {string.Join(", ", flaky)}");
        }
    }

    /// <summary>
    /// Ghi báo cáo JSON vào thư mục đầu ra, tên file theo thời gian chạy.
    /// </summary>
    /// <param name="results">Toàn bộ kết quả chạy.</param>
    /// <param name="outputDirectory">Thư mục ghi báo cáo.</param>
    /// <returns>Đường dẫn file báo cáo.</returns>
    public static string WriteJson(IReadOnlyList<EvalCaseResult> results, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        var path = Path.Combine(outputDirectory, $"eval-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        File.WriteAllText(path, JsonSerializer.Serialize(results, ReportJsonOptions));
        return Path.GetFullPath(path);
    }
}

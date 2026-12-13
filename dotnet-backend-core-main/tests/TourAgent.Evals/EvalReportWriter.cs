using System.Text.Json;
using System.Text.Json.Nodes;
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
    /// Tổng hợp số liệu thống kê theo nhóm, tổng thể, token, chi phí, độ trễ và các case flaky.
    /// </summary>
    /// <param name="results">Toàn bộ kết quả chạy.</param>
    /// <returns>Bản tổng hợp thống kê.</returns>
    public static EvalReportSummary BuildSummary(IReadOnlyList<EvalCaseResult> results)
    {
        var byCategory = results
            .GroupBy(r => r.Category)
            .OrderBy(g => g.Key)
            .Select(group =>
            {
                var groupPassed = group.Count(r => r.Passed);
                var groupTotal = group.Count();
                return new EvalCategorySummary(
                    group.Key,
                    groupPassed,
                    groupTotal,
                    CalculatePassRatePercent(groupPassed, groupTotal));
            })
            .ToList();

        var totalPassed = results.Count(r => r.Passed);
        var totalCount = results.Count;
        var flakyCases = results
            .GroupBy(r => r.CaseId)
            .Where(g => g.Select(r => r.Passed).Distinct().Count() > 1)
            .Select(g => g.Key)
            .ToList();

        return new EvalReportSummary(
            DateTimeOffset.Now,
            totalPassed,
            totalCount - totalPassed,
            totalCount,
            CalculatePassRatePercent(totalPassed, totalCount),
            results.Sum(r => r.TotalTokens),
            results.Sum(r => r.EstimatedCostUsd),
            totalCount == 0 ? 0 : (int)results.Average(r => r.LatencyMs),
            flakyCases,
            byCategory);
    }

    /// <summary>
    /// In pass rate theo nhóm, tổng token/chi phí/latency và các case flaky (khi --repeat > 1).
    /// </summary>
    /// <param name="results">Toàn bộ kết quả chạy.</param>
    public static void PrintSummary(IReadOnlyList<EvalCaseResult> results)
    {
        var summary = BuildSummary(results);

        Console.WriteLine();
        Console.WriteLine("===== TỔNG KẾT =====");
        foreach (var group in summary.ByCategory)
        {
            Console.WriteLine($"{group.Category,-16} {group.Passed}/{group.Total}  ({group.PassRatePercent:0.#}%)");
        }

        Console.WriteLine($"{"TỔNG",-16} {summary.Passed}/{summary.Total}  ({summary.PassRatePercent:0.#}%)");
        Console.WriteLine($"Tokens: {summary.TotalTokens:N0} | Cost ước tính: ${summary.EstimatedCostUsd:0.0000} | Latency TB: {summary.AverageLatencyMs}ms");

        if (summary.FlakyCases.Count > 0)
        {
            Console.WriteLine($"Case FLAKY (lúc pass lúc fail): {string.Join(", ", summary.FlakyCases)}");
        }
    }

    /// <summary>
    /// Ghi báo cáo JSON (gồm phần tổng hợp và chi tiết từng case) vào thư mục đầu ra
    /// và cập nhật file <c>manifest.js</c> để <c>eval-viewer.html</c> tự động nạp khi mở trực tiếp.
    /// </summary>
    /// <param name="results">Toàn bộ kết quả chạy.</param>
    /// <param name="outputDirectory">Thư mục ghi báo cáo.</param>
    /// <returns>Đường dẫn file báo cáo.</returns>
    public static string WriteJson(IReadOnlyList<EvalCaseResult> results, string outputDirectory)
    {
        Directory.CreateDirectory(outputDirectory);
        var path = Path.Combine(outputDirectory, $"eval-{DateTime.Now:yyyyMMdd-HHmmss}.json");
        var report = new EvalReport(BuildSummary(results), results);
        File.WriteAllText(path, JsonSerializer.Serialize(report, ReportJsonOptions));
        WriteViewerManifest(outputDirectory);
        return Path.GetFullPath(path);
    }

    /// <summary>
    /// Gom toàn bộ file <c>eval-*.json</c> trong thư mục đầu ra vào <c>manifest.js</c>
    /// để trang <c>eval-viewer.html</c> có thể tự đọc qua thẻ script mà không bị chặn CORS trên <c>file://</c>.
    /// </summary>
    /// <param name="outputDirectory">Thư mục chứa các file kết quả eval.</param>
    public static void WriteViewerManifest(string outputDirectory)
    {
        var entries = Directory.GetFiles(outputDirectory, "eval-*.json")
            .OrderByDescending(Path.GetFileName)
            .Select(filePath => new JsonObject
            {
                ["name"] = Path.GetFileName(filePath),
                ["lastModified"] = new DateTimeOffset(File.GetLastWriteTimeUtc(filePath)).ToUnixTimeMilliseconds(),
                ["data"] = JsonNode.Parse(File.ReadAllText(filePath))
            })
            .ToList();

        var manifestPath = Path.Combine(outputDirectory, "manifest.js");
        var payload = "// Tự động sinh bởi EvalReportWriter — không sửa tay.\n"
            + $"window.__EVAL_MANIFEST__ = {JsonSerializer.Serialize(entries, ReportJsonOptions)};\n";
        File.WriteAllText(manifestPath, payload);
    }

    /// <summary>
    /// Tính tỷ lệ pass (%) làm tròn 1 chữ số thập phân.
    /// </summary>
    /// <param name="passed">Số lượt pass.</param>
    /// <param name="total">Tổng số lượt chạy.</param>
    /// <returns>Tỷ lệ phần trăm từ 0 đến 100.</returns>
    private static double CalculatePassRatePercent(int passed, int total)
        => total == 0 ? 0 : Math.Round(100.0 * passed / total, 1);
}

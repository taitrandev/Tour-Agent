namespace TourAgent.Evals.Models;

/// <summary>
/// Phần tổng hợp thống kê của một lần chạy eval.
/// </summary>
/// <param name="GeneratedAt">Thời điểm xuất báo cáo.</param>
/// <param name="Passed">Tổng số lượt chạy pass.</param>
/// <param name="Failed">Tổng số lượt chạy fail.</param>
/// <param name="Total">Tổng số lượt chạy.</param>
/// <param name="PassRatePercent">Tỷ lệ pass tổng thể (%).</param>
/// <param name="TotalTokens">Tổng số token tiêu thụ.</param>
/// <param name="EstimatedCostUsd">Tổng chi phí ước tính (USD).</param>
/// <param name="AverageLatencyMs">Độ trễ trung bình mỗi lượt chạy (ms).</param>
/// <param name="FlakyCases">Danh sách mã case có kết quả lúc pass lúc fail khi chạy lặp.</param>
/// <param name="ByCategory">Thống kê chi tiết theo từng nhóm case.</param>
public sealed record EvalReportSummary(
    DateTimeOffset GeneratedAt,
    int Passed,
    int Failed,
    int Total,
    double PassRatePercent,
    int TotalTokens,
    decimal EstimatedCostUsd,
    int AverageLatencyMs,
    IReadOnlyList<string> FlakyCases,
    IReadOnlyList<EvalCategorySummary> ByCategory);

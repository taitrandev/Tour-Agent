namespace TourAgent.Evals.Models;

/// <summary>
/// Thống kê kết quả eval theo từng nhóm case.
/// </summary>
/// <param name="Category">Tên nhóm case.</param>
/// <param name="Passed">Số lượt chạy pass.</param>
/// <param name="Total">Tổng số lượt chạy trong nhóm.</param>
/// <param name="PassRatePercent">Tỷ lệ pass (%).</param>
public sealed record EvalCategorySummary(
    string Category,
    int Passed,
    int Total,
    double PassRatePercent);

namespace TourAgent.Evals.Models;

/// <summary>
/// Cấu trúc file báo cáo JSON đầy đủ gồm phần tổng hợp và chi tiết từng case.
/// </summary>
/// <param name="Summary">Thống kê tổng hợp theo tổng thể và theo từng nhóm.</param>
/// <param name="Results">Danh sách kết quả chi tiết của từng lượt chạy case.</param>
public sealed record EvalReport(
    EvalReportSummary Summary,
    IReadOnlyList<EvalCaseResult> Results);

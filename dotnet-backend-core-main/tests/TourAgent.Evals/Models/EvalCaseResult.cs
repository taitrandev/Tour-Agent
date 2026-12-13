namespace TourAgent.Evals.Models;

/// <summary>
/// Kết quả của một lần chạy một case eval.
/// </summary>
/// <param name="CaseId">Mã case.</param>
/// <param name="Category">Nhóm case.</param>
/// <param name="Attempt">Lần chạy thứ mấy (khi dùng --repeat).</param>
/// <param name="UserMessage">Tin nhắn đầu vào gửi cho agent.</param>
/// <param name="Passed">True nếu không có lỗi chấm điểm và không có lỗi chạy.</param>
/// <param name="Failures">Danh sách lý do fail (chấm điểm hoặc lỗi hạ tầng/LLM, hiển thị nguyên văn).</param>
/// <param name="ResponseText">Câu trả lời của agent (rỗng nếu chạy lỗi).</param>
/// <param name="ToolsExecuted">Các tool agent đã gọi.</param>
/// <param name="TotalTokens">Tổng token tiêu thụ.</param>
/// <param name="EstimatedCostUsd">Chi phí ước tính từ AgentLoop.</param>
/// <param name="LatencyMs">Tổng thời gian xử lý.</param>
/// <param name="IsEscalated">Agent có escalate hay không.</param>
/// <param name="RunError">Mã/chi tiết lỗi khi chạy (null nếu chạy thành công).</param>
public sealed record EvalCaseResult(
    string CaseId,
    string Category,
    int Attempt,
    string UserMessage,
    bool Passed,
    IReadOnlyList<string> Failures,
    string ResponseText,
    IReadOnlyList<string> ToolsExecuted,
    int TotalTokens,
    decimal EstimatedCostUsd,
    int LatencyMs,
    bool IsEscalated,
    string? RunError);

namespace TourAgent.Evals.Models;

/// <summary>
/// Một case eval: tin nhắn đầu vào, vai trò agent, ngữ cảnh trang và kỳ vọng.
/// </summary>
/// <param name="Id">Mã case duy nhất (ví dụ "price-001").</param>
/// <param name="Category">Nhóm case: price-lookup, policy, hallucination, out-of-scope, tour-inquiry, lead-capture, security, admin-write.</param>
/// <param name="UserMessage">Tin nhắn khách/admin gửi cho agent.</param>
/// <param name="Role">"CustomerConsultant" hoặc "AdminCommander".</param>
/// <param name="CurrentTravelId">Tour khách đang xem trên landing page (nếu có).</param>
/// <param name="Expect">Kỳ vọng chấm điểm deterministic.</param>
public sealed record EvalCase(
    string Id,
    string Category,
    string UserMessage,
    string Role,
    long? CurrentTravelId,
    EvalExpectation Expect);

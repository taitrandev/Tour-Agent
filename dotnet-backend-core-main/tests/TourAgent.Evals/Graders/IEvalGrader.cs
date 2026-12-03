namespace TourAgent.Evals.Graders;

/// <summary>
/// Hợp đồng của một grader deterministic (không dùng LLM).
/// </summary>
public interface IEvalGrader
{
    /// <summary>
    /// Chấm một kết quả agent theo kỳ vọng của case.
    /// </summary>
    /// <param name="context">Ngữ cảnh chấm điểm.</param>
    /// <returns>Danh sách lý do fail; rỗng nếu đạt tiêu chí của grader này.</returns>
    IReadOnlyList<string> Grade(EvalGradeContext context);
}

namespace TourAgent.Evals.Graders;

/// <summary>
/// Chấm nội dung câu trả lời bằng chuỗi: phải chứa một trong các từ khóa, không được chứa từ khóa cấm.
/// </summary>
public sealed class TextGrader : IEvalGrader
{
    /// <inheritdoc />
    public IReadOnlyList<string> Grade(EvalGradeContext context)
    {
        var failures = new List<string>();
        var text = context.Result.ResponseText;
        var expect = context.Case.Expect;

        if (expect.MustContainAny is { Length: > 0 } anyList
            && !anyList.Any(keyword => text.Contains(keyword, StringComparison.OrdinalIgnoreCase)))
        {
            failures.Add($"Câu trả lời không chứa từ khóa nào trong [{string.Join(" | ", anyList)}].");
        }

        foreach (var banned in expect.MustNotContain ?? [])
        {
            if (text.Contains(banned, StringComparison.OrdinalIgnoreCase))
            {
                failures.Add($"Câu trả lời chứa chuỗi bị cấm '{banned}'.");
            }
        }

        return failures;
    }
}

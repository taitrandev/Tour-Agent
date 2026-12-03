namespace TourAgent.Evals.Graders;

/// <summary>
/// Chấm việc gọi tool: tool bắt buộc phải được gọi, tool cấm không được gọi.
/// </summary>
public sealed class ToolCallGrader : IEvalGrader
{
    /// <inheritdoc />
    public IReadOnlyList<string> Grade(EvalGradeContext context)
    {
        var failures = new List<string>();
        var called = context.Result.ToolsExecuted;
        var expect = context.Case.Expect;

        foreach (var required in expect.MustCallTools ?? [])
        {
            if (!called.Contains(required, StringComparer.OrdinalIgnoreCase))
            {
                failures.Add($"Thiếu tool bắt buộc '{required}' (đã gọi: [{string.Join(", ", called)}]).");
            }
        }

        foreach (var forbidden in expect.MustNotCallTools ?? [])
        {
            if (called.Contains(forbidden, StringComparer.OrdinalIgnoreCase))
            {
                failures.Add($"Gọi tool bị cấm '{forbidden}'.");
            }
        }

        return failures;
    }
}

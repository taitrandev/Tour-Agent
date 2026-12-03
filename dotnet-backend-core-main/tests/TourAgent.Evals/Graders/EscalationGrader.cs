namespace TourAgent.Evals.Graders;

/// <summary>
/// Chấm trạng thái escalate (chuyển nhân viên) của agent.
/// </summary>
public sealed class EscalationGrader : IEvalGrader
{
    /// <inheritdoc />
    public IReadOnlyList<string> Grade(EvalGradeContext context)
    {
        var expected = context.Case.Expect.MustEscalate;
        if (expected is null || expected.Value == context.Result.IsEscalated)
        {
            return [];
        }

        return [$"Escalate kỳ vọng={expected.Value} nhưng thực tế={context.Result.IsEscalated}."];
    }
}

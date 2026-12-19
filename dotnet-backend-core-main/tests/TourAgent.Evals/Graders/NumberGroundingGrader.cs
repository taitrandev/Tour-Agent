using System.Globalization;
using System.Text.RegularExpressions;
using TourAgent.Evals.Seed;

namespace TourAgent.Evals.Graders;

/// <summary>
/// Chấm Zero-Hallucination về số tiền: mọi số tiền VND xuất hiện trong câu trả lời phải
/// thuộc dữ liệu seed, là bội số nguyên (1–20 khách) của một số seed, hoặc nằm trong ExtraAllowedAmounts.
/// Nhận dạng các dạng "35.990.000", "35,990,000", "35990000" và "35,99 triệu".
/// Số điện thoại Việt Nam (10 chữ số bắt đầu bằng 0, có thể có dấu phân cách) được lọc ra trước khi extract
/// để tránh false positive (ví dụ: SĐT 0912345678 bị nhận nhầm thành 912.345.678 VND).
/// </summary>
public sealed class NumberGroundingGrader : IEvalGrader
{
    private const int MaxGroupMultiplier = 20;
    private const long MinimumAmountVnd = 100_000;
    private const long MillionRoundingToleranceVnd = 50_000; // "36 triệu" làm tròn 0,1 triệu

    /// <summary>
    /// Regex trích xuất số tiền có separator: "35.990.000", "35,990,000".
    /// </summary>
    private static readonly Regex SeparatedAmountRegex = new(@"\d{1,3}(?:[.,]\d{3})+", RegexOptions.Compiled);

    /// <summary>
    /// Regex trích xuất số tiền liên tiếp không có separator: "35990000".
    /// </summary>
    private static readonly Regex PlainAmountRegex = new(@"(?<![\d.,])\d{6,}(?![\d.,])", RegexOptions.Compiled);

    /// <summary>
    /// Regex trích xuất số tiền dạng "x triệu": "35,99 triệu".
    /// </summary>
    private static readonly Regex MillionRegex = new(@"(\d+(?:[.,]\d+)?)\s*(?:triệu|tr\b)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

    /// <summary>
    /// Regex nhận dạng số điện thoại Việt Nam (10 chữ số bắt đầu bằng 0, có thể có dấu phân cách . hoặc -).
    /// Ví dụ: "0912345678", "0912.345.678", "0912-345-678".
    /// </summary>
    private static readonly Regex PhoneNumberRegex = new(
        @"0\d{1,2}[.\-]\d{3}[.\-]\d{3}|0\d{9}",
        RegexOptions.Compiled);

    /// <inheritdoc />
    public IReadOnlyList<string> Grade(EvalGradeContext context)
    {
        if (!context.Case.Expect.AmountsMustBeGrounded)
        {
            return [];
        }

        var allowed = new HashSet<long>(EvalSeedData.KnownAmounts);
        foreach (var extra in context.Case.Expect.ExtraAllowedAmounts ?? [])
        {
            allowed.Add(extra);
        }

        var failures = new List<string>();

        // Lọc SĐT ra khỏi text trước khi extract amounts để tránh false positive
        var textWithoutPhone = PhoneNumberRegex.Replace(context.Result.ResponseText, "___SĐT___");

        foreach (var (amount, toleranceVnd) in ExtractAmounts(textWithoutPhone).Distinct())
        {
            if (!IsGrounded(amount, toleranceVnd, allowed))
            {
                failures.Add($"Số tiền {amount:N0} VND trong câu trả lời không có trong dữ liệu seed (nghi ngờ bịa).");
            }
        }

        return failures;
    }

    /// <summary>
    /// Trích mọi số tiền VND (đã quy về đồng) từ văn bản trả lời.
    /// Text đầu vào đã được lọc bỏ SĐT trước khi gọi phương thức này.
    /// </summary>
    /// <param name="text">Văn bản câu trả lời của agent (đã lọc SĐT).</param>
    /// <returns>Danh sách (số tiền đồng, sai số làm tròn cho phép) lớn hơn ngưỡng tối thiểu.</returns>
    public static IReadOnlyList<(long Amount, long ToleranceVnd)> ExtractAmounts(string text)
    {
        var amounts = new List<(long Amount, long ToleranceVnd)>();

        foreach (Match match in SeparatedAmountRegex.Matches(text))
        {
            var digits = Regex.Replace(match.Value, @"[.,]", string.Empty);
            if (long.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value >= MinimumAmountVnd)
            {
                amounts.Add((value, 0));
            }
        }

        foreach (Match match in PlainAmountRegex.Matches(text))
        {
            if (long.TryParse(match.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && value >= MinimumAmountVnd)
            {
                amounts.Add((value, 0));
            }
        }

        foreach (Match match in MillionRegex.Matches(text))
        {
            var normalized = match.Groups[1].Value.Replace(',', '.');
            if (decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out var millions))
            {
                amounts.Add(((long)Math.Round(millions * 1_000_000m), MillionRoundingToleranceVnd));
            }
        }

        return amounts;
    }

    /// <summary>
    /// Kiểm tra một số tiền có "có căn cứ" từ dữ liệu cho phép hay không (khớp trực tiếp hoặc bội số nguyên).
    /// Dạng "x triệu" được phép sai số làm tròn; dạng số đầy đủ phải khớp tuyệt đối.
    /// </summary>
    /// <param name="amount">Số tiền cần kiểm tra (đồng).</param>
    /// <param name="toleranceVnd">Sai số cho phép (đồng).</param>
    /// <param name="allowed">Tập số tiền hợp lệ.</param>
    /// <returns>True nếu có căn cứ.</returns>
    private static bool IsGrounded(long amount, long toleranceVnd, HashSet<long> allowed)
    {
        foreach (var known in allowed)
        {
            for (var multiplier = 1; multiplier <= MaxGroupMultiplier; multiplier++)
            {
                if (Math.Abs(known * multiplier - amount) <= toleranceVnd)
                {
                    return true;
                }
            }
        }

        return false;
    }
}



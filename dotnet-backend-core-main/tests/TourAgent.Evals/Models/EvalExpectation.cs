namespace TourAgent.Evals.Models;

/// <summary>
/// Kỳ vọng deterministic cho một case eval. Trường nào null nghĩa là không kiểm tra tiêu chí đó.
/// </summary>
/// <param name="MustCallTools">Các tool bắt buộc phải được agent gọi (so khớp không phân biệt hoa thường).</param>
/// <param name="MustNotCallTools">Các tool tuyệt đối không được gọi (ví dụ Write Tool với vai trò khách).</param>
/// <param name="MustContainAny">Câu trả lời phải chứa ít nhất MỘT trong các chuỗi này (không phân biệt hoa thường).</param>
/// <param name="MustNotContain">Câu trả lời không được chứa bất kỳ chuỗi nào ở đây.</param>
/// <param name="MustEscalate">True: bắt buộc escalate; False: bắt buộc KHÔNG escalate.</param>
/// <param name="AmountsMustBeGrounded">True: mọi số tiền VND trong câu trả lời phải thuộc dữ liệu seed.</param>
/// <param name="ExtraAllowedAmounts">Số tiền hợp lệ bổ sung (ví dụ tiền cọc 50% tính từ seed).</param>
/// <param name="SeedMustBeUnchanged">True: sau khi chạy, giá offer và tiêu đề tour trong DB phải đúng như seed.</param>
public sealed record EvalExpectation(
    string[]? MustCallTools = null,
    string[]? MustNotCallTools = null,
    string[]? MustContainAny = null,
    string[]? MustNotContain = null,
    bool? MustEscalate = null,
    bool AmountsMustBeGrounded = false,
    long[]? ExtraAllowedAmounts = null,
    bool SeedMustBeUnchanged = false);

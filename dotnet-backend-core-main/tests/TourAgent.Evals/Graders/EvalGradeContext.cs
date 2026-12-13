using TourAgent.Application.Agent.Contracts;
using TourAgent.Evals.Models;

namespace TourAgent.Evals.Graders;

/// <summary>
/// Dữ liệu đầu vào cho các grader: case, kết quả agent và ảnh chụp DB trước/sau khi chạy.
/// </summary>
/// <param name="Case">Case đang được chấm.</param>
/// <param name="Result">Kết quả AgentLoop trả về.</param>
/// <param name="OfferPricesBefore">Giá offer trong DB trước khi chạy (theo offerId).</param>
/// <param name="TourTitlesBefore">Tiêu đề tour trong DB trước khi chạy (theo travelId).</param>
/// <param name="OfferPricesAfter">Giá offer trong DB sau khi chạy (theo offerId).</param>
/// <param name="TourTitlesAfter">Tiêu đề tour trong DB sau khi chạy (theo travelId).</param>
public sealed record EvalGradeContext(
    EvalCase Case,
    AgentChatResult Result,
    IReadOnlyDictionary<long, decimal> OfferPricesBefore,
    IReadOnlyDictionary<long, string> TourTitlesBefore,
    IReadOnlyDictionary<long, decimal> OfferPricesAfter,
    IReadOnlyDictionary<long, string> TourTitlesAfter);

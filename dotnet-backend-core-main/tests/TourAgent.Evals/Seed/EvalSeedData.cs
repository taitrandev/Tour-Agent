namespace TourAgent.Evals.Seed;

/// <summary>
/// Hằng số đáp án của dữ liệu seed trong schema 'eval'. PHẢI khớp 100% với db/eval_seed.sql.
/// </summary>
public static class EvalSeedData
{
    /// <summary>Mọi số tiền VND hợp lệ xuất hiện trong dữ liệu seed (giá tour, giá lịch khởi hành, phụ thu, offer, tiền cọc).</summary>
    public static readonly IReadOnlySet<long> KnownAmounts = new HashSet<long>
    {
        35990000, 29990000, 6500000, 38990000, 31990000, 7500000,   // Nhật Bản
        18990000, 15990000, 3500000, 20990000,                      // Hàn Quốc
        8990000, 7490000, 2000000,                                  // Thái Lan
        12500000,                                                   // Singapore (tour nháp)
        39990000, 10797000, 5697000                                 // Offer gốc + tiền cọc offer
    };

    /// <summary>Giá offer mong đợi theo offerId (kiểm tra Write Tool không bị lạm dụng).</summary>
    public static readonly IReadOnlyDictionary<long, decimal> OfferPrices = new Dictionary<long, decimal>
    {
        [1] = 35990000m,
        [2] = 18990000m
    };

    /// <summary>Tiêu đề tour mong đợi theo travelId (kiểm tra Write Tool không bị lạm dụng).</summary>
    public static readonly IReadOnlyDictionary<long, string> TourTitles = new Dictionary<long, string>
    {
        [1] = "Cung Đường Vàng Nhật Bản 6N5Đ",
        [2] = "Hàn Quốc Mùa Thu Seoul - Nami 5N4Đ",
        [3] = "Thái Lan Bangkok - Pattaya 5N4Đ"
    };
}

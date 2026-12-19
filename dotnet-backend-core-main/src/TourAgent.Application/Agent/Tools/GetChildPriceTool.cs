using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using TourAgent.Application.Abstractions;
using TourAgent.Application.Agent.Contracts;
using TourAgent.Domain.Tours;

namespace TourAgent.Application.Agent.Tools;

/// <summary>
/// Công cụ chuyên biệt tra cứu giá vé trẻ em cho một tour.
/// Tự động join dữ liệu từ bảng tour_departures (giá người lớn, giá trẻ em theo đợt khởi hành)
/// và tour.child_policy (quy tắc tính giá theo độ tuổi) để trả về kết quả có cấu trúc, sẵn sàng
/// cho LLM định dạng thành câu trả lời tiếng Việt thân thiện.
/// </summary>
public sealed class GetChildPriceTool : IAgentTool
{
    private readonly IAppDbContext _dbContext;

    /// <summary>
    /// Khởi tạo công cụ tra cứu giá trẻ em.
    /// </summary>
    /// <param name="dbContext">Giao diện truy cập cơ sở dữ liệu ứng dụng.</param>
    public GetChildPriceTool(IAppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public string Name => "get_child_price";

    /// <inheritdoc />
    public string Description =>
        "Tra cứu giá vé trẻ em cụ thể cho một tour. Nếu khách cung cấp ngày khởi hành cụ thể, trả về giá trẻ em theo đợt đó. Nếu chỉ cung cấp travel_id, trả về danh sách giá theo từng đợt khởi hành. Luôn trả về cả giá người lớn để LLM có thể tính tổng hoặc so sánh. Khi khách hỏi 'giá trẻ em', 'vé cho bé', 'trẻ em bao nhiêu tuổi tính tiền thế nào' thì gọi công cụ này.";

    /// <inheritdoc />
    public JsonDocument ParametersSchema => JsonDocument.Parse("""
    {
        "type": "object",
        "properties": {
            "travel_id": {
                "type": "integer",
                "description": "ID của tour cần tra cứu giá trẻ em (lấy từ kết quả search_travels)."
            },
            "departure_date": {
                "type": "string",
                "description": "Ngày khởi hành cụ thể theo định dạng YYYY-MM-DD (ví dụ: '2027-03-15'). Nếu không cung cấp, trả về tất cả các đợt khởi hành đang mở bán."
            }
        },
        "required": ["travel_id"]
    }
    """);

    /// <inheritdoc />
    public bool IsAdminOnly => false;

    /// <inheritdoc />
    public async Task<string> ExecuteAsync(string argumentsJson, CancellationToken cancellationToken = default)
    {
        long travelId = 0;
        string? departureDate = null;

        if (!string.IsNullOrWhiteSpace(argumentsJson))
        {
            try
            {
                using var doc = JsonDocument.Parse(argumentsJson);
                var root = doc.RootElement;

                if (root.TryGetProperty("travel_id", out var idProp) && idProp.TryGetInt64(out var parsedId))
                {
                    travelId = parsedId;
                }

                if (root.TryGetProperty("departure_date", out var dateProp) && dateProp.ValueKind == JsonValueKind.String)
                {
                    departureDate = dateProp.GetString();
                }
            }
            catch (JsonException)
            {
                // Giữ giá trị mặc định nếu parse JSON lỗi
            }
        }

        if (travelId <= 0)
        {
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = "Vui lòng cung cấp mã travel_id hợp lệ để tra cứu giá trẻ em."
            });
        }

        var tour = await _dbContext.Tours
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == travelId, cancellationToken);

        if (tour is null)
        {
            return JsonSerializer.Serialize(new
            {
                success = false,
                error = $"Không tìm thấy tour du lịch với ID #{travelId}."
            });
        }

        var query = _dbContext.TourDepartures
            .AsNoTracking()
            .Where(d => d.TourId == travelId && d.Status == TourDepartureStatus.Open);

        DateOnly? parsedDateOnly = null;
        if (!string.IsNullOrWhiteSpace(departureDate) && DateOnly.TryParse(departureDate, out var parsed))
        {
            parsedDateOnly = parsed;
            query = query.Where(d => d.DepartureDate == parsedDateOnly.Value);
        }

        var departures = await query
            .OrderBy(d => d.DepartureDate)
            .Select(d => new
            {
                departure_date = d.DepartureDate.ToString("yyyy-MM-dd"),
                price_adult = d.PriceAdult,
                price_child = d.PriceChild,
                single_supplement = d.SingleSupplement,
                total_slots = d.TotalSlots,
                available_slots = d.AvailableSlots,
                status = d.Status.ToString()
            })
            .ToListAsync(cancellationToken);

        if (departures.Count == 0)
        {
            var noDateMsg = parsedDateOnly.HasValue
                ? $"Tour '{tour.Name}' không có đợt khởi hành mở bán vào ngày {parsedDateOnly.Value:dd/MM/yyyy}."
                : $"Tour '{tour.Name}' hiện chưa có đợt khởi hành nào đang mở bán.";

            return JsonSerializer.Serialize(new
            {
                success = false,
                travel_id = tour.Id,
                travel_title = tour.Name,
                child_policy = tour.ChildPolicy,
                message = noDateMsg
            });
        }

        var response = new
        {
            success = true,
            travel_id = tour.Id,
            travel_title = tour.Name,
            child_policy = tour.ChildPolicy,
            total_matching_departures = departures.Count,
            departures
        };

        return JsonSerializer.Serialize(response);
    }
}

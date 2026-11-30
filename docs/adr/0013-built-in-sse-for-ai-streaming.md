# ADR-0013: Built-in Server-Sent Events (TypedResults.ServerSentEvents) for AI Streaming

- **Trạng thái**: Accepted (Đã chấp thuận & Áp dụng)
- **Ngày quyết định**: 2026-11-30
- **Người tham gia**: User (Product Owner) & Antigravity Agent
- **Phạm vi ảnh hưởng**: `TourAgent.Api` (`AgentController`, `Program.cs`), `tour-agent-frontend` (`streamSSE`)

---

> [!IMPORTANT]
> ### 🛑 NGUYÊN TẮC BẤT DI BẤT DỊCH CHO AI AGENT (Golden Rules)
> - **✅ ĐƯỢC PHÉP**: Mọi endpoint streaming SSE trong `TourAgent.Api` phải trả về `IResult` thông qua `TypedResults.ServerSentEvents(...)` của ASP.NET Core 10, kèm `[ProducesResponseType<T>(StatusCodes.Status200OK, "text/event-stream")]` để giữ tài liệu Swagger. Không truyền tham số `eventType` ở tầng SSE frame để giữ định dạng `data: {json}\n\n` tương thích với `streamSSE` ở frontend.
> - **❌ TUYỆT ĐỐI CẤM**: Không dùng `[Produces("text/event-stream")]` kết hợp với `IAsyncEnumerable<T>` trong MVC Controller (gây lỗi `406 Not Acceptable`). Không tự viết `TextOutputFormatter` tùy chỉnh hoặc tự ghi `Response.WriteAsync` + `FlushAsync` thủ công (vi phạm YAGNI). Không cấu hình lặp `AddJsonOptions` / `ConfigureHttpJsonOptions` nếu chỉ sử dụng `camelCase` mặc định.

---

## 1. Bối Cảnh & Vấn Đề (Context & Problem Statement)

Khi triển khai 2 endpoint streaming AI (`POST /api/v1/agent/chat/stream` và `POST /api/v1/agent/admin/chat/stream`) trong `AgentController.cs`, mã nguồn ban đầu sử dụng:

```csharp
[HttpPost("chat/stream")]
[Produces("text/event-stream")]
public async IAsyncEnumerable<AgentStreamEvent> StreamChatAsync(...)
```

Ở phía frontend (`tour-agent-frontend/src/api/client.ts`), `streamSSE` gửi header `Accept: text/event-stream`. Vì MVC Controllers mặc định chỉ đăng ký `OutputFormatter` cho `application/json` (không có formatter cho `text/event-stream`), ASP.NET Core MVC không tìm được formatter phù hợp để serialize `IAsyncEnumerable<AgentStreamEvent>` và trả về lỗi **`406 Not Acceptable`** ngay từ tầng content negotiation trước khi `AgentLoop` kịp chạy.

---

## 2. Các Lựa Chọn Đã Xem Xét (Options Considered)

- **Phương án A (Được chọn) — `TypedResults.ServerSentEvents` (ASP.NET Core 10 Built-in)**:
  - Sử dụng trực tiếp `TypedResults.ServerSentEvents(_agentLoop.StreamRunAsync(input, cancellationToken))` và đổi kiểu trả về của action sang `IResult`.
  - Framework tự động thiết lập `Content-Type: text/event-stream`, `Cache-Control: no-cache`, tắt response buffering, serialize từng item sang `data: {json}\n\n` và gọi `FlushAsync`.
- **Phương án B (Bị bác bỏ) — Ghi SSE thủ công qua `HttpContext.Response`**:
  - Tự set header, tự serialize JSON, tự ghi `data: ...\n\n` và `FlushAsync` trong vòng lặp `await foreach`.
  - Bị bác bỏ vì phải tự viết lại toàn bộ cơ chế xử lý flush/disconnect/headers (~15–20 dòng lặp lại mỗi endpoint) trong khi .NET 10 đã có sẵn.
- **Phương án C (Bị bác bỏ) — Tự viết `TextOutputFormatter` cho `text/event-stream`**:
  - Giữ nguyên chữ ký `IAsyncEnumerable<T>` + `[Produces("text/event-stream")]`.
  - Bị bác bỏ vì tạo thêm abstraction không cần thiết (trái nguyên tắc YAGNI) và dễ phát sinh lỗi buffering.
- **Phương án D (Bị bác bỏ) — Bỏ `[Produces("text/event-stream")]`, trả JSON array streaming**:
  - Bị bác bỏ vì phá vỡ chuẩn SSE (`streamSSE` ở frontend và dễ bị reverse proxy của Azure Container Apps buffer toàn bộ response).

---

## 3. Quyết Định Kiến Trúc (Decision Outcome)

Chuẩn hóa toàn bộ endpoint SSE trong `TourAgent.Api` sang dùng `TypedResults.ServerSentEvents` của ASP.NET Core 10. Đồng thời, vì cả MVC (`AddControllers`) và Minimal API / `IResult` (`Http.Json`) đều sử dụng `JsonSerializerDefaults.Web` theo mặc định (đã bật sẵn `CamelCase` và `PropertyNameCaseInsensitive = true`), `Program.cs` chỉ cần giữ gọn `builder.Services.AddControllers();` mà không cần lặp lại cấu hình `camelCase` thủ công.

### Mã Nguồn / Cấu Hình Mẫu Chuẩn (Standard Code Example):

```csharp
[HttpPost("chat/stream")]
[ProducesResponseType<AgentStreamEvent>(StatusCodes.Status200OK, "text/event-stream")]
public IResult StreamChatAsync(
    [FromBody] ChatRequest request,
    CancellationToken cancellationToken)
{
    var convId = request.ConversationId ?? DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();

    var input = new AgentChatInput(
        ConversationId: convId,
        UserMessage: request.Message,
        CurrentTravelId: request.CurrentTravelId,
        CurrentTravelTitle: request.CurrentTravelTitle,
        Country: request.Country,
        Role: AgentRole.CustomerConsultant);

    // Dùng SSE built-in của ASP.NET Core 10: tự set header, format "data:" và flush từng event
    return TypedResults.ServerSentEvents(_agentLoop.StreamRunAsync(input, cancellationToken));
}
```

---

## 4. Hệ Quả & Đánh Đổi (Consequences & Trade-offs)

### Ưu điểm (Pros)
- **Tối giản & Chuẩn Framework**: Chỉ mất 1 dòng `TypedResults.ServerSentEvents(...)` cho mỗi endpoint, không cần thêm NuGet package hay custom formatter.
- **Tương thích Proxy / Cloud**: Tự động gửi đủ header chống cache/buffering, hoạt động ổn định qua ingress của Azure Container Apps.
- **Giữ nguyên Contract**: `AgentLoop.StreamRunAsync` (`IAsyncEnumerable<AgentStreamEvent>`) và `streamSSE` trên frontend không phải thay đổi cấu trúc.

### Đánh đổi / Điểm cần lưu ý (Cons / Trade-offs)
- **Tách biệt cấu hình JSON giữa MVC và `IResult`**: `TypedResults.ServerSentEvents` dùng `Microsoft.AspNetCore.Http.Json.JsonOptions`, còn MVC dùng `Microsoft.AspNetCore.Mvc.JsonOptions`. Hiện tại cả hai đều dùng mặc định `JsonSerializerDefaults.Web` (`camelCase`) nên hoàn toàn đồng nhất. Tuy nhiên, nếu trong tương lai dự án cần thêm rule JSON tùy chỉnh (ví dụ `JsonStringEnumConverter` hoặc `DefaultIgnoreCondition = WhenWritingNull`), bắt buộc phải cấu hình đồng bộ cho cả `AddJsonOptions` lẫn `ConfigureHttpJsonOptions`.
- **Tài liệu Swagger**: Khi action trả về `IResult`, phải gắn `[ProducesResponseType<AgentStreamEvent>(StatusCodes.Status200OK, "text/event-stream")]` để OpenAPI/Swagger nhận diện đúng schema.

---

## 5. Kiểm Thử Bảo Vệ (Verification & Test Guard)
- Kiểm tra build toàn bộ solution và bộ Architecture/Unit Tests bằng lệnh:
  ```bash
  dotnet test dotnet-backend-core-main/TourAgent.slnx
  ```
- Kiểm tra type-check frontend:
  ```bash
  cd tour-agent-frontend && npx tsc -b --noEmit
  ```

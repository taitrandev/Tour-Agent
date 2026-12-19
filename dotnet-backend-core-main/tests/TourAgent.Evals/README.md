# TourAgent.Evals — Bộ đánh giá (Eval) AI Agent

Project console đánh giá độ chính xác của `AgentLoop` (dùng chung cho Telegram và Chat Box Landing Page) với **LLM thật** và **Supabase schema `eval`** (cách ly hoàn toàn khỏi `public`).

> Project này nằm **ngoài** `TourAgent.slnx` để không làm chậm hoặc gây flaky cho `dotnet test` (gọi LLM thật, tốn token).

## 1. Chuẩn bị Database trên Supabase (chỉ làm 1 lần đầu)

Mở **Supabase SQL Editor**, chạy theo thứ tự:
1. `dotnet-backend-core-main/db/eval_schema.sql` — tạo schema `eval` và toàn bộ bảng cần thiết.
2. `dotnet-backend-core-main/db/eval_seed.sql` — nạp dữ liệu tour, lịch khởi hành và offer cố định (nguồn đáp án).

> Trước mỗi lần chạy lại toàn bộ eval (đặc biệt sau khi chạy nhóm `admin-write`), hãy chạy lại `db/eval_seed.sql` để reset dữ liệu về trạng thái chuẩn.

## 2. Chạy Eval (Zero-Setup — không cần set biến môi trường)

`EvalHost` tự động:
- Đọc `ConnectionStrings:DefaultConnection` từ `src/TourAgent.Api/appsettings.Development.json` (hoặc `appsettings.json`) và **ép cứng `SearchPath=eval`** để cô lập tuyệt đối khỏi `public`.
- Đọc `llm_settings` trực tiếp từ bảng `public.system_settings` (chỉ đọc).

```powershell
# Chạy toàn bộ 40 cases (7 nhóm + admin-write)
dotnet run --project dotnet-backend-core-main/tests/TourAgent.Evals

# Chỉ chạy 1 nhóm (price-lookup, policy, hallucination, out-of-scope, tour-inquiry, lead-capture, security, admin-write)
dotnet run --project dotnet-backend-core-main/tests/TourAgent.Evals -- --category security

# Chạy 1 case cụ thể và lặp 3 lần để đo độ ổn định (flakiness)
dotnet run --project dotnet-backend-core-main/tests/TourAgent.Evals -- --case price-001 --repeat 3
```

Kết quả JSON chi tiết được xuất ra thư mục `dotnet-backend-core-main/tests/TourAgent.Evals/eval-results/eval-{timestamp}.json` (có thể đổi bằng `--out <path>`).
- Exit code `0`: 100% pass.
- Exit code `1`: có ít nhất 1 case fail.
- Exit code `2`: lỗi cấu hình hoặc hạ tầng.

> **Xem kết quả trực quan (không cần mở JSON thô)**: Double-click mở trực tiếp file `dotnet-backend-core-main/tests/TourAgent.Evals/eval-viewer.html` trên trình duyệt — trang tự động nạp danh sách kết quả từ `eval-results/manifest.js` (hoặc bấm **Chọn thư mục** / kéo-thả file JSON bất kỳ để xem thêm).

## 3. Tùy chọn Override (nếu cần chạy DB/Key khác mặc định)

```powershell
$env:EVAL_DB_CONNECTION = "Host=...;Database=postgres;Username=...;Password=...;"
$env:CLAUDE_API_KEY = "sk-ant-..."
```

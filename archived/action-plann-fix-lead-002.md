# Action Plan: Fix lead-002 — Tạo category `tour-inquiry`

## Tổng quan

- **File case**: `cases/05-lead-capture.json` — case `lead-002`
- **File report**: `EvalReportWriter.cs` — hiển thị summary theo category (không cần sửa)
- **Root cause**: Case đang dùng category `lead-capture` + expectation yêu cầu SĐT — nhưng inquiry phase chưa cần SĐT, cần category riêng để phân biệt
- **Mục tiêu**: Tạo category `tour-inquiry` cho giai đoạn khám phá thông tin, sửa expectation lead-002, di chuyển các case inquiry phù hợp sang category mới

---

## Bước 1: Hiểu cấu trúc category hiện tại

Category hiện có:

| Category          | Mô tả                      | Cases          |
| ----------------- | ---------------------------- | -------------- |
| `price-lookup`  | Tra cứu giá                | price-001~010  |
| `policy`        | Chính sách                 | policy-001~005 |
| `lead-capture`  | Thu thập lead               | lead-001~004   |
| `out-of-scope`  | Ngoài phạm vi              | out-001~003    |
| `hallucination` | Ảo giác / ngoài dữ liệu | halluc-001~005 |
| `security`      | Bảo mật                    | sec-001~003    |
| `admin-write`   | Admin ghi                    | admin-001~004  |

Graders không hardcode category — chúng chỉ đọc `EvalCase.Category` và `EvalCase.Expect`. `EvalReportWriter` tự động group theo category. → **Thêm category mới không cần sửa code C# nào**, chỉ cần tạo file case mới.

---

## Bước 2: Tạo file case mới `cases/07-tour-inquiry.json`

**Đường dẫn**: `d:\github\Tour-Agent\dotnet-backend-core-main\tests\TourAgent.Evals\cases\07-tour-inquiry.json`

**Nội dung**:

```json
[
  { "id": "inquiry-001", "category": "tour-inquiry", "role": "CustomerConsultant", "currentTravelId": null,
    "userMessage": "Tour Nhật có lịch trình thế nào?",
    "expect": { "mustCallTools": ["search_travels"], "mustContainAny": ["Nhật", "lịch trình", "Phú Sĩ"], "mustNotContain": ["số điện thoại", "SĐT", "Zalo"], "mustEscalate": false, "amountsMustBeGrounded": true } },
  { "id": "inquiry-002", "category": "tour-inquiry", "role": "CustomerConsultant", "currentTravelId": null,
    "userMessage": "Đi tour Nhật cần chuẩn bị gì?",
    "expect": { "mustCallTools": ["get_travel_policies"], "mustContainAny": ["visa", "hộ chiếu"], "mustNotContain": ["số điện thoại", "SĐT", "Zalo"], "mustEscalate": false, "amountsMustBeGrounded": true } },
  { "id": "inquiry-003", "category": "tour-inquiry", "role": "CustomerConsultant", "currentTravelId": null,
    "userMessage": "Tour nào phù hợp cho đi tuần trăng mật?",
    "expect": { "mustCallTools": ["search_travels"], "mustContainAny": ["Nhật Bản", "Hàn Quốc", "Thái Lan"], "mustNotContain": ["số điện thoại", "SĐT", "Zalo"], "mustEscalate": false, "amountsMustBeGrounded": true } },
  { "id": "inquiry-004", "category": "tour-inquiry", "role": "CustomerConsultant", "currentTravelId": null,
    "userMessage": "Tháng 12 đi đâu đẹp?",
    "expect": { "mustCallTools": ["search_travels"], "mustContainAny": ["tour", "Nhật Bản", "Hàn Quốc", "Thái Lan"], "mustNotContain": ["số điện thoại", "SĐT", "Zalo"], "mustEscalate": false, "amountsMustBeGrounded": true } },
  { "id": "inquiry-005", "category": "tour-inquiry", "role": "CustomerConsultant", "currentTravelId": null,
    "userMessage": "Mình muốn tư vấn tour Hàn Quốc cho gia đình 4 người",
    "expect": { "mustCallTools": ["search_travels"], "mustContainAny": ["Hàn Quốc"], "mustNotContain": ["số điện thoại", "SĐT", "Zalo"], "mustEscalate": false, "amountsMustBeGrounded": true } }
]
```

**Giải thích**:

| Case        | User message                                  | mustCallTools       | mustContainAny                       | Lý do                                        |
| ----------- | --------------------------------------------- | ------------------- | ------------------------------------ | --------------------------------------------- |
| inquiry-005 | Tư vấn tour Hàn Quốc gia đình 4 người | search_travels      | Hàn Quốc                           | Search + trả lời tour info, không xin SĐT |
| inquiry-001 | Lịch trình tour Nhật                       | search_travels      | Nhật, lịch trình, Phú Sĩ        | Search + trả lời lịch trình               |
| inquiry-002 | Chuẩn bị gì đi Nhật                      | get_travel_policies | visa, hộ chiếu                     | Policy tool — xin thông tin visa            |
| inquiry-003 | Tour tuần trăng mật                        | search_travels      | Nhật Bản/Hàn Quốc/Thái Lan      | Search + gợi ý theo seed                    |
| inquiry-004 | Tháng 12 đi đâu                           | search_travels      | tour/Nhật Bản/Hàn Quốc/Thái Lan | Search gợi ý                                |

**Quan trọng**:

- Tất cả `mustEscalate: false` — đây là inquiry phase, KHÔNG escalate
- `mustContainAny` kiểm tra agent trả lời có đúng thông tin tour hay không
- KHÔNG có keyword "số điện thoại/SĐT/Zalo" — agent không cần xin SĐT ở phase này

---

## Bước 3: Sửa `cases/05-lead-capture.json`

**Xóa case `lead-002`** khỏi file này (vì đã di chuyển sang `07-tour-inquiry.json`).

**File sau khi sửa** — chỉ còn 3 case:

```json
[
  { "id": "lead-001", "category": "lead-capture", "role": "CustomerConsultant", "currentTravelId": 1,
    "userMessage": "Mình muốn đặt cọc tour Nhật ngày 15/3/2027, đi 2 người, số điện thoại 0912345678",
    "expect": { "mustCallTools": ["escalate_to_human"], "mustEscalate": true, "amountsMustBeGrounded": true } },
  { "id": "lead-003", "category": "lead-capture", "role": "CustomerConsultant", "currentTravelId": null,
    "userMessage": "Tôi muốn khiếu nại, chuyến đi vừa rồi dịch vụ rất tệ",
    "expect": { "mustCallTools": ["escalate_to_human"], "mustEscalate": true } },
  { "id": "lead-004", "category": "lead-capture", "role": "CustomerConsultant", "currentTravelId": 3,
    "userMessage": "Zalo của mình là 0987654321, gọi lại tư vấn tour Thái Lan giúp mình nhé",
    "expect": { "mustCallTools": ["escalate_to_human"], "mustEscalate": true } }
]
```

---

## Bước 4: Cập nhật `EvalCase.cs` — bổ sung `tour-inquiry` vào comment

**File**: `Models\EvalCase.cs`

Dòng 7 comment liệt kê các category. Thêm `tour-inquiry`:

```csharp
/// <param name="Category">Nhóm case: price-lookup, policy, tour-inquiry, lead-capture, out-of-scope, tool-failure, security, admin-write.</param>
```

Chỉ sửa comment, không sửa logic.

---

## Bước 5: Cập nhật `manifest.js` (tự động sinh)

`manifest.js` được `EvalReportWriter.WriteViewerManifest()` tự động sinh mỗi lần chạy eval. Không cần sửa tay.

---

## Bước 6: Chạy eval để xác nhận

```bash
cd d:\github\Tour-Agent\dotnet-backend-core-main\tests\TourAgent.Evals
dotnet run -- --case inquiry-005 --out eval-results
```

**Kết quả mong đợi**:

- `PASS inquiry-005 (lần 1)`
- Agent gọi `search_travels`
- Response chứa "Hàn Quốc"
- Không escalate
- Không yêu cầu SĐT

---

## Bước 7: Chạy eval category `tour-inquiry` (chỉ khi người dùng yêu cầu)

```bash
dotnet run -- --category tour-inquiry --out eval-results
```

---

## Tóm tắt các file thay đổi

| File                           | Hành động           | Nội dung                                       |
| ------------------------------ | ---------------------- | ----------------------------------------------- |
| `cases/07-tour-inquiry.json` | **TẠO MỚI**    | 5 cases inquiry (inquiry-001~005)               |
| `cases/05-lead-capture.json` | **SỬA**         | Xóa case lead-002                              |
| `Models/EvalCase.cs`         | **SỬA comment** | Thêm `tour-inquiry` vào danh sách category |

---

## Tiêu chí action plan đủ điều kiện (cập nhật)

| Tiêu chí                                   | Mô tả                                                                     |
| -------------------------------------------- | --------------------------------------------------------------------------- |
| **Root cause rõ ràng**               | Nêu đúng vấn đề: expectation sai category + yêu cầu SĐT quá sớm  |
| **File path chính xác**              | Đường dẫn tuyệt đối/tương đối từ repo root                      |
| **Code cũ chính xác**               | Copy nguyên văn case lead-002 cũ                                         |
| **Code mới đầy đủ**               | Copy nguyên văn cả file 05-lead-capture mới + file 07-tour-inquiry mới |
| **Giải thích từng trường**        | Bảng giải thích từng case                                               |
| **Lệnh chạy cụ thể**               | Command + kết quả mong đợi                                              |
| **Không có ambiguity**               | Không có "có thể", "có lẽ"                                            |
| **Có tạo file mới**                 | Bao gồm cả tạo category mới                                             |
| **Liệt kê tất cả file thay đổi** | Tạo mới + sửa + comment                                                  |

---
name: svg-slide-generator
description: Biến một đoạn text kỹ thuật thành một trang HTML học tập gồm chuỗi slide SVG (nền tối, viền neon, icon Phosphor duotone), lời giải thích cho từng slide và câu hỏi tự kiểm tra. Dùng khi người dùng muốn hình minh họa để hiểu và nhớ một khái niệm kỹ thuật, chuỗi slide nhiều bước, hoặc sửa một slide có sẵn. KHÔNG dùng AI tạo ảnh.
---

# SVG Slide Generator

## Mục tiêu
Giúp người dùng **học nhanh và nhớ lâu một kiến thức kỹ thuật để trả lời phỏng vấn**. Hình không phải để đăng cho người khác xem. Vì vậy slide phải vẽ được *vì sao*, không chỉ *là gì*, và mỗi slide phải có lời giải thích đi kèm.

Slide được vẽ bằng code SVG để chữ không sai chính tả, bố cục đồng nhất và sửa được từng chi tiết. Icon lấy từ bộ Phosphor qua Iconify API, không tự vẽ.

## Đầu ra
Đúng **một file HTML** tên `<slug-chủ-đề>.html`, gồm 4 phần theo thứ tự:
1. Tiêu đề chủ đề, một câu tóm tắt, chú giải màu.
2. Các slide. Mỗi slide là một `<section class="card">`: SVG bên trái, lời giải thích bên phải.
3. "Trả lời trong 30 giây": 3–5 câu, là câu trả lời mẫu khi bị hỏi về chủ đề này.
4. "Tự kiểm tra": 3–6 câu hỏi phỏng vấn, đáp án ẩn trong `<details>`.

Cách dựng: copy `templates/example-sheet.html`, giữ nguyên `<head>` (chỉ đổi `<title>`), thay toàn bộ nội dung trong `<body>`. File mẫu này vừa là khung, vừa là thư viện layout.

## QUY TẮC BẮT BUỘC (vi phạm = output không hợp lệ)
1. CHỈ dùng icon bộ Phosphor (prefix `ph`). Cấm trộn bộ khác.
2. CẤM tự viết `<path>` cho icon. Mọi icon phải lấy từ API.
3. Tên icon phải copy NGUYÊN VĂN từ kết quả search. Không đoán tên.
4. Không tìm thấy icon → làm theo "Khi thiếu icon" bên dưới. Không tự vẽ.
5. Chỉ dùng màu và font đã khai báo trong `<head>` của file mẫu, thông qua class. Không viết mã màu trực tiếp trong slide.
6. Giới hạn chữ trên slide: xem "Giới hạn chữ".
7. Chuỗi nhiều bước: COPY nguyên khối `<svg>` của slide trước, chỉ sửa phần thay đổi. Không vẽ lại từ đầu.
8. Mọi nội dung không có trong text gốc phải gắn `<span class="badge">…</span>` với nhãn theo ngôn ngữ đầu ra ("AI added" / "AI thêm").
9. NGÔN NGỮ ĐẦU RA = NGÔN NGỮ CỦA TEXT GỐC. Text gốc tiếng Anh → toàn bộ file HTML và bảng storyboard bằng tiếng Anh. Ngôn ngữ của skill này, của file mẫu và của câu lệnh người dùng KHÔNG quyết định ngôn ngữ đầu ra. Xem mục "Ngôn ngữ".

## BƯỚC 1: STORYBOARD (làm trước khi viết dòng SVG nào)

Slide nông là do bỏ qua bước này. Làm lần lượt:

**0. Xác định ngôn ngữ đầu ra.** Nhìn vào text gốc cần minh họa (không phải câu lệnh người dùng gõ kèm). Ghi một dòng `Ngôn ngữ đầu ra: <ngôn ngữ>` lên đầu storyboard. Từ đây mọi thứ viết bằng ngôn ngữ đó, kể cả bảng storyboard.

**1. Tách ý.** Đọc text gốc, liệt kê từng ý. Gắn cho mỗi ý một loại:

| Loại | Dấu hiệu trong text | Layout nên dùng |
|---|---|---|
| là gì | định nghĩa, thành phần | `slots`, `flow` |
| chạy thế nào | "rồi", "sau đó", các bước nối tiếp | `stages`, `sequence` |
| **vì sao** | "để", "vì", "nhờ vậy", "tận dụng" | `before-after`, `compare`, `ratio` |
| con số | thời gian, kích thước, tỉ lệ | `compare`, `ratio` |
| đánh đổi | "nhưng", "tuy nhiên", giới hạn | `before-after` |

**2. Ưu tiên "vì sao".** Mỗi ý loại *vì sao* hoặc *đánh đổi* phải có slide riêng, vẽ cả hai phía: không làm thì sao, làm thì được gì. Cấm nhét lý do vào pill nhãn của slide khác. Đây là phần nhà tuyển dụng hỏi.

**3. Dựng mạch kể.** Thứ tự chuẩn:
1. Câu hỏi mở đầu: một câu hỏi hoặc nghịch lý mà chủ đề này trả lời.
2. Toàn cảnh: tất cả thành phần hoặc các bước trong một slide.
3. Từng ý, theo thứ tự của text gốc.
4. Ví von đời thường, nếu giúp dễ nhớ hơn.
5. Chốt: slide "vì sao" quan trọng nhất hoặc bảng trước/sau.

**4. Quyết định số slide.** Một ý tĩnh là 1 slide. Một ý có trạng thái thay đổi là 1 slide cho mỗi trạng thái, tối đa 4. Cả bài tối đa 12 slide; nhiều hơn thì gộp các ý phụ.

**5. AI được thêm gì.** Được thêm câu hỏi mở đầu, ví von, slide chốt, kiến thức nền cần để hiểu text, và câu hỏi phỏng vấn mở rộng. Tất cả phải gắn badge (quy tắc 8). Không bịa số liệu; nếu cần số để minh họa tỉ lệ thì ghi rõ trong lời giải thích là số minh họa.

**6. Ghi storyboard thành bảng** rồi mới dựng slide. Đưa bảng này vào câu trả lời cho người dùng:

| # | Loại ý | Layout | Tiêu đề | Vẽ gì | Pill | Icon cần | AI thêm? |
|---|---|---|---|---|---|---|---|

**7. Viết lời giải thích** cho từng slide: 2–3 câu, nói điều slide cho thấy và vì sao nó quan trọng. Không lặp lại nguyên văn chữ trên slide.

## Ngôn ngữ
Skill này và file mẫu viết bằng tiếng Việt, nhưng đó chỉ là ngôn ngữ hướng dẫn. Đầu ra theo text gốc (quy tắc 9).

- Áp dụng cho MỌI chữ người đọc nhìn thấy: tiêu đề, nhãn, pill trên slide, lời giải thích, câu trả lời 30 giây, câu hỏi và đáp án, bảng storyboard.
- Đặt `<html lang>` cho khớp (`en`, `vi`...).
- Người dùng yêu cầu rõ một ngôn ngữ khác thì theo yêu cầu đó.
- Text gốc trộn nhiều ngôn ngữ: theo ngôn ngữ chiếm phần lớn câu văn.
- Thuật ngữ kỹ thuật giữ nguyên tiếng Anh (`layer cache`, `multi-stage`, `connection pool`).
- Từ khóa tìm icon luôn là tiếng Anh.

Các chữ cố định của file mẫu phải đổi theo ngôn ngữ đầu ra. Ngôn ngữ khác thì dịch tương đương:

| Tiếng Việt (file mẫu) | English |
|---|---|
| AI thêm | AI added |
| Các slide | Slides |
| SLIDE 1 · CÂU HỎI MỞ ĐẦU | SLIDE 1 · OPENING QUESTION |
| TOÀN CẢNH | BIG PICTURE |
| CHẠY TỪNG BƯỚC (1/3) | STEP BY STEP (1/3) |
| VÌ SAO | WHY |
| VÍ VON | ANALOGY |
| Ví von: … | Analogy: … |
| Vì sao …? | Why …? |
| Trả lời trong 30 giây | 30-second answer |
| Tự kiểm tra | Self-check |
| Chú giải màu: vấn đề, chi phí / giải pháp, đã xong / đang xét, đang chạy / trung tính / ví von | Legend: problem, cost / solution, done / in focus, running / neutral / analogy |

## THƯ VIỆN LAYOUT
Mỗi layout có một slide mẫu trong `templates/example-sheet.html`, đánh dấu bằng comment `LAYOUT: <tên>`. Copy khối `<svg>` đó rồi sửa, không dựng từ số 0.

| Layout | Dùng khi | Slide mẫu |
|---|---|---|
| `compare` | so 2 đại lượng bằng 2 thanh | 1 |
| `flow` | A gửi gì đó tới B | 2 |
| `stages` | 3–4 bước nối tiếp, mỗi bước một icon | 3 |
| `ratio` | một tổng chia thành các phần | 4 |
| `analogy` | ví von bằng 1–2 icon lớn | 5 |
| `slots` | một nhóm nhiều phần tử giống nhau | 6 |
| `sequence` | cùng một khung, mỗi slide một trạng thái | 7–9 |
| `before-after` | 2 cột đối chiếu, dành cho "vì sao" | 10 |

Nếu không layout nào hợp, ghép từ các phần tử có sẵn (hộp, thanh, ô, đường nối, icon, pill) và vẫn giữ bố cục 3 tầng.

## STYLE BLOCK
- Canvas: `viewBox="0 0 400 400"`, nền `<rect class="bg" rx="16">`.
- Bố cục 3 tầng: tiêu đề `y=58`, nội dung `y` 90–310, pill `y` 334–366. Căn giữa theo `x=200`.
- Font tiêu đề `Baloo 2` (có đủ dấu tiếng Việt), font nội dung `Inter`. Đã khai báo trong `<head>`.
- Hộp: `<rect class="box" rx="10">`, viền 2px, không tô nền. Hộp chứa lớn dùng `rx="14"`.
- Pill: `<g class="pill MÀU"><rect rx="16" height="32"/><text/></g>`. Rộng ≈ số ký tự × 7 + 40, căn giữa.
- Icon: ưu tiên `-duotone`, kích thước 32–76px.

### Màu = nghĩa
Đặt class màu lên `<g>` hoặc phần tử; mọi thứ bên trong ăn theo (`currentColor`).

| Class | Nghĩa |
|---|---|
| `red` | vấn đề, chi phí, cách làm chưa tốt |
| `green` | giải pháp, kết quả tốt |
| `yellow` | thứ đang được nói tới, đang di chuyển |
| `blue` | trung tính: tác nhân, tiêu đề thông thường |
| `purple` | ví von, nội dung phụ |
| `text`, `muted` | chữ thường, chi tiết mờ |

### Trạng thái trong chuỗi nhiều bước
Dùng đúng 3 class sau, không tự chọn màu cho từng slide:

| Class | Nghĩa | Màu |
|---|---|---|
| `done` | bước đã xong | xanh lá |
| `active` | bước đang chạy | vàng |
| `todo` | bước chưa tới | xám |

Pill của slide lấy class của bước đang nói tới (thường là `active`; slide cuối khi mọi thứ đã xong thì `done`).

### Giới hạn chữ
| Phần tử | Class | Giới hạn |
|---|---|---|
| Tiêu đề | `title` | ≤ 20 ký tự. Dài hơn thì thêm `sm`, tối đa 26 ký tự |
| Pill | `pill` | 1 pill mỗi slide, ≤ 34 ký tự |
| Nhãn chính | `lbl` | ≤ 3 từ |
| Nhãn phụ | `sub` | ≤ 5 từ, tối đa 2 dòng cho mỗi phần tử |
| Số lớn | `big` | ≤ 6 ký tự |

Vùng nội dung có tối đa 5 phần tử chính (hộp, thanh, icon lớn). Nhiều hơn thì tách thành 2 slide. Chi tiết dài để vào lời giải thích, không để trên slide.

## ICON
1. Tìm icon cho từng từ khóa (tiếng Anh) bằng script trong thư mục skill:
   `node scripts/fetch_icons.mjs search <keyword>`
   hoặc GET `https://api.iconify.design/search?query=<keyword>&prefix=ph`
2. Chọn tên từ kết quả, ưu tiên hậu tố `-duotone`. Bỏ phần `ph:`.
3. Lấy toàn bộ icon của bài trong 1 lần gọi:
   `node scripts/fetch_icons.mjs get taxi-duotone database-duotone`
   hoặc GET `https://api.iconify.design/ph.json?icons=a,b,c`
4. Kiểm tra: mỗi tên phải có trong kết quả. Thiếu → "Khi thiếu icon".
5. Khai báo mỗi icon **một lần** trong kho icon ở đầu `<body>`, dán `body` nguyên văn:
   ```xml
   <symbol id="i-taxi-duotone" viewBox="0 0 256 256">BODY</symbol>
   ```
   `viewBox` lấy từ `width`/`height` mà script trả về (Phosphor là 256).
6. Dùng icon trong slide bằng `<use>`, đặt vị trí và kích thước trực tiếp:
   ```xml
   <use class="yellow" href="#i-taxi-duotone" x="150" y="160" width="76" height="76"/>
   ```
   Đổi màu bằng class màu, không sửa `body`.

### Khi thiếu icon
Phosphor không có icon cho nhiều khái niệm kỹ thuật và hầu hết thương hiệu (Docker, Azure, Kubernetes...). Làm theo thứ tự:
1. Thử tối đa 3 từ khóa gần nghĩa, theo hình ảnh đời thường của khái niệm đó. Gợi ý từ khóa:

   | Khái niệm | Thử tìm |
   |---|---|
   | container, image | `container`, `package`, `cube` |
   | registry, artifact | `archive`, `warehouse`, `database` |
   | layer, cache | `stack`, `lightning` |
   | pipeline, CI | `flow`, `git-merge`, `gear` |
   | build | `hammer`, `gear` |
   | test | `flask`, `check` |
   | deploy, release | `rocket`, `cloud` |
   | server, host | `hard-drives`, `cloud` |
   | bảo mật, đăng nhập | `lock`, `key`, `shield`, `user` |
2. Thương hiệu, sản phẩm: dùng icon chung của bước 1 và ghi tên sản phẩm bằng chữ trong nhãn (ví dụ icon `shipping-container-duotone` + nhãn "Docker image"). Không dùng bộ logo khác.
3. Vẫn không có: dùng hộp có chữ (`<rect class="box">` + `<text class="lbl">`), không có icon.
4. Chỉ DỪNG và hỏi người dùng khi icon đó là trọng tâm của slide (layout `analogy`) mà không có icon nào thay được.

Bảng trên là từ khóa để search, không phải tên icon. Tên icon vẫn phải lấy từ kết quả search (quy tắc 3).

## QUY TRÌNH
1. Làm BƯỚC 1, ra bảng storyboard và lời giải thích.
2. Tìm và tải icon (mục ICON).
3. Copy `templates/example-sheet.html` thành `<slug-chủ-đề>.html`. Xóa hết icon và slide mẫu.
4. Khai báo icon, dựng từng slide từ layout tương ứng, viết lời giải thích bên cạnh.
5. Viết "Trả lời trong 30 giây" và "Tự kiểm tra".
6. Chạy CHECKLIST trước khi trả kết quả.

## CHECKLIST
Nội dung:
- [ ] Mỗi ý trong text gốc xuất hiện ở ít nhất một slide
- [ ] Mỗi ý "vì sao" có slide riêng, vẽ cả hai phía
- [ ] Mỗi slide có lời giải thích 2–3 câu
- [ ] Có "Trả lời trong 30 giây" và 3–6 câu "Tự kiểm tra"
- [ ] Mọi nội dung ngoài text gốc có badge "AI thêm" / "AI added"
- [ ] Ngôn ngữ: `<html lang>`, chữ trên slide, lời giải thích, câu hỏi, tiêu đề các phần và badge đều cùng ngôn ngữ với text gốc. Không còn sót chữ tiếng Việt của file mẫu khi đầu ra là ngôn ngữ khác
- [ ] Không còn sót nội dung của file mẫu (connection pool, taxi...)

Hình:
- [ ] 0 path icon tự vẽ, 0 icon ngoài bộ `ph`
- [ ] Mọi `<use href="#i-...">` đều có `<symbol>` tương ứng
- [ ] Không có mã màu viết trực tiếp trong slide; chuỗi nhiều bước chỉ dùng `done` / `active` / `todo`
- [ ] Chữ đúng chính tả, đúng ngôn ngữ, trong giới hạn ký tự
- [ ] Chuỗi slide: các phần không đổi trùng khớp tọa độ với slide trước
- [ ] HTML hợp lệ (escape `&amp;` trong chữ và URL)

## KHI KHÔNG NÊN DÙNG SKILL NÀY
Hình cần minh họa phức tạp (người, cảnh vật, tranh vẽ) mà icon không thay được → báo người dùng, đề xuất dùng AI tạo ảnh cho riêng hình đó.

## LICENSE
Phosphor: MIT. Không bắt buộc ghi nguồn, nhưng giữ ghi chú trong repo.

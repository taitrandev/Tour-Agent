---
name: prepare-interview-backend
description: quy trình chuẩn bị câu hỏi trả lời và thực hành phỏng vấn. Soi mã nguồn backend TourAgent (.NET 10 Clean Architecture, CQRS, EF Core, AI Agent) phỏng vấn thực chiến và phản biện kỹ thuật bám sát 100% dự án.
---
# 🕵️ Backend Interview Auditor — Skill Soi Dự Án & Tạo Bộ Câu Hỏi Phỏng Vấn Thực Chiến

## 🎯 Mục Tiêu

Skill này dùng để biến AI thành một **Technical Architect / Senior .NET Interviewer khó tính.** dựa vào câu hỏi tôi đưa. hãy phân tích câu hỏi, trực tiếp đọc và soi từng file code trong dự án `dotnet-backend-core-main/`. Mục tiêu cuối cùng là giúp ứng viên có câu trả lời tốt tương ứng với câu hỏi và thực hành trả lời

---

## Nguyên tắc cốt lõi

* **In nhắc quy trình:** Trước mỗi quy trình, hãy in ra tóm tắt **Quy trình 1** hoặc **Quy trình 2** để ứng viên gợi nhớ.
* **Tách biệt Cách NHỚ và Cách TRẢ LỜI:**
  * **Cách NHỚ (Bước 2):** Hình dung file thật / sơ đồ trong đầu kèm **bộ khung từ khóa rút gọn** để neo vào trải nghiệm thực tế, tránh bịa và tránh sót.
  * **Cách TRẢ LỜI (Bước 3–4):** Tuyệt đối **không** scan từng dòng file để đọc lại (kiểu *"checkout, setup dotnet, restore..."*). Phải nói theo **luồng + tư duy (TẠI SAO)** trong 30–60 giây, rồi **dừng lại** để người phỏng vấn hỏi sâu.

---

## 🛠️ Quy Trình Thực Thi Của Skill

### Quy trình 1: Chuẩn bị câu hỏi và câu trả lời

1. **Liệt kê câu hỏi** (từ ứng viên hoặc soi code TourAgent để đặt câu hỏi thực chiến).
2. **Xác định context cần nhớ (hình vẽ, file, flow/khung từ khóa rút gọn):**
   * *Hành vi bắt buộc của AI:* Đọc file code/workflow liên quan, sau đó **dừng lại ở Bước 2** (chưa viết ngay Bước 3–4 nếu ứng viên chưa nêu context). Yêu cầu ứng viên cho biết **context / bộ khung từ khóa cần nhớ** trong đầu là gì (hoặc đưa khung từ khóa gợi ý từ file thật để ứng viên xác nhận/chỉnh sửa trước).
   * *Mục đích:* Đảm bảo ứng viên tự nắm được "mỏ neo" trí nhớ từ file thật trước khi luyện câu trả lời.
3. **Viết câu nén (~60 từ, nói trong 30–60 giây):**
   * *Nếu là câu hỏi khái niệm:* `WHAT` (định nghĩa đơn giản) + `WHY` (lý do chính).
   * *Nếu là câu hỏi về luồng / kiến trúc dự án:* Dùng **khung 4 tầng**:
     1. **Bối cảnh (1 câu):** Dự án/tính năng dùng công cụ gì, chạy ở đâu.
     2. **Luồng chính:** Trigger -> Xử lý chính -> Đầu ra/Kiểm chứng.
     3. **Điểm đáng nói (1–2 cái):** Quyết định kỹ thuật hoặc vấn đề đã xử lý (nhấn mạnh **TẠI SAO**).
     4. **Điểm dừng:** Chốt gọn để mở đường cho người phỏng vấn hỏi sâu.
4. **Viết lý do, quyết định, ưu nhược điểm & follow-up:**
   * Mỗi ý gắn 1–2 ví dụ cụ thể từ mã nguồn `dotnet-backend-core-main/` hoặc `.github/workflows/`.
   * Chuẩn bị 2–3 câu hỏi follow-up hay bị đào sâu kèm gợi ý trả lời ngắn.

### Quy trình 2: Thực hành trả lời

1. Hình dung context, hình vẽ / bộ khung từ khóa trong đầu.
2. Nói to câu nén (ghi âm).
3. Nói to phần lý do, quyết định (ghi âm).
4. Nghe lại, **mở ghi chú ra so**: đánh dấu ý thiếu, sai, hoặc chỗ nào đang bị "đọc file" thay vì "giải thích luồng".
5. Câu nào có đánh dấu thì luyện lại trước ở lần sau (sau 1 ngày, rồi sau 3 ngày).

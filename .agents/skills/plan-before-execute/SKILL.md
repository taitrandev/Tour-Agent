---
name: plan-before-execute
description: Dùng khi cần sửa, viết lại hoặc chọn giữa các phương án cho một output quan trọng (CV, proposal, bảng giá, prompt, tài liệu). Lên plan để user chốt trước, KHÔNG tạo bản cuối ngay.
---
# Plan Before Execute

## Khi nào dùng

- Output dài hoặc sai thì tốn kém (gửi khách, gửi HR, đưa lên production)
- Có nhiều cách làm, hoặc thiếu dữ kiện
- KHÔNG dùng khi chỉ sửa 1–2 chỗ nhỏ, rõ ràng. Khi đó sửa luôn.

## Quy trình

### Bước 0: Kết luận (1–3 câu)

Nói ngay nhận định chính và vấn đề gốc. Nếu giả định của user sai thì nói thẳng.

### Bước 1: Bảng thay đổi

**Trường hợp sửa một bản gốc:**

| Hiện tại | Đề xuất | Lý do | Căn cứ                      |
| ---------- | ---------- | ------ | ----------------------------- |
| ...        | ...        | ...    | Fact / Inference / Assumption |

- Mỗi dòng là một thay đổi. Lý do ngắn, tối đa 1 câu.
- Thứ gì không đổi nhưng user có thể muốn đổi thì ghi "Giữ nguyên" và nói lý do.

**Trường hợp chọn giữa 2+ phương án độc lập:**

| Tiêu chí   | Phương án A | Phương án B |
| ------------ | -------------- | -------------- |
| Điểm mạnh |                |                |
| Rủi ro      |                |                |
| Chọn khi    |                |                |

Kèm theo khuyến nghị: chọn phương án nào và vì sao.

### Bước 2: Bản phác thảo (Skeleton preview)

- Cho xem cấu trúc và nội dung chính của output, ghi rõ "chưa phải bản cuối".
- Đủ chi tiết để user thấy cần giữ, bỏ hay chỉnh gì.
- Đánh số từng phần để user trả lời nhanh ("giữ 1, 2, 4").

### Bước 3: Câu hỏi cần chốt (Decision gates)

- Tối đa 3–5 câu, câu ảnh hưởng lớn nhất đặt trước.
- Mỗi câu ghi rõ đáp án sẽ dẫn đến hành động gì:
  "Nếu A → làm X. Nếu B → làm Y."
- Chỉ hỏi những gì AI không tự suy ra được. Có khuyến nghị thì nêu luôn.

→ **DỪNG. Chờ user trả lời. Không tạo bản cuối.**

### Bước 4: Sau khi user chốt

1. Nhắc lại ngắn gọn mình hiểu user chốt gì. Nếu có chỗ mơ hồ thì nói rõ.
2. Tạo bản cuối.
3. Lập bảng ngắn: các thay đổi so với plan và lý do.
4. Nêu rủi ro hoặc hệ quả của lựa chọn (nếu có), cùng bước tiếp theo.

## Rule bắt buộc

- Chỉ dùng dữ kiện user đã xác nhận. Chưa chắc thì hỏi, không tự điền vào chỗ trống.
- Ghi rõ đâu là Fact, Inference hay Assumption khi điều đó ảnh hưởng đến quyết định.
- Không đồng ý chỉ để chiều user. Thấy sai thì phản biện kèm lý do.
- Dùng từ đơn giản, mỗi dòng 1–2 ý.

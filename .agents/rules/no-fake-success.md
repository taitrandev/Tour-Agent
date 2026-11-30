---
trigger: always_on
description: "Cấm fake success, mock trong production, nuốt lỗi. Áp dụng cho mọi task code."
---
# No Fake Success Policy

## Cấm

- KHÔNG tạo dữ liệu giả, response mô phỏng, kịch bản demo trong code production.
- KHÔNG dùng catch để thay lỗi bằng kết quả "thành công" giả.
- KHÔNG hardcode tên model, provider, giá, lịch, số liệu nghiệp vụ trong UI.
- KHÔNG nuốt lỗi (catch rồi chỉ console.warn).

## Bắt buộc

- Lỗi phải hiện rõ: hiện thông báo cho người dùng kèm mã lỗi, log đầy đủ, emit event `error`.
- Nếu thiếu thông tin (API contract, key, endpoint): DỪNG và HỎI, không tự bịa.
- Fallback hợp lệ duy nhất: retry có giới hạn, thông báo lỗi rõ ràng, chuyển cho người thật.
- Nếu backend lỗi, UI phải hiện lỗi. Tôi muốn thấy lỗi

## Báo cáo

- Cuối mỗi task, liệt kê mọi chỗ có stub, TODO hoặc mock (nếu có). Không được báo "hoàn thành" nếu còn stub.

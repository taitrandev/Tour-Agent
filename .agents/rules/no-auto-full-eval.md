# Không Tự ý Chạy Full Eval

Agent tuyệt đối KHÔNG chạy full eval (chạy toàn bộ cases) tự ý sau khi fix một lỗi.

Quy trình bắt buộc:
1. Fix một lỗi
2. Chạy eval chỉ cho case/lỗi đó vừa fix để xác nhận
3. Dừng lại, đợi người dùng kiểm tra kết quả
4. Chỉ chạy full eval khi người dùng yêu cầu rõ ràng

Lý do: Full eval tốn thời gian và token, người dùng muốn kiểm tra từng bước.

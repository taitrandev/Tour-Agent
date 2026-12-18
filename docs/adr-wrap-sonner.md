```
câu hỏi:
- tôi đang ko biết suy nghĩ của tôi có phải là best practice ko, và có nên đưa vào cân nhắc mỗi khi dùng 1 thư viện mới ko
- hiện tại web của tôi đang dùng thư viện sonner để hiện thông báo
- tôi không biết là có nên wrap thư viện lại vào 1 function của dự án ko? mục đích là để tránh việc phải import library tràn lan mọi nơi trong dự án, đến khi muốn thay đổi thì sẽ phải sửa toàn bộ dự án, dễ break code. còn nếu wrap lại thì gần như chỉ cần sửa 1 chỗ thôi
- tôi nghĩ tư duy của tôi liên quan nguyên lý dependency inversion để tránh sự phụ thuộc. module cấp cao có thể xem là giao diện, business đang có. còn module cấp thấp là library. cả 2 chỉ nên phụ thuộc vào 1 interface hoặc 1 lớp trung gian
```

# Kết luận

Với sonner (thư viện toast), bọc lại là **nên làm**. Nhưng có 3 điểm trong suy nghĩ của bạn cần sửa:

1. Cái bạn mô tả là **Facade/Adapter**, chưa phải Dependency Inversion.
2. "Chỉ sửa 1 chỗ" chỉ đúng khi wrapper **không để lộ API của sonner ra ngoài**.
3. Không nên áp dụng cho mọi thư viện mới. Cần có tiêu chí để quyết định.

Không có ý nào sai nặng. Sai lớn nhất là gọi tên nguyên lý chưa đúng, và chưa thấy rủi ro **leaky abstraction** (abstraction bị rò rỉ).

---

## Đánh giá từng ý

### Ý 1: "Bọc lại để tránh import tràn lan, sau này đổi thư viện chỉ sửa 1 chỗ"

**Đúng về hướng, nhưng hơi lạc quan.**

- **Đúng:** toast được gọi ở hàng chục, hàng trăm chỗ. Gom về một điểm giúp thay thế dễ, đồng bộ style và thời gian hiển thị, và thêm log/analytics ở một nơi.
- **Chưa đủ:** nếu wrapper chỉ là `export { toast } from 'sonner'`, hoặc nhận nguyên `options` của sonner, thì code toàn dự án vẫn phụ thuộc ngầm vào API sonner. Khi đổi thư viện bạn vẫn phải sửa khắp nơi. Đó là leaky abstraction.
- **Phóng đại:** "import tràn lan dễ break code" chưa chính xác. Đổi đường dẫn import thì find/replace hoặc codemod làm vài phút là xong. Chỗ dễ vỡ thật là **khác biệt về hành vi**: `toast.promise`, nút action, toast render JSX, dedupe theo id, component `<Toaster />`. Wrapper chỉ bảo vệ được bạn khi interface của nó đủ hẹp.

### Ý 2: "Đây là Dependency Inversion"

**Chưa đúng hẳn.**

- DIP nghĩa là module cấp cao **sở hữu** abstraction, module cấp thấp **implement** abstraction đó, và chiều phụ thuộc bị đảo ngược. Thường đi kèm injection (ví dụ React Context hoặc provider).
- File `lib/notify.ts` mà `import { toast } from 'sonner'` thì chiều phụ thuộc vẫn giữ nguyên, chỉ được **gom về một chỗ**. Đây là **Facade / Adapter**, hay nói rộng hơn là "isolate volatile dependencies" (cô lập phụ thuộc dễ thay đổi).
- Nó chỉ thành DIP đúng nghĩa khi bạn định nghĩa interface `Notifier`, rồi inject implementation qua Context. Với toast thì làm vậy là **overkill**, trừ khi bạn cần mock trong test hoặc cần nhiều implementation (web, native).

Kết luận: Facade là đủ. Không cần cố làm đúng DIP cho toast.

### Ý 3: "UI/business là cấp cao, library là cấp thấp"

**Gần đúng, cần tinh chỉnh.**

Cấp cao thực ra là **ý định nghiệp vụ** ("báo người dùng là đã lưu thành công"), chứ không phải bản thân UI. Vì vậy API của wrapper nên mang tính ngữ nghĩa, theo kiểu `notify.success("Đã lưu")`, chứ không phải `toast(..., { sonnerOption })`.

### Ý 4: "Có nên cân nhắc điều này mỗi khi dùng thư viện mới?"

**Nên cân nhắc, nhưng không nên mặc định bọc.** Bọc mọi thứ sẽ sinh ra lớp trung gian vô nghĩa, tốn công bảo trì, và làm mất tài liệu/type tốt của thư viện gốc. Dùng 4 tiêu chí sau:

| Tiêu chí                                        | Nên bọc                                             | Không cần bọc                                               |
| ------------------------------------------------- | ----------------------------------------------------- | -------------------------------------------------------------- |
| Mức độ lan rộng                               | Gọi ở nhiều nơi                                   | Chỉ dùng 1–2 chỗ                                           |
| API surface bạn thực sự dùng                  | Hẹp (toast, HTTP client, analytics, logger, storage) | Rộng, đan sâu vào code (React, React Query, Zod, Tailwind) |
| Khả năng phải thay thế                        | Có thể đổi (vendor, SaaS, thư viện UI nhỏ)     | Là nền tảng, gần như không đổi                         |
| Có định nghĩa được interface riêng không | Có, ví dụ `success/error/info`                   | Không. Bọc lại thì thực chất chỉ là sao chép API gốc |

Áp vào chính file của bạn:

- `sonner`: thỏa cả 4 tiêu chí, nên bọc.
- `apiFetch`: bạn đã bọc rồi, đúng.
- `React`: không bọc.

---

## Cách làm gọn

```ts
// src/lib/notify.ts — file DUY NHẤT được import 'sonner'
import { toast } from 'sonner';

type NotifyOptions = { description?: string; duration?: number }; // type của dự án, không dùng type của sonner

export const notify = {
  success: (msg: string, o?: NotifyOptions) => toast.success(msg, o),
  error:   (msg: string, o?: NotifyOptions) => toast.error(msg, o),
  info:    (msg: string, o?: NotifyOptions) => toast(msg, o),
};
```

Dùng ESLint để chặn import trực tiếp. Nếu không có bước này, sau vài tháng sẽ có người import `sonner` thẳng vào component:

```js
'no-restricted-imports': ['error', {
  paths: [{ name: 'sonner', message: 'Dùng notify từ @/lib/notify' }]
}]
```

Bật thêm `overrides` để cho phép riêng `notify.ts` và file chứa `<Toaster />` được import sonner.

**Nguyên tắc:** chỉ thêm method vào wrapper khi thực sự cần (YAGNI). Nếu sau này cần `toast.promise`, hãy viết nó bằng type của dự án, đừng truyền thẳng type của sonner ra ngoài.

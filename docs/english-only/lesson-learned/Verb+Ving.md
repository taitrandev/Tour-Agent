# 1: Verb + Gerund V-ing

## Đúc kết

### 1: Bản chất của **`include` đòi hỏi một "Cái gì?" (Danh từ)** Về mặt ngữ nghĩa

* `include`nghĩa là *"bao gồm cái gì đó"*. Vì vậy, thứ đứng sau nó bắt buộc phải là một **Danh từ (Noun)**

### 2: **`V-ing` thực chất là cách "ép kiểu" Động từ thành Danh từ**

* Khi bạn muốn nói *"Giai đoạn 1 bao gồm **việc di chuyển** settings"*, từ `move`gốc là động từ (chỉ hành động), không phải danh từ. Để biến nó thành một "cái/việc" (Object) bỏ vừa vào sau `include`, tiếng Anh thêm đuôi `-ing`

### 3: Tại sao không dùng to V

* Trong tiếng Anh, `to V`thường mang nghĩa **mục tiêu / hướng tới tương lai**(ví dụ: *I plan  **to move** ...*— tôi dự định sẽ làm việc đó).
  Còn `include`chỉ đơn thuần liệt kê **các thành phần nằm bên trong một tập hợp**, không mang tính "mục tiêu hay dự định", nên nó không đi với `to V`mà chỉ đi với `Noun`hoặc `V-ing`.

### 4: các từ thông dụng hay dùng trong team dev

* Tất cả các từ dưới đây đều có chung bản chất như `include`: phía sau nói về **một việc/một thứ cụ thể**(nên dùng **Noun** hoặc **V-ing**), không mang nghĩa "mục tiêu tương lai" (`to V`).
* **Nhóm liệt kê, đề xuất, yêu cầu:**

  * **`involve`**(liên quan đến / bao gồm): *This task involves **updating** the config.*
  * **`require`**(đòi hỏi / cần): *This issue requires **checking** the logs.*
  * **`suggest` / `recommend`**(đề xuất): *I suggest **using** Docker.*
  * **`consider`**(cân nhắc): *We should consider **splitting** this service.*
* **Nhóm dừng, tránh, hoàn thành:**

  * **`avoid`**(tránh): *Avoid **hardcoding** API keys.*
  * **`finish`**(hoàn thành): *I finished **writing** the unit tests.*
  * **`delay` / `postpone`**(trì hoãn): *We delayed **deploying** to production.*
  * **`keep`**(tiếp tục): *The service keeps  **crashing** .*
* **Mở rộng — Mọi Giới từ (`for`, `by`, `about`, `without`, `before`, `after`, `instead of`...):**

  * Giới từ cũng chỉ nhận **Noun**hoặc **V-ing**theo đúng bản chất đó:
  * *Thanks for **reviewing** my PR.*
  * *We fixed it by **restarting** the container.*
  * *Instead of **creating** a new endpoint, we reused the old one.*

---

## Raw Context

**1. Ý rút gọn (VI):**

- Đầu tiên, tôi đã lên kế hoạch với AI để tạo một CI/CD pipeline phiên bản MVP.
- Kế hoạch gồm 3 giai đoạn: chuẩn bị source code, xây dựng CI, và xây dựng CD.
- Giai đoạn 1 là chuẩn bị source code: chuyển settings và secrets vào appsettings, thêm health endpoint để kiểm tra DB và API, và tạo Dockerfile.
- Giai đoạn 2 là xây dựng CI pipeline bằng GitHub workflow.
- Giai đoạn 3 là thêm luồng CD.

**2. English:**
First, I planned with AI to create an MVP CI/CD pipeline. The plan has 3 phases: preparing the source code, building CI, and building CD. Phase 1 is preparing the source code. It includes moving settings and secrets into appsettings, adding a health endpoint to check the DB and API, and creating a Dockerfile. Phase 2 is building the CI pipeline with a GitHub workflow. Phase 3 is adding the CD flow.

**3. Câu tương ứng:**

| Ý tiếng Việt                                                                                                                     | Câu tiếng Anh                                                                                                                        |
| :---------------------------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------- |
| Đầu tiên, tôi đã lên kế hoạch với AI để tạo một CI/CD pipeline phiên bản MVP.                                       | First, I planned with AI to create an MVP CI/CD pipeline.                                                                              |
| Kế hoạch gồm 3 giai đoạn: chuẩn bị source code, xây dựng CI, và xây dựng CD.                                            | The plan has 3 phases: preparing the source code, building CI, and building CD.                                                        |
| Giai đoạn 1 là chuẩn bị source code.                                                                                           | Phase 1 is preparing the source code.                                                                                                  |
| Nó gồm việc chuyển settings và secrets vào appsettings, thêm health endpoint để kiểm tra DB và API, và tạo Dockerfile. | It includes moving settings and secrets into appsettings, adding a health endpoint to check the DB and API, and creating a Dockerfile. |
| Giai đoạn 2 là xây dựng CI pipeline bằng GitHub workflow.                                                                     | Phase 2 is building the CI pipeline with a GitHub workflow.                                                                            |
| Giai đoạn 3 là thêm luồng CD.                                                                                                  | Phase 3 is adding the CD flow.                                                                                                         |

**4. Điểm cần chú ý:**

- Chia thì: dùng quá khứ đơn (`planned`) cho việc đã lên kế hoạch, và hiện tại đơn (`has`, `is`, `includes`) để mô tả nội dung kế hoạch.
- Danh động từ (`V-ing`): dùng `preparing`, `building`, `moving`, `adding`, `creating` sau `is` hoặc `includes` khi liệt kê các đầu việc.
- Mạo từ `a/an`: dùng `an` trước `MVP` (vì phát âm là /em-vi-pi/, bắt đầu bằng nguyên âm), và `a` trước `health endpoint`, `Dockerfile`, `GitHub workflow`.

**5. Mẫu câu:**

- `The plan has [number] phases: [V-ing 1], [V-ing 2], and [V-ing 3].`
- `Phase [number] includes [V-ing 1], [V-ing 2], and [V-ing 3].`

**6. Anki:**
`Đầu tiên, tôi lên kế hoạch với AI để tạo MVP CI/CD pipeline gồm 3 giai đoạn. | First, I planned with AI to create an MVP CI/CD pipeline. The plan has 3 phases. | The plan has [number] phases: [V-ing 1], [V-ing 2], and [V-ing 3].`

```
bản chất tại sao sau include lại phải là V-ing? tôi đang muốn hiểu chứ không phải học thuộc. có thể giải thích để hiểu không? hay cho nguyên tắc là vậy?
```

Để hiểu bản chất mà không cần học thuộc vẹt, bạn có thể nhìn theo 3 ý sau:

**1. `include` đòi hỏi một "Cái gì?" (Danh từ)**
Về mặt ngữ nghĩa, `include` nghĩa là *"bao gồm cái gì đó"*. Vì vậy, thứ đứng sau nó bắt buộc phải là một **Danh từ (Noun)** — một sự vật, một thành phần, hoặc một hạng mục trong danh sách.

- *A pizza includes **cheese**.* (Pizza gồm **phô mai** -> danh từ).

**2. `V-ing` thực chất là cách "ép kiểu" Động từ thành Danh từ**
Khi bạn muốn nói *"Giai đoạn 1 bao gồm **việc di chuyển** settings"*, từ `move` gốc là động từ (chỉ hành động), không phải danh từ. Để biến nó thành một "cái/việc" (Object) bỏ vừa vào sau `include`, tiếng Anh thêm đuôi `-ing`:

- `move` (động từ: di chuyển) ➔ `moving` (danh từ: **việc** di chuyển)
- `add` (động từ: thêm) ➔ `adding` (danh từ: **việc** thêm)

Nếu liên hệ với lập trình: hàm `include(item: Noun)` chỉ nhận đầu vào kiểu `Noun`. Khi bạn có một `Verb`, bạn phải cast nó thành `V-ing` để đúng kiểu `Noun`.

**3. Tại sao không dùng `to V` (`to move`)?**
Trong tiếng Anh, `to V` thường mang nghĩa **mục tiêu / hướng tới tương lai** (ví dụ: *I plan **to move**...* — tôi dự định sẽ làm việc đó).
Còn `include` chỉ đơn thuần liệt kê **các thành phần nằm bên trong một tập hợp**, không mang tính "mục tiêu hay dự định", nên nó không đi với `to V` mà chỉ đi với `Noun` hoặc `V-ing`.

```
- còn những từ thông dụng nào có format tương tự include mà phía sau chỉ có N hoặc V-ing không?
- có tên gọi cho format này không?
```

**1. Tên gọi của format này:**
Trong ngữ pháp, dạng này gọi là **Verb + Gerund (V-ing)** (hoặc **Gerund as Direct Object** — *Danh động từ làm tân ngữ*). Nhóm các động từ này thường được gọi là **Verbs followed by Gerunds** (các động từ chỉ nhận `Noun` hoặc `V-ing`, không nhận `to V`).

---

**2. Các từ thông dụng (đặc biệt hay dùng trong team Dev):**

Tất cả các từ dưới đây đều có chung bản chất như `include`: phía sau nói về **một việc/một thứ cụ thể** (nên dùng **Noun** hoặc **V-ing**), không mang nghĩa "mục tiêu tương lai" (`to V`).

- **Nhóm liệt kê, đề xuất, yêu cầu:**

  - **`involve`** (liên quan đến / bao gồm): *This task involves **updating** the config.*
  - **`require`** (đòi hỏi / cần): *This issue requires **checking** the logs.*
  - **`suggest` / `recommend`** (đề xuất): *I suggest **using** Docker.*
  - **`consider`** (cân nhắc): *We should consider **splitting** this service.*
- **Nhóm dừng, tránh, hoàn thành:**

  - **`avoid`** (tránh): *Avoid **hardcoding** API keys.*
  - **`finish`** (hoàn thành): *I finished **writing** the unit tests.*
  - **`delay` / `postpone`** (trì hoãn): *We delayed **deploying** to production.*
  - **`keep`** (tiếp tục): *The service keeps **crashing**.*
- **Mở rộng — Mọi Giới từ (`for`, `by`, `about`, `without`, `before`, `after`, `instead of`...):**

  - Giới từ cũng chỉ nhận **Noun** hoặc **V-ing** theo đúng bản chất đó:
  - *Thanks for **reviewing** my PR.*
  - *We fixed it by **restarting** the container.*
  - *Instead of **creating** a new endpoint, we reused the old one.*

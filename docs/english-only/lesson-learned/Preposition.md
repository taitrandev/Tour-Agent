# 1: Preposition

## Đúc kết

### 1: Bản chất của Giới từ là gì?

* bản chất giới từ giống như 1 cầu nối quan hệ, lấy 1 sự vật, sự việc nối vào câu để trả lời câu hỏi ở đâu? khi nào? bằng cách nào? điều kiện gì?

  * một giới từ ko bao giờ đứng trơ trọi 1 mình, nó luôn cần **"1 đầu bên kia cầu"**
  * `without` là một **giới từ (preposition)** (giống `in`, `on`, `for`, `by`, `about`). Trong tiếng Anh, chữ đứng sau giới từ  **bắt buộc phải là một thứ gì đó (kiểu `Noun`)** :
* `without` + `sugar` (không đường)
* `without` + `secrets` (không cần secrets)
* `without` + `a password` (không cần mật khẩu)
* `before` + **merging** *(trước  **việc merge** )*
* `after` + **testing** *(sau  **việc test** )*
* `for` + **caching** *(cho  **việc cache** )*
* `by` + **using OIDC** *(bằng  **việc dùng OIDC** )*

### 3: Include khác without như thế nào?

* trả lời ngắn gọn: khác từ loại, nhưng giống nhau ở "kiểu dữ liệu đầu vào"
* include là Động Từ, làm hành động chính trong câu, có chia thì và thêm -s
* without là giới từ (Preposition) không phải động từ, không chia thì. Nó là câu nối bổ sung điều kiện cho hành động khác

### 4: các từ thông dụng hay dùng trong team dev

* Nhóm Cách thức & Điều kiện (Hay dùng khi giải thích kỹ thuật / CI-CD)
  * **`by` + N/V-ing** *(bằng cách...)*: *We sped up the build **by** caching NuGet packages.*
  * **`via` / `through` + N** *(thông qua...)*: *GitHub Actions authenticates with Azure **via** OIDC.*
  * **`without` + N/V-ing** *(mà không cần...)*: *It builds the image **without** pushing it to ACR.*
  * **`instead of` + N/V-ing** *(thay vì...)*: *We use `github.sha` **instead of** the `latest` tag.*
  * **`in case of` + N/V-ing** *(trong trường hợp...)*: *We can rollback quickly **in case of** a failed deployment.*

---

* Nhóm Nguyên nhân & Mục đích (Hay dùng khi báo bug / PR)
  * **`due to` / `because of` + N/V-ing** *(do / bởi vì...)*: *The job failed **due to** a timeout.* *(Lưu ý: `because` là liên từ đi với `S + V`, còn `because of` / `due to` là giới từ đi với `N/V-ing`)*.
  * **`for` + N/V-ing** *(cho việc / cảm ơn vì...)*: *Thanks **for** reviewing my PR.* / *This endpoint is **for** checking readiness.*
  * **`about` + N/V-ing** *(về việc...)*: *I have a question **about** deploying to Production.*

---

* Nhóm Thời gian & Trình tự (Hay dùng khi mô tả luồng chạy)
  * **`before` / `after` + N/V-ing** *(trước / sau khi...)*: *It runs unit tests **before** building the Docker image.*
  * **`on` + N/V-ing** *(ngay khi... — rất gọn cho CI/CD)*: ***On** pushing to `main`, the deploy job starts.*
  * **`during` + N** *(trong suốt quá trình...)*: *No requests were dropped **during** the deployment.*
  * **`until` + N** *(cho đến khi...)*: *It retries **until** the health check passes.*

---

* Nhóm Ngoại lệ & Bổ sung (Hay dùng khi chốt scope công việc)
  * **`besides` / `apart from` + N/V-ing** *(ngoài ... ra)*: ***Apart from** fixing the bug, I also updated the docs.*
  * **`except (for)` + N/V-ing** *(ngoại trừ...)*: *All tests passed **except** the integration test.*

---

* Nhóm Động từ + Giới từ cố định (Dev Việt hay dùng thiếu hoặc sai giới từ)
* Các cụm này luôn đi cặp với nhau, và sau giới từ vẫn là **`Noun / V-ing`**:
  * **`work on`** *(đang làm task/feature nào đó)*: *I'm **working on** the payment API.*
  * **`focus on`** *(tập trung vào)*: *Let's **focus on** fixing the critical bugs first.*
  * **`depend on`** *(phụ thuộc vào)*: *The deploy job **depends on** `docker-build-and-push`.*
  * **`look into`** *(xem xét, điều tra bug)*: *I will **look into** the 500 error in production.*
  * **`wait for`** *(chờ ai/cái gì)*: *I'm **waiting for** QA approval.*
  * **`deal with`** *(xử lý vấn đề)*: *We use `concurrency` to **deal with** overlapping runs.* *(Lưu ý: dùng `handle` thì **không** có `with` — `handle overlapping runs`, còn `deal` thì **phải có** `with`)*.

---

**Mẹo dùng nhanh:** Nếu cần copy vào Notion/Anki, bạn chỉ cần nhớ 1 khung duy nhất:
`[Động từ / Cụm từ] + [Giới từ] + [Noun / V-ing]`. Khi đọc lướt thấy sau giới từ là một động từ thường (không có `-ing`), 99% là cần thêm `-ing` vào.

---

## Raw Context

**1. Ý rút gọn (VI):**

* Tôi dùng GitHub Actions để tạo pipeline CI/CD.
* Khi tạo PR, pipeline chỉ build, chạy test và build Docker image, chưa push lên registry.
* Khi code vào `main`, pipeline chạy toàn bộ luồng: build, test, build và push Docker image lên registry, deploy lên Container App, rồi gọi endpoint `/health/ready` để kiểm tra DB và AI API.
* Pipeline có 3 điểm chính:
  * Dùng `concurrency` để workflow chạy tuần tự, không chạy chồng chéo.
  * Dùng cache để tăng tốc độ build cho các lần sau.
  * Dùng OIDC và Managed Identity để xác thực giữa GitHub và Azure, không dùng secret hay password.

**2. English:**
I use GitHub Actions to build the CI/CD pipeline. On a pull request, the pipeline only builds, runs tests, and builds a Docker image without pushing it to the registry. When code is merged into `main`, it runs the full flow: build, test, build and push the Docker image, deploy to Container Apps, and call the `/health/ready` endpoint to check the database and the AI API. There are three key highlights in this pipeline:

- It uses `concurrency` so workflows run sequentially instead of overlapping.
- It uses caching to speed up future builds.
- It uses OIDC and Managed Identity to authenticate between GitHub and Azure without using secrets or passwords.

**3. Câu tương ứng:**

| Ý (VI)                                                                                                       | English                                                                                                                                                                                                         |
| :------------------------------------------------------------------------------------------------------------ | :-------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Tôi dùng GitHub Actions để tạo pipeline CI/CD.                                                           | I use GitHub Actions to build the CI/CD pipeline.                                                                                                                                                               |
| Khi PR, chỉ build, test và build Docker image, chưa push lên registry.                                    | On a pull request, the pipeline only builds, runs tests, and builds a Docker image without pushing it to the registry.                                                                                          |
| Khi code vào `main`, chạy full flow từ build đến deploy và gọi `/health/ready` test DB và AI API. | When code is merged into `main`, it runs the full flow: build, test, build and push the Docker image, deploy to Container Apps, and call the `/health/ready` endpoint to check the database and the AI API. |
| Dùng `concurrency` để workflow chạy tuần tự, không chồng chéo.                                     | It uses `concurrency` so workflows run sequentially instead of overlapping.                                                                                                                                   |
| Dùng cache để tăng tốc build cho các lần sau.                                                          | It uses caching to speed up future builds.                                                                                                                                                                      |
| Dùng OIDC và Managed Identity để xác thực giữa GitHub và Azure, không dùng secret/password.         | It uses OIDC and Managed Identity to authenticate between GitHub and Azure without using secrets or passwords.                                                                                                  |

**4. Điểm cần chú ý:**

* **Mạo từ (`a` / `the`):** Danh từ đếm được số ít phải có mạo từ (`a pull request`, `a Docker image`, `the registry`, `the database`), không để trống như tiếng Việt.
* **Động từ theo chủ ngữ số ít & danh từ số nhiều:** `the pipeline` đi với `builds`, `runs`, `uses` (thêm `-s`); nói chung về `tests`, `workflows`, `secrets or passwords` thì dùng số nhiều.
* **Cấu trúc chỉ mục đích (`to` + V):** Dùng `to build`, `to check`, `to speed up`, `to authenticate`; sau giới từ `without` dùng `V-ing` (`without pushing`, `without using`).

**5. Mẫu câu:**

* `On [event], the pipeline [action 1] and [action 2] without [V-ing].`
* `It uses [feature] to [benefit] instead of [V-ing].`

**6. Anki:**
`Tôi dùng GitHub Actions tạo CI/CD; PR chỉ build/test/build image; main chạy full flow tới deploy và check /health/ready; dùng concurrency, cache và OIDC không cần secret. | I use GitHub Actions to build the CI/CD pipeline. On a pull request, it builds, runs tests, and builds a Docker image without pushing it. On main, it runs the full flow, deploys to Container Apps, and checks /health/ready. It uses concurrency, caching, and OIDC without secrets. | It uses [X] to [benefit] without [V-ing].`

```
bản chất tại sao sau without lại phải là V-ing? tôi đang muốn hiểu chứ không phải học thuộc. có thể giải thích để hiểu không? hay do nguyên tắc là vậy?
```


Không phải học vẹt đâu — nó có logic rất chặt chẽ, giống hệt **kiểu dữ liệu (type system)** trong lập trình vậy:

### 1. Bản chất: Giới từ bắt buộc nhận đầu vào là **Danh từ (Noun)**

`without` là một **giới từ (preposition)** (giống `in`, `on`, `for`, `by`, `about`).
Trong tiếng Anh, chữ đứng sau giới từ **bắt buộc phải là một thứ gì đó (kiểu `Noun`)**:

* `without` + `sugar` (không đường)
* `without` + `secrets` (không cần secrets)
* `without` + `a password` (không cần mật khẩu)

### 2. Muốn đưa "hành động" vào sau giới từ → phải **ép kiểu** sang Danh từ

Nếu bạn muốn nói *"không cần **dùng** secrets"* hay *"không **push** lên"*, thì `use` và `push` đang ở kiểu **Động từ (`Verb`)** — không nhét trực tiếp vào chỗ đòi `Noun` được.

Để biến một **Động từ** thành **Danh từ chỉ hành động đó** (gọi là *Gerund — Danh động từ*), tiếng Anh dùng đuôi **`-ing`**:

* `push` *(đẩy)* ➔ `pushing` ***(việc đẩy)***
* `use` *(dùng)* ➔ `using` ***(việc dùng)***

Lúc này nó khớp hoàn toàn về mặt kiểu dữ liệu:

* `without` + **`pushing`** = không có ***việc đẩy***
* `without` + **`using secrets`** = không có ***việc dùng secrets***

### 3. Quy tắc nhớ bằng hiểu (không cần học thuộc riêng `without`)

Từ bản chất này, bạn suy ra được cho **tất cả các giới từ khác** luôn:

* `before` + **merging** *(trước **việc merge**)*
* `after` + **testing** *(sau **việc test**)*
* `for` + **caching** *(cho **việc cache**)*
* `by` + **using OIDC** *(bằng **việc dùng OIDC**)*

**Mẹo kiểm tra nhanh:** Khi dịch trong đầu, nếu bạn ghép được chữ **"việc ..."** vào sau giới từ (`without` = *mà không có **việc**...*, `before` = *trước **việc**...*), thì chỗ đó chắc chắn phải là **`V-ing`** (hoặc một Danh từ thật).

```
- từ without có thuộc nhóm từ giống include không hay là khác? tôi thấy bạn nói without là preposition
- giải thích thêm về bản chất của từ preposition. sau preposition có phải luôn luôn là N hoặc V-ing không?
```


### 1. `without` có giống `include` không?

Trả lời ngắn gọn: **Khác từ loại, nhưng giống nhau ở "kiểu dữ liệu đầu vào".**

* **Khác về Từ loại (Part of Speech):**
  * **`include`** (cùng nhóm `involve`, `require`, `avoid`, `finish` trong ghi chú của bạn) là **Động từ (Verb)** — làm hành động chính trong câu, có chia thì và thêm `-s` (*Phase 1 **includes**...*).
  * **`without`** là **Giới từ (Preposition)** — **không phải động từ**, không chia thì, không đứng làm động từ chính được. Nó chỉ làm "cầu nối" bổ sung điều kiện cho hành động khác (*It builds the image **without** pushing it.*).
* **Giống về "Type Signature" (thứ đứng ngay sau nó):**
  * Cả nhóm động từ trên và nhóm giới từ (`without`, `for`, `by`, `before`...) đều đòi **Tân ngữ (Object)** đứng ngay sau là một **"cái gì / việc gì"** → nên đều nhận **`Noun`** hoặc **`V-ing`** (động từ ép kiểu sang danh từ).
  * Vì vậy, ghi chú của bạn xếp giới từ vào phần *"Mở rộng"* là hoàn toàn hợp lý: chung cách dùng phía sau, chỉ khác vai trò ngữ pháp trong câu.

---

### 2. Bản chất của Preposition (Giới từ) là gì?

Chữ **Pre-position** nghĩa đen là *"đặt ở phía trước"* (đặt trước một danh từ).

Bản chất nó giống như một **cầu nối quan hệ**: lấy một **sự vật / sự việc** nối vào câu để trả lời câu hỏi *Ở đâu? Khi nào? Bằng cách nào? Điều kiện gì?*:

* `in` + *the container* (vị trí)
* `before` + *deploying* (thời gian)
* `by` + *using cache* (cách thức)
* `without` + *secrets* (điều kiện thiếu/không có)

Một giới từ không bao giờ đứng trơ trọi một mình — nó luôn cần một "đầu bên kia của cây cầu" (gọi là **Tân ngữ của giới từ**).

---

### 3. Sau Preposition có phải LUÔN LUÔN là `Noun` hoặc `V-ing` không?

**95% trường hợp là `Noun` hoặc `V-ing`.** Nếu nói chuẩn xác 100% theo bản chất, sau giới từ là **bất kỳ thứ gì đóng vai trò như một Danh từ (Noun-equivalent)**, cụ thể gồm 4 dạng:

1. **Danh từ (`Noun`):** `without` + *secrets*
2. **Danh động từ (`V-ing`):** `without` + *pushing it*
3. **Đại từ (`Pronoun` — thay thế cho Noun):** `without` + *it / them / me*
4. **Cụm mệnh đề danh từ (`what / how / whether + S + V`):** Cả cụm này gộp lại tương đương 1 danh từ chỉ "cái gì / việc như thế nào":
   * *"Thanks for **what you did**."* (Cảm ơn vì **những gì bạn đã làm**.)
   * *"We optimize it based on **how fast it runs**."* (Dựa trên **tốc độ nó chạy**.)

#### ⚠️ Một bẫy rất hay nhầm (liên quan tới `before`, `after`, `since`, `until`):

Nhiều từ vừa làm **Giới từ**, vừa làm **Liên từ (Conjunction — nối 2 câu)**:

* Dùng như **Giới từ** → sau nó là `Noun / V-ing`: *after **testing***, *before **deployment***.
* Dùng như **Liên từ** → sau nó là cả câu `S + V`: *after **we test** the code*.

Riêng **`without` chỉ là Giới từ** (không phải liên từ), nên **tuyệt đối không** ghép `without + S + V` (ví dụ: không viết *"without we push it"* ❌ → phải viết *"without pushing it"* ✅).

## câu hỏi:

Em hãy mô tả luồng CI/CD mà em đã thiết lập cho dự án

## câu trả lời:

Để tránh kiểu trả lời "đọc từng step YAML", bạn chỉ cần neo trong đầu **luồng 3 chặng + 3 chốt kỹ thuật** sau:

```text
[Trigger: push/PR main + path filter]
       │
       ▼
(1) build-and-test ──▶ (2) docker-build-and-push ──▶ (3) deploy (chỉ push main)
    (.NET 10 + cache)      ├─ PR: build test (push=false)   ├─ Azure Login (OIDC)
                           └─ main: OIDC -> push ACR        ├─ ACA update (tag=sha)
                                                            └─ Smoke test /health/ready
```

**Bộ khung từ khóa gợi ý:**

* **Công cụ & Trigger:** GitHub Actions, lọc theo `paths` (`dotnet-backend-core-main/**` và file workflow) trên nhánh `main` (`push` & `pull_request`).
* **Kiểm soát chạy & Bảo mật (Cross-cutting):**
  * `concurrency`: Hủy run cũ trên `pull_request`, **không** hủy ngang khi đang deploy `main`.
  * `permissions`: Least Privilege (`contents: read` mặc định; chỉ job cần mới cấp `id-token: write`).
  * **OIDC (`azure/login@v2`):** Đăng nhập Azure không cần lưu static secret/password.
* **3 Jobs tuần tự:**
  1. **`build-and-test`:** Setup .NET 10 (cache NuGet theo `.csproj` và `Directory.Build.props`) → `restore` → `build Release` → `test`.
  2. **`docker-build-and-push`:** Dùng Buildx + GitHub Actions cache (`type=gha`). Nếu là PR thì chỉ build kiểm tra Dockerfile (`push: false`); nếu là `push` vào `main` thì push lên **Azure Container Registry (ACR)** với tag `${{ github.sha }}`.
  3. **`deploy`:** Chỉ chạy khi `push` vào `main`. Cập nhật **Azure Container Apps (ACA)** theo image tag `github.sha`, lấy FQDN và chạy **Smoke Test** vào `/health/ready` (`curl -f` retry 6 lần, mỗi lần cách 10s).

---

### Bước 3: Câu nén (Nói trong 30–45 giây, theo khung 4 tầng)

> **Lưu ý khi nói:** Không đọc tên từng step YAML (`checkout`, `restore`...). Hãy nói theo **luồng giá trị + lý do thiết kế**, rồi dừng lại mở đường cho người phỏng vấn hỏi sâu.

#### Phiên bản nói liền mạch (bạn có thể đọc thử thành tiếng):

> *"Với backend .NET 10, em dựng pipeline CI/CD trên GitHub Actions ([backend-ci.yml](file:///d:/github/Tour-Agent/.github/workflows/backend-ci.yml)) để tự động kiểm thử và deploy lên Azure Container Apps.*
>
> *Khi có PR hoặc push vào nhánh `main` chạm tới code backend, pipeline chạy qua 3 chặng: build & test toàn bộ solution, build Docker image, và deploy. Ở chặng cuối, hệ thống cập nhật container bằng image gắn tag theo `github.sha`, rồi gọi smoke test vào endpoint `/health/ready` để chắc chắn app khởi động thành công chứ không chỉ deploy xong là xong.*
>
> *Điểm em chú trọng nhất là **tách rạch ròi luồng PR và `main`** — PR chỉ build thử Dockerfile để bắt lỗi sớm chứ không push lên registry — và **xác thực Azure bằng OIDC** kèm phân quyền tối thiểu để không phải lưu static secret trên GitHub.*
>
> *Nếu anh/chị muốn, em có thể chia sẻ sâu hơn về cách em cấu hình OIDC, tối ưu cache, hoặc lý do chọn smoke test ở bước cuối ạ."*

---

#### Bóc tách theo khung 4 tầng để bạn dễ nhớ cấu trúc:

1. **Bối cảnh:** Backend .NET 10 + GitHub Actions → deploy lên Azure Container Apps.
2. **Luồng chính:** Trigger (PR/`main` + path filter) → 3 chặng (`build-and-test` → `docker-build-and-push` → `deploy` bằng tag `github.sha` + smoke test `/health/ready`).
3. **Điểm đáng nói (TẠI SAO):** Tách PR vs `main` (an toàn, bắt lỗi Dockerfile sớm) + OIDC & Least Privilege (không lộ static secret).
4. **Điểm dừng:** Chủ động mời interviewer chọn hướng đào sâu (OIDC / cache / smoke test).

---


### Bước 4: Lý do, Quyết định kỹ thuật, Ưu/Nhược điểm & Follow-up

Tất cả các ý dưới đây đều bám trực tiếp vào [backend-ci.yml](file:///d:/github/Tour-Agent/.github/workflows/backend-ci.yml):

#### 1. Các quyết định kỹ thuật & Lý do (The WHY)

* **Path Filtering + Concurrency có điều kiện (tối ưu chi phí & an toàn deploy):**
  * **Quyết định:** Chỉ trigger khi có thay đổi trong `dotnet-backend-core-main/**` hoặc chính file workflow; `concurrency` đặt `cancel-in-progress: ${{ github.event_name == 'pull_request' }}`.
  * **Lý do:** Sửa frontend hoặc docs không kích hoạt build backend. Trên PR, push commit mới sẽ hủy run cũ để phản hồi nhanh; còn trên `main` thì **không hủy ngang** để tránh đứt gãy giữa chừng khi đang cập nhật container.
* **Bảo mật Least Privilege + OIDC thay cho Static Secret:**
  * **Quyết định:** Cấp workflow chỉ để `permissions: contents: read`; chỉ 2 job cần đụng Azure mới xin `id-token: write` và dùng `azure/login@v2` với `AZURE_CLIENT_ID`, `AZURE_TENANT_ID`, `AZURE_SUBSCRIPTION_ID`.
  * **Lý do:** Không cần lưu Client Secret dài hạn trên GitHub, giảm nguy cơ lộ credential và không phải xoay vòng (rotate) secret định kỳ.
  * **Đánh đổi:** Phải cấu hình Federated Identity Credentials bên Azure khớp đúng repo/branch.
* **Cache đúng chỗ (NuGet + Docker Buildx GHA Cache):**
  * **Quyết định:** NuGet cache trỏ `cache-dependency-path` vào `**/*.csproj` và `Directory.Build.props`; Docker dùng `cache-from/cache-to` với `type=gha,mode=max,scope=backend`.
  * **Lý do:** File `TourAgent.slnx` chỉ liệt kê danh sách project nên không đổi khi thêm/sửa NuGet package; còn `mode=max` cache cả các layer trung gian của multi-stage Dockerfile.
  * **Đánh đổi:** `mode=max` tốn dung lượng GHA cache hơn `mode=min`.
* **Tag theo `github.sha` + Smoke Test `/health/ready`:**
  * **Quyết định:** Push ACR với tag `${{ github.sha }}` (thay vì `latest`), deploy lên Azure Container Apps xong thì lấy FQDN và chạy `curl -f .../health/ready --retry 6 --retry-delay 10`.
  * **Lý do:** Tag theo SHA giúp truy vết chính xác commit đang chạy trên production. Smoke test đảm bảo app thực sự sẵn sàng nhận traffic (chứ không chỉ dừng ở mức lệnh `az containerapp update` trả về exit code 0).
  * **Điểm có thể cải thiện (tự phản biện để ghi điểm):** Hiện tại nếu smoke test fail thì pipeline báo đỏ để dev xử lý, chưa tự động rollback về revision trước đó, và chưa tích hợp bước chạy DB migration tự động.

---

#### 2. Câu hỏi Follow-up hay bị đào sâu & Gợi ý trả lời ngắn

1. **Hỏi:** *"Tại sao em dùng `github.sha` làm Docker tag thay vì `latest`? Nếu deploy xong mà `/health/ready` fail thì sao?"*

   * **Gợi ý:** Dùng `latest` dễ gây lệch phiên bản hoặc cache nhầm giữa các lần deploy; `github.sha` đảm bảo tính bất biến (immutable) và truy vết được đúng commit. Hiện tại nếu `/health/ready` fail sau 6 lần retry (~60s), job `deploy` fail để cảnh báo ngay; hướng nâng cấp tiếp theo là dùng revision traffic splitting hoặc tự động rollback về tag SHA trước đó.
2. **Hỏi:** *"Tại sao `cache-dependency-path` của .NET em lại trỏ vào `.csproj` và `Directory.Build.props` mà không trỏ vào `.slnx`?"*

   * **Gợi ý:** Vì `.slnx` chỉ khai báo cấu trúc solution (danh sách project), không chứa thông tin package version. Nếu hash theo `.slnx`, khi em thêm hoặc nâng cấp NuGet package trong `.csproj` hoặc `Directory.Build.props`, key cache sẽ không đổi và CI có nguy cơ dùng lại cache cũ.
3. **Hỏi:** *"OIDC trong GitHub Actions hoạt động thế nào mà không cần password/secret?"*

   * **Gợi ý:** Khi job có `id-token: write`, GitHub cấp cho runner một JWT ngắn hạn chứa thông tin định danh (repo, branch, workflow). `azure/login@v2` gửi JWT đó sang Microsoft Entra ID; Azure kiểm tra với Federated Credential đã khai báo trước rồi cấp access token tạm thời chỉ sống trong phiên chạy đó.

---

### Quy trình 2: Thực hành trả lời (Dành cho bạn tự luyện)

Mình nhắc lại 5 bước của **Quy trình 2** để bạn tự luyện ngay sau đây:

1. Hình dung **context / sơ đồ 3 chặng** trong đầu (không nhìn YAML).
2. Nói to **câu nén (Bước 3)** và ghi âm lại (mục tiêu 30–45 giây).
3. Nói to phần **lý do, quyết định & đánh đổi (Bước 4)** và ghi âm.
4. Nghe lại, đối chiếu ghi chú: đánh dấu ý thiếu, ý sai, hoặc chỗ nào bị sa vào "đọc tên step".
5. Câu nào bị đánh dấu thì ôn lại trước ở lần sau (sau 1 ngày, rồi sau 3 ngày).

Nếu bạn muốn mình **đóng vai Interviewer hỏi xoáy đáp xoay** trực tiếp (mock interview 2–3 lượt) cho chính câu CI/CD này, cứ nhắn mình bắt đầu nhé!

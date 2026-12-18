## note quá trình làm

* 80/20, MVP, câu cốt lõi

### 1: Em hãy kể nhanh gọn về quá trình làm CI CD (Tell me about your CI/CD process)

#### Context, Keyword

| keyword           | sentences Vi (ra từ keyword)                                                                                                          | sentences Eng                                                                                                                            |
| ----------------- | -------------------------------------------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------- |
| plan with AI, mvp | Đầu tiên là e plan với AI để tạo ra CI CD pipeline phiên bản MVP                                                            | First, I planned with AI to create an MVP CI/CD pipeline                                                                                 |
| 3 phases          | plan gồm 3 phases: chuẩn bị source code, xây dựng CI, và xây dựng CD                                                           | The plan has 3 phases: preparing the source code, building CI, and building CD                                                           |
| phase 1          | phase 1 là chuẩn bị source code.                                                                                                   | Phase 1 is preparing the source code                                                                                                     |
| Tasks             | Nó gồm việc chuyển settings và secrets vào appsettings, thêm health endpoint để kiểm tra DB và API AI, và tạo Dockerfile. | It includes moving settings and secrets into appsettings, adding a health endpoint to check the DB and API AI, and creating a Dockerfile |
| phase 2           | phase 2 là xây dựng CI pipeline bằng github action workflow                                                                       | Phase 2 is building the CI pipeline with a GitHub Action workflow                                                                        |
| phase 3           | phase 3 là thêm luồng CD                                                                                                           | Phase 3 is adding the CD flow                                                                                                            |

### 2: Quá trình tạo docker file (What's your process for creating a Dockerfile?)

| keyword             | sentences Vi (ra từ keyword)                                                                                                                     | sentences Eng                                                                                                                              |
| ------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------ |
| Dockerfile, 3 stage | Dockerfile có 3 stage chính: `restore`, `publish` và `final`                                                                             | The Dockerfile has three main stages: `restore`, `publish`, and `final`                                                              |
| restore             | Stage `restore` chỉ restore các package.                                                                                                     | The `restore` stage only restores the packages.                                                                                          |
| layer cache         | để tận dụng layer cache cho những lần build sau, e chỉ copy các file `.csproj` trước, rồi restore, sau đó mới copy source code | To take advantage of layer caching for future builds, I just copy the `.csproj` files first, restore them, and then copy the source code |
| publish             | Stage `publish` dùng tiếp stage `restore` để publish ứng dụng.                                                                          | The `publish` stage builds on the `restore` stage to publish the app.                                                                  |
| final               | Stage final dùng để đóng gói Docker image                                                                                                   | The `final` stage packages the Docker image.                                                                                             |
| multi stage         | e dùng multi-stage để tách riêng bước build và đóng gói.                                                                              | I use a multi-stage to separate building and packaging.                                                                                    |
| final image         | Nhờ vậy, image cuối cùng chỉ giữ file đã publish và runtime cần thiết, không có SDK                                                  | Because of this, the final image only keeps the published files and the runtime, without the SDK.                                          |

### **1: Mô tả chi tiết luồng CI/CD mà em đã thiết lập? (Can you describe in detail the CI/CD pipeline you set up?)**

ref file lấy từ chat session: [mo-ta-luong-CI-CD.md](D:\github\Tour-Agent\prepare-interview\study-notes\05_CICD\mo-ta-luong-CI-CD.md)

| keyword                            | sentences Vi (ra từ keyword)                                                                                                                                                                         | sentences Eng                                                                                                                                                                                                                 |
| ---------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| PR<br />container registry         | Khi PR, chỉ build, test và build Docker image, chưa push lên registry.                                                                                                                            | On a pull request, the pipeline only builds, runs tests, and builds a Docker image without pushing it to the registry                                                                                                         |
| main => acr => aca => health/ready | <br />Khi code vào `main`, chạy full flow từ build, test, build và push Docker image lên registry, deploy vào container app và gọi api `/health/ready` để kiểm tra DB và API API. | When code is merged into `main`, it runs the full flow: build, test, build and push the Docker image to the Registry, deploy to Container Apps, and call the `/health/ready`endpoint to check the database and the AI API |
| 3 key highlights                   | trong pipeline có 3 điểm hay đối với e là                                                                                                                                                     | There are three key highlights in this pipeline                                                                                                                                                                               |
| concurrency                        | Dùng `concurrency` để workflow chạy tuần tự, không chồng chéo.                                                                                                                             | It uses concurrency so workflows run sequentially instead of overlapping                                                                                                                                                      |
| cache                              | Dùng cache để tăng tốc build cho các lần sau.                                                                                                                                                  | It uses caching to speed up future builds                                                                                                                                                                                     |
| OIDC & Managed Identity            | dùng OIDC và Managed Identity để xác thực giữa Github và Azure, không dùng secret/password                                                                                                  | It uses OIDC and Managed Identity to authenticate between GitHub and Azure without using secrets or passwords                                                                                                                 |

#### Câu hỏi Follow-up

#### Q1. Tại sao trong bước CI lại build Docker nhưng không push lên registry? (Why do we build the Docker image in CI without pushing it to the registry?)

| Keyword                         | Câu VI                                                                                          | Câu EN                                                                                                                  |
| :------------------------------ | :----------------------------------------------------------------------------------------------- | :----------------------------------------------------------------------------------------------------------------------- |
| `CI build → no errors`       | Chúng ta build trước để chắc chắn không có lỗi.                                        | We build it first to make sure there are no errors.                                                                      |
| `main only → clean registry` | Pipeline chỉ tạo và push image khi code được merge vào `main` để giữ registry sạch. | Second, the pipeline only creates and pushes the image when code is merged into `main`. This keeps the registry clean. |

#### Q2. Tại sao dùng `concurrency`? (Why do we use `concurrency`?)

| Keyword                                    | Câu VI                                                                        | Câu EN                                                                                          |
| :----------------------------------------- | :----------------------------------------------------------------------------- | :----------------------------------------------------------------------------------------------- |
| `multiple PRs → parallel`               | Khi nhiều PR merge vào `main` cùng lúc, nhiều pipeline chạy song song. | When multiple PRs are merged into `main` at the same time, multiple pipelines run in parallel. |
| `old overwrites new → missing features` | Bản deploy cũ có thể ghi đè bản mới, gây thiếu feature.              | An older deployment might overwrite a newer one, which causes missing features.                  |

#### Q3. Tại sao dùng GitHub Actions cache? (Why do we use GitHub Actions cache?)

| Keyword                                  | Câu VI                                                                                                         | Câu EN                                                                                                                                                              |
| :--------------------------------------- | :-------------------------------------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `new runner → deleted → store cache` | Mỗi job có runner mới rồi bị xóa sau khi xong nên cần nơi lưu cache.                                  | Each job gets a new runner, and GitHub deletes it after the job finishes, so we need a place to store the cache.                                                     |
| `YAML: gha, min/max, scope, from/to`   | Cấu hình dễ dàng trong YAML với `type: gha`, `mode: min/max`, `scope`, `cache-from`, `cache-to`. | It is easy to set up in the YAML file with properties like `type: gha`, `mode: min/max`, `scope` (`backend`/`frontend`), `cache-from`, and `cache-to`. |
| `min (final) vs max (all)`             | `mode: min` chỉ cache stage cuối, còn `mode: max` cache toàn bộ stage.                                 | `mode: min` only caches the final stage, while `mode: max` caches all stages.                                                                                    |

#### Q4. Tại sao dùng SHA làm Docker tag thay vì `latest`? (Why do we use the commit SHA as the Docker tag instead of `latest`?)

| Keyword                  | Câu VI                                                                  | Câu EN                                                          |
| :----------------------- | :----------------------------------------------------------------------- | :--------------------------------------------------------------- |
| `SHA → exact commit`  | Dùng SHA giúp chúng ta biết chính xác commit của từng container. | Using the SHA helps us know the exact commit for each container. |
| `tracking & rollbacks` | Nó giúp việc truy vết và rollback dễ hơn nhiều.                  | It makes tracking and rollbacks much easier.                     |

#### Q5. Cơ chế xác thực giữa GitHub Actions và Azure tại sao không cần secret hay password? (How does authentication between GitHub Actions and Azure work without secrets or passwords?)

| Keyword                                       | Câu VI                                                                                             | Câu EN                                                                                                                  |
| :-------------------------------------------- | :-------------------------------------------------------------------------------------------------- | :----------------------------------------------------------------------------------------------------------------------- |
| `runner → OIDC token (org, repo, branch)`  | Khi runner chạy, nó xin token từ GitHub OIDC gồm org, repo và branch.                          | When the runner starts, it requests a token from GitHub OIDC with the org, repo, and branch.                             |
| `Entra ID → Federated Credential → token` | Runner gửi token tới Entra ID; Entra ID kiểm tra Federated Credential và trả về access token. | The runner sends this token to Microsoft Entra ID. Entra ID checks the Federated Credential and returns an access token. |
| `access token → push & deploy`             | Runner dùng access token đó để push Docker image lên registry và deploy lên Container Apps. | The runner then uses that access token to push the Docker image to the registry and deploy to Container Apps.            |

---

### Giải thích thêm về cơ chế xác thực giữa github và azure bằng OIDC và Managed Identity

### **Câu 4: Làm thế nào để đạt Zero-Downtime Deployment trên Azure container App?**

### **Câu 5: Nếu sau khi deploy phiên bản mới phát sinh lỗi nghiêm trọng, em rollback thế nào?**

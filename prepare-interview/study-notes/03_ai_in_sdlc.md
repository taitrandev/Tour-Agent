## 1. Khi nhận được 1 task mới thì e làm gì? và nếu task mơ hồ thì sao? (What do I do when I receive a new task? And what if the task is unclear?)

với task mới thì e nghĩ đến quy trình sau:

* understand requirement > plan and debate > decide option > break task > set timebox > implement > test > review

đầu tiên sẽ là hiểu rõ requirement, kiểm tra AC. nếu task mơ hồ thì cần xác định những điểm mơ hồ, chuẩn bị sẵn câu hỏi kèm theo giả định để làm việc với BA, TA. Plan và debate với AI để có được action plan, có thể tìm những nguy hiểm tiềm ẩn bằng tư duy inversion thinking > mỗi khi có nhiều lựa chọn liên quan đến kỹ thuật thì mỗi lựa chọn nên biết được ưu điểm, nhược điểm, tại sao dùng, có impact gì ko, có phù hợp với dự án ko > dựa vào những thông tin có được thì mình sẽ là người ra quyết định phương pháp nào, nếu khó quyết định và thấy impact lớn thì đưa TA review thêm > khi mọi thứ đã đầy đủ thì bắt đầu break task > set timebox > implement > testing đã đúng AC chưa > review


| Keyword                                                 | Câu VI                                                                                                  | Câu EN                                                                                       |
| ------------------------------------------------------- | -------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------- |
| new task / unclear                                      | Khi nhận task mới tôi làm gì? Nếu task mơ hồ thì sao?                                           | What do I do when I receive a new task? What if it is unclear?                                |
| process (8 steps)                                       | Với task mới, tôi làm theo quy trình 8 bước này.                                                 | For a new task, I follow this 8-step process.                                                 |
| understand → AC                                        | Đầu tiên, tôi hiểu yêu cầu và kiểm tra AC.                                                      | First, I understand the requirements and check the AC.                                        |
| unclear → questions + assumptions                      | Nếu task mơ hồ, tôi chuẩn bị câu hỏi và giả định để hỏi BA, TA.                           | If the task is unclear, I prepare questions and assumptions for the BA and TA.                |
| plan + debate AI → risks                               | Tiếp theo, tôi lập kế hoạch và phản biện với AI để tìm rủi ro tiềm ẩn.                    | Next, I plan and debate with AI to find potential risks.                                      |
| options → pros/cons/impact/fit                         | Khi có nhiều lựa chọn kỹ thuật, tôi kiểm tra ưu nhược điểm, tác động và độ phù hợp. | With multiple technical options, I check the pros, cons, impact, and project fit.             |
| decide / big impact → TA                               | Tôi chọn phương án, nhưng nếu tác động lớn thì tôi nhờ TA review.                          | I decide the approach, or ask the TA to review if it has a big impact.                        |
| break down → timebox → implement → test AC → review | Khi đủ thông tin, tôi chia nhỏ task, đặt timebox, code, test theo AC, rồi review.                | Once ready, I break down the task, set a timebox, implement, test against the AC, and review. |

## 2. Khi nhận 1 bug ticket thì e làm gì?

với bug thì e nghĩ đến quy trình sau:

* reproduce and isolate > root cause > list out solution > decide solution > break task > set timebox > fixing > test > review

đầu tiên e sẽ reproduce và khoanh vùng bug > xác định root cause thật sự > tìm những giải pháp để fix. mỗi giải pháp nên biết ưu điểm, nhược điểm. tại sao dùng? có impact gì không? có phù hợp với dự án không? > dựa vào những thông tin có được thì e sẽ là người quyết định giải pháp nào > khi mọi thứ đã đầy đủ thì bắt đầu break task > set timebox >  fixing > testing đúng AC chưa > review

e nghĩ là dev nên khắc được tư duy solution bias vào đầu. nếu không nhận thức được thì dev thường sẽ hành động theo cảm tính, lúc nhớ lúc quên. lúc quên sẽ yêu cầu AI fix lỗi, lúc nhớ thì yêu cầu tìm root cause. Việc này dẫn đến việc fix bug có kết quả không được ổn định

sau khi fix xong thì sẽ cập nhật nguyên nhân và cách fix vào lesson learned để team tránh mắc lại lỗi tương tự


| Keyword                                             | Câu VI                                                                                                                                | Câu EN                                                                                                                                                |
| --------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------ |
| Bug process (9 steps)                               | Tôi theo quy trình: tái hiện, tìm nguyên nhân gốc, liệt kê và chọn giải pháp, chia task, timebox, sửa, test và review. | I follow this process: reproduce and isolate, find the root cause, list and choose a solution, break down tasks, set a timebox, fix, test, and review. |
| Reproduce → root cause                             | Đầu tiên, tôi tái hiện và khoanh vùng lỗi, rồi tìm nguyên nhân gốc thật sự.                                            | First, I reproduce and isolate the bug, then I find the real root cause.                                                                               |
| List solutions (pros/cons, impact, fit)             | Tiếp theo, tôi liệt kê các giải pháp và xem ưu nhược điểm, lý do dùng, tác động và độ phù hợp dự án.          | Next, I list possible solutions and check their pros and cons, reason, impact, and project fit.                                                        |
| Decide solution                                     | Dựa trên thông tin đó, tôi quyết định giải pháp nào sẽ dùng.                                                             | Based on this information, I decide which solution to use.                                                                                             |
| Break task → timebox → fix → test (AC) → review | Khi mọi thứ rõ ràng, tôi chia task, đặt timebox, sửa lỗi, test theo AC và review.                                            | When everything is clear, I break down the tasks, set a timebox, fix the bug, test against AC, and review.                                             |
| Solution bias (awareness)                           | Tôi nghĩ dev cần luôn nhớ về solution bias để không làm theo cảm tính.                                                     | I think developers need to stay aware of solution bias so they do not act on feeling.                                                                  |
| Forget (AI fix) vs remember (root cause)            | Lúc quên, họ nhờ AI sửa ngay; lúc nhớ, họ mới tìm nguyên nhân gốc.                                                        | Sometimes they forget and ask AI to fix it right away. Other times, they remember to look for the root cause.                                          |
| Not consistent                                      | Việc này làm cho kết quả sửa lỗi không ổn định.                                                                             | This makes the bug-fixing results not consistent.                                                                                                      |
| Update lessons learned                              | Sau khi sửa xong, tôi ghi nguyên nhân và cách sửa vào lessons learned để team tránh lỗi tương tự.                       | After I finish the fix, I add the root cause and solution to lessons learned so the team can avoid the same bug.                                       |

## 3. Làm sao để tiết kiệm token? (How can we save tokens?)

đối với dự án nhỏ có thể ít tốn, nhưng nếu dự án lớn ko biết biết cách kiểm soát việc đọc của AI thì sẽ tốn rất nhiều, có những kỹ thuật nên biết là:

* thứ nhất là plan và debate kỹ để ra được file action plan trước khi quyết định code. vì trước khi thấy được bức tranh toàn cảnh mà nhảy vào code liền thì sẽ dễ bị sai, mà chi phí code sai sẽ luôn đắt hơn chi phí plan sai
* thứ 2 là Model routing: dùng model cho đúng việc. thường thì những model reasoning mạnh thì e sẽ chỉ dùng để plan và debate, system design, debug những logic khó, audit security. còn model nhanh/rẻ thì e sẽ dùng cho việc code theo action plan
* thứ 3 là không nên giữ 1 chat sesion quá lâu: context càng lớn thì càng tốn tiền lại còn bị loãng, dẫn đến AI dễ bị ảo giác. Nếu task quá lớn thì nên chia scope để implement, khi xong thì qua chat session khác để làm scope tiếp theo. trong lúc làm thì nên giữ context quan trọng như là những quyết định, những gì ko có trong code. Nhờ context này mà giúp AI thấy và hiểu được những gì đã làm trước đó
* thứ 4 là tối ưu output token: bản chất output token mắc gấp nhiều lần so với input token. nên yêu cầu AI chỉ trả về những gì cần update thay vì viết lại toàn bộ
* thứ 5 là dùng git diff khi review code: chỉ review những phần change thay vì review toàn bộ file
* thứ 6 là tạo specialized prompt: đây là việc thiết kế prompt cho từng loại công việc, không cố gắng nhồi nhét nhiều công việc vào cùng 1 prompt. ví dụ khi implement feature xong thì nên có skill hoặc sub agent riêng để review lại code và AC? skill riêng để soi security. skill riêng để tạo unit test


| Keyword                                    | Câu VI                                                                                                    | Câu EN                                                                                               |
| ------------------------------------------ | ---------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------- |
| `large project → control AI reads`      | Dự án lớn sẽ tốn rất nhiều nếu chúng ta không kiểm soát những gì AI đọc.                   | Large projects will cost a lot if we do not control what the AI reads.                                |
| `plan + debate → action plan`           | Chúng ta nên tạo file action plan trước khi bắt đầu code.                                          | We should create an action plan file before we start coding.                                          |
| `no big picture → mistakes`             | Nếu nhảy vào code ngay khi chưa thấy toàn cảnh, chúng ta dễ làm sai.                             | If we jump straight into code without seeing the big picture, we can easily make mistakes.            |
| `wrong code > wrong plan`                | Sửa code sai luôn đắt hơn sửa plan sai.                                                              | Fixing wrong code always costs more than fixing a wrong plan.                                         |
| `strong model → plan, design, audit`    | Tôi chỉ dùng model reasoning mạnh để plan, thiết kế hệ thống và kiểm tra bảo mật.            | I only use strong reasoning models for planning, system design, and security audits.                  |
| `fast/cheap model → code`               | Tôi dùng model nhanh và rẻ để viết code theo action plan.                                           | I use fast and cheap models to write code based on the action plan.                                   |
| `long session → cost + hallucinate`     | Context lớn tốn nhiều tiền hơn, bị loãng và làm AI dễ ảo giác.                                 | A large context costs more money, gets diluted, and makes the AI hallucinate more easily.             |
| `big task → split scope → new session` | Nếu task quá lớn, chúng ta nên chia scope và mở chat session mới cho phần tiếp theo.             | If a task is too big, we should split the scope and start a new chat session for the next part.       |
| `keep context (decisions)`               | Chúng ta nên giữ lại context quan trọng như các quyết định không có trong code.                | We should keep important context, such as key decisions that are not in the code.                     |
| `output > input token`                   | Output token đắt hơn input token nhiều lần.                                                           | Output tokens cost much more than input tokens.                                                       |
| `return updates only`                    | Chúng ta nên yêu cầu AI chỉ trả về phần cần cập nhật thay vì viết lại toàn bộ file.        | We should ask the AI to return only the parts we need to update, instead of rewriting the whole file. |
| `git diff → review changes`             | Chúng ta chỉ nên review các thay đổi thay vì review toàn bộ file.                                 | We should only review the changes instead of reviewing the whole file.                                |
| `1 task = 1 specialised prompt`          | Chúng ta nên thiết kế prompt riêng cho từng loại việc, không nhồi nhiều việc vào một prompt. | We should design a separate prompt for each type of task, and not put too many tasks into one prompt. |
| `separate skill (AC, security, tests)`   | Chúng ta nên dùng skill riêng để review code và AC, kiểm tra bảo mật và viết unit test.        | We should use separate skills to review code and AC, check security, and write unit tests.            |

## 4. Thường e sẽ làm gì khi code review? (What do I usually do during code review?)

đây là giai đoạn self review trước khi tạo PR thì e có quy trình sau:

* scan code and create action plan > review plan > fix > regression test > update lesson learned
* bước 1: là cho AI quét và tạo action plan. trong plan nên có 1 danh sách review summary về những gì cần fix để dễ quan sát. AI sẽ quét 3 góc nhìn sau

  * thứ nhất là code quality: như là coding convention, code smell
  * thứ 2 là business logic có đúng với AC chưa?
  * thứ 3 là impact analysis: code này có gây ra side effect cho module khác không? có bị security, performance, critical bug ko?
* bước 2: là Review. e sẽ đọc hiểu plan. phân tích và đánh giá những đề xuất thực sự cần fix
* bước 3: là Fix. để AI fix theo những gì đã duyệt
* bước 4: là regression test. Chạy lại unit test để bảo đảm ko bị regression bug. yêu cầu AI review lại những gì vừa sửa xem có phát sinh lỗi mới ko. e cũng sẽ tự check xem AI có fix đúng với những gì đã duyệt trong action plan chưa, để tránh trường hợp AI fix thêm hoặc thiếu
* bước 5 là: Update lesson learned. với bất cứ quyết định hoặc lỗi có khả năng xảy ra lại thì nên có tư duy đặt câu hỏi sau "lỗi này có thể khóa lại bằng unit test ko?" nếu được thì sẽ ưu tiên viết regression test để đưa vào pipeline CI. bởi vì unit test mang tính chắc chắn, đỏ là chặn PR ngay. AI hoặc dev không thể nào gặp lại lỗi đó. với những thứ unit test không bắt được thì sẽ đúc kết đưa vào lesson learned để làm bộ nhớ dài hạn cho AI ở chat session khác

  * có ví dụ về việc tạo quy tắc thay vì tạo unit test là: liên quan đến AsNoTracking ki query, unit test chỉ có thể test được là lấy được data hay không, test chạy xanh, nhưng vấn đề xảy ra khi chạy production có quá nhiều request đến mà trong code không có AsNoTracking, dẫn đến tốn tài nguyên, giảm tốc độ. cho nên cần tạo quy tắc để AI scan trong query bắt buộc phải có AsNoTracking


| Keyword                   | Câu VI                                                                                                            | Câu EN                                                                                                         |
| ------------------------- | ------------------------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------------------------------------- |
| self-review → 5 steps    | Trước khi tạo PR, tôi tự review theo 5 bước: tạo plan, review, sửa, test, và cập nhật lesson learned.  | Before I create a PR, I do a five-step self-review: plan, review, fix, test, and update lessons learned.        |
| AI scan + summary list    | Bước 1, tôi cho AI quét code và tạo action plan có danh sách tóm tắt các chỗ cần sửa.                | In step one, I ask the AI to scan the code and create an action plan with a summary list of fixes.              |
| 1. code quality           | Thứ nhất, AI kiểm tra chất lượng code như coding convention và code smell.                                 | First, the AI checks code quality, such as coding conventions and code smells.                                  |
| 2. business logic vs AC   | Thứ hai, AI kiểm tra business logic xem có đúng với AC chưa.                                                | Second, it checks if the business logic matches the AC.                                                         |
| 3. impact analysis        | Thứ ba, AI phân tích tác động để tìm side effect, security, performance hoặc critical bug.               | Third, it runs an impact analysis to check for side effects, security, performance, or critical bugs.           |
| review & select           | Bước 2, tôi đọc plan và chọn ra những đề xuất thực sự cần sửa.                                      | In step two, I read the plan and decide which suggestions we actually need to fix.                              |
| AI fix (approved)         | Bước 3, tôi để AI sửa code theo đúng những mục tôi đã duyệt.                                         | In step three, I let the AI fix the code based on the approved items.                                           |
| re-run unit tests         | Bước 4, tôi chạy lại unit test để đảm bảo không có regression bug.                                     | In step four, I re-run the unit tests to make sure there are no regression bugs.                                |
| AI re-review + self-check | Tôi bảo AI review lại phần vừa sửa và tự kiểm tra để AI không sửa thừa hay thiếu.                   | I ask the AI to review its changes, and I check that it did not add extra changes or miss anything.             |
| lock with unit test?      | Bước 5, với lỗi dễ lặp lại, tôi tự hỏi có khóa bằng unit test được không.                         | In step five, for bugs that might happen again, I ask if we can lock them down with a unit test.                |
| CI blocks PR              | Nếu được, tôi viết regression test cho CI để test đỏ là chặn PR ngay.                                  | If yes, I write a regression test for CI so a failing test blocks the PR right away.                            |
| long-term memory          | Với lỗi unit test không bắt được, tôi lưu vào lesson learned làm bộ nhớ dài hạn cho AI.             | For things unit tests cannot catch, I add them to lessons learned as long-term memory for the AI.               |
| AsNoTracking (prod slow)  | Ví dụ, unit test không bắt được việc thiếu `AsNoTracking` làm chậm production khi có nhiều request. | For example, a unit test cannot catch missing `AsNoTracking`, which slows down production under high traffic. |
| rule → enforce           | Vì vậy, tôi tạo quy tắc để AI tự quét và bắt buộc dùng `AsNoTracking` trong query.                  | So I create a rule for the AI to scan queries and enforce `AsNoTracking`.                                     |

## 5. Làm sao để review PR của junior do AI gen 100%? (How do I review a PR that a junior developer generated 100% with AI?)

Đối với phase review PR thì e nghĩ cần phải qua được chốt chặn CI pipeline trước, CI phải xanh thì mới review

Sau đó thì đến quy trình sau

* understand requirement and impact analysis > review test and output > read code > explain code
* Bước 1: thì em cần hiểu yêu cầu và AC để khoanh vùng sự thay đổi. Kiểm tra xem có sửa gì ngoài task không, có impact đến những module khác không
* Bước 2: Sẽ review unit test có bám AC không? Đặc biệt là soi assert có chặt chẽ không? Có bị over-mocking dẫn đến che mất business cần test không? Review output thông qua hình ảnh, video, log được đính kèm trong PR description.
* Bước 3: Là đọc code theo luồng input, process, output. Tập trung vào các đoạn business phức tạp và kỹ thuật mới thay vì soi style của từng dòng.
* Bước 4: Là yêu cầu dev giải thích được những business phức tạp, kỹ thuật mới, cơ chế hoạt động. Mục đích của việc này là trong team phải có người hiểu được những đoạn code đó, không để nợ vibe coding lọt vào production.

Thông tin thêm:

* tư duy gatekeeper: đưa chốt chặn CI pipeline lên đầu, điều này chứng minh bạn quý thời gian của bản thân và tôn trọng quy trình automation
* ở bước 3, nếu người review mà manual test thì sẽ biến thành manual QA, biến thành bottleneck của cả team, junior sẽ bị ỷ lại vì có người review test


| Keyword                                | Câu VI                                                                                                                         | Câu EN                                                                                                                    |
| -------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------- |
| CI pass first (gatekeeper)             | Trước khi tôi review PR, CI pipeline phải chạy pass trước.                                                               | Before I review a PR, the CI pipeline must pass first.                                                                     |
| value time + automation                | Điều này thể hiện tư duy gatekeeper: tôi quý thời gian của mình và tôn trọng quy trình automation.               | This shows a gatekeeper mindset: I value my time and respect the automation process.                                       |
| 4 steps overview                       | Sau đó, tôi làm theo 4 bước: hiểu yêu cầu và ảnh hưởng, review test và output, đọc code, và giải thích code. | After that, I follow four steps: understand requirements and impact, review tests and output, read code, and explain code. |
| Step 1: AC + scope                     | Bước 1: Tôi đọc yêu cầu và AC để khoanh vùng thay đổi.                                                             | Step 1: I read the requirements and AC to scope the changes.                                                               |
| Step 1: out-of-task + modules          | Tôi kiểm tra xem PR có sửa gì ngoài task hoặc ảnh hưởng đến các module khác không.                               | I check if the PR changes anything outside the task or affects other modules.                                              |
| Step 2: unit test vs AC                | Bước 2: Tôi kiểm tra xem unit test có bám sát AC không.                                                                 | Step 2: I check if the unit tests match the AC.                                                                            |
| Step 2: assertions + over-mocking      | Tôi kiểm tra kỹ assert có chặt chẽ không và over-mocking có che mất logic nghiệp vụ cần test không.               | I check closely if the assertions are strict enough, and if over-mocking hides the business logic we need to test.         |
| Step 2: PR output (img/video/log)      | Tôi cũng xem output qua ảnh, video hoặc log trong mô tả PR.                                                               | I also review the output using screenshots, videos, or logs in the PR description.                                         |
| Step 3: input → process → output     | Bước 3: Tôi đọc code theo luồng input, process, output.                                                                   | Step 3: I read the code following the input, process, and output flow.                                                     |
| Step 3: complex logic vs style         | Tôi tập trung vào logic phức tạp và kỹ thuật mới thay vì soi style từng dòng.                                       | I focus on complex business logic and new techniques instead of checking line-by-line style.                               |
| Step 3: no manual test (QA/bottleneck) | Nếu người review manual test, họ sẽ thành manual QA và bottleneck của cả team.                                         | If the reviewer does manual testing, they become a manual QA and a bottleneck for the whole team.                          |
| Step 3: junior rely on reviewer        | Khi đó, junior sẽ ỷ lại vào người review để test hộ họ.                                                             | Then, the junior developer will rely on the reviewer to test for them.                                                     |
| Step 4: dev explains code              | Bước 4: Tôi yêu cầu dev giải thích logic phức tạp, kỹ thuật mới và cách code hoạt động.                        | Step 4: I ask the developer to explain the complex logic, new techniques, and how the code works.                          |
| Step 4: no vibe coding debt            | Mục đích là để team có người hiểu code đó, không để nợ "vibe coding" lọt vào production.                      | The goal is to make sure someone on the team understands that code, so we do not let "vibe coding" debt reach production.  |

## 6. E định nghĩa DONE như thế nào? (How do I define DONE?)

1 task đc xem là done khi qua được 3 cổng, có thể tưởng tượng các cổng này sẽ trải dài từ local đến staging

* đầu tiên là cổng local ở dev

  * cần đáp ứng đủ AC bao gồm happy case và edge case
  * self-review lại git diff: để bao đảm ko vi phạm coding convention, security. Đặc biệt là nợ vibe coding, dev nên hiểu mọi dòng code AI sinh ra, giải thích được lý do kỹ thuật và business phức tạp
  * pass toàn bộ unit test, integration test
* thứ 2 là cổng PR và CI

  * PR cần có description rõ ràng: có ghi giải pháp kèm ưu điểm, nhược điểm, tại sao dùng. output có hình ảnh, video hoặc log
  * chạy CI không có warning: cần pass build, unit test, sonar, secret, security
  * review bởi 1-2 người: giải quyết các comment và approve
* thứ 3 là cổng testing và staging

  * code được deploy lên môi trường test để QA test. sau đó là lên staging để khách hàng nghiệm thu
  * update document như là lesson learned, technical doc, api doc
* Thông tin thêm:

  * về góc nhìn của sprint thì việc chuyển ticket DONE chỉ là đóng pham vi công việc của sprint
  * Còn góc nhìn trách nhiệm sản phẩm thì nên coi trọng staging hơn. vì môi trường testing chỉ có mock data, QA test ổn, nhưng lên staging có dữ liệu lớn và sát thực tế thì mới dễ xảy ra lỗi. Không nên giữ tư duy "kéo ticket sang DONE là xong việc". Bản thân nên chủ động theo dõi chức năng khi lên staging để bảo đảm an toàn


| Keyword                              | Câu VI                                                                                              | Câu EN                                                                                             |
| ------------------------------------ | ---------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------- |
| 3 gates (local → staging)           | Tôi coi task là DONE khi qua 3 cổng từ local đến staging.                                      | I consider a task DONE when it passes 3 gates, from local to staging.                               |
| AC: happy + edge cases               | Ở local, dev đáp ứng đủ AC gồm happy case và edge case.                                      | On local, we meet all AC, including happy cases and edge cases.                                     |
| self-review diff + AI code           | Dev tự review git diff và hiểu rõ từng dòng code AI sinh ra.                                   | We self-review the git diff and understand every line of AI-generated code.                         |
| pass unit + integration              | Toàn bộ unit test và integration test phải pass.                                                 | All unit tests and integration tests must pass.                                                     |
| PR desc: pros/cons + output          | Dev viết mô tả PR gồm giải pháp, ưu nhược điểm và ảnh/video/log.                        | We write a clear PR description with pros, cons, and screenshots or logs.                           |
| CI: 0 warning + security             | Pipeline CI chạy không warning và pass build, test, Sonar, security.                              | The CI pipeline runs with zero warnings and passes build, tests, Sonar, and security checks.        |
| 1-2 reviews + resolve                | 1-2 người review và dev xử lý hết comment trước khi approve.                                 | 1 or 2 teammates review it, and we resolve all comments before approval.                            |
| deploy test (QA) → staging (client) | Chúng tôi deploy lên test cho QA, rồi lên staging cho khách hàng nghiệm thu.                 | We deploy to test for QA, and then to staging for client acceptance.                                |
| update docs                          | Chúng tôi cập nhật lessons learned, technical doc và API doc.                                   | We update lessons learned, technical docs, and API docs.                                            |
| sprint vs product (staging)          | Kéo ticket sang DONE chỉ đóng sprint, nhưng staging mới là nơi dễ lỗi vì dữ liệu thật. | Moving a ticket to DONE only closes the sprint, but staging has real data where bugs happen easily. |
| monitor staging                      | Tôi chủ động theo dõi tính năng trên staging để bảo đảm an toàn.                       | I actively monitor the feature on staging to make sure it is safe.                                  |

## 7. Dev nhận thức về việc nợ vibe coding và cách trả nợ bằng AI? (How should developers understand "vibe coding debt" and pay it back with AI?)

việc nợ vibe coding thực chất là nợ kỹ thuật bị phóng đại bởi tốc độ của AI, dẫn đến việc dev ko thực sự hiểu cơ chế bên dưới. hậu quả là khi gặp bug thì dev sẽ gặp khó khăn khi muốn xử lý. cách để trả nợ là:

* mọi dòng code AI sinh ra đều phải đọc hiểu tường tận
* dùng unit test để ép não đọc hiểu bussiness thêm 1 lần nữa: khi tạo unit test thì dev nên đưa danh sách test case dựa vào AC để AI gen unit test. sau đó dev cần soi kỹ phần Assert xem có chặt ko?
* tự tay refactor code, ý nghĩa của "tự tay" ở đây ko phải tự gõ bằng cơm mà là biết mình muốn gì và tại sao
  * dev sẽ là người cầm lái, đưa ra suy nghĩ và ý định. AI sẽ đánh giá ý định. Dev thấy hợp lý sẽ yêu cầu AI thực hiện
  * sau khi refactor xong thì bắt buộc phải chạy lại unit test ngay để bảo đảm code ko thay đổi business logic, ko phát sinh regression bug


| Keyword                                   | Câu VI                                                                                   | Câu EN                                                                                                |
| ----------------------------------------- | ----------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------ |
| `vibe coding debt = fast tech debt`     | Nợ vibe coding là nợ kỹ thuật tăng nhanh vì tốc độ AI.                          | Vibe coding debt is technical debt that grows faster because of AI speed.                              |
| `not understand → hard to fix`         | Dev không hiểu logic bên dưới nên rất khó sửa bug.                               | Developers do not understand the logic behind the code, so they struggle to fix bugs.                  |
| `read every line`                       | Dev phải đọc và hiểu kỹ từng dòng code AI tạo ra.                                | Developers must read and understand every line of code that AI generates.                              |
| `unit test ← AC → check Assert`       | Dev liệt kê test case theo AC để AI viết test, rồi kiểm tra kỹ phần Assert.      | Developers list test cases from the AC, ask AI to write the tests, and check the assertions carefully. |
| `refactor = know what & why`            | Tự refactor nghĩa là biết mình muốn sửa gì và vì sao, không phải tự gõ tay. | Refactoring ourselves does not mean typing manually; it means knowing what we want and why.            |
| `dev leads → AI reviews → AI applies` | Dev đưa ra mục tiêu, AI đánh giá, rồi dev yêu cầu AI thực hiện nếu hợp lý. | Developers share their goals, AI reviews them, and then developers ask AI to apply the changes.        |
| `run tests → no regression`            | Sau khi refactor, dev chạy lại unit test ngay để tránh regression bug.               | After refactoring, developers run the unit tests right away to prevent regression bugs.                |

## 8. Trong dự án nên tổ chức các file context như thế nào? (How should we organise context files in a project?)

context engineering rất quan trọng, vì context quyết định AI nhìn thấy được gì. E nghĩ trong dự án nên có những file như là:

* project architecture: để nắm overview, tech stack
* coding rule và convention: để chứa những ví dụ code mẫu để AI follow, dùng ví dụ như few-shot example sẽ mạnh hơn là dùng lời nói
* security: để tránh những vấn đề liên quan security
* lesson learned: để chưng cất lại những gì tốt đã làm đã quyết định. thường có thể chia những nhóm như là:

  * core: dùng cho toàn dự án để lưu các quy tắc chung --- domain, feature để chuyên cho module --- review checklist: tổng hợp các lỗi dev trong team hay mắc phải khi tạo PR
* prompt: chứa những prompt template để chuẩn hóa các quy trình hằng ngày như là start chat session mới, implement, fix bug, review, onboarding dev mới
* ADR (Architecture decision record): Code chỉ cho biết "làm như thế nào" là HOW, còn ADR giải thích "tại sao làm vậy và tại sao dùng kiến trúc, mô hình, third patty này này" là WHY và TRADE-OFF

  * Nếu không có ADR thì khi AI đọc codebase có xu hướng "refactor ngược", tức là sẽ gợi ý lại các phương pháp mà team đã cân nhắc và cố tình ko dùng. vd gợi ý dùng MediatR trong khi dự án đã quyết định tự tạo handler
  * Nên tạo các file adr cho 2 level: là project và feature. ví dụ level project như là tại sao không dùng mediatR. tại sao ko dùng AutoMapper. level feature như là chức năng thanh toán trực tuyến tại sao dùng Sepay mà không dùng của hệ thống khác
* Thông tin thêm:

  * Bản chất của lesson learned là bộ nhớ dài hạn giúp chống lại bệnh mất trí nhớ của AI. mỗi khi mở 1 chat session mới thì AI sẽ mất trí nhớ hoàn toàn về những sai lầm trong quá khứ. Nếu không có lesson learned thì AI sẽ tiếp tục lặp lại đúng những sai lầm mà lần trước đã mắc phải
  * file lesson learned nên có cấu trúc, đừng viết kiểu văn xuôi:

    > ### [Tên lỗi/Vấn đề]:
    >
    > * **Vấn đề (Symptom)**:
    >
    > - **Root Cause**:
    > - **Quy tắc giải pháp (Rule)**:
    > - **Anti-pattern cần tránh**:
    >


| Keyword                                        | Câu VI                                                                                    | Câu EN                                                                                    |
| ---------------------------------------------- | ------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------ |
| `context → AI sees`                         | Context engineering rất quan trọng vì context quyết định những gì AI nhìn thấy.  | Context engineering is very important because context decides what the AI can see.         |
| `project architecture → overview`           | File project architecture giúp AI nắm tổng quan dự án và tech stack.                 | The project architecture file helps the AI understand the project overview and tech stack. |
| `few-shot > text`                            | Dùng ví dụ mẫu hiệu quả hơn là chỉ giải thích bằng lời.                       | Showing few-shot examples works better than using text explanations alone.                 |
| `security → avoid issues`                   | File security giúp AI tránh các vấn đề bảo mật.                                    | The security file helps the AI avoid security issues.                                      |
| `lessons learned: core / domain / checklist` | Chúng ta có thể chia lessons learned thành core, domain/feature, và review checklist. | We can split lessons learned into core, domain/feature, and a review checklist.            |
| `prompts → standardise daily tasks`         | File prompts chứa các template để chuẩn hoá công việc hằng ngày.                 | The prompts file stores templates to standardise daily tasks.                              |
| `code = HOW, ADR = WHY + trade-offs`         | Code chỉ cho biết cách làm, còn ADR giải thích lý do và các đánh đổi.        | Code only shows how we build something, while an ADR explains why and the trade-offs.      |
| `no ADR → suggest rejected patterns`        | Nếu không có ADR, AI có xu hướng gợi ý các mẫu mà team đã từ chối.          | Without ADRs, the AI tends to suggest patterns that our team already rejected.             |
| `ADR: project + feature level`               | Chúng ta nên tạo ADR ở hai cấp độ là project và feature.                          | We should create ADRs at two levels: project and feature.                                  |

## 9. Bên trên muốn bảo đảm chất lượng nhưng deadline bị ép thì e làm gì? (If management wants to ensure quality under a tight deadline, what would you do?)

e sẽ ưu tiên giảm scope, chứ ko giảm quality và test. sau đó công khai với mọi người và khách hàng

việc giảm cần có chiến lược đúng đắn. mọi người cần biết giảm gì? phần còn lại sẽ lùi đến khi nào làm tiếp? có rủi ro gì cần nhận thức không? quyết định sẽ nằm ở khách hoặc PM

thứ thường có thể cắt là edge case, tối ưu performance. cần phải tạo ticket đưa vào backlog ngay, tránh việc hoãn biến thành quên luôn và sinh ra bug sau này


| Keyword                            | Câu VI                                                                                            | Câu EN                                                                                                                |
| ---------------------------------- | -------------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------- |
| `quality vs tight deadline`      | Nếu cấp trên muốn đảm bảo chất lượng nhưng deadline bị ép, tôi sẽ làm gì?         | If management wants to ensure quality under a tight deadline, what would you do?                                       |
| `reduce scope, not quality/test` | Tôi sẽ ưu tiên giảm scope, chứ không giảm chất lượng và test.                          | I would prioritise reducing the scope, not cutting quality or testing.                                                 |
| `communicate → team & client`   | Sau đó, tôi sẽ thông báo rõ ràng với cả đội và khách hàng.                          | Then, I would communicate this clearly to the team and the client.                                                     |
| `clear plan → reduce scope`     | Chúng ta cần một kế hoạch rõ ràng khi giảm scope.                                          | We need a clear plan when we reduce the scope.                                                                         |
| `what cut / when resume / risks` | Mọi người cần biết chúng ta cắt gì, khi nào làm tiếp, và có rủi ro gì cần lưu ý. | Everyone needs to know what we are cutting, when we will do the remaining work, and what risks we need to be aware of. |
| `client / PM → final decision`  | Khách hàng hoặc PM sẽ đưa ra quyết định cuối cùng.                                      | The client or the PM will make the final decision.                                                                     |
| `cut edge cases / performance`   | Chúng ta thường có thể cắt edge case hoặc tối ưu hiệu năng.                             | We can usually cut edge cases or performance optimisation.                                                             |
| `create tickets → backlog now`  | Chúng ta phải tạo ticket và đưa vào backlog ngay lập tức.                                 | We must create tickets and put them into the backlog immediately.                                                      |
| `stop forgetting → bugs later`  | Việc này giúp chúng ta không quên phần việc bị hoãn và tránh gây bug sau này.        | This stops us from forgetting the delayed work and causing bugs later.                                                 |

## 10. Nhận thức rủi ro bảo mật code đối với AI (Awareness of AI code security risks)

E nghĩ cần nhận thức được những rủi ro sau

* thứ nhất là package hallucinate: AI có thể gợi ý package ko tồn tại hoặc gần giống package thật, hacker có thể giả mạo lợi dụng tạo package chứa mã độc. trước khi dùng cần kiểm tra kỹ tuổi đời, nguồn gốc, tác giả, số download, scan với lệnh dotnet
* thứ 2 là AI hardcode secret key hoặc log thông tin nhạy cảm: cần scan secret trong CI và tránh dùng thông tin thật của khách hàng
* thứ 3 là AI dùng những kiến thức, api, thuật toán mã hóa đã lỗi thời. nên có file system rule để chặn AI dùng những hàm, thư viện lỗi thời
* thứ 4 là Gen code không bảo mật: code AI trông rất hợp lý nhưng có thể dùng các pattern thiếu an toàn như sql injection, redos, thiếu sanitization
* thông tin thêm:
  * redos là 1 cách DOS bằng việc gửi 1 chuỗi độc hại vào regex viết không cẩn thận, dẫn đến việc regrex quay lui (backtracking) khi 1 chuỗi không khớp thì sẽ thử nhánh khác. giải quyết bằng cách set timeout hoặc option NonBacktracking của .NET 7 trở lên
  * thiếu sanitization là việc tin tưởng input người dùng. bị hacker đưa mã html có thể bị XSS, hoặc dấu slash đường dẫn dẫn đến path traversal. cách giải quyết là validate allow-list tùy vào bối cảnh. thư viện htmlsanitizer hoặc encode output trước khi hiển thị


| Keyword                      | Câu VI                                                                                        | Câu EN                                                                                  |
| ---------------------------- | ---------------------------------------------------------------------------------------------- | ---------------------------------------------------------------------------------------- |
| `AI security risks`        | Tôi nghĩ chúng ta cần biết các rủi ro bảo mật của AI.                                | I think we need to be aware of AI security risks.                                        |
| `Package hallucination`    | AI có thể gợi ý package không tồn tại hoặc giống tên thật.                          | AI may suggest a non-existent package or a similar name.                                 |
| `Fake packages (malware)`  | Hacker có thể tạo package giả chứa mã độc để lợi dụng.                             | Hackers can create fake packages with malware to exploit this.                           |
| `Check + dotnet scan`      | Trước khi dùng, chúng ta phải kiểm tra nguồn gốc và quét bằng `dotnet`.           | Before using it, we must check its source and scan it with `dotnet`.                   |
| `Hardcoded secrets / logs` | AI có thể gán cứng secret key hoặc ghi log dữ liệu nhạy cảm.                          | AI may hardcode secret keys or log sensitive data.                                       |
| `CI secret scan`           | Chúng ta cần quét secret trong CI và tránh dùng dữ liệu thật của khách.             | We need to scan for secrets in CI and avoid real customer data.                          |
| `Outdated APIs / crypto`   | AI có thể dùng kiến thức, API hoặc thuật toán mã hóa lỗi thời.                     | AI may use outdated knowledge, APIs, or encryption algorithms.                           |
| `System rule file`         | Chúng ta nên có file system rule để chặn AI dùng hàm lỗi thời.                       | We should have a system rule file to block outdated functions.                           |
| `Insecure code patterns`   | Code AI trông hợp lý nhưng có thể chứa SQL injection, ReDoS, hoặc thiếu sanitisation. | AI code looks reasonable, but it may have SQL injection, ReDoS, or missing sanitisation. |

## 11. Những rule mà nên đặt cho team dev khi dùng AI? (What rules should we set for the dev team when using AI?)

có thể chia làm 4 cổng chính:

* cổng input
  * không đưa thông tin nhạy cảm như secret, api key, dữ liệu khách hàng vào AI
  * không tự ý dùng các tool AI khác mà chưa có thỏa thuận enterprise, privacy bảo vệ bản quyền của công ty
* cổng process
  * đối với bất kỳ task hay bug cũng cần plan và debate với AI để ra file action plan. sau đó review trước khi gen code. Chi phí sửa plan luôn rẻ hơn chi phí sửa code sai
  * Test do người định đoạt: phải tự xác định test case dựa trên AC, sau đó mới yêu cầu AI viết unit test. tránh trường hợp AI hợp thức hóa code sai
* cổng output
  * Dev phải giải thích được code do AI sinh ra. đặc biệt là những kỹ thuật, security. ko giải thích được ko merge
  * đặt các chốt chặn tự động trong CI/CD: scan SAST, DAST. Áp dụng nguyên tắc cốt lõi là "Shift Left", đẩy bảo mật về phía bên trái để phát hiện và sửa lỗi ngay khi vừa code xong (quy trình chuẩn là: planning > coding > CI pipeline > deployment > production)
* cổng học tập
  * mỗi khi fix bug phức tạp hoặc edge case nguy hiểm thì bắt buộc update vào lesson learned theo cấu trúc "vấn đề - root cause - cách giải quyết" để lần sau AI và team không bị lại nữa

sẽ có trường hợp dev sẽ ko tuân thủ và vi phạm, cho nên rule chỉ có tác dụng khi hầu hết các cổng nên dùng cách tự động hóa

* cổng input: dùng công cụ AI enterprise có chính sách no-training. file ignore cho AI. chỉ dùng dữ liệu giả
* cổng output: có pipeline CI để bắt buộc pass test case và scan SAST
* quy tắc con người duy nhất cần giữ nghiêm là khi review PR, nếu dev ko giải thích được cơ chế hoạt động của code do AI sinh ra thì reject PR


| Keyword                                    | Câu VI                                                                                                     | Câu EN                                                                                               |
| ------------------------------------------ | ----------------------------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------------------------------- |
| `4 gates`                                | Chúng ta có thể chia các rule thành 4 cổng chính.                                                    | We can divide the rules into 4 main gates.                                                            |
| `Input: no secrets`                      | Ở cổng input, dev không được đưa secret, API key, hay dữ liệu khách hàng vào AI.               | At the input gate, devs must not put secrets, API keys, or customer data into AI tools.               |
| `Input: no external AI`                  | Dev không được dùng tool AI ngoài khi chưa có thỏa thuận enterprise và chính sách bảo mật.   | Devs must not use external AI tools without an enterprise agreement and a privacy policy.             |
| `Process: action plan`                   | Với mọi task hay bug, dev cần tạo action plan với AI và review trước khi sinh code.                 | For any task or bug, devs need to create an action plan with AI and review it before generating code. |
| `plan cheaper than code`                 | Sửa plan luôn rẻ hơn sửa code sai.                                                                     | Fixing a plan is always cheaper than fixing wrong code.                                               |
| `Process: human tests`                   | Dev tự viết test case theo AC trước, rồi mới nhờ AI viết unit test.                                 | Devs define test cases based on the AC first, then ask AI to write unit tests.                        |
| `prevent validating wrong code`          | Việc này giúp tránh trường hợp AI hợp thức hóa code sai.                                          | This prevents AI from validating wrong code.                                                          |
| `Output: explain code`                   | Dev phải giải thích được code AI tạo ra, nhất là phần kỹ thuật và bảo mật.                   | Devs must explain the code that AI generates, especially the technical and security parts.            |
| `no explain, no merge`                   | Nếu dev không giải thích được, chúng ta không merge PR.                                            | If they cannot explain it, we do not merge the PR.                                                    |
| `Output: Shift Left CI/CD`               | Chúng ta đặt scan SAST, DAST trong CI/CD để áp dụng nguyên tắc Shift Left.                         | We set up SAST and DAST scans in CI/CD to apply the Shift Left principle.                             |
| `detect early`                           | Nhờ đó, chúng ta phát hiện và sửa lỗi bảo mật ngay sau khi code xong.                            | That way, we detect and fix security issues right after coding.                                       |
| `Learning: Lessons Learned`              | Khi fix bug phức tạp hoặc edge case nguy hiểm, dev phải cập nhật file Lessons Learned.               | When devs fix a complex bug or a risky edge case, they must update the Lessons Learned file.          |
| `Problem - Root Cause - Solution`        | Chúng ta ghi theo cấu trúc Vấn đề - Root Cause - Cách giải quyết để tránh lặp lại.            | We follow the "Problem - Root Cause - Solution" structure to avoid repeating the issue.               |
| `automate gates`                         | Vì dev có thể vi phạm rule, chúng ta cần tự động hóa hầu hết các cổng.                        | Because devs may break the rules, we need to automate most of the gates.                              |
| `Input auto: enterprise + ignore + mock` | Ở cổng input, chúng ta dùng AI có chính sách no-training, file ignore và chỉ dùng dữ liệu giả. | For the input gate, we use no-training AI tools, ignore files, and mock data only.                    |
| `Output auto: CI pass + SAST`            | Ở cổng output, CI pipeline bắt buộc phải pass test case và scan SAST.                                 | For the output gate, the CI pipeline requires passing test cases and SAST scans.                      |
| `Human rule: reject PR`                  | Quy tắc con người duy nhất là reject PR nếu dev không giải thích được code AI viết.            | The only human rule is to reject the PR if the dev cannot explain the AI-generated code.              |

## 12. Làm sao e biết được context file, prompt viết cho AI đọc có hiệu quả không? (How do I know if my AI context files and prompts are effective?)

* có thể đo lường qua tầng suất lặp lại lỗi (regression / repetition rate). nếu cùng 1 lỗi cũ mà sau khi có rule vẫn mắc phải nghĩ là prompt/rule bị loãng (context window drift hoặc lost in the middle). e cần phải refactor lại rule ngắn gọn, có ví dụ, hoặc chuyển rule đưa vào CI/CD


| Keyword                                | Câu VI                                                                           | Câu EN                                                                              |
| -------------------------------------- | --------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------ |
| `measure → repetition rate`         | Tôi có thể đo bằng tần suất AI lặp lại lỗi.                             | I can measure this by tracking the error repetition rate.                            |
| `same mistake after rule → diluted` | Nếu AI vẫn mắc lỗi cũ sau khi tôi thêm rule, nghĩa là rule bị loãng.   | If the AI still makes the same mistake after I add a rule, the rule is diluted.      |
| `drift / lost in the middle`         | Việc này xảy ra do context window drift hoặc lost in the middle.              | This happens because of context window drift or "lost in the middle".                |
| `shorter + examples + CI/CD`         | Tôi cần viết lại rule ngắn gọn hơn, thêm ví dụ, hoặc đưa vào CI/CD. | I need to refactor the rule to make it shorter, add examples, or move it into CI/CD. |

## 13. DEV nên có những nhận thức gì trong thời đại AI? (What mindset should developers have in the AI era?)

theo e thì trong thời đại AI thì năng lực của senior ko còn nằm ở tốc độ gõ code, mà nằm ở 3 nhận thức cốt lõi sau

* thứ nhất là trách nhiệm giải trình

  * AI dẫn đường còn dev thì cầm lái. AI có thể gợi ý 90% code, nhưng người commit và chịu trách nhiệm khi hệ thống sập trên production luôn là dev. cũng vì vậy dev nên giữ nguyên tắc là ko bao giờ hỏi AI "cách fix lỗi" trước mà phải hỏi "root cause" trước. cần phải biết "tại sao" trước khi hỏi "làm thế nào"
* thứ hai là kỹ năng xác minh quan trọng hơn kỹ năng code

  * Code AI sinh ra thường có bẫy nguy hiểm là False Confidence, nhìn rất sạch, compile chạy ngay nhưng tiềm ẩn edge case, sai business logic. Nếu dev ko hiểu mà merge vội thì thường tạo ra nợ vibe coding. vì vậy, dev cần biết cách kiểm soát AI, biết AI làm gì, biết xác minh và quyết định, biết từ chối output sai trông như đúng
* thứ ba là tư duy quy trình và hàng rào kiểm soát

  * Hiện tại AI phát huy sức mạnh khi được đặt trên 1 đường ray chuẩn. Thay vì làm việc theo cảm tính lúc nhớ lúc quên thì nên rút ra những quy trình làm việc cho bản thân và AI để đi đúng và nhanh hơn. xây những chốt chặn để bảo mật, ko paste secret key, dữ liệu nhạy cảm của khách hàng vào AI. tạo hàng rào CI/CD để đảm bảo cả người và AI đều làm đúng chuẩn


| Keyword                                   | Câu VI                                                                                                      | Câu EN                                                                                                         |
| ----------------------------------------- | ------------------------------------------------------------------------------------------------------------ | --------------------------------------------------------------------------------------------------------------- |
| `senior ≠ typing speed → 3 mindsets`  | Theo tôi, năng lực của senior không nằm ở tốc độ gõ code mà ở 3 nhận thức.                    | In my opinion, a senior developer's strength is not typing speed, it is three core mindsets.                    |
| `1. accountability`                     | Thứ nhất là trách nhiệm giải trình.                                                                   | First is accountability.                                                                                        |
| `AI 90% → dev in control`              | AI gợi ý 90% code, nhưng dev mới là người kiểm soát.                                                | AI can suggest 90% of the code, but the developer is in control.                                                |
| `commit → prod down → responsible`    | Dev commit code và chịu trách nhiệm nếu production sập.                                                | The developer commits the code and takes responsibility if production goes down.                                |
| `root cause → fix`                     | Chúng ta cần hỏi nguyên nhân gốc trước khi hỏi cách sửa.                                          | We should ask for the root cause before we ask how to fix it.                                                   |
| `why → how`                            | Chúng ta cần hiểu "tại sao" trước khi hỏi "làm thế nào".                                           | We need to understand "why" before we ask "how".                                                                |
| `2. verification > coding`              | Thứ hai, kỹ năng kiểm chứng quan trọng hơn kỹ năng code.                                            | Second, verification skills are more important than coding skills.                                              |
| `AI code → false confidence`           | Code do AI tạo ra thường gây ra sự tự tin giả.                                                        | AI-generated code often creates false confidence.                                                               |
| `clean + compiles ≠ no bug`            | Nó nhìn sạch và biên dịch ngay, nhưng vẫn có thể thiếu edge case hoặc sai logic.                 | It looks clean and compiles right away, but it can still have edge cases or wrong business logic.               |
| `merge blindly → vibe coding debt`     | Nếu dev merge mà không hiểu code, họ sẽ tạo ra nợ vibe coding.                                       | If a developer merges it without understanding it, they create vibe coding debt.                                |
| `control → verify → reject`           | Chúng ta phải biết AI làm gì, kiểm chứng kết quả và từ chối output sai dù nhìn có vẻ đúng. | We must know what AI is doing, verify the output, and reject wrong code even when it looks right.               |
| `3. process + guardrails`               | Thứ ba là tư duy quy trình và các hàng rào kiểm soát.                                              | Third is a process mindset and guardrails.                                                                      |
| `AI + standard workflow → best`        | AI hoạt động tốt nhất khi chúng ta đặt nó vào một quy trình chuẩn.                              | AI works best when we put it inside a standard workflow.                                                        |
| `no ad-hoc → clear workflow`           | Thay vì làm việc tùy hứng, dev nên tạo quy trình rõ ràng cho mình và AI.                         | Instead of working without a consistent process, developers should build clear workflows for themselves and AI. |
| `security → no secret / customer data` | Chúng ta không được dán secret key hay dữ liệu khách hàng vào AI.                                 | We must never paste secret keys or sensitive customer data into AI.                                             |
| `CI/CD → human + AI standards`         | Chúng ta cần quy trình kiểm tra CI/CD để cả người và AI đều làm đúng chuẩn.                  | We need CI/CD checks to make sure both humans and AI follow the same standards.                                 |

## 14. Những từ khóa liên quan đến AI nên nhận thức được là gì?

* context window drift, hallucinate, lost in the middle
* context window drift: là khi chat quá dài, context bị phình to khiến AI dần quên đi các system prompt, coding rule ban đầu và bắt đầu sinh code lệch chuẩn
* hallucinate: là AI tự bịa ra thông tin, logic ko có thật
* lost in the middle: là hiện tượng AI chú ý ở phần đầu và cuối của prompt dài, còn phần giữa dễ bị bỏ sót

## AI viết test đạt coverage cao rất dễ, nhưng sao làm biết test có thực sự bắt được bug khi sửa code bị impact, hay chỉ là test cho xanh?

bản chất con số code coverage chỉ là số đo ảo. AI rất hay mắc lỗi assert yếu hoặc over-mocking dẫn đến business logic bị che mất, dù code bị sửa sai nhưng vẫn chạy xanh

những cách để giải quyết:

* thứ nhất là tách việc định nghĩa test case khỏi việc viết test: giai đoạn định nghĩa sẽ kết với với AI để tạo ra test case dựa vào AC. sau khi có danh sách test case thì dev phải tự đọc hiểu và soi test case có bám AC ko, những edge case có hợp lý không
* thứ 2 là áp dụng Mutation Testing: bản chất là cố ý phá hoại code, tạo ra các thay đổi nhỏ gọi là mutant để đánh giá assert của bộ unit test có đủ mạnh hay không
  * ví dụ trong code có logic là giá >= 0, khi test thì thư viện sẽ đổi condition thành giá > 0, nếu vẫn xanh thì có nghĩa unit test chưa đủ mạnh, assert đang yếu, cần phải cover thêm
  * trade-off là thời gian chạy test chậm hơn nhiều so với dotnet test, vì phải chạy cho rất nhiều thay đổi nhỏ. có thư viện stryker.net hỗ trợ việc này
* thứ 3 là soi kỹ phần assert: khi review test code thì đa số nên soi kỹ phần assert, xem giá trị mong đợi có khớp với business ko

## Những tư duy nên có trong quá trình implementation là gì?

* Plan and debate first: cần nhớ là đa số chi phí sửa lỗi trên action plan sẽ rẻ hơn nhiều so với sửa code. trước khi code thì phải nhìn được luồng input process output
* tư duy refactor trước khi merge: Mặc dù đã có các file rule để AI tuân theo, nhưng vẫn có khả AI làm khác. Cần phải coi code cho AI sinh ra là bản draft. dev phải dùng lại các rule đã quy định để sàn lọc và điều chỉnh lại cho đúng
* simplicity over cleverness: AI rất thường viết code phức tạp dẫn đến over engineering,
* system view và detail view: system view để xem dòng chảy dữ liệu, các thành phần, liên kết giữa các thành phần từ đó giúp nhận biết impact. còn detail view để biết những gì mình làm có đúng chưa
  * ví dụ khi fix bug thì ban đầu e dùng system view vì lỗi có thể nằm ở những thành phần khác, khi khoanh vùng được thì bắt đầu dùng detail view để fix. khi fix xong thì dùng system view để xem lại có impact những thành phần khác ko
* Defensive programming and fail fast (phòng thủ và thất bại sớm)
  * giữ tâm thế: mọi thứ bên ngoài đều có thể sai hoặc fail như là third party, api sập, db timeout, user gửi dữ liệu rác
  * cần validate dữ liệu ngay các cổng, tránh để lỗi lọt vào hệ thống
* Atomic Increment
  * không làm 1 lúc cả tính năng lớn. nên chia nhỏ và từng phần độc lập để hiểu được, kiểm soát và được và tránh bị nợ vibe coding

## 16. Tư duy inversion thinking

e thấy dev nên có tư duy inversion thinking. thay vì hỏi làm sao để chức năng chạy tốt, thành công thì tư duy này chủ yếu dùng để tìm các lỗi khiến cho chức năng bị chạy sai, bị thất bại. tư duy này có chút thiên về phòng thủ, có thể làm chậm quá trình nhưng thật sự tốt nếu áp dụng có chừng mực

ví dụ: thay vì hỏi làm sao để AI tư vấn tour hay? thì mình sẽ hỏi "điều gì khiến agent phá hỏng trải nghiệm người dùng". câu trả lời sẽ là bịa giá tour, confirm là book lịch tư vấn rồi nhưng db chưa lưu. từ đó e thiết kế tool guardrail

## 17. Những từ khóa quan trọng trong SDLC nên nhận thức là gì?

e nghĩ có thể chia làm 3 nhóm chính:

* nhóm 1, Business Value đảm bảo giải quyết đúng nỗi đau của khách hàng. gồm có từ khóa: business logic, AC, Accuracy
* nhóm 2, resilience và non-functional đảm bảo hệ thống an toàn, sống sót và tự phục hồi khi có sự cố. gồm có từ khóa: Security, Performance, scalability, observability
* nhóm 3, Maintainability & life-cycle đảm bảo code sạch, dễ bảo trì, sống khỏe qua nhiều chu kỳ thay đổi công nghệ. gồm có từ khóa: Impact analysis, Backward compatibility, Testability, code smell
* mindset đúc kết được là: junior sẽ tập trung cho nhóm 1 làm sao cho code chạy . senior sẽ chịu cả 3 nhóm, điểm khác là senior nhìn thấy nhóm 2 và 3 trước và là người gác cổng để hệ thống ko sập trên production và dự án dễ bảo trì về sau

thông tin thêm:

* tưởng tượng phần mềm giống như 1 chiếc xe máy. Business value là xe phải nổ máy được, vặn ga chạy được. đây là lý do cốt lõi mà khách bỏ tiền mua chiếc xe. Resilience & non functional là xe chạy êm không? có bền không? Maintainability & life cycle là sau 3-5 năm xe bị hư thì có phụ tùng để thay ko? thợ bình thường có dễ dàng sửa ko hay phải mua lại xe mới?
* bản chất và mục đích của nhóm Resilience & non-functional là bảo đảm hệ thống sống sót, chạy ổn định và an toàn trong môi trường thực tế khắc nghiệt, chứ ko chỉ chạy được trên máy local của dev
  * Functional: trả lời cho câu hỏi "hệ thống làm được gì?"
  * Non-functional: trả lời cho câu hỏi "hệ thống làm điều đó tốt như thế nào?"
  * Resilience dịch nghĩa là có khả năng chống chịu, tự phục hồi và bật trở lại sau sự cố
    * khi 1 bộ phận hỏng thì hệ thống ko chết chùm (graceful degradation)
    * có cơ chế thử lại thông minh (retry với exponential backoff), hoặc ngắt mạch khi third-party sập hẳn (circuit breaker)
    * có khả năng tự chữa lành, tự khôi phục khi third-party hoạt động trở lại
  * bản chất và mục đích của nhóm maintainability: là đo lường mức độ dễ dàng khi 1 lập trình viên khác đọc code, thêm, sửa, bảo trì tính năng. giữ cho tốc độ phát triển không bị chậm dần theo thời gian. tránh sửa 1 dòng ở module này thì bị lỗi tính năng ở module khác
  * bản chất và mục đích của life-cycle là: nhận thức được toàn bộ quá trình từ lúc code sinh ra > lên production > vận hành > nâng cấp > khai tử
    * khi chạy trên production có log rõ ràng để trace bug ko? biết hệ thống khỏe hay yếu?
    * khi nâng cấp thì có làm phiên bản cũ bị crash ko?
    * trong clean architecture khi tách domain ra khỏi EF Core chính là đang nhìn vào life-cycle, vòng đời của business logic kéo dài hàng chục năm. trong khi vòng đời của công nghệ thì chỉ kéo dài vài tháng hoặc vài năm. tách rời giúp hệ thống sống sót qua nhiều chu kỳ thay đổi công nghệ
  * Bản chất Impact Analysis là dự đoán trước toàn bộ hiệu ứng dây chuyền mà 1 thay đổi nhỏ trong code có thể gây ra cho hệ thống trước khi code
    * ví dụ ẩn dụ trong trò rút gỗ, junior thấy thanh gỗ sẽ rút ngay mà ko nhìn xung quanh tháp. còn senior sẽ quan sát nếu mình rút thanh này thì những thanh nào sẽ có nguy cơ làm tháp bị sụp
    * senior nên quan sát impact ở 3 tầng
      * tầng 1 là code: sửa hàm hoặc interface có lỗi logic khác ko
      * tầng 2 là database: thêm hoặc thay đổi column thì có ảnh hưởng data cũ ko?
      * tầng 3 là integration và system: sửa response API thì UI có bị lỗi ko

## 18. Những loại bẫy dev nên nhận thức được?

* bẫy tự hợp thức hóa lỗi:
  * hiện tượng là dev dùng AI gen tính năng A, code đó bị thiếu 1 edge case, ví dụ tour hết chỗ nhưng vẫn book được. sau đó mình yêu cầu AI viết unit test cho chức năng book tour
  * hậu quả là AI sẽ đọc code hiện tại và viết unit test cho logic bị sai. test chạy xanh lè nhưng khách vẫn book được tour khi đã hết chỗ
  * cách giải quyết là dev ko chỉ yêu cầu mơ hồ "viết unit test cho chức năng đó". mà cần yêu cầu chi tiết hơn bằng cách đưa danh sách test case cụ thể dựa vào AC. sau khi AI generate xong thì dev sẽ soi kỹ phần Assert xem kết quả có đúng logic ko. việc đưa test case dựa vào AC cũng là 1 lần giúp dev đọc và nắm kỹ business logic hơn

## 19. E dùng AI để học kiến thức mới như thế nào?

e áp dụng mô hình input - process - output

* input là e sẽ đọc tài liệu
* process là sẽ dùng AI học chung, hỏi những câu như là bản chất? mục đích? cách hoạt động? ưu điểm, nhược điểm? trade-off? dùng tốt và ko tốt khi nào?
* output là sẽ tạo ra 1 project để thấy được cách hoạt đông của những kiến thức đó

## 20. Làm sao để e biết được là mình đã hiểu và tưởng đã hiểu

thường thì e sẽ có 3 cách để test

1 là e sẽ thử dự đoán trường hợp sẽ xảy ra. 2 là tự giải thích được cho người khác. 3 là nắm được ưu điểm, nhược điểm, tại sao dùng

## 21. Các chân lý trong lập trình

* mọi thứ đều có thể fail
  * tại sao mọi thứ đều có thể fail?
    * 1 chương trình chạy và phụ thuộc nhiều vào rất nhiều yếu tố bên ngoài mà lập trình viên ko thể kiểm soát
      * phần cứng có thể hỏng như cpu quá tải, thiếu bộ nhớ
      * third party bị sập: api bị lỗi, dịch vụ cloud gặp sự cố
      * người dùng nhập liệu sai
      * lập trình viên handle thiếu edge case
    * cách để giải quyết đối với những vấn đề này là
      * phòng thủ khi viết code: luôn kiểm tra dữ liệu đầu vào như null, undefined trước khi dùng
      * handle exception tại middleware, global handler
      * cơ chế tự phục hồi: nếu server sập thì chuyển hướng user sang server phụ
      * thiết kế decoupling: chia nhỏ hệ thống, lỗi chức năng này ko được phép ảnh hưởng chức năng khác
      * log và monitor: để giám sát ngay khi có lỗi xảy ra, biết chính xác lỗi ở dòng code nào để sửa
* code chỉ được viết 1 lần, nhưng đọc hàng trăm lần
  * điều này dẫn đến nguyên lý cốt lõi là: sự đơn giản luôn quan trọng hơn sự thông minh (simplicity over cleverness)
    * nguyên lý này được cụ thể qua 1 định luật: bất kỳ kẻ ngốc nào cũng có thể code mà máy hiểu được. lập trình viên giỏi code mà con người có thể hiểu được
    * KISS
    * YAGNI
    * premature optimization (tối ưu hóa sớm là nguồn cơn của mọi tội lỗi)

---

## Skill

* **Progressive disclosure là cách chỉ đưa ra thông tin khi thật sự cần, thay vì đưa hết từ đầu**
* **Nguồn gốc:** thuật ngữ này có từ ngành thiết kế giao diện (UX), không phải từ AI. Ví dụ quen thuộc là nút "Advanced settings": người dùng mới chỉ thấy vài tùy chọn cơ bản, ai cần thì bấm vào để xem thêm.
* **Bản chất ở cả hai nơi là giống nhau:** người hoặc AI có  **sự chú ý giới hạn** , nên ta sắp xếp thông tin thành các tầng:

  * Tầng trên: ngắn, luôn hiển thị, đủ để quyết định có cần đi sâu hay không.
  * Tầng dưới: chi tiết, chỉ mở ra khi tầng trên cho biết là cần.
* Cơ chế trong Skills

  * Hãy hình dung một thư viện:

  1. **Mục lục (luôn nằm trong context):** khi khởi động, AI chỉ đọc `name` và `description` của mọi skill, mỗi skill vài dòng. Có 20 skill thì cũng chỉ tốn rất ít token.
  2. **Mở sách (khi cần):** bạn gõ "dịch câu này sang tiếng Anh", AI so khớp với description và thấy `vi-en-dev-translator` phù hợp, lúc đó mới đọc toàn bộ `SKILL.md`.
  3. **Tra phụ lục (khi cần nữa):** nếu `SKILL.md` viết "xem bảng thuật ngữ ở `references/glossary.md`", AI chỉ mở file đó khi gặp đúng tình huống.

## 21. AI gen 90% code rồi, tại sao team cần senior mà không cần junior + AI?

chi phí của việc gõ code đúng là đang rẻ, nhưng phần đắt lên là quyết định và kiểm chứng đúng hay chưa và chịu trách nhiệm khi sai

* trước code thì cần hiểu yêu cầu: phát hiện những điểm mơ hồ và làm rõ. chọn giải pháp theo ưu điểm, nhược điểm, trade-off theo dự án. junior + AI có thể làm code chạy nhưng dính nhiều bẫy như là nợ kỹ thuật, leak data, sai business logic, nhưng senior + AI thì sẽ nhìn được rộng hơn so với junior, biết cách đặt câu hỏi đúng, khoanh vùng được những bẫy ngầm sau khi code
* sau code thì cần kiểm chứng: AI thường tạo ra code sai nhưng trông như đúng, người review phải biết lỗi nằm ở đâu

## 23. Estimate một task khi dùng AI khác gì trước đây?

* lúc trước cần estimate thời gian hiểu + code + test. nhưng bây giờ phần code đã giảm lại nhiều, nhưng phần hiểu và test lại thì không đổi, có khi còn tăng vì phải review code mình ko gõ

## 24. e làm việc với legacy code không có test thì phải làm thế nào, AI giúp gì ở đó?

* e nghĩ tư duy là nên có lưới an toàn trước khi làm với legacy code, nếu ko có thì cần phải tạo
* đọc hiểu: dùng system view để tóm tắt các module, dependency, input/output của mỗi module
* ghi lại những hành vi hiện tại kể cả hành vi sai: có thể xem như là snapshot
* chỉ refactor trong vùng có lưới, làm từng bước nhỏ, chạy test mỗi bước

## 27. Khi em và AI bất đồng về giải pháp, em quyết định dựa trên gì?

AI thường sẽ đưa giải pháp phổ biến, còn e thì sẽ muốn giải pháp phù hợp và tối ưu cho dự án

* Có thể yêu cầu AI đưa ra những giả định đang dựa vào, việc này giúp e biết được AI đang dựa trên những thông tin, tiêu chí nào để đưa ra giải pháp
* Khi bất đồng giải pháp thì thường có thể là do đưa context chưa đủ để AI đánh giá và gợi ý
* Nếu đủ context mà vẫn bất đồng thì không nên tranh luận nhiều mà nên tạo test, poc nhỏ để thấy được output. từ đó có thể đánh giá xem giải pháp nào tối ưu và phù hợp với dự án hơn

## 28. Nếu team phản đối quy trình AI của em quá rườm rà, em sẽ làm gì?

* Cần biết lắng nghe, team có thể đúng, hãy coi đây là tín hiệu tốt
* xác định bước nào bị phản đối để giải quyết
* tìm nguyên nhân bằng cách đặt nhiều câu hỏi "tại sao". biết điều gì sẽ làm giảm ma sát để phù hợp với team
* đánh giá chi phí thử

  * nếu rẻ và dễ đảo ngược thì thử ngay, ko tranh luận nhiều
  * nếu mắc và khó đảo ngược thì cần phân tích và đánh giá kỹ hơn về chi phí/rủi ro. thử nhỏ + metric để biết kết quả nhanh
* nếu kết quả có cải thiện và hiệu quả thì giữ lại. nếu không thì cải thiện tiếp

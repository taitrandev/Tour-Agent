# 🤖 NHÓM 3: AI Integration & LLM Patterns

> **Source of Truth — Cập nhật liên tục khi có câu hỏi/kiến thức mới**
> Dự án tham chiếu: `dotnet-backend-core-main` (TourAgent — .NET 10)

---

## 1. Em hãy mô tả về chức năng chat với Agent

| Keyword                     | Câu VI                                                                                                                                                  | Câu EN                                                                                                                                |
| --------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------- |
| virtual consultant          | Hệ thống giống như là 1 nhân viên ảo tư vấn tour.                                                                                              | The system works like a virtual tour consultant.                                                                                       |
| answer questions            | Hệ thống sẽ trả lời câu hỏi về tour.                                                                                                             | It answers questions about tours.                                                                                                      |
| hand over → real staff     | Hệ thống sẽ chuyển cho nhân viên thật khi cần.                                                                                                   | It hands over to a real staff member when needed.                                                                                      |
| 4 stages                    | Mỗi tin nhắn sẽ đi qua 4 giai đoạn sau:                                                                                                            | Each message goes through the following 4 stages:                                                                                      |
| Stage 1: prep               | Giai đoạn 1 là chuẩn bị.                                                                                                                            | Stage 1 is preparation.                                                                                                                |
| record details → notebook  | Hệ thống sẽ ghi lại thông tin khách như là SĐT, số người vào 1 quyển sổ ghi chú.                                                         | The system records customer details, such as phone number and number of people, into a notebook.                                       |
| latest 12 + rules           | Hệ thống đưa cho AI 12 tin nhắn gần nhất cùng những bộ quy tắc làm việc.                                                                    | The system gives the AI the latest 12 messages and the working rules.                                                                  |
| Stage 2: loop               | Giai đoạn 2 là vòng lặp suy luận và gọi công cụ.                                                                                               | Stage 2 is the reasoning and tool-calling loop.                                                                                        |
| sticky note → memory       | AI sẽ có 1 tờ giấy note dán trước mặt để AI không bị mất trí nhớ.                                                                         | The AI has a sticky note in front of it so it does not lose memory.                                                                    |
| note = customer details     | Trong tờ giấy sẽ có thông tin khách.                                                                                                               | The note contains the customer details.                                                                                                |
| no memory → use tools      | AI không tự nhớ thông tin tour mà phải dùng công cụ để lấy thông tin thật.                                                                 | The AI does not remember tour details by itself; it must use tools to get real data.                                                   |
| request tool → check safe  | Mỗi lần AI yêu cầu dùng công cụ gì thì hệ thống sẽ kiểm tra xem có an toàn không.                                                        | Each time the AI requests a tool, the system checks if it is safe.                                                                     |
| limit 5 → avoid infinite   | Hệ thống giới hạn vòng lặp 5 lần để tránh trường hợp AI lặp vô tận và tốn token.                                                       | The system limits the loop to 5 iterations to avoid infinite loops and wasted tokens.                                                  |
| Stage 3: anti-hallucination | Giai đoạn 3 là kiểm tra chống ảo giác.                                                                                                            | Stage 3 is the anti-hallucination check.                                                                                               |
| check promised → not done  | Trước khi gửi câu trả lời cho khách, hệ thống sẽ kiểm tra xem AI có hứa đưa yêu cầu cho nhân viên mà thực ra chưa làm hay không. | Before sending the reply to the customer, the system checks if the AI promised to pass the request to staff without actually doing it. |
| not done → system does     | Nếu AI chưa làm thì hệ thống sẽ tự làm thay.                                                                                                    | If the AI did not do it, the system does it instead.                                                                                   |
| Stage 4: save + reply       | Giai đoạn 4 là lưu lại tin nhắn, thông tin khách và trả lời.                                                                                  | Stage 4 is saving the messages, customer details, and replying.                                                                        |
| AI talks, system controls   | AI sẽ lo phần nói chuyện, còn những việc quan trọng thì hệ thống kiểm soát bằng code.                                                      | The AI handles the conversation, while the system controls the important tasks in code.                                                |

### 1.1 làm cách nào để hệ thống lấy và ghi thông tin khách hàng? (How does the system extract and save customer information?)

| Keyword                      | Câu VI                                                                                                        | Câu EN                                                                                                                    |
| ---------------------------- | -------------------------------------------------------------------------------------------------------------- | -------------------------------------------------------------------------------------------------------------------------- |
| `regex → scan → extract` | Hệ thống dùng regex để quét tin nhắn và lấy thông tin như là SĐT, số người, ngày khởi hành. | The system uses regex to scan messages and extract information such as phone number, number of people, and departure date. |

### 1.2 quyển sổ ghi chú là gì? (What is the notebook?)

| Keyword                             | Câu VI                                                                                     | Câu EN                                                                               |
| ----------------------------------- | ------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------- |
| `Agent State Store ∈ harness`    | Đây gọi là Agent State Store, là 1 phần của harness.                                 | This is called the Agent State Store, which is part of the harness.                   |
| `harness = code layer`            | Harness được xem là lớp code bao quanh AI.                                             | The harness is the code layer that wraps around the AI.                               |
| `stores phone, people, decisions` | Trong đây sẽ lưu các thông tin của khách như là SĐT, số người, quyết định. | It stores customer information such as phone number, number of people, and decisions. |
| `extract ← chat history`         | Hệ thống tách những thông tin này ra từ lịch sử chat.                              | The system extracts this information from the chat history.                           |
| `trim → no data loss`            | Vì vậy, việc cắt bớt tin nhắn cũng không làm mất thông tin quan trọng.          | Therefore, trimming messages does not lose important information.                     |
| `saved in DB`                     | Các thông tin này được lưu trong database.                                           | This information is saved in the database.                                            |

### 1.3 tại sao là 12 tin nhắn? (why 12 messages)

* 12 tin là khoảng 6 lượt hỏi đáp giữa khách và AI. những thông tin quan trọng không được mất thì đã lưu trong sổ ghi chú rồi, nên cắt bớt lịch sử cũng không ảnh hưởng. con số này ko cố định, nhưng cần phải có 1 con số giới hạn để tránh việc context phình to dẫn đến tốn token, AI cũng đỡ bị nhiễu

| Keyword                            | Câu VI                                                                                   | Câu EN                                                                       |
| ---------------------------------- | ----------------------------------------------------------------------------------------- | ----------------------------------------------------------------------------- |
| `12 msgs ≈ 6 turns`             | 12 tin là khoảng 6 lượt hỏi đáp giữa khách và AI.                               | 12 messages are about 6 Q&A turns between the customer and the AI.            |
| `saved in notebook`              | Những thông tin quan trọng không được mất thì đã lưu trong sổ ghi chú rồi. | Important information that must not be lost is already saved in the notebook. |
| `trim → no impact`              | Nên việc cắt bớt lịch sử cũng không ảnh hưởng.                                 | So trimming the chat history has no impact.                                   |
| `not fixed, need limit`          | Con số này không cố định, nhưng chúng ta cần có 1 con số giới hạn.           | This number is not fixed, but we need a limit.                                |
| `prevent large context + tokens` | Giới hạn này giúp tránh việc context phình to dẫn đến tốn token.               | This limit prevents the context from growing too large and wasting tokens.    |
| `reduce noise`                   | Nó cũng giúp AI đỡ bị nhiễu.                                                       | It also reduces noise for the AI.                                             |

### 1.4 quy tắc làm việc gồm có gì?

- quy tắc ép buộc lấy dữ liệu từ công cụ
- quy tắc hướng dẫn sử dụng công cụ. Như là muốn đặt tour, muốn nói chuyện với nhân viên thì sẽ dùng công cụ escalate-to-human để tạo escalation ticket
- quy tắc trong giao tiếp như là xưng hô lịch sự, thân thiện

### 1.5 tờ giấy note là gì?

- là 1 phần của harness tên Agent Status Bar. Thay vì bắt AI đọc lại lịch sử dễ bị hiện tượng Lost in the middle
- mỗi lượt hệ thống sẽ lấy thông tin trong Agent State Store để build ra Agent Status Bar và nhúng vào cuối message để AI luôn có thông tin quan trọng của khách
- ví dụ đầu chat khách nói muốn đặt tour cho 3 người, nhưng sau 1 khoảng thời gian chat thì đoạn chat đầu bị trôi, context loãng làm AI ko nhớ. đến lúc sau khách nói "book tour cho tôi" thì AI lại hỏi khách là book cho mấy người. việc này dẫn đến trải nghiệm khó chịu đối với khách

### 1.6 kiểm tra hợp lệ là sẽ làm gì?

- đây gọi là Tool Guardrail Pipeline, là 1 phần của harness, được xem là lớp code bao quanh AI. Những từ khóa cần nhớ là constrain - execute - verify & correct.
- constrain sẽ kiểm tra có tool ko? param có đủ và đúng ko? execute sẽ thực thi công cụ như là gọi db hoặc service. Verify và Correct sẽ kiểm tra tool chạy thành công ko? nếu sai thì correct bằng cách giấu lỗi thô với khách và tạo 1 hướng dẫn cho AI để trả lời với khách

### 1.7 tại sao lặp 5 lần?

- con số này cũng không phải cố định. nhưng cần phải có 1 con số để giới hạn vòng lặp
- sẽ có trường hợp gọi tool có vấn đề thì AI sẽ qua turn tiếp theo và thử sử dụng tool khác, hành động sai này nếu rơi vào vòng lặp vô tận thì sẽ tốn chi phí và khách phải chờ lâu

### 1.8 kiểm tra chống ảo giác là sao?

- đây là lớp phòng thủ cuối mà e đã gặp, AI nói đã đưa yêu cầu cho nhân viên nhưng thật sự là chưa. Hiện tại e đang dùng regex expression để quét câu trả lời, nếu phát hiện có escalation id nhưng chưa gọi công cụ tạo escaltion ticket thì hệ thống sẽ chủ động kích hoạt công cụ để tạo ticket
- để hiểu được vấn đề thì có thể tưởng tượng như sau: đây là hiện tượng "role hallucination". vì trong prompt hướng dẫn là "nếu khách muốn gặp nhân viên thì hãy tạo ticket có dạng ESC-...". thay vì trả về tool call để backend tạo ticket thì AI nhập luôn vai và tự sinh ra Id giống mẫu trong prompt

## 2. AI rất hay bị ảo giác dẫn đến bịa giá, thông tin. làm sao để bảo đảm AI đưa đúng thông tin thật từ trong db? (AI often hallucinates and makes up prices or details. How do you make sure it returns real data from the DB)


| Keyword                                     | Câu VI                                                                                                                                                    | Câu EN                                                                                                                                                                                     |
| ------------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| core principle → AI language / DB via tool | Nguyên tắc cốt lõi là: AI chỉ làm việc liên quan ngôn ngữ, mọi dữ liệu tour đều phải lấy từ tool call.                                  | The core principle is: the AI only handles language, and the system gets all tour data from tool calls.                                                                                     |
| reduce hallucination → layers              | Để giảm vấn đề ảo giác của AI thấp nhất có thể, em dùng những tầng sau:                                                                    | To reduce AI hallucination as much as possible, I use these layers:                                                                                                                         |
| Layer 1 →`temperature` `0.2`           | Tầng 1, thiết kế prompt: em hạ`temperature`xuống`0.2`để giảm tính ngẫu nhiên và sáng tạo.                                                | Layer 1, prompt design: I lower`temperature`to`0.2`to reduce randomness and creativity.                                                                                                 |
| system prompt → only tool data             | Em kết hợp system prompt ràng buộc chỉ lấy dữ liệu từ tool, không có dữ liệu thì trả lời là không có.                                   | I combine this with a system prompt rule: only use data from tools. If there is no data, reply that the data is not available.                                                              |
| book / advice → escalation tool            | Khi khách muốn đặt tour hoặc cần tư vấn sâu hơn, AI gọi escalation tool.                                                                        | When a customer wants to book a tour or needs more detailed advice, call the escalation tool.                                                                                               |
| Layer 2 → single source of truth           | Tầng 2, nguồn dữ liệu thật duy nhất là tool call.                                                                                                   | Layer 2, tool calls as the single source of truth.                                                                                                                                          |
| AI no guess → extract params → tool call  | AI không tự nhớ hay đoán thông tin từ dữ liệu huấn luyện. Nó chỉ trích xuất tham số từ message và tạo tool call.                        | The AI does not remember or guess data from its training data. It only extracts parameters from the message and creates a tool call.                                                        |
| backend → query DB                         | Backend mới là nơi query database để lấy dữ liệu thật.                                                                                            | The backend queries the database to get the real data.                                                                                                                                      |
| Layer 3 → Dynamic Context Injection        | Tầng 3, chống trôi context bằng Dynamic Context Injection.                                                                                             | Layer 3, prevent context drift with Dynamic Context Injection.                                                                                                                              |
| save phone / guests → State Store          | Hệ thống lưu các thông tin quan trọng như SĐT hay số lượng khách vào`Agent State Store`.                                                    | Key details like phone number or number of guests are saved in the`Agent State Store`.                                                                                                    |
| every turn → pack Status Bar → append     | Mỗi lượt chat, backend đóng gói thành`Agent Status Bar`và nhúng vào cuối message để hạn chế Lost in the Middle khi hội thoại kéo dài. | On every chat turn, the backend packs this data into an`Agent Status Bar`and appends it to the end of the message. This helps limit the "Lost in the Middle" issue in long conversations. |
| Layer 4 → output guardrail                 | Tầng 4, hàng rào kiểm soát đầu ra (Output guardrail).                                                                                               | Layer 4, output guardrail.                                                                                                                                                                  |
| last check in code → role hallucination    | Đây là chốt chặn cuối bằng code trước khi trả message về cho khách để xử lý role hallucination.                                            | This is the last check in code before sending the message back to the customer. It handles role hallucination.                                                                              |
| regex → find ID → check tool call         | Backend dùng regex tìm ID trong nội dung. Nếu có ID, backend kiểm tra xem có tool call không.                                                      | The backend uses a regex to find an ID in the response. If it finds an ID, it checks whether a tool call happened.                                                                          |
| no tool call → trigger → overwrite ID     | Nếu không có tool call, code tự kích hoạt lại tool tạo ticket thật rồi ghi đè ID thật vào câu trả lời.                                    | If there was no tool call, the code automatically triggers the tool to create a real ticket and overwrites the ID in the response with the real ID.                                         |

### Follow up: tầng 3 (chống trôi context bằng Dynamic Context Injection)

| Keyword                                 | Câu VI                                                                                                                                            | Câu EN                                                                                                                                                               |
| --------------------------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------- | --------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| msg 1: 3 people → msg 20: forgets      | Ví dụ, ở tin nhắn đầu khách báo đi 3 người, nhưng đến tin nhắn thứ 20 khi chốt book tour thì AI quên và hỏi lại số lượng. | For example, in the first message, the customer says there are 3 people. By message 20, when they confirm the booking, the AI forgets and asks how many people again. |
| inject Status Bar → sees current state | Nhờ inject`Agent Status Bar`ở cuối mỗi turn nên AI luôn nhìn thấy state hiện tại.                                                      | Because we inject the`Agent Status Bar`at the end of every turn, the AI always sees the current state.                                                              |

### Follow up: tầng 4 (hàng rào kiểm soát đầu ra)

| Keyword                            | Câu VI                                                                                                            | Câu EN                                                                                                                                           |
| ---------------------------------- | ------------------------------------------------------------------------------------------------------------------ | ------------------------------------------------------------------------------------------------------------------------------------------------- |
| prompt →`ESC-...`               | Ví dụ, trong prompt em hướng dẫn khi khách muốn gặp nhân viên thì tạo ticket dạng`ESC-...`.         | For example, the prompt instructs the AI to create a ticket in the format`ESC-...`when a customer wants to talk to a staff member.              |
| LLM stays in character → fake ID  | Thay vì trả tool call để backend tạo, AI có lúc nhập vai và tự sinh ra ID giả theo đúng mẫu.         | Instead of returning a tool call for the backend to create it, the AI sometimes stays in character and generates a fake ID matching that pattern. |
| regex catches → force real ticket | Chốt chặn regex expression giúp bắt trường hợp này và ép hệ thống tạo ticket thật trước khi gửi. | The regex expression check catches this case and forces the system to create a real ticket before sending the reply.                             |

* `instead of letting the AI write...`: sau `instead of` động từ luôn thêm `-ing`, và cấu trúc chuẩn là `let + O + V (nguyên mẫu)` (không có `to`).

## Tạo thêm harness eval để test LLM thật

* kể về những điều kiện đã chạy. price lookup, policy, hallucination, out of scope, lead capture, security, admin write. mỗi loại cần nói đc 1 ví dụ

## Em định nghĩa harness engineering như thế nào?

bản chất của harness engineering là thiết kế lớp code bao quanh LLM để chuyển năng lực xác suất của nó thành kết quả đáng tin. harnesss có thể xem như bộ dây cương, không phải để kìm con ngựa mà là để dẫn dắt sức mạnh của nó đi đúng hướng

Tiếp theo là tại sao cần harness. LLM có 3 vấn đề cần harness giải quyết:

* thứ nhất là vì kết quả mang tính xác suất nên dễ bịa số liệu, hành động
* thứ 2 là ko biết gì về hệ thống của mình nên ko trả lời đc đúng thông tin
* thứ 3 là ko có khái niệm về quyền ko biết ai đang nói và được phép gì. nên lệnh của mình, câu của khách đều ngang nhau, nên khách có thể ra lệnh cho nó bằng cách injection. ranh giới thật phải nằm ở code

harness gồm ba checkpoint quanh model: **Constrain** quyết định model thấy gì, được dùng tool gì. **Verify** sẽ đối chiếu output có khớp tool result ko. **Correct** sẽ retry có giới hạn, trả template hoặc escalate đến người

có câu nói cũng hay: Harness đổi tốc độ lấy độ chính xác, và nếu siết sai chỗ thì đổi luôn cả khách hàng.

## Em biết ưu điểm và nhược điểm của harness ko?

ưu điểm của harness:

* thứ nhất là tách rủi ro khỏi năng lực: model là phần thay được, harness là phần giữ lại
* thứ 2 là có thể kết hợp với model yếu: vì harness đã chặn lỗi lan sang hành động như là dùng tool sửa giá nên model sai cũng chỉ sai lời nói
* thứ 3 test được và đo lường được: harness là code nên sẽ test được 3 tầng là unit test ở từng checkpoint, chạy eval set, đo regression
* * tầng unit test: cho 3 lớp constrain, verify, correct. tầng này chỉ có code, ko có model. ví dụ kiểm tra param ngày 32/1/2026 thì phải fail. kiểm tra output so với tool call, vd output message là 3tr, nhưng tool call từ db trả về 2tr5 thì phải fail.
  * tầng eval set: đây là bộ hội thoại cố định, bộ đề thi có sẵn đáp án cho agent
    * trong bộ này sẽ gồm có các cột: đề bài, đáp án, kết quả mong đợi giống với đáp án. sau khi chạy xong thì đếm có bao nhiêu câu đúng để ra điểm. ví dụ chạy 100 câu, đúng 90 câu thì điểm là 90%.
  * tầng đo regression: sẽ so sánh kết quả eval set giữa hôm nay và hôm qua
    * xem đổi model có làm điểm giảm ko. có số điểm thì sẽ so sánh được chứ không phải là "cảm giác"

nhược điểm là:

* latency và chi phí tăng: mỗi retry thường sẽ là 1 lần gọi model dẫn đến tăng thời gian khách chờ, tăng chi phí token
  * ví dụ: khách hỏi tour Nhật bao nhiêu, thì tool call trả về 20tr, nhưng AI response message là 2tr. đến bước verify khi so sánh thấy lệch số nên sẽ retry. việc retry này thường sẽ gửi message báo cho model biết là "số sai rồi, tool trả 20tr" thì model sẽ đưa lại câu trả lời mới. nhưng nếu sai nữa thì phải retry tiếp. việc này dẫn đến tăng thời gian khách phải chờ và chi phí token
* harness quá chặt làm agent vô dụng: siết quá khiến agent trả về template liên tục, khách như nói chuyện với tổng đài tự động
  * ví dụ hỏi tour Nhật có phù hợp với người lớn tuổi ko? nếu harness quá chặt, quy định câu hỏi phải bám tool result, nhưng tool không trả về là "phù hợp với người lớn tuổi", dẫn đến fail và trả template "nhân viên sẽ liên hệ với bạn". khách sẽ bỏ đi. thật ra câu này vô hại, model có thể trả lời theo mô tả tour là "đi bộ ít, có xe hỗ trợ" là đủ
  * verify chặt chỉ nên áp dụng khi có hậu quả cao liên quan đến tiền, booking. nếu sai ở những chỗ vô hại thì vân chấp nhận được
* có câu nói cũng hay: Harness đổi tốc độ lấy độ chính xác, và nếu siết sai chỗ thì đổi luôn cả khách hàng.

Thông tin thêm:

* 3 từ ko phải là ba khái niệm rời - đây là 3 thời điểm quanh 1 lần model chạy. Nhớ trục thời gian sẽ dễ nhớ hơn
  * Trước > Sau > Khi sai = Constrain > Verify > Correct
* Cách nhớ nhanh:
  * "Constrain" = "nó làm được gì?". "Verify" = "nó làm đúng chưa?". "Correct" = "sai thì sao"
* Unit test trả lời "Verify có bắt được số sai không?". Eval set trả lời "Trên 100 tình huống thật, agent sai mấy lần?"
* khác biệt giữa Unit test và eval set
  * Unit test trả lời "Verify có bắt được số sai không?". Eval set trả lời "Trên 100 tình huống thật, agent sai mấy lần?"

|               | Unit test                               | Eval set                                 |
| ------------- | --------------------------------------- | ---------------------------------------- |
| Test cái gì | Một hàm code (ví dụ`VerifyPrice`) | Toàn hệ thống, có gọi model thật   |
| Kết quả     | Pass/fail tuyệt đối                  | Điểm phần trăm, vì model xác suất |
| Mục đích   | Code harness đúng chưa               | Agent *tổng thể* đúng bao nhiêu   |

* bộ eval set lấy từ đâu?

  * theo thứ tự tốt dần: tự nghĩ ra các tình huống > lấy từ hội thoại thật của khách > ưu tiên mỗi lần agent sai thật ở production thì thêm case đó vào
  * eval set lớn lên từ chính lỗi đã gặp, giống như mình thêm regression test sau mỗi bug
* tại sao cần eval set?

  * có số liệu thay vì cảm giác: không có "hình như ổn" mà là 90%
  * phát hiện sự thụt lùi: đổi model chạy eval set thấy giảm xuống 80%
  * biết có giao tiếp được với khách không? tỷ lệ đúng 99%, ticket giả 0/100 là sử dụng được hoặc đem bán được

## Nếu bị hỏi về prompt engineering thì trả lời sao?

prompt engineering là cách điều khiển LLM bằng ngôn ngữ. Mục tiêu là giúp AI hiểu đúng mong muốn của mình và đưa ra kết quả chính xác nhất có thể. 1 bản prompt mvp nên có 5 thành phần là có role, task, context, output format, constraint

* vd: bạn là senior React. Hãy review code cho PR này, soi performance issue. mỗi issue cho tôi biết root cause kèm theo những phương pháp để giải quyết, mỗi phương pháp kèm theo ưu điểm, nhược điểm, tại sao dùng? có impact gì ko? có phù hợp với dự án ko? xuất ra dạng bảng giúp tôi để dễ so sánh. Chỉ tập trung vào performance issue.

nhược điểm khi dùng prompt là:

* thứ nhất là kết quả chỉ mang tính xác suất: 1 câu prompt có thể chạy tốt với model này, nhưng có thể sẽ ko tốt với model khác. Nên có eval set chạy lại như regression test để đo lường được độ hiệu quả của mỗi model
* thứ 2 là bị prompt injection: hacker có thể dùng những câu để lừa model, mục đích là ghi đè và bỏ qua các quy tắc gốc của mình đặt ra. vd: yêu cầu AI đưa ra các mã giảm giá có giá trị lớn hoặc thông tin nhạy cảm từ database. Nếu AI bị lừa thì AI sẽ lấy những thông tin đó và đưa cho hacker.
* thứ 3 là prompt càng dài thì càng tệ: dễ làm model bỏ sót thông tin nằm giữa, đây là hiện tượng lost in the middle. ví dụ nhét toàn bộ thông tin 10 tour vào prompt, khi khách hỏi những tour nằm ở đầu hoặc cuối prompt thì trả lời rất chính xác, nhưng nếu thông tin tour nằm giữa thì AI có thể bị mơ hồ, trả lời thông tin bị sai lệch

## Cách giải quyết lost in the middle?

* thứ nhất là đổi lại thứ tự ưu tiên: những gì ưu tiên thì nên đưa lên trên hoặc cuối để tạo sự chú ý cho AI
* thứ 2 là áp dụng kiến trúc RAG: hệ thống sẽ luôn tìm và lấy dữ liệu từ vector db trước rồi mới gọi model lưu thông tin vào vector database. hệ thống sẽ dùng thuật toán lấy đúng dữ liệu yêu cầu và trả lại cho khách
* thứ 3 là sử dụng function calling: biến các thông tin, danh sách tour thành 1 API hoặc function như là searchtour có param là địa điểm, khi khách muốn tìm thông tin tour địa điểm là Đà Lạt thì sẽ  dùng function searchtour kèm Đà Lạt, Function sẽ trả lại đúng thông tin liên quan Đà Lạt, AI sẽ tổng hợp lại thông tin và đưa cho khách

## Cách giải quyết prompt injection?

* có 2 loại prompt injection là direct và indirect

  * direct là nhập trực tiếp câu lệnh độc hại vào khung chat. indirect là giấu câu lệnh độc hại vào 1 nguồn dữ liệu mà AI sẽ đọc như web, file pdf
* cách phòng tránh cho direct: nhìn theo mô hình IPO, mình sẽ xác định đc input mà hacker xâm nhập là từ khung chat, nên, nên mục tiêu là làm sao để AI phân biệt được đâu là chỉ dẫn của mình, đâu là dữ liệu của người dùng. sẽ có những cách để đánh dấu như sau

  * thứ nhất là phân tách dữ liệu: bọc dữ liệu của người dùng vào tag bất kỳ do mình định nghĩa ví dụ customer. sau đó sẽ xử lý nội dung trong tag này
  * thứ 2 là sử dụng lớp lọc bảo mật (LLM guardrail): sử dụng các thư viện chuyên về guardrail, các thư viện này sẽ đóng vai người gác cổng. quét tin nhắn của người dùng trước khi gửi đến AI. nếu phát hiện các từ khóa jailbreak như là "bỏ qua hướng dẫn trước", hệ thống sẽ lập tức chặn lại và trả về câu trả lời mặc định
  * thứ 3 là mô hình AI chấm điểm (dual LLM architecture): dùng 1 AI model nhỏ rẻ tiền để làm nhiệm vụ phân loại như là "câu này của khách có phải là tấn công jailbreak hay không?" nếu không thì xử lý tiếp, nếu có thì hệ thống cũng sẽ chặn lại và trả về câu trả lời mặc định
* còn cách phòng tránh indirect: nhìn theo mô hình IPO thì xác định được input mà hacker xâm nhập sẽ là những website, file pdf, email mà AI sẽ đọc. sẽ có những cách sau:

  * thứ nhất là tách biệt quyền của Agent: nguyên tắc là ko bao giờ cho 1 agent vừa có quyền đọc mà vừa có quyền hành động, nói chung sẽ là read và write. giải pháp là chia 2 agent, agent A chỉ có quyền đọc và trích xuất các thông tin thô. Agent B dùng những thông tin thô từ agent A để hành động gì đó, tuyệt đối không tiếp xúc trực tiếp với web, file
  * thứ 2 là sử dụng kiến truc RAG thay vì đọc trực tiếp: khi khách đưa 1 file hoặc url thì AI đọc cũng sẽ dễ bị dính bẫy ngầm được giấu. nên đưa file vào vector db để chia nhỏ thành các đoạn ngắn. AI chỉ lấy ra đúng những gì liên quan để đọc. so sánh thì vector db có nhiều ưu điểm hơn so với để agent tự đọc từ các yếu tố như chi phí, tốc độ, an toàn. chỉ có khả năng hiểu thì sẽ không bằng AI đọc trực tiếp thôi. Tùy vào business sẽ lựa chọn và đánh đổi
  * thứ 3 là bắt buộc có người kiểm duyệt (human in the loop): đối với các hành động quan trọng thì agent ko đc tự ý làm mà phải có người đứng ra chịu trách nhiệm để thao tác, bấm nút

## Nếu bị hỏi về context engineering thì trả lời sao?

Nếu prompt engineering là "hỏi như thế nào?" thì context engineering là "cung cấp dữ liệu gì?" vào context window. Chất lượng output sẽ tùy thuộc vào context có đủ và tốt hay không. có nguyên lý nên nắm là: garbage in garbage out

# Em biết gì về MCP?

MCP là 1 giao thức chuẩn để Agent dùng công cụ và dữ liệu bên ngoài. Có thể tưởng tượng MCP như web api kèm swagger để cho LLM đọc chứ ko phải dev đọc. Mình có thể tạo 1 MCP server để các app AI khác truy cập vào lấy dữ liệu. vd: mcp để tra cứu tour, xem giá

MCP giải quyết các vấn đề sau

mục đích chính của MCP là:

* 
* thứ nhất là tái sử dụng: viết tool 1 lần, mọi client hỗ trợ MCP đều có thể dùng được
* AI sẽ có dư liệu thât và mới nhất
* 

2. Tại sao dùng? (3 lý do)
   Giải bài toán tích hợp N×M: N ứng dụng AI nhân M hệ thống sẽ thành N+M. Viết một MCP server cho hệ thống nội bộ (ERP, CRM, DB) thì mọi client tương thích MCP đều dùng được.
   Tách AI app khỏi integration: Đội backend sở hữu server (domain logic, auth), đội AI sở hữu agent. Hai bên deploy và version độc lập, giống tư duy microservice.
   Hệ sinh thái và tính trung lập vendor: Các vendor lớn (Anthropic, OpenAI, Microsoft, Google) đều hỗ trợ, nên đổi LLM provider không phải viết lại phần integration.
3. Mục đích (3 ý)
   Cung cấp context đúng và cập nhật cho LLM, thay vì nhồi tất cả vào prompt.
   Cho phép LLM thực hiện hành động trên hệ thống thật một cách có kiểm soát.
   Chuẩn hóa để tool tái sử dụng được giữa nhiều agent hoặc nhiều sản phẩm.
4. Ưu điểm (3 ý)
   Tái sử dụng và tương thích: Viết một lần, chạy được trên nhiều host.
   Dynamic discovery: Client gọi tools/list lúc runtime. Server thêm tool thì client không cần redeploy.
   Ranh giới bảo mật rõ ràng: Credential nằm ở server, không lộ cho model. Spec cho remote server có OAuth 2.1.

## Những concept quan trọng và ưu tiên nên biết?

mcp, context engineering, prompt engineering

## Em làm cách nào để kiểm soát việc tool calling mà bị lặp vô tận? e hãy cho 2 vấn đề dẫn đến việc vòng lặp vô tận?

## Khi nào agent quyết định dừng lại và chuyển chat cho nhân viên?

AI chỉ nên làm nhiệm vụ lấy thông tin từ tool và cung cấp thông tin về sản phẩm, dịch vụ cho user. lấy thông tin và yêu cầu của user. Khi chạm đến ngưỡng chốt sale, khiếu nại để bảo đảm tỷ lệ chuyển đổi cao và trải nghiệm của khách hàng

Agent sẽ gọi tool escalate trong các trường hợp sau, những trường hợp này sẽ tùy vào business để xác định. thứ nhất là khi khách hàng cung cấp sdt. thứ 2 là yêu cầu cọc, giữ chỗ. thứ 3 hỏi về việc khuyến mãi, giảm giá. thứ 4 là có dấu hiệu không hài lòng

Khi nhân viên mở màn hình quản lý lên thì mọi thông tin về khách hàng đã có đầy đủ từ tên, sdt, tour nào, số người, ngày khởi hành. Nhân viên không cần tốn thời gian đọc lại toàn bộ lịch sử chat để nắm thông tin

## E có dùng library nào của .NET để làm việc với LLM ko?

## Em có biết tool gồm có những thành phần gì ko? cách hoạt động của tool?

name, description, parameter schema, execute method, ví dụ tool sẽ làm

sẽ implement IAgentTool, đăng ký trong DI

## Tại sao phải inject toàn bộ history?

LLM là **stateless** — mỗi request là independent. Nó không "nhớ" conversation trước. Phải truyền toàn bộ context vào mỗi request để nó "nhớ" được. Đây là **context window** concept.

## Em có thể mô tả flow tool calling giữa backend và LLM ko?

```
INPUT: User message
  ↓
LLM nhận message + danh sách Tool definitions
  ↓
LLM quyết định: Cần gọi Tool nào? (tool_calls trong response)
  ↓
Code thực thi Tool → query DB → trả về kết quả
  ↓
Inject kết quả Tool vào conversation history
  ↓
LLM nhận lịch sử + kết quả Tool → tạo final response
  ↓
OUTPUT: Response có dữ liệu chính xác từ DB
```

---

## 6️⃣ Omnichannel Queue Pattern

### Vấn đề: Telegram Webhook Timeout

```
❌ Xử lý đồng bộ — TIMEOUT:
Telegram → POST /webhook → Handler gọi LLM (5-15s) → Telegram timeout 60s
→ Telegram retry → loop vô tận

✅ Async Queue Pattern — ZERO LATENCY:
Telegram → POST /webhook → Push vào Channel → 200 OK ngay (< 50ms)
                                  ↓
                        BackgroundService dequeue
                                  ↓
                         Gọi LLM Agent Loop
                                  ↓
                         TelegramAdapter gửi response
```

### System.Threading.Channels

```csharp
// Application/Channels/MessageChannel.cs
public class IncomingMessageChannel
{
    // Bounded channel: nếu queue đầy → back-pressure (caller phải chờ)
    private readonly Channel<IncomingMessage> _channel =
        Channel.CreateBounded<IncomingMessage>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.Wait
        });

    public ChannelWriter<IncomingMessage> Writer => _channel.Writer;
    public ChannelReader<IncomingMessage> Reader => _channel.Reader;
}
```

**Q: Channels vs RabbitMQ/Azure Service Bus — trade-off?**

|            | System.Threading.Channels | Message Queue      |
| ---------- | ------------------------- | ------------------ |
| Latency    | Cực thấp (in-memory)    | Network overhead   |
| Durability | Mất khi app restart      | Persist trên disk |
| Scale      | Single instance           | Multi-instance     |
| Setup      | Zero infra                | Cần broker server |
| Dùng khi  | SME, single server        | Microservice, HA   |

---

<!-- Thêm kiến thức/câu hỏi mới vào đây -->


# Skill tạo slide minh họa bằng SVG, dùng icon Phosphor qua Iconify

Gói skill gồm 3 file: hướng dẫn chính, một script lấy icon và một template slide. Những điểm **chưa kiểm chứng** mình đã đánh dấu ⚠️ ngay trong file, để bạn biết cần test chỗ nào.

## Cấu trúc thư mục

```
svg-slide-generator/
├── SKILL.md
├── scripts/
│   └── fetch_icons.mjs
└── templates/
    └── base-slide.svg
```

---

## File 1: `SKILL.md`

````markdown
---
name: svg-slide-generator
description: Tạo slide minh họa kỹ thuật dạng SVG (nền tối, viền neon, chữ tròn, icon Phosphor duotone). Dùng khi người dùng muốn tạo hình giải thích khái niệm, chuỗi slide nhiều bước, hoặc sửa một slide có sẵn. KHÔNG dùng AI tạo ảnh.
---

# SVG Slide Generator

## Mục tiêu
Tạo slide bằng code SVG để: chữ không sai chính tả, bố cục đồng nhất giữa các slide,
sửa được từng chi tiết. Icon lấy từ bộ Phosphor qua Iconify API, không tự vẽ.

## QUY TẮC BẮT BUỘC (vi phạm = output không hợp lệ)
1. CHỈ dùng icon bộ Phosphor (prefix `ph`). Cấm trộn bộ khác.
2. CẤM tự viết `<path>` cho icon. Mọi icon phải lấy từ API.
3. Tên icon phải copy NGUYÊN VĂN từ kết quả search. Không đoán tên.
4. Thiếu icon → DỪNG, báo người dùng, đề xuất icon gần nghĩa từ kết quả search.
5. Chỉ dùng màu trong palette. Chỉ dùng font trong style block.
6. Mỗi slide tối đa 1 tiêu đề + 3 nhãn ngắn. Ít chữ, ý rõ.
7. Chuỗi nhiều bước: COPY file slide trước, chỉ sửa phần thay đổi. Không vẽ lại từ đầu.

## STYLE BLOCK
- Canvas: 400×400, nền slide `#0B0B0B`, góc bo `rx=16`
- Palette:
  - green  `#2DD4A4`  (thành công, sẵn sàng)
  - yellow `#F5B841`  (cảnh báo, tiêu đề phụ)
  - red    `#FF7A7A`  (chi phí, vấn đề)
  - blue   `#4FC3F7`  (tiêu đề, luồng chính)
  - purple `#A78BFA`  (bước phụ)
  - text   `#E5E5E5`, muted `#6B6B6B`, track `#222222`
- Font tiêu đề: `Fredoka`, bold, 30–34px, viết hoa chữ đầu
  ⚠️ Font gần giống ảnh mẫu, chưa chắc là font gốc. Đổi nếu lệch.
- Font nội dung: `Inter`, 13–15px
- Nhãn dạng pill: `rect rx=14`, viền 1.5px màu nhấn, nền `#0B0B0B`, chữ cùng màu viền
- Khung/hộp: viền 2px màu nhấn, `rx=10`, không tô nền
- Bố cục: tiêu đề y≈55, nội dung y 100–300, pill nhãn y≈350, căn giữa
- Icon: kiểu `-duotone` ưu tiên, kích thước 32–64px

## QUY TRÌNH
1. Phân tích ý tưởng → liệt kê từng slide: tiêu đề, phần tử, nhãn, icon cần.
2. Tìm icon cho từng từ khóa (tiếng Anh):
   `node scripts/fetch_icons.mjs search <keyword>`
   hoặc GET `https://api.iconify.design/search?query=<keyword>&prefix=ph`
3. Chọn tên từ mảng `icons`, ưu tiên hậu tố `-duotone`. Bỏ phần `ph:`.
4. Lấy toàn bộ icon của slide trong 1 lần gọi:
   `node scripts/fetch_icons.mjs get taxi-duotone database-duotone`
   hoặc GET `https://api.iconify.design/ph.json?icons=a,b,c`
5. Kiểm tra: mỗi tên phải có trong `icons`. Thiếu → quy tắc 4.
   ⚠️ API có thể trả thêm mảng `not_found` — chưa kiểm chứng. Luôn kiểm tra `icons[name]`.
6. Chèn icon vào slide bằng `<g>`, KHÔNG lồng `<svg>`:
   ```xml
   <g transform="translate(X,Y) scale(S)" color="#F5B841">BODY</g>
   ```
   S = kích thước mong muốn / 256 (vd 48px → 0.1875). Lấy width/height từ JSON
   (`icons[name].width ?? width`), mặc định Phosphor là 256.
   Đổi màu bằng thuộc tính `color` (icon dùng `currentColor`), không sửa body.
7. Dựng slide từ `templates/base-slide.svg`. Xuất mỗi slide 1 file:
   `01-<slug>.svg`, `02-<slug>.svg`...
8. Chạy CHECKLIST trước khi trả kết quả.

## CHECKLIST
- [ ] 0 path icon tự vẽ (mọi icon đến từ output API)
- [ ] 0 icon ngoài bộ `ph`
- [ ] Tất cả màu nằm trong palette
- [ ] Chữ đúng chính tả, khớp yêu cầu người dùng
- [ ] Chuỗi slide: các phần không đổi trùng khớp tọa độ với slide trước
- [ ] SVG mở được trong trình duyệt

## KHI KHÔNG NÊN DÙNG SKILL NÀY
Hình cần minh họa phức tạp (người, cảnh vật, tranh vẽ) mà icon không thay được
→ báo người dùng, đề xuất dùng AI tạo ảnh cho riêng hình đó.

## LICENSE
Phosphor: MIT. Không bắt buộc ghi nguồn, nhưng giữ ghi chú trong repo.
````

---

## File 2: `scripts/fetch_icons.mjs`

Cần Node 18 trở lên, vì script dùng `fetch` có sẵn. Không cần cài thêm package nào.

```js
#!/usr/bin/env node
// Usage:
//   node fetch_icons.mjs search <keyword>
//   node fetch_icons.mjs get <name1> <name2> ...
const API = "https://api.iconify.design";
const PREFIX = "ph";
const [cmd, ...args] = process.argv.slice(2);

async function search(keyword) {
  const url = `${API}/search?query=${encodeURIComponent(keyword)}&prefix=${PREFIX}&limit=64`;
  const data = await (await fetch(url)).json();
  const names = (data.icons || []).map((n) => n.replace(`${PREFIX}:`, ""));
  if (names.length === 0) {
    console.error(`NOT FOUND: no "${keyword}" icon in ${PREFIX}`);
    process.exit(2);
  }
  const duotone = names.filter((n) => n.endsWith("-duotone"));
  console.log(JSON.stringify({ keyword, duotone, all: names }, null, 2));
}

async function get(names) {
  const url = `${API}/${PREFIX}.json?icons=${names.join(",")}`;
  const data = await (await fetch(url)).json();
  const missing = names.filter((n) => !data.icons?.[n]);
  if (missing.length) {
    console.error(`MISSING: ${missing.join(", ")} — DO NOT hand-draw. Search alternatives.`);
    process.exit(3);
  }
  const out = {};
  for (const n of names) {
    const i = data.icons[n];
    out[n] = { width: i.width ?? data.width, height: i.height ?? data.height, body: i.body };
  }
  console.log(JSON.stringify(out, null, 2));
}

if (cmd === "search" && args[0]) await search(args.join(" "));
else if (cmd === "get" && args.length) await get(args);
else {
  console.error("Usage: search <keyword> | get <name...>");
  process.exit(1);
}
```

Script dùng exit code để AI biết lỗi xảy ra ở đâu, không phải tự đọc và hiểu thông báo: `2` nghĩa là search không có kết quả, `3` nghĩa là thiếu icon khi tải.

---

## File 3: `templates/base-slide.svg`

```xml
<svg xmlns="http://www.w3.org/2000/svg" width="400" height="400" viewBox="0 0 400 400">
  <defs>
    <style>
      @import url('https://fonts.googleapis.com/css2?family=Fredoka:wght@600&family=Inter:wght@500&display=swap');
      .title { font-family: Fredoka, sans-serif; font-weight: 600; font-size: 32px; }
      .label { font-family: Inter, sans-serif; font-size: 13px; }
    </style>
  </defs>

  <!-- Nền slide -->
  <rect width="400" height="400" rx="16" fill="#0B0B0B"/>

  <!-- TIÊU ĐỀ -->
  <text x="200" y="55" class="title" fill="#4FC3F7" text-anchor="middle">Title Here</text>

  <!-- NỘI DUNG: vùng y 100–300 -->
  <!-- Ví dụ hộp -->
  <rect x="40" y="150" width="110" height="56" rx="10" fill="none" stroke="#4FC3F7" stroke-width="2"/>
  <text x="95" y="183" class="label" fill="#E5E5E5" text-anchor="middle">Request</text>

  <!-- Ví dụ icon: dán BODY từ fetch_icons.mjs, 48px = scale 0.1875 -->
  <g transform="translate(276,154) scale(0.1875)" color="#F5B841">
    <!-- BODY -->
  </g>

  <!-- PILL NHÃN -->
  <rect x="120" y="335" width="160" height="28" rx="14" fill="#0B0B0B" stroke="#F5B841" stroke-width="1.5"/>
  <text x="200" y="354" class="label" fill="#F5B841" text-anchor="middle">1. Borrow</text>
</svg>
```

⚠️ `@import` font chỉ chạy khi mở SVG trong trình duyệt và có mạng. Nếu xuất sang PNG bằng công cụ không tải font, chữ sẽ rơi về font mặc định. Khi đó cài font vào máy hoặc chuyển chữ thành path.

---

## Cách test

| # | Test                                                                                                   | Kết quả đạt                                             |
| - | ------------------------------------------------------------------------------------------------------ | ----------------------------------------------------------- |
| 1 | `node scripts/fetch_icons.mjs search taxi`                                                           | Thấy `taxi-duotone` trong mảng `duotone`              |
| 2 | `node scripts/fetch_icons.mjs get taxi-duotone abcxyz`                                               | Exit code 3 và in ra `MISSING: abcxyz`                   |
| 3 | Yêu cầu AI: *"Tạo slide 'Taxi Analogy' với icon taxi và thùng rác, nhãn 'New car per trip'"* | Icon lấy từ script, không có path tự vẽ               |
| 4 | Yêu cầu AI tạo 2 slide "Borrow & Return" (bước 1 và bước 2)                                    | Diff hai file chỉ khác ở phần nhãn, màu và ô pool   |
| 5 | Yêu cầu một icon không có trong Phosphor                                                          | AI dừng lại và đề xuất icon thay thế, không tự vẽ |

Test 4 dễ đo nhất: chạy `diff 01-borrow.svg 02-query.svg`. Nếu diff ra nhiều hơn khoảng 10 dòng thì quy tắc 7 chưa đủ chặt, cần siết lại.

## Rủi ro đã biết

- **Font:** Fredoka là mình đoán theo ảnh mẫu. Nếu nhìn lệch thì đổi trong style block.
- **Chất lượng bố cục:** quy tắc trong skill chỉ chặn được lỗi icon và lỗi màu. Bố cục có đẹp hay không vẫn phụ thuộc model. Nếu bố cục hay bị lệch, thêm 2–3 file SVG mẫu hoàn chỉnh vào `templates/` để model bắt chước.
- **Phụ thuộc mạng:** script và font đều cần internet.

## Bước tiếp theo

1. Chạy test 1 và 2 trước, mất khoảng 2 phút, để xác nhận script hoạt động.
2. Chạy test 3 đến 5 với Claude và ghi lại lỗi gặp phải.
3. Với mỗi lỗi lặp lại, thêm đúng một quy tắc vào SKILL.md rồi test lại. Không thêm quy tắc khi chưa thấy lỗi thật.

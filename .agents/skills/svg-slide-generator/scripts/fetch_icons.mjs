#!/usr/bin/env node
// Usage:
//   node fetch_icons.mjs search <keyword>
//   node fetch_icons.mjs get <name1> <name2> ...
const API = "https://api.iconify.design";
const PREFIX = "ph";
const [cmd, ...args] = process.argv.slice(2);

/**
 * Tìm kiếm icon trong bộ Phosphor (prefix `ph`) theo từ khóa.
 * Exit code 2 nếu không tìm thấy icon nào.
 */
async function search(keyword) {
  const url = `${API}/search?query=${encodeURIComponent(keyword)}&prefix=${PREFIX}&limit=64`;
  const data = await (await fetch(url)).json();
  const names = (data.icons || []).map((n) => n.replace(`${PREFIX}:`, ""));
  if (names.length === 0) {
    console.error(`NOT FOUND: no "${keyword}" icon in ${PREFIX}`);
    process.exitCode = 2;
    return;
  }
  const duotone = names.filter((n) => n.endsWith("-duotone"));
  console.log(JSON.stringify({ keyword, duotone, all: names }, null, 2));
}

/**
 * Lấy SVG body và kích thước của danh sách icon từ Iconify API.
 * Exit code 3 nếu có bất kỳ icon nào bị thiếu.
 */
async function get(names) {
  const url = `${API}/${PREFIX}.json?icons=${names.join(",")}`;
  const data = await (await fetch(url)).json();
  const missing = names.filter((n) => !data.icons?.[n]);
  if (missing.length) {
    console.error(`MISSING: ${missing.join(", ")} — DO NOT hand-draw. Search alternatives.`);
    process.exitCode = 3;
    return;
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

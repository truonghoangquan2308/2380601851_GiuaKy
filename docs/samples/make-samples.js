// Sinh 2 tệp .docx mẫu theo Bộ Tags 2380601851 (chạy: node make-samples.js <thư mục node_modules có jszip> <thư mục xuất>).
const JSZip = require(process.argv[2] + "/jszip"); const fs = require("fs"); const path = require("path");
const out = process.argv[3]; const S = "2380601851";
const esc = s => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;");
const tag = (p, k, v) => `[${S}|${p}|${k}] ${v}`;
function question(part, n, text, opts, ans, hint, group) {
  const L = []; const q = "Q" + String(n).padStart(3, "0");
  if (text) L.push(tag("P" + part, q + "|CONTENT", text));
  ["A", "B", "C", "D"].forEach((c, i) => { if (opts[i] != null) L.push(tag("P" + part, q + "|" + c, opts[i])); });
  if (ans) L.push(tag("P" + part, q + "|ANSWER", ans));
  if (hint) L.push(tag("P" + part, q + "|HINT", hint));
  if (group) L.push(tag("P" + part, q + "|GROUP", group));
  return L;
}
function build(bad) {
  const L = [];
  L.push(tag("EXAM", "TITLE", "TOEIC Reading · Đề luyện tập 07"), tag("EXAM", "DURATION", "75"), tag("EXAM", "SHUFFLEQ", "on"), tag("EXAM", "SHUFFLEA", "off"));
  for (let n = 1; n <= 30; n++) {
    const text = n === 1 ? "All employees must submit their expense reports ___ the end of each month." : `Sample sentence number ${n} requires the ___ word to complete the meaning.`;
    const opts = n === 1 ? ["during", "by", "from", "over"] : [`option ${n}a`, `option ${n}b`, `option ${n}c`, `option ${n}d`];
    let t = text, o = opts;
    if (bad && n === 12) t = null;
    if (bad && n === 24) o = [opts[0], opts[1], opts[2], null];
    L.push(...question(5, n, t, o, n === 1 ? "B" : "A", n === 1 ? "Dùng “by” để chỉ hạn chót không muộn hơn một thời điểm." : null));
  }
  // Part 6: 4 đoạn, mỗi đoạn 4 câu (31-34, 35-38, 39-42, 43-46)
  for (let g = 0; g < 4; g++) {
    const first = 31 + g * 4, key = "G" + String(g + 1).padStart(2, "0");
    let passage = g === 0 ? "The Riverfront Library will (31) ___ its online booking system next month. Members can use the updated site to (32) ___ meeting rooms. (33) ___ , the library will publish a short guide to the site on Monday. (34) ___"
      : `Notice ${g + 1}: please (${first}) ___ the form, then (${first + 1}) ___ it, and (${first + 2}) ___ the fee, and finally (${first + 3}) ___ the desk.`;
    if (bad && g === 0) passage = passage.replace("(34)", "(99)");
    L.push(tag("P6", key + "|PASSAGE", passage));
    for (let n = first; n < first + 4; n++) L.push(...question(6, n, `Chọn từ thích hợp cho chỗ trống (${n}).`, n === 31 ? ["improve", "improved", "improving", "improvement"] : [`w${n}a`, `w${n}b`, `w${n}c`, `w${n}d`], "A", n === 31 ? "Sau “will”, động từ chính dùng dạng nguyên mẫu." : null, key));
  }
  // Part 7: 54 câu, 9 bài x 6 câu (47-100)
  for (let g = 0; g < 9; g++) {
    const first = 47 + g * 6, key = "G" + String(g + 1).padStart(2, "0");
    L.push(tag("P7", key + "|DOC1TITLE", "Thông báo"), tag("P7", key + "|DOC1", g === 0 ? "Training workshop\nFriday, May 16 · 10:00 a.m. · Room 204\nA projector and training materials will be provided." : `Reading passage ${g + 1}, document one.`));
    if (g === 0) L.push(tag("P7", key + "|DOC2TITLE", "Email"), tag("P7", key + "|DOC2", "From: Julia Carter · To: David Lee\nPlease confirm the number of attendees by Thursday so I can prepare sufficient materials for the workshop."));
    for (let n = first; n < first + 6; n++) {
      let t = n === 47 ? "What does Ms. Carter ask Mr. Lee to do by Thursday?" : `Question ${n} about reading passage ${g + 1}?`;
      if (bad && n === 69) t = `Question 68 about reading passage ${g + 1}?`;
      L.push(...question(7, n, t, n === 47 ? ["Reserve the meeting room.", "Confirm the number of attendees.", "Arrange for a projector.", "Send an updated schedule."] : [`p${n}a`, `p${n}b`, `p${n}c`, `p${n}d`], n === 47 ? "B" : "C", n === 47 ? "Đối chiếu thời hạn “by Thursday” trong email với yêu cầu về số người tham dự." : null, key));
    }
  }
  if (bad) { // câu 69 trùng nội dung câu 68
    const i68 = L.findIndex(x => x.includes("|Q068|CONTENT")); const t68 = L[i68].replace(/^\[.*?\]\s*/, "");
    const i69 = L.findIndex(x => x.includes("|Q069|CONTENT")); L[i69] = tag("P7", "Q069|CONTENT", t68);
  }
  for (let i = 0; i < L.length; i++) { L[i] = L[i].replace(/\|Q(\d{3})\|/, (_, d) => "|Q" + (+d + 100) + "|"); if (L[i].includes("|PASSAGE]")) L[i] = L[i].replace(/\((\d+)\)/g, (_, d) => "(" + (+d + 100) + ")"); }
  const body = L.map(l => `<w:p><w:r><w:t xml:space="preserve">${esc(l)}</w:t></w:r></w:p>`).join("");
  const zip = new JSZip();
  zip.file("[Content_Types].xml", `<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types"><Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/><Default Extension="xml" ContentType="application/xml"/><Override PartName="/word/document.xml" ContentType="application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml"/></Types>`);
  zip.file("_rels/.rels", `<?xml version="1.0" encoding="UTF-8" standalone="yes"?><Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships"><Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="word/document.xml"/></Relationships>`);
  zip.file("word/document.xml", `<?xml version="1.0" encoding="UTF-8" standalone="yes"?><w:document xmlns:w="http://schemas.openxmlformats.org/wordprocessingml/2006/main"><w:body>${body}</w:body></w:document>`);
  return zip.generateAsync({ type: "nodebuffer", compression: "DEFLATE" });
}
(async () => {
  fs.mkdirSync(out, { recursive: true });
  fs.writeFileSync(path.join(out, "toeic_reading_de_07.docx"), await build(false));
  fs.writeFileSync(path.join(out, "toeic_reading_de_07_thieu_tags.docx"), await build(true));
})();

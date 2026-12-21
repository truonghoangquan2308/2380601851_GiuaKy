using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace TOEIC.Toeic;

/// <summary>
/// Đọc tệp .docx theo "Bộ Tags 2380601851". Mỗi dòng là một tag:
///   [2380601851|P5|Q001|CONTENT] nội dung       (Part 5/7: câu hỏi; Part 6 có thể bỏ trống)
///   [2380601851|P5|Q001|A] ... B, C, D          (lựa chọn)
///   [2380601851|P5|Q001|ANSWER] B               (đáp án đúng)
///   [2380601851|P5|Q001|HINT] gợi ý             (tùy chọn)
///   [2380601851|P6|G01|PASSAGE] đoạn văn có (31) ___ ...
///   [2380601851|P7|G01|DOC1] nội dung tài liệu 1   (+ DOC1TITLE tiêu đề, DOC1TYPE loại)
///   [2380601851|P6|Q031|GROUP] G01              (câu thuộc nhóm nào, Part 6/7)
///   [2380601851|EXAM|TITLE|CODE|DURATION|SHUFFLEQ|SHUFFLEA] giá trị
/// Cấu trúc đề: Part 5 = câu 101-130, Part 6 = 131-146, Part 7 = 147-200 (đúng số câu trong đề).
/// Quy cách tag do người dùng cung cấp trong tài liệu riêng chưa có trong source: đổi tại file này nếu khác.
/// </summary>
public static class ToeicDocxParser
{
    public const string ParserVersion = "1.0";
    public const string TagSet = "2380601851";
    public static readonly (int Part, int From, int To)[] Parts = { (5, 101, 130), (6, 131, 146), (7, 147, 200) };

    public class PQuestion
    {
        public int Number, Part;
        public string Text, Hint, GroupKey, Answer;
        public Dictionary<string, string> Options = new();
    }
    public class PDoc { public int Index; public string Type, Title, Content; }
    public class PGroup { public int Part; public string Key; public string Passage; public SortedDictionary<int, PDoc> Docs = new(); }
    public class Parsed
    {
        public string Title, Code; public int? Duration; public bool ShuffleQ, ShuffleA;
        public Dictionary<int, PQuestion> Questions = new();
        public Dictionary<string, PGroup> Groups = new();
        public List<ImportErrorDto> Errors = new();
    }

    static readonly Regex TagRx = new(@"^\s*\[\s*(?<set>[^|\]]+)\|(?<a>[^|\]]+)\|(?<b>[^|\]]+)(\|(?<c>[^|\]]+))?\s*\]\s*(?<val>.*)$", RegexOptions.Compiled);
    static readonly Regex RefRx = new(@"^Q(?<n>\d{1,3})$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static List<string> ReadParagraphs(byte[] data)
    {
        using var zip = new ZipArchive(new MemoryStream(data), ZipArchiveMode.Read);
        var entry = zip.GetEntry("word/document.xml") ?? throw new InvalidDataException("Không phải tệp Word hợp lệ.");
        XNamespace w = "http://schemas.openxmlformats.org/wordprocessingml/2006/main";
        using var s = entry.Open();
        var doc = XDocument.Load(s);
        var res = new List<string>();
        foreach (var p in doc.Descendants(w + "p"))
        {
            var sb = new StringBuilder();
            foreach (var n in p.Descendants())
            {
                if (n.Name == w + "t") sb.Append(n.Value);
                else if (n.Name == w + "tab") sb.Append(' ');
                else if (n.Name == w + "br") sb.Append('\n');
            }
            res.Add(sb.ToString());
        }
        return res;
    }

    public static Parsed Parse(byte[] data)
    {
        var r = new Parsed();
        List<string> paras;
        try { paras = ReadParagraphs(data); }
        catch (Exception) { r.Errors.Add(new ImportErrorDto { Message = "Không đọc được tệp. Chỉ hỗ trợ định dạng .docx." }); return r; }

        var hasText = paras.Any(p => !string.IsNullOrWhiteSpace(p));
        if (!hasText)
        {
            r.Errors.Add(new ImportErrorDto
            {
                Message = "DOCX không chứa văn bản trích xuất được; file có thể là bản scan/ảnh. Hãy cung cấp DOCX có text, đầy đủ Tag 2380601851 và lựa chọn A/B/C/D."
            });
            return r;
        }

        int line = 0;
        var foundTag = false;
        foreach (var raw in paras)
        {
            line++;
            // Dòng xuống hàng (Shift+Enter) trong cùng đoạn không phải tag thì nối vào giá trị của tag trước nó.
            var chunks = new List<(Match m, string val)>();
            foreach (var one in raw.Split('\n'))
            {
                var tm = TagRx.Match(one);
                if (tm.Success) chunks.Add((tm, tm.Groups["val"].Value));
                else if (chunks.Count > 0 && !string.IsNullOrWhiteSpace(one))
                    chunks[^1] = (chunks[^1].m, chunks[^1].val + "\n" + one.Trim());
            }
            foreach (var (m, rawVal) in chunks)
            {
                foundTag = true;
                var val = rawVal.Trim();
                if (m.Groups["set"].Value.Trim() != TagSet)
                { r.Errors.Add(new ImportErrorDto { Message = $"Dòng {line}: sai mã bộ Tags (cần {TagSet})." }); continue; }
                var a = m.Groups["a"].Value.Trim().ToUpperInvariant();
                var b = m.Groups["b"].Value.Trim().ToUpperInvariant();
                var c = m.Groups["c"].Success ? m.Groups["c"].Value.Trim().ToUpperInvariant() : null;
                try { Apply(r, a, b, c, val, line); }
                catch (Exception) { r.Errors.Add(new ImportErrorDto { Message = $"Dòng {line}: tag không hợp lệ." }); }
            }
        }
        if (!foundTag)
        {
            r.Errors.Add(new ImportErrorDto
            {
                Message = "Không tìm thấy Tag 2380601851 trong DOCX. Tệp không đúng quy cách Tag đã xác nhận; không thể trích xuất câu hỏi và lựa chọn."
            });
            return r;
        }
        Validate(r);
        return r;
    }

    static int PartOf(string a) => a switch { "P5" => 5, "P6" => 6, "P7" => 7, _ => 0 };

    static void Apply(Parsed r, string a, string b, string c, string val, int line)
    {
        if (a == "EXAM")
        {
            switch (b)
            {
                case "TITLE": r.Title = val; break;
                case "CODE": r.Code = val; break;
                case "DURATION": r.Duration = int.Parse(val); break;
                case "SHUFFLEQ": r.ShuffleQ = val.Equals("on", StringComparison.OrdinalIgnoreCase); break;
                case "SHUFFLEA": r.ShuffleA = val.Equals("on", StringComparison.OrdinalIgnoreCase); break;
                default: r.Errors.Add(new ImportErrorDto { Message = $"Dòng {line}: tag EXAM không hỗ trợ." }); break;
            }
            return;
        }
        var part = PartOf(a);
        if (part == 0) { r.Errors.Add(new ImportErrorDto { Message = $"Dòng {line}: phần thi không hợp lệ." }); return; }
        var qm = RefRx.Match(b);
        if (qm.Success)
        {
            int n = int.Parse(qm.Groups["n"].Value);
            if (!r.Questions.TryGetValue(n, out var q)) r.Questions[n] = q = new PQuestion { Number = n, Part = part };
            else if (q.Part != part) { r.Errors.Add(new ImportErrorDto { Number = n, Part = part, Message = $"Câu {n} bị khai báo ở nhiều Part." }); return; }
            var key = c ?? "";
            if (key == "CONTENT") q.Text = val;
            else if (key == "HINT") q.Hint = val;
            else if (key == "ANSWER") q.Answer = val.ToUpperInvariant();
            else if (key == "GROUP") q.GroupKey = val.ToUpperInvariant();
            else if (key.Length == 1 && "ABCD".Contains(key)) q.Options[key] = val;
            else r.Errors.Add(new ImportErrorDto { Number = n, Part = part, Message = $"Tag \"{key}\" không hỗ trợ." });
            return;
        }
        // nhóm: Gxx
        if (b.StartsWith("G"))
        {
            var gk = part + ":" + b;
            if (!r.Groups.TryGetValue(gk, out var g)) r.Groups[gk] = g = new PGroup { Part = part, Key = b };
            var key = c ?? "";
            if (key == "PASSAGE") g.Passage = val;
            else
            {
                var dm = Regex.Match(key, @"^DOC(?<i>\d)(?<s>TITLE|TYPE)?$");
                if (!dm.Success) throw new FormatException();
                int i = int.Parse(dm.Groups["i"].Value);
                if (!g.Docs.TryGetValue(i, out var d)) g.Docs[i] = d = new PDoc { Index = i };
                if (dm.Groups["s"].Value == "TITLE") d.Title = val;
                else if (dm.Groups["s"].Value == "TYPE") d.Type = val;
                else d.Content = val;
            }
            return;
        }
        throw new FormatException();
    }

    static void Validate(Parsed r)
    {
        void Err(PQuestion q, string msg) => r.Errors.Add(new ImportErrorDto { Number = q.Number, Part = q.Part, Message = msg });
        foreach (var (part, from, to) in Parts)
            for (int n = from; n <= to; n++)
                if (!r.Questions.ContainsKey(n) )
                    r.Errors.Add(new ImportErrorDto { Number = n, Part = part, Message = "Thiếu toàn bộ Tags của câu hỏi." });

        var seen = new Dictionary<string, int>();
        foreach (var q in r.Questions.Values.OrderBy(x => x.Number))
        {
            var range = Parts.FirstOrDefault(p => p.Part == q.Part);
            if (q.Number < range.From || q.Number > range.To) { Err(q, $"Số câu ngoài phạm vi Part {q.Part} ({range.From}–{range.To})."); continue; }
            if (q.Part != 6 && string.IsNullOrWhiteSpace(q.Text)) Err(q, "Thiếu Tags chứa nội dung câu hỏi.");
            foreach (var code in "ABCD")
                if (!q.Options.TryGetValue(code.ToString(), out var v) || string.IsNullOrWhiteSpace(v)) Err(q, $"Thiếu lựa chọn {code}.");
            if (string.IsNullOrWhiteSpace(q.Answer)) Err(q, "Thiếu đáp án đúng.");
            else if (q.Answer.Length != 1 || !"ABCD".Contains(q.Answer)) Err(q, "Đáp án đúng phải là A, B, C hoặc D.");
            if ((q.Text?.Length ?? 0) > 2000) Err(q, "Nội dung câu hỏi quá dài (tối đa 2000 ký tự).");
            if (q.Options.Values.Any(v => v.Length > 1000)) Err(q, "Lựa chọn quá dài (tối đa 1000 ký tự).");
            if (q.Part == 6 || q.Part == 7)
            {
                if (string.IsNullOrWhiteSpace(q.GroupKey) || !r.Groups.TryGetValue(q.Part + ":" + q.GroupKey, out var g)) Err(q, "Thiếu nhóm đoạn văn/tài liệu (tag GROUP).");
                else if (q.Part == 6)
                {
                    if (string.IsNullOrWhiteSpace(g.Passage)) Err(q, $"Thiếu đoạn văn của nhóm {g.Key}.");
                    else if (!g.Passage.Contains($"({q.Number})")) Err(q, "Thứ tự câu không khớp với chỗ trống.");
                }
                else if (!g.Docs.Values.Any(d => !string.IsNullOrWhiteSpace(d.Content))) Err(q, $"Thiếu tài liệu của nhóm {g.Key}.");
            }
            if (q.Part != 6 && !string.IsNullOrWhiteSpace(q.Text))
            {
                // Trùng = cùng nội dung VÀ cùng 4 lựa chọn (đề thật hay lặp câu chuẩn như "What is the purpose of...?").
                var k = q.Part + "|" + Regex.Replace(q.Text.Trim().ToLowerInvariant(), @"\s+", " ") + "|" +
                        string.Join("|", "ABCD".Select(c => q.Options.TryGetValue(c.ToString(), out var ov) ? Regex.Replace(ov.Trim().ToLowerInvariant(), @"\s+", " ") : ""));
                if (seen.TryGetValue(k, out var prev)) Err(q, $"Nội dung trùng với câu {prev}.");
                else seen[k] = q.Number;
            }
        }
        if (r.Duration is <= 0) r.Errors.Add(new ImportErrorDto { Message = "Thời gian làm bài phải lớn hơn 0." });
        r.Errors = r.Errors.OrderBy(e => e.Number == 0 ? int.MaxValue : e.Number).ToList();
    }
}

using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using Shouldly;
using TOEIC.Toeic;
using Xunit;

namespace TOEIC.Tests.Toeic;

public class ToeicDocxParser_Tests
{
    [Fact]
    public void ValidSample_Parses_100_Questions_By_Parts()
    {
        var sample = FindRepoFile(
            @"backend\aspnet-core\src\TOEIC.Web.Mvc\wwwroot\samples\toeic_reading_de_07.docx");
        var parsed = ToeicDocxParser.Parse(File.ReadAllBytes(sample));

        parsed.Errors.ShouldBeEmpty();
        parsed.Questions.Count.ShouldBe(100);
        parsed.Questions.Values.Count(q => q.Part == 5).ShouldBe(30);
        parsed.Questions.Values.Count(q => q.Part == 6).ShouldBe(16);
        parsed.Questions.Values.Count(q => q.Part == 7).ShouldBe(54);
        parsed.Questions.Values.ShouldAllBe(q =>
            q.Options.Count == 4 &&
            "ABCD".All(code => q.Options.ContainsKey(code.ToString())));
    }

    [Fact]
    public void ReadingV05_Tagged_Parses_Clean_With_Multiline_Passages()
    {
        var file = FindRepoFile(@"docs\samples\Reading_v05_tagged.docx");
        var parsed = ToeicDocxParser.Parse(File.ReadAllBytes(file));

        parsed.Errors.ShouldBeEmpty();
        parsed.Questions.Count.ShouldBe(100);
        parsed.Questions.Values.ShouldAllBe(q => q.Options.Count == 4 && !string.IsNullOrEmpty(q.Answer));
        parsed.Groups["6:G01"].Passage.ShouldContain("Jim Martel");
        parsed.Groups["7:G15"].Docs.Count.ShouldBe(3);
    }

    [Fact]
    public void MissingOptions_Sample_Is_Rejected()
    {
        var sample = FindRepoFile(
            @"backend\aspnet-core\src\TOEIC.Web.Mvc\wwwroot\samples\toeic_reading_de_07_thieu_tags.docx");
        var parsed = ToeicDocxParser.Parse(File.ReadAllBytes(sample));

        parsed.Errors.ShouldNotBeEmpty();
        parsed.Questions.Values.Any(q =>
            q.Options.Count != 4).ShouldBeTrue();
    }

    [Fact]
    public void ImageOnlyDocx_Is_Rejected_With_Specific_Scan_Error()
    {
        var bytes = CreateImageOnlyDocx();
        var parsed = ToeicDocxParser.Parse(bytes);

        parsed.Errors.Any(e =>
            e.Message.Contains("không chứa văn bản trích xuất", StringComparison.OrdinalIgnoreCase))
            .ShouldBeTrue();
    }

    private static byte[] CreateImageOnlyDocx()
    {
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
        {
            var entry = zip.CreateEntry("word/document.xml");
            using var writer = new StreamWriter(entry.Open(), Encoding.UTF8);
            writer.Write(
                "<w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
                "<w:body><w:p><w:r><w:drawing/></w:r></w:p></w:body></w:document>");
        }
        return stream.ToArray();
    }

    private static string FindRepoFile(string relativePath)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory != null)
        {
            var candidate = Path.Combine(directory.FullName, relativePath);
            if (File.Exists(candidate))
                return candidate;
            directory = directory.Parent;
        }
        throw new FileNotFoundException("Không tìm thấy tệp DOCX mẫu.", relativePath);
    }
}

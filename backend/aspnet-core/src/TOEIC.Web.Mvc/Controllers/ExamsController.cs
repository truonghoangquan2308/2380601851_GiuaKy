using System.Threading.Tasks;
using System.IO;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Controllers;
using TOEIC.Toeic;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize]
public class ExamsController : TOEICControllerBase
{
    private readonly IExamAppService _exams;
    public ExamsController(IExamAppService exams) { _exams = exams; }

    public async Task<ActionResult> Index(string keyword, string status, int page = 1)
    {
        var r = await _exams.GetList(new GetExamsInput { Keyword = keyword, Status = status, Page = page, PageSize = 8 });
        ViewBag.Keyword = keyword; ViewBag.Status = status; ViewBag.Page = page;
        return View(r);
    }

    public ActionResult Import() => View();

    public async Task<ActionResult> Detail(long id, bool edit = false)
    {
        var d = await _exams.GetDetail(id);
        ViewBag.Edit = edit;
        return View(d);
    }

    [HttpPost]
    [RequestSizeLimit(100 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 100 * 1024 * 1024, ValueLengthLimit = 1024 * 1024)]
    public async Task<JsonResult> ImportFile(IFormFile file)
    {
        if (file == null) return Json(new ImportResultDto { Errors = { new ImportErrorDto { Message = "Chưa chọn tệp." } } });
        if (!file.FileName.EndsWith(".docx", System.StringComparison.OrdinalIgnoreCase))
            return Json(new ImportResultDto { Errors = { new ImportErrorDto { Message = "Chỉ hỗ trợ định dạng .docx." } } });
        if (file.Length > 100 * 1024 * 1024)
            return Json(new ImportResultDto { FileName = file.FileName, FileSize = file.Length, Errors = { new ImportErrorDto { Message = "Tệp DOCX vượt quá giới hạn 100 MB." } } });
        using var ms = new MemoryStream();
        await file.CopyToAsync(ms);
        return Json(await _exams.ValidateImport(file.FileName, ms.ToArray()));
    }

    [HttpPost]
    public async Task<JsonResult> ConfirmImport([FromBody] ConfirmImportInput input)
    {
        if (input == null) return Json(new ImportResultDto { Errors = { new ImportErrorDto { Message = "Thiếu phiên xem trước." } } });
        return Json(await _exams.ConfirmImport(input.PreviewToken, input.FileName));
    }

    [HttpPost] public async Task<JsonResult> UpdateQuestion([FromBody] UpdateQuestionInput input) { await _exams.UpdateQuestion(input); return Json(new { ok = true }); }
    [HttpPost] public async Task<JsonResult> UpdateShuffle([FromBody] UpdateShuffleInput input) { await _exams.UpdateShuffle(input); return Json(new { ok = true }); }
    [HttpPost] public async Task<JsonResult> Publish([FromBody] IdInput input) { await _exams.Publish(input.Id); return Json(new { ok = true }); }
    [HttpPost] public async Task<JsonResult> Deactivate([FromBody] IdInput input) { await _exams.Deactivate(input.Id); return Json(new { ok = true }); }
    [HttpPost] public async Task<JsonResult> Delete([FromBody] IdInput input) { await _exams.Delete(input.Id); return Json(new { ok = true }); }
}

public class IdInput { public long Id { get; set; } }
public class ConfirmImportInput { public string PreviewToken { get; set; } public string FileName { get; set; } }

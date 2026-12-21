using System.Linq;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Controllers;
using TOEIC.Toeic;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize]
public class ExamSessionsController : TOEICControllerBase
{
    private readonly IExamSessionAppService _sessions;
    private readonly IExamAppService _exams;
    public ExamSessionsController(IExamSessionAppService sessions, IExamAppService exams) { _sessions = sessions; _exams = exams; }

    /// <param name="id">ca thi đang chọn</param><param name="examId">đề dùng cho ca thi mới</param>
    public async Task<ActionResult> Index(long? id, long? examId, string status)
    {
        ViewBag.Status = status;
        ViewBag.Sessions = await _sessions.GetList(status);
        ViewBag.Exams = await _exams.GetPublishedOptions();
        ViewBag.Selected = id.HasValue ? await _sessions.Get(id.Value) : null;
        ViewBag.ExamId = examId;
        return View();
    }

    [HttpPost] public async Task<JsonResult> Save([FromBody] SaveSessionInput input) => Json(await _sessions.Save(input));
    [HttpPost] public async Task<JsonResult> Activate([FromBody] IdInput input) { await _sessions.Activate(input.Id); return Json(new { ok = true }); }
    [HttpPost] public async Task<JsonResult> Stop([FromBody] IdInput input) { await _sessions.Stop(input.Id); return Json(new { ok = true }); }
}

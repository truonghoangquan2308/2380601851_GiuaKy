using Abp.AspNetCore.Mvc.Authorization;
using TOEIC.Controllers;
using TOEIC.Toeic;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize]
public class HomeController : TOEICControllerBase
{
    private readonly IStatsAppService _stats;
    private readonly IExamAppService _exams;
    private readonly IExamSessionAppService _sessions;

    public HomeController(IStatsAppService stats, IExamAppService exams, IExamSessionAppService sessions)
    { _stats = stats; _exams = exams; _sessions = sessions; }

    public async Task<ActionResult> Index() => View(await _stats.GetDashboard());

    /// <summary>Nội dung hộp thoại Thông báo: đề bản nháp mới nhất và ca thi đang hoạt động (dữ liệu thật).</summary>
    public async Task<JsonResult> Notifications()
    {
        var items = new System.Collections.Generic.List<object>();
        var drafts = await _exams.GetList(new GetExamsInput { Status = "Draft", PageSize = 3 });
        foreach (var d in drafts.Items)
            items.Add(new { title = d.Title, meta = $"Đề thi bản nháp · {d.CreationTime:dd/MM/yyyy}", action = "Xem đề", url = Url.Action("Detail", "Exams", new { id = d.Id }) });
        foreach (var s in (await _sessions.GetList("Active")).Take(3))
            items.Add(new { title = s.Name, meta = $"Đang hoạt động · {s.StartAt:dd/MM/yyyy}", action = "Xem ca", url = Url.Action("Index", "ExamSessions", new { id = s.Id }) });
        return Json(new { items });
    }
}

using System;
using System.Threading.Tasks;
using Abp.AspNetCore.Mvc.Authorization;
using Microsoft.AspNetCore.Mvc;
using TOEIC.Controllers;
using TOEIC.Toeic;

namespace TOEIC.Web.Controllers;

[AbpMvcAuthorize]
public class ResultsController : TOEICControllerBase
{
    private readonly IStatsAppService _stats;
    private readonly IExamAppService _exams;
    private readonly IExamSessionAppService _sessions;
    public ResultsController(IStatsAppService stats, IExamAppService exams, IExamSessionAppService sessions) { _stats = stats; _exams = exams; _sessions = sessions; }

    public async Task<ActionResult> Index(long? examId, long? sessionId, DateTime? from, DateTime? to)
    {
        from ??= DateTime.Now.Date.AddDays(-6); to ??= DateTime.Now.Date;
        ViewBag.Exams = (await _exams.GetList(new GetExamsInput { PageSize = 100 })).Items;
        ViewBag.Sessions = await _sessions.GetList(null);
        ViewBag.ExamId = examId; ViewBag.SessionId = sessionId; ViewBag.From = from; ViewBag.To = to;
        var input = new StatsInput { ExamId = examId, SessionId = sessionId, From = from, To = to };
        ViewBag.AttemptResults = await _stats.GetAttemptResults(input);
        return View(await _stats.GetStats(input));
    }
}

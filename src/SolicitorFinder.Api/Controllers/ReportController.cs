using Microsoft.AspNetCore.Mvc;
using SolicitorFinder.Core.Reporting;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Controllers;

[ApiController]
[Route("api/report")]
public class ReportController(ISolicitorRepository solicitors, IScanRunRepository scanRuns) : ControllerBase
{
    [HttpGet]
    public async Task<Report> Get(CancellationToken cancellationToken)
    {
        var newCutoff = await scanRuns.GetNewSolicitorCutoffAsync(cancellationToken);
        var offices = await solicitors.FindAsync(new SolicitorQuery(), cancellationToken);

        return ReportBuilder.Build(offices, newCutoff);
    }
}

using System.Text;
using Microsoft.AspNetCore.Mvc;
using SolicitorFinder.Api.Contracts;
using SolicitorFinder.Api.Services;
using SolicitorFinder.Core.Repositories;

namespace SolicitorFinder.Api.Controllers;

[ApiController]
[Route("api/solicitors")]
public class SolicitorsController(ISolicitorRepository solicitors, IScanRunRepository scanRuns) : ControllerBase
{
    [HttpGet]
    public async Task<PagedResult<SolicitorDto>> Search(
        [FromQuery] SolicitorSearchRequest request, CancellationToken cancellationToken)
    {
        var newCutoff = await scanRuns.GetNewSolicitorCutoffAsync(cancellationToken);

        if (NothingCanBeNew(request, newCutoff))
        {
            return new PagedResult<SolicitorDto>([], 0, request.Page, request.PageSize);
        }

        var page = await solicitors.SearchAsync(
            request.ToQuery(newCutoff), request.Page, request.PageSize, cancellationToken);

        var items = page.Items.Select(solicitor => SolicitorDto.From(solicitor, newCutoff)).ToList();
        return new PagedResult<SolicitorDto>(items, page.Total, page.Page, page.PageSize);
    }

    [HttpGet("export")]
    public async Task<FileContentResult> Export(
        [FromQuery] SolicitorSearchRequest request, CancellationToken cancellationToken)
    {
        var newCutoff = await scanRuns.GetNewSolicitorCutoffAsync(cancellationToken);

        var matches = NothingCanBeNew(request, newCutoff)
            ? []
            : await solicitors.FindAsync(request.ToQuery(newCutoff), cancellationToken);

        var csv = SolicitorCsvWriter.Write(matches.Select(solicitor => SolicitorDto.From(solicitor, newCutoff)));

        // The byte-order mark tells Excel the file is UTF-8, so names with accents display correctly.
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(bytes, "text/csv", $"solicitors-{DateTime.UtcNow:yyyy-MM-dd}.csv");
    }

    /// <summary>"New only" was asked for, but there is no earlier scan to compare against.</summary>
    private static bool NothingCanBeNew(SolicitorSearchRequest request, DateTime? newCutoff) =>
        request.NewOnly && newCutoff is null;
}

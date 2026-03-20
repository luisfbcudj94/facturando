using Facturando.Application.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Facturando.Api.Controllers;

[ApiController]
[Route("api/invoices")]
public sealed class InvoicesController(IInvoiceService invoiceService) : ControllerBase
{
    [HttpPost("issue")]
    [ProducesResponseType(typeof(IssueInvoiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Issue([FromBody] IssueInvoiceRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var response = await invoiceService.IssueAsync(request, cancellationToken);
            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("status/{trackId}")]
    [ProducesResponseType(typeof(DianStatusResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetStatus([FromRoute] string trackId, CancellationToken cancellationToken)
    {
        var response = await invoiceService.GetStatusAsync(trackId, cancellationToken);
        return Ok(response);
    }
}

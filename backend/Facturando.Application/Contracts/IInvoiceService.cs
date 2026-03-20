namespace Facturando.Application.Contracts;

public interface IInvoiceService
{
    Task<IssueInvoiceResponse> IssueAsync(IssueInvoiceRequest request, CancellationToken cancellationToken);
    Task<DianStatusResult> GetStatusAsync(string trackId, CancellationToken cancellationToken);
}

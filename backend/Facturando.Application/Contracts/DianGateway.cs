namespace Facturando.Application.Contracts;

public interface IDianGateway
{
    Task<DianSubmissionResult> SendInvoiceAsync(DianSubmissionRequest request, CancellationToken cancellationToken);
    Task<DianStatusResult> GetStatusAsync(string trackId, CancellationToken cancellationToken);
}

public sealed record DianSubmissionRequest(
    string FileName,
    string ZipBase64,
    string? TestSetId,
    string ClientReference);

public sealed record DianSubmissionResult(
    bool IsSuccess,
    string TrackId,
    string StatusCode,
    string StatusDescription,
    string RawResponse,
    string Mode);

public sealed record DianStatusResult(
    bool IsSuccess,
    string TrackId,
    string StatusCode,
    string StatusDescription,
    string RawResponse,
    string Mode);

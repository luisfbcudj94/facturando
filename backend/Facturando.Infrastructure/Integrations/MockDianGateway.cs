using Facturando.Application.Contracts;
using Facturando.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Facturando.Infrastructure.Integrations;

public sealed class MockDianGateway(IOptions<DianOptions> options) : IDianGateway
{
    private readonly DianOptions _options = options.Value;

    public async Task<DianSubmissionResult> SendInvoiceAsync(DianSubmissionRequest request, CancellationToken cancellationToken)
    {
        await Task.Delay(_options.MockLatencyMs, cancellationToken);

        var trackId = $"MOCK-{DateTimeOffset.UtcNow:yyyyMMddHHmmssfff}";
        return new DianSubmissionResult(
            IsSuccess: true,
            TrackId: trackId,
            StatusCode: "00",
            StatusDescription: "Aceptado en simulación local (mock)",
            RawResponse: "{\"mock\":true,\"message\":\"Factura recibida\"}",
            Mode: "Mock");
    }

    public async Task<DianStatusResult> GetStatusAsync(string trackId, CancellationToken cancellationToken)
    {
        await Task.Delay(_options.MockLatencyMs, cancellationToken);

        return new DianStatusResult(
            IsSuccess: true,
            TrackId: trackId,
            StatusCode: "00",
            StatusDescription: "Documento validado (mock)",
            RawResponse: "{\"mock\":true,\"status\":\"validated\"}",
            Mode: "Mock");
    }
}

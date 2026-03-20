using System.Text;
using System.Xml.Linq;
using Facturando.Application.Contracts;
using Facturando.Infrastructure.Options;
using Microsoft.Extensions.Options;

namespace Facturando.Infrastructure.Integrations;

public sealed class SoapDianGateway(IHttpClientFactory httpClientFactory, IOptions<DianOptions> options) : IDianGateway
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly DianOptions _options = options.Value;

    public async Task<DianSubmissionResult> SendInvoiceAsync(DianSubmissionRequest request, CancellationToken cancellationToken)
    {
        var mode = ResolveMode();
        var serviceUrl = ResolveServiceUrl();
        var soapEnvelope = BuildSendBillSyncEnvelope(request);

        using var response = await SendSoapRequestAsync(serviceUrl, soapEnvelope, cancellationToken);
        var raw = await response.Content.ReadAsStringAsync(cancellationToken);

        var parsed = ParseSoapResponse(raw, "SendBillSyncResult");
        return new DianSubmissionResult(
            IsSuccess: response.IsSuccessStatusCode,
            TrackId: parsed.trackId,
            StatusCode: parsed.statusCode,
            StatusDescription: parsed.statusDescription,
            RawResponse: raw,
            Mode: mode);
    }

    public async Task<DianStatusResult> GetStatusAsync(string trackId, CancellationToken cancellationToken)
    {
        var mode = ResolveMode();
        var serviceUrl = ResolveServiceUrl();
        var soapEnvelope = BuildGetStatusEnvelope(trackId);

        using var response = await SendSoapRequestAsync(serviceUrl, soapEnvelope, cancellationToken);
        var raw = await response.Content.ReadAsStringAsync(cancellationToken);

        var parsed = ParseSoapResponse(raw, "GetStatusResult");
        return new DianStatusResult(
            IsSuccess: response.IsSuccessStatusCode,
            TrackId: trackId,
            StatusCode: parsed.statusCode,
            StatusDescription: parsed.statusDescription,
            RawResponse: raw,
            Mode: mode);
    }

    private async Task<HttpResponseMessage> SendSoapRequestAsync(string url, string envelope, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, url)
        {
            Content = new StringContent(envelope, Encoding.UTF8, "application/soap+xml")
        };

        var client = _httpClientFactory.CreateClient(nameof(SoapDianGateway));
        return await client.SendAsync(request, cancellationToken);
    }

    private static string BuildSendBillSyncEnvelope(DianSubmissionRequest request)
    {
        XNamespace soap = "http://www.w3.org/2003/05/soap-envelope";
        XNamespace tem = "http://tempuri.org/";

        var document = new XDocument(
            new XElement(soap + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soap", soap.NamespaceName),
                new XAttribute(XNamespace.Xmlns + "tem", tem.NamespaceName),
                new XElement(soap + "Body",
                    new XElement(tem + "SendBillSync",
                        new XElement(tem + "fileName", request.FileName),
                        new XElement(tem + "contentFile", request.ZipBase64)))));

        return document.ToString(SaveOptions.DisableFormatting);
    }

    private static string BuildGetStatusEnvelope(string trackId)
    {
        XNamespace soap = "http://www.w3.org/2003/05/soap-envelope";
        XNamespace tem = "http://tempuri.org/";

        var document = new XDocument(
            new XElement(soap + "Envelope",
                new XAttribute(XNamespace.Xmlns + "soap", soap.NamespaceName),
                new XAttribute(XNamespace.Xmlns + "tem", tem.NamespaceName),
                new XElement(soap + "Body",
                    new XElement(tem + "GetStatus",
                        new XElement(tem + "trackId", trackId)))));

        return document.ToString(SaveOptions.DisableFormatting);
    }

    private static (string trackId, string statusCode, string statusDescription) ParseSoapResponse(string responseXml, string resultElementName)
    {
        try
        {
            var doc = XDocument.Parse(responseXml);
            var result = doc.Descendants().FirstOrDefault(x => x.Name.LocalName == resultElementName);
            if (result is null)
            {
                return (string.Empty, "SOAP_UNKNOWN", "No se encontró nodo de resultado esperado en la respuesta SOAP.");
            }

            var statusCode = result.Descendants().FirstOrDefault(x => x.Name.LocalName is "StatusCode" or "statusCode")?.Value ?? "SOAP_OK";
            var statusDescription = result.Descendants().FirstOrDefault(x => x.Name.LocalName is "StatusDescription" or "statusDescription")?.Value
                ?? "Respuesta recibida desde DIAN";
            var trackId = result.Descendants().FirstOrDefault(x => x.Name.LocalName is "XmlDocumentKey" or "ZipKey" or "TrackId" or "trackId")?.Value
                ?? string.Empty;

            return (trackId, statusCode, statusDescription);
        }
        catch
        {
            return (string.Empty, "SOAP_PARSE_ERROR", "No fue posible parsear la respuesta SOAP de DIAN.");
        }
    }

    private string ResolveServiceUrl()
        => ResolveMode() == "Produccion"
            ? _options.ProduccionServiceUrl
            : _options.HabilitacionServiceUrl;

    private string ResolveMode()
        => _options.Mode.Equals("Produccion", StringComparison.OrdinalIgnoreCase)
            ? "Produccion"
            : "Habilitacion";
}

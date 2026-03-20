using System.IO.Compression;
using System.Text;
using System.Xml.Linq;
using Facturando.Application.Contracts;
using Facturando.Domain.Entities;

namespace Facturando.Application.Services;

public sealed class InvoiceService(IDianGateway dianGateway) : IInvoiceService
{
    public async Task<IssueInvoiceResponse> IssueAsync(IssueInvoiceRequest request, CancellationToken cancellationToken)
    {
        ValidateRequest(request);

        var invoice = new InvoiceDraft(
            request.Prefix,
            request.Number,
            request.IssuedAt ?? DateTimeOffset.UtcNow,
            request.Seller.ToDomain(),
            request.Buyer.ToDomain(),
            request.Items.Select(i => i.ToDomain()).ToArray(),
            request.Currency);

        var xml = BuildSimpleInvoiceXml(invoice);
        var unsignedZipBase64 = BuildZipBase64($"{invoice.DocumentKey}.xml", xml);
        var payloadZip = string.IsNullOrWhiteSpace(request.SignedZipBase64)
            ? unsignedZipBase64
            : request.SignedZipBase64;

        var result = await dianGateway.SendInvoiceAsync(
            new DianSubmissionRequest(
                FileName: $"{invoice.DocumentKey}.zip",
                ZipBase64: payloadZip,
                TestSetId: request.TestSetId,
                ClientReference: request.ClientReference),
            cancellationToken);

        var warning = string.IsNullOrWhiteSpace(request.SignedZipBase64)
            ? "Se envió un ZIP generado por la API (sin firma XAdES). Para DIAN real debes enviar SignedZipBase64 firmado conforme al anexo técnico."
            : string.Empty;

        return new IssueInvoiceResponse(
            result.IsSuccess,
            result.TrackId,
            result.StatusCode,
            result.StatusDescription,
            result.Mode,
            xml,
            unsignedZipBase64,
            warning,
            result.RawResponse);
    }

    public Task<DianStatusResult> GetStatusAsync(string trackId, CancellationToken cancellationToken)
        => dianGateway.GetStatusAsync(trackId, cancellationToken);

    private static void ValidateRequest(IssueInvoiceRequest request)
    {
        if (request.Items.Count == 0)
        {
            throw new ArgumentException("La factura debe tener al menos un ítem.");
        }

        if (string.IsNullOrWhiteSpace(request.Prefix) || string.IsNullOrWhiteSpace(request.Number))
        {
            throw new ArgumentException("Prefix y Number son obligatorios.");
        }

        if (string.IsNullOrWhiteSpace(request.ClientReference))
        {
            throw new ArgumentException("ClientReference es obligatorio.");
        }
    }

    private static string BuildSimpleInvoiceXml(InvoiceDraft invoice)
    {
        XNamespace fe = "urn:facturando:simple:invoice:1";

        var xml = new XDocument(
            new XElement(fe + "Invoice",
                new XElement(fe + "ID", invoice.DocumentKey),
                new XElement(fe + "IssueDate", invoice.IssuedAt.ToString("yyyy-MM-dd")),
                new XElement(fe + "IssueTime", invoice.IssuedAt.ToString("HH:mm:sszzz")),
                new XElement(fe + "Currency", invoice.Currency),
                new XElement(fe + "Seller",
                    new XElement(fe + "DocumentType", invoice.Seller.DocumentType),
                    new XElement(fe + "DocumentNumber", invoice.Seller.DocumentNumber),
                    new XElement(fe + "Name", invoice.Seller.Name),
                    new XElement(fe + "Email", invoice.Seller.Email),
                    new XElement(fe + "Address", invoice.Seller.Address),
                    new XElement(fe + "City", invoice.Seller.City),
                    new XElement(fe + "CountryCode", invoice.Seller.CountryCode)),
                new XElement(fe + "Buyer",
                    new XElement(fe + "DocumentType", invoice.Buyer.DocumentType),
                    new XElement(fe + "DocumentNumber", invoice.Buyer.DocumentNumber),
                    new XElement(fe + "Name", invoice.Buyer.Name),
                    new XElement(fe + "Email", invoice.Buyer.Email),
                    new XElement(fe + "Address", invoice.Buyer.Address),
                    new XElement(fe + "City", invoice.Buyer.City),
                    new XElement(fe + "CountryCode", invoice.Buyer.CountryCode)),
                new XElement(fe + "Items",
                    invoice.Items.Select(item =>
                        new XElement(fe + "Item",
                            new XElement(fe + "Code", item.Code),
                            new XElement(fe + "Description", item.Description),
                            new XElement(fe + "Quantity", item.Quantity),
                            new XElement(fe + "UnitPrice", item.UnitPrice),
                            new XElement(fe + "TaxPercent", item.TaxPercent),
                            new XElement(fe + "LineSubtotal", item.Subtotal),
                            new XElement(fe + "LineTax", item.TaxAmount),
                            new XElement(fe + "LineTotal", item.Total)))),
                new XElement(fe + "Totals",
                    new XElement(fe + "Subtotal", invoice.Subtotal),
                    new XElement(fe + "TaxTotal", invoice.TaxTotal),
                    new XElement(fe + "GrandTotal", invoice.GrandTotal))));

        return xml.ToString(SaveOptions.DisableFormatting);
    }

    private static string BuildZipBase64(string fileName, string xmlContent)
    {
        using var output = new MemoryStream();
        using (var archive = new ZipArchive(output, ZipArchiveMode.Create, leaveOpen: true))
        {
            var entry = archive.CreateEntry(fileName, CompressionLevel.Optimal);
            using var entryStream = entry.Open();
            using var writer = new StreamWriter(entryStream, Encoding.UTF8);
            writer.Write(xmlContent);
        }

        return Convert.ToBase64String(output.ToArray());
    }
}

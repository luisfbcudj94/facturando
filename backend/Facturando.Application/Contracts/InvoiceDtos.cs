using Facturando.Domain.Entities;

namespace Facturando.Application.Contracts;

public sealed record IssueInvoiceRequest(
    string Prefix,
    string Number,
    DateTimeOffset? IssuedAt,
    PartyDto Seller,
    PartyDto Buyer,
    IReadOnlyCollection<InvoiceItemDto> Items,
    string Currency,
    string? SignedZipBase64,
    string? TestSetId,
    string ClientReference);

public sealed record PartyDto(
    string DocumentType,
    string DocumentNumber,
    string Name,
    string Email,
    string Address,
    string City,
    string CountryCode)
{
    public Party ToDomain() => new(
        DocumentType,
        DocumentNumber,
        Name,
        Email,
        Address,
        City,
        CountryCode);
}

public sealed record InvoiceItemDto(
    string Code,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxPercent)
{
    public InvoiceItem ToDomain() => new(Code, Description, Quantity, UnitPrice, TaxPercent);
}

public sealed record IssueInvoiceResponse(
    bool IsSuccess,
    string TrackId,
    string StatusCode,
    string StatusDescription,
    string Mode,
    string GeneratedXml,
    string GeneratedZipBase64,
    string Warning,
    string RawResponse);

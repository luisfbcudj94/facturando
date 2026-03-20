namespace Facturando.Domain.Entities;

public sealed record Party(
    string DocumentType,
    string DocumentNumber,
    string Name,
    string Email,
    string Address,
    string City,
    string CountryCode);

public sealed record InvoiceItem(
    string Code,
    string Description,
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxPercent)
{
    public decimal Subtotal => Quantity * UnitPrice;
    public decimal TaxAmount => Subtotal * (TaxPercent / 100m);
    public decimal Total => Subtotal + TaxAmount;
}

public sealed record InvoiceDraft(
    string Prefix,
    string Number,
    DateTimeOffset IssuedAt,
    Party Seller,
    Party Buyer,
    IReadOnlyCollection<InvoiceItem> Items,
    string Currency)
{
    public decimal Subtotal => Items.Sum(i => i.Subtotal);
    public decimal TaxTotal => Items.Sum(i => i.TaxAmount);
    public decimal GrandTotal => Subtotal + TaxTotal;

    public string DocumentKey => $"{Prefix}{Number}";
}

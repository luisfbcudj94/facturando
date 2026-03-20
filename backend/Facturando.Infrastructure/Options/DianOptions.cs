namespace Facturando.Infrastructure.Options;

public sealed class DianOptions
{
    public const string SectionName = "Dian";

    public string Mode { get; set; } = "Mock";
    public string HabilitacionServiceUrl { get; set; } = "https://vpfe-hab.dian.gov.co/WcfDianCustomerServices.svc";
    public string ProduccionServiceUrl { get; set; } = "https://vpfe.dian.gov.co/WcfDianCustomerServices.svc";
    public int MockLatencyMs { get; set; } = 350;
}

using U202222275.Platform.Dealership.Domain.Model.ValueObjects;
using U202222275.Platform.Shared.Domain.Model.Entities;
using U202222275.Platform.Shared.Domain.Model.ValueObjects;

namespace U202222275.Platform.Dealership.Domain.Model.Aggregates;

/// <summary>
/// Represents a Dealer aggregate root in the Napoleon system.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public partial class Dealer : IAuditableEntity
{
    public int Id { get; private set; }
    public NapoleonDealerId DealerId { get; private set; }
    public DealerContactName ContactName { get; private set; }
    public PhoneNumber ContactPhone { get; private set; }
    public EmailAddress ContactEmail { get; private set; }
    public string CompanyName { get; private set; }
    public string City { get; private set; }
    public string? ProvinceOrState { get; private set; }
    public string CountryOrRegion { get; private set; }

    // IAuditableEntity implementation
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }

    protected Dealer() { }

    public Dealer(
        NapoleonDealerId dealerId,
        DealerContactName contactName,
        PhoneNumber contactPhone,
        EmailAddress contactEmail,
        string companyName,
        string city,
        string? provinceOrState,
        string countryOrRegion)
    {
        DealerId = dealerId;
        ContactName = contactName;
        ContactPhone = contactPhone;
        ContactEmail = contactEmail;
        CompanyName = companyName;
        City = city;
        ProvinceOrState = provinceOrState;
        CountryOrRegion = countryOrRegion;
    }
}
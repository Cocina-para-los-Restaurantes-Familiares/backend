using Microsoft.EntityFrameworkCore;
using U202222275.Platform.Dealership.Domain.Model.Aggregates;

namespace U202222275.Platform.Dealership.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

/// <summary>
/// Extension methods for configuring the Dealership context.
/// </summary>
/// <remarks>
/// Author: Guillermo Howard Robles - u202222275
/// </remarks>
public static class ModelBuilderExtensions
{
    public static void ApplyDealershipConfiguration(this ModelBuilder builder)
    {
        builder.Entity<Dealer>(dealer =>
        {
            dealer.ToTable("Dealers", "Napoleon");
            dealer.HasKey(d => d.Id);
            dealer.Property(d => d.Id)
                .IsRequired()
                .ValueGeneratedOnAdd();

            // NapoleonDealerId (Owned Type)
            dealer.OwnsOne(d => d.DealerId, id =>
            {
                id.WithOwner().HasForeignKey("Id");
                id.Property(i => i.Value)
                    .HasColumnName("DealerId")
                    .IsRequired();
            });

            // DealerContactName (Owned Type)
            dealer.OwnsOne(d => d.ContactName, name =>
            {
                name.WithOwner().HasForeignKey("Id");
                name.Property(n => n.FirstName)
                    .HasColumnName("RepresentativeFirstName")
                    .HasMaxLength(100)
                    .IsRequired();
                name.Property(n => n.LastName)
                    .HasColumnName("RepresentativeLastName")
                    .HasMaxLength(100)
                    .IsRequired();
            });

            // ContactPhone (Owned Type)
            dealer.OwnsOne(d => d.ContactPhone, phone =>
            {
                phone.WithOwner().HasForeignKey("Id");
                phone.Property(p => p.Value)
                    .HasColumnName("ContactPhone")
                    .HasMaxLength(20)
                    .IsRequired();
            });

            // ContactEmail (Owned Type)
            dealer.OwnsOne(d => d.ContactEmail, email =>
            {
                email.WithOwner().HasForeignKey("Id");
                email.Property(e => e.Value)
                    .HasColumnName("ContactEmail")
                    .HasMaxLength(100)
                    .IsRequired();
            });

            // CompanyName
            dealer.Property(d => d.CompanyName)
                .HasColumnName("CompanyName")
                .HasMaxLength(200)
                .IsRequired();

            // City
            dealer.Property(d => d.City)
                .HasColumnName("City")
                .HasMaxLength(100)
                .IsRequired();

            // ProvinceOrState (optional)
            dealer.Property(d => d.ProvinceOrState)
                .HasColumnName("ProvinceOrState")
                .HasMaxLength(100);

            // CountryOrRegion
            dealer.Property(d => d.CountryOrRegion)
                .HasColumnName("CountryOrRegion")
                .HasMaxLength(100)
                .IsRequired();

            // Audit fields
            dealer.Property(d => d.CreatedAt)
                .HasColumnName("CreatedAt")
                .IsRequired();
            dealer.Property(d => d.UpdatedAt)
                .HasColumnName("UpdatedAt");
            
        });
    }
}
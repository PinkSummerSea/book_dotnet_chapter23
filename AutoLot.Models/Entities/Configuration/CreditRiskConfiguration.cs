using System;

namespace AutoLot.Models.Entities.Configuration;

public class CreditRiskConfiguration : IEntityTypeConfiguration<CreditRisk>
{
    public void Configure(EntityTypeBuilder<CreditRisk> builder)
    {
        builder.HasOne(c => c.CustomerNavigation)
            .WithMany(c => c.CreditRisks)
            .HasConstraintName("FK_CreditRisks_Customers");
        builder.OwnsOne(c => c.PersonInformation, pd =>
        {
            pd.Property<string>(nameof(Person.FirstName))
                .HasColumnName(nameof(Person.FirstName))
                .HasColumnType("nvarchar(50)");
            pd.Property<string>(nameof(Person.LastName))
                .HasColumnName(nameof(Person.LastName))
                .HasColumnType("nvarchar(50)");
            pd.Property(p => p.FullName)
            .HasColumnName(nameof(Person.FullName))
            .HasComputedColumnSql("[LastName] + ', ' + [FirstName]");
        });
        builder.Navigation(c => c.PersonInformation).IsRequired(true);
    }
}

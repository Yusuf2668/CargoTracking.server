using CargoTracking.server.Domain.Cargos;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CargoTracking.server.Infrastructure.Configurations;

internal sealed class CargoConfiguration : IEntityTypeConfiguration<Cargo>
{
    public void Configure(EntityTypeBuilder<Cargo> builder)
    {
        builder.OwnsOne(p => p.Sender, builder =>
        {
            builder.Property(p => p.Name).HasColumnType("varchar(50)");
            builder.Property(p => p.Surname).HasColumnType("varchar(50)");
        });
        builder.OwnsOne(p => p.Receiver);
        builder.OwnsOne(p => p.DeliveryAddress);
        builder.OwnsOne(p => p.CargoInformation, builder =>
        {
            builder
            .Property(p => p.CargoType)
            .HasConversion(t => t.Value, value => CargoTypeEnum.FromValue(value));
        });
        builder
            .Property(p => p.cargoSituationEnum)
            .HasConversion(t => t.Value, value => CargoSituationEnum.FromValue(value));
    }
}


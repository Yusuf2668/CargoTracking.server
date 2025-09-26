using CargoTracking.server.Domain.Abstractions;
namespace CargoTracking.server.Domain.Cargos;

public sealed class Cargo : Entity
{
    public Person Sender { get; set; } = default!;
    public Person Receiver { get; set; } = default!;
    public Address DeliveryAddress { get; set; } = default!;
    public CargoInformation CargoInformation { get; set; } = default!;
    public CargoSituationEnum cargoSituationEnum { get; set; } = default!;
}

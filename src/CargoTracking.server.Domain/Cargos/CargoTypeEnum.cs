using Ardalis.SmartEnum;
namespace CargoTracking.server.Domain.Cargos;

public sealed class CargoTypeEnum : SmartEnum<CargoTypeEnum>
{
    public static CargoTypeEnum Packet = new("Paket", 0);
    public static CargoTypeEnum Letter = new("Zarf", 1);
    public static CargoTypeEnum Box = new("Koli", 2);
    public CargoTypeEnum(string name, int value) : base(name, value)
    {
    }
}
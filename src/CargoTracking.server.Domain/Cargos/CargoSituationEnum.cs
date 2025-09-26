using Ardalis.SmartEnum;
namespace CargoTracking.server.Domain.Cargos;

public sealed class CargoSituationEnum : SmartEnum<CargoSituationEnum>
{
    public static CargoSituationEnum Waiting = new("Bekliyor", 0);
    public static CargoSituationEnum DeliveredToCar = new("Araca Teslim edildi", 1);
    public static CargoSituationEnum OnTheTrack = new("Yola Çıktı", 2);
    public static CargoSituationEnum ReachedTheDeliveryBranch = new("Teslim Şubesine Ulaştı", 3);
    public static CargoSituationEnum OnTheTrackForDelivery = new("Teslim için yola çıktı", 4);
    public static CargoSituationEnum WasDelivered = new("Teslim edildi", 5);
    public static CargoSituationEnum NoBodyHome = new("Adreste kimse bulunamadı", 6);
    public static CargoSituationEnum Canceled = new("İptal edildi", 7);
    public CargoSituationEnum(string name, int value) : base(name, value)
    {
    }
}

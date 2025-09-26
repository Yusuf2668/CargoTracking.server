namespace CargoTracking.server.Domain.Cargos;

public sealed record CargoInformation(
    CargoTypeEnum CargoType,
    int Weight
    );

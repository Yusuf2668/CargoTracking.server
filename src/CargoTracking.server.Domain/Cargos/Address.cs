namespace CargoTracking.server.Domain.Cargos;

public sealed record Address(
    string City,
    string Town,
    string NeighborHood,
    string Street,
    string FullAdress
    );

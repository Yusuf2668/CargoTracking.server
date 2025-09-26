namespace CargoTracking.server.Domain.Cargos;

public sealed record Person
(
    string Name,
    string Surname,
    string NationalId,
    string Email,
    string PhoneNumber
);

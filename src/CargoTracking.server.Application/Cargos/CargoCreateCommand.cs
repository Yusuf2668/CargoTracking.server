
using CargoTracking.server.Domain.Cargos;

using FluentValidation;

using GenericRepository;

using Mapster;

using MediatR;

using TS.Result;

namespace CargoTracking.server.Application.Cargos;

public sealed record CargoCreateCommand(
    Person Sender,
    Person Receiver,
    Address DeliveryAddress,
    CargoInformationDto CargoInformation
    ) : IRequest<Result<string>>;

public sealed record CargoInformationDto
(
    int CargoInformationValue,
    int weight
    );

public sealed class CargoCreateCommandValidator : AbstractValidator<CargoCreateCommand>
{
    public CargoCreateCommandValidator()
    {
        RuleFor(p => p.Sender.Name).NotEmpty().WithMessage("Geçerli bir gönderen adı girin");
        RuleFor(p => p.Sender.Surname).NotEmpty().WithMessage("Geçerli bir gönderen soyadı girin");
        RuleFor(p => p.Receiver.Name).NotEmpty().WithMessage("Geçerli bir alıcı adı girin");
        RuleFor(p => p.Receiver.Surname).NotEmpty().WithMessage("Geçerli bir alıcı soyadı girin");
        RuleFor(p => p.DeliveryAddress.FullAdress).NotEmpty().WithMessage("Geçerli bir alıcı adresi girin");
        RuleFor(p => p.DeliveryAddress.City).NotEmpty().WithMessage("Geçerli bir şehir girin");
        RuleFor(p => p.DeliveryAddress.Town).NotEmpty().WithMessage("Geçerli bir ilçe girin");
        RuleFor(p => p.DeliveryAddress.NeighborHood).NotEmpty().WithMessage("Geçerli bir mahalle girin");
        RuleFor(p => p.CargoInformation.CargoInformationValue)
            .GreaterThan(0).WithMessage("Geçerli bir kargo tipi seçin girin")
            .LessThan(CargoTypeEnum.List.Count()).WithMessage("Geçerli bir kargo tipi seçin girin");
    }
}

internal sealed class CargorCreateCommandHandler(ICargoRepository cargoRepository, IUnitOfWork unitOfWork) : IRequestHandler<CargoCreateCommand, Result<string>>
{
    public async Task<Result<string>> Handle(CargoCreateCommand request, CancellationToken cancellationToken)
    {
        Cargo cargo = request.Adapt<Cargo>();
        CargoInformation cargoInformation = new(
             CargoTypeEnum.FromValue(request.CargoInformation.CargoInformationValue),
             request.CargoInformation.weight
            );
        cargo.CargoInformation = cargoInformation;
        cargo.cargoSituationEnum = CargoSituationEnum.Waiting;
        cargoRepository.Add(cargo);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return "Kargo başarıyla kaydedildi.";
    }
}

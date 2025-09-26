
using System.Collections;
using System.Linq.Expressions;
using System.Security.Cryptography.X509Certificates;

using CargoTracking.server.Domain.Abstractions;
using CargoTracking.server.Domain.Cargos;
using CargoTracking.server.Domain.Users;

using MediatR;

using Microsoft.AspNetCore.Identity;

namespace CargoTracking.server.Application.Cargos;
public sealed record CargoGetAllQuery() : IRequest<IQueryable<CargoGetAllQueryResponse>>;


public sealed class CargoGetAllQueryResponse : EntityDto
{
    public string SenderFullName { get; set; } = default!;
    public string ReceiverFullName { get; set; } = default!;
    public string DeliveryAddressCity { get; set; } = default!;
    public string DeliveryAddressTown { get; set; } = default!;
    public string CargoTypeName { get; set; } = default!;
    public int Weight { get; set; }
    public string CargoStuationName { get; set; } = default!;
}

internal sealed class CargoGetAllQueryHandler(ICargoRepository cargoRepository, UserManager<AppUser> userManager) : IRequestHandler<CargoGetAllQuery,
        IQueryable<CargoGetAllQueryResponse>>
{
    public Task<IQueryable<CargoGetAllQueryResponse>> Handle(CargoGetAllQuery request, CancellationToken cancellationToken)
    {
        var response = (from entity in cargoRepository.GetAll()
                        join create_user in userManager.Users.AsQueryable() on entity.CreateUserId equals create_user.Id
                        join update_user in userManager.Users.AsQueryable() on entity.CreateUserId equals update_user.Id into update_user
                        from update_users in update_user.DefaultIfEmpty()
                        select new CargoGetAllQueryResponse
                        {
                            ReceiverFullName = entity.Receiver.Name + " " + entity.Receiver.Surname,
                            SenderFullName = entity.Sender.Name + " " + entity.Sender.Surname,
                            Weight = entity.CargoInformation.Weight,
                            CargoTypeName = entity.CargoInformation.CargoType.Name,
                            DeliveryAddressCity = entity.DeliveryAddress.City,
                            DeliveryAddressTown = entity.DeliveryAddress.Town,
                            CargoStuationName = entity.cargoSituationEnum.Name,
                            CreateAt = entity.CreateAt,
                            DeleteAt = entity.DeleteAt,
                            Id = entity.Id,
                            IsDeleted = entity.IsDeleted,
                            UpdateAt = entity.UpdateAt,
                            CreateUserId = entity.CreateUserId,
                            CreateUserName = create_user.FirstName + " " + create_user.LastName + " (" + create_user.Email + ")",
                            UpdateUserId = entity.UpdateUserId,
                            UpdateUserName = entity.UpdateUserId == null ? null : update_users.FirstName + " " + update_users.LastName + " (" + update_users.Email + ")",
                        });
        return Task.FromResult(response);
    }
}

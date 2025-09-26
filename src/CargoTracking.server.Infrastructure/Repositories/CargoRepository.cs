using CargoTracking.server.Domain.Cargos;
using CargoTracking.server.Infrastructure.Context;

using GenericRepository;

namespace CargoTracking.server.Infrastructure.Repositories;
internal sealed class CargoRepository : Repository<Cargo, ApplicationDbContext>, ICargoRepository
{
    public CargoRepository(ApplicationDbContext context) : base(context)
    {
    }
}

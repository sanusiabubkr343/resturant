using Resturants.Domain.Entities;

namespace Resturants.Domain.Repositories;

public interface  IResturantsRepository
{
    Task<IEnumerable<Resturant>>  GetAllAsync(string ?  searchTerm = null);
    Task<Resturant?> GetByIdAsync(int id);

    Task<int> CreateAsync(Resturant resturant);
    Task DeleteResturantAsync(Resturant restuarnt);

    Task SaveChanges(Resturant resturant);

}
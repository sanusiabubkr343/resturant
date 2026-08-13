using Resturants.Domain.Entities;

namespace Resturants.Domain.Repositories;

public interface IDishesRepository
{
    Task<int> Create(Dish dish);
    Task<IEnumerable<Dish>> GetAll();

    Task<Dish?> GetByIdAsync(int id);

    Task DeleteDishAsync(Dish dish);
}
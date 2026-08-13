using Microsoft.EntityFrameworkCore;
using Resturants.API.Resturants.Infrastructure.Persistence;
using Resturants.Domain.Entities;
using Resturants.Domain.Repositories;

namespace Resturants.Infrastructure.Repositories;

public class DishesRepository(ResturantsDbContext dbContext):IDishesRepository
{
    public async Task<int> Create(Dish dish)
    {
        await dbContext.Dishes.AddAsync(dish);
        await dbContext.SaveChangesAsync();
        return dish.Id;
    }

    public async Task<IEnumerable<Dish>> GetAll()
    {
        return await dbContext.Dishes.ToListAsync();
    }

    public async Task<Dish?> GetByIdAsync(int id)
    {
        return await dbContext.Dishes.FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task DeleteDishAsync(Dish dish)
    {
         dbContext.Dishes.Remove(dish);
        await dbContext.SaveChangesAsync();
    }
}
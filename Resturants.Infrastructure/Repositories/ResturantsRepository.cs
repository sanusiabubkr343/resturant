using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Resturants.API.Resturants.Infrastructure.Persistence;
using Resturants.Domain.Entities;
using Resturants.Domain.Repositories;

namespace Resturants.Infrastructure.Repositories;

public class ResturantsRepository : IResturantsRepository
{
    private readonly ResturantsDbContext _dbContext;

    public ResturantsRepository(ResturantsDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task<IEnumerable<Resturant>> GetAllAsync(string? searchTerm = null)
    {

       var query = _dbContext.Resturants.AsQueryable();
       if (!string.IsNullOrEmpty(searchTerm))
       {
           query = query.Where(r => r.Name.Contains(searchTerm));
       }
      var resturantrs =  query.Include(r=>r.Dishes).ToListAsync();
      return await resturantrs;

    }

    public async Task<Resturant?> GetByIdAsync(int id)
    {
      return await _dbContext.Resturants.Include(r=>r.Dishes).
          FirstOrDefaultAsync(x => x.Id == id);
    }

    public async Task<int> CreateAsync(Resturant resturant)
    {
        var result = await _dbContext.Resturants.AddAsync(resturant);
        await _dbContext.SaveChangesAsync();
        return resturant.Id;
    }

    public async Task DeleteResturantAsync(Resturant restuarnt)
    {
        _dbContext.Resturants.Remove(restuarnt);
       await _dbContext.SaveChangesAsync();
    }

    public async Task SaveChanges(Resturant resturant)
    {
        await _dbContext.SaveChangesAsync();

    }


}
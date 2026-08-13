using Microsoft.AspNetCore.Identity;
using Resturants.API.Resturants.Infrastructure.Persistence;
using Resturants.Domain.Constants;
using Resturants.Domain.Entities;

namespace Resturants.Infrastructure.Seeders;

internal class ResturantSeeder(ResturantsDbContext dbContext):IResturantSeeder
{
    public async Task Seed()
    {
        if (await dbContext.Database.CanConnectAsync())
        {
            if (!dbContext.Resturants.Any())
            {
                var resturants = GetResturants();
                await dbContext.Resturants.AddRangeAsync(resturants);
                await dbContext.SaveChangesAsync();
            }
            if (!dbContext.Roles.Any())
            {
                var roles = GetRoles();
                await dbContext.Roles.AddRangeAsync(roles);
                await dbContext.SaveChangesAsync();

            }
        }
    }

    private IEnumerable<Resturant> GetResturants()
    {
        List<Resturant> resturants =
        [
            new Resturant()
            {
                Name = "Resturant1",
                Description = "Description1",
                ContactEmail = "sharc@gmail.com",
                ContactNumber = "0777777777",
                HasDelivery = true,
                Category = "Fast Food",
                Dishes =
                [
                    new()
                    {
                        Name = "Dish1",
                        Description = "Description1",
                        Price = 10.00M
                    },
                    new()
                    {
                        Name = "Dish2",
                        Description = "Description2",
                        Price = 20.00M
                    }
                ],
                Address = new()
                {
                    City = "London",
                    Street = "Street1",
                    PostalCode = "12345"
                }

            },
            new Resturant()
            {
                Name = "Resturant1",
                Description = "Description2",
                Category = "Fast Food",
                ContactEmail = "sh3c@gmail.com",
                ContactNumber = "0777777772",
                HasDelivery = true,
                Dishes = [],

                Address = new()
                {
                    City = "London",
                    Street = "Street1",
                    PostalCode = "12345"
                }
            }

        ];


     return resturants;
    }


    private IEnumerable<IdentityRole> GetRoles()
    {
        List<IdentityRole> roles =
        [
            new (UserRoles.User){NormalizedName= UserRoles.User.ToUpper()},
            new (UserRoles.Admin){NormalizedName= UserRoles.Admin.ToUpper()},
            new (UserRoles.Owner){NormalizedName= UserRoles.Owner.ToUpper()}

        ];

        return roles;
    }


}


using AutoMapper;
using Resturants.Application.Resturants.Commands.CreateResturant;
using Resturants.Application.Resturants.Commands.UpdateResturant;
using Resturants.Domain.Entities;

namespace Resturants.Application.Resturants.Dtos;

public class ResturantsProfile:Profile
{

    public ResturantsProfile()
    {
        CreateMap<CreateResturantCommand,Resturant>()
            .ForMember(d => d.Address,opt
                =>opt.MapFrom(s=>new Address
                {
                    City=s.City,
                    PostalCode=s.PostalCode,
                    Street=s.Street
                }));

        CreateMap<Resturant, ResturantDto>()
            .ForMember(d => d.City,
                o => o.MapFrom(s => s.Address.City))
            .ForMember(d => d.PostalCode,
                o => o.MapFrom(s => s.Address.PostalCode))
            .ForMember(d => d.Street,
                o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.Dishes,
                o => o.MapFrom(s => s.Dishes));

        CreateMap<UpdateResturantCommand,Resturant>().ForAllMembers(opts =>
            opts.Condition((src, dest, srcMember) => srcMember != null));
    }

}
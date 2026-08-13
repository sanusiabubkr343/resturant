using MediatR;
using Resturants.Application.Resturants.Dtos;

namespace Resturants.Application.Resturants.Queries.GetAllResturants;

public class GetAllResturantQuery:IRequest<IEnumerable<ResturantDto>>
{
  public string? SearchTerm { get; set; }
}
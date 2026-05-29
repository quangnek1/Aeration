using AerationSterilize.Application.Features.V1.Auth.Common;
using AutoMapper;

namespace AerationSterilize.Application.Mapper;
public class ServiceProfile : Profile
{
    public ServiceProfile()
    {
        CreateMap<Domain.Entities.Identity.AppUser, Command.RegisterCommand>()
            .ForMember(dest => dest.FullName,
            opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"))
            .ReverseMap();
    }
}

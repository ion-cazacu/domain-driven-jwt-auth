using AutoMapper;
using Web.Api.Core.Dtos.Identity;
using Web.Api.Infrastructure.Identity;

namespace Web.Api.Infrastructure.Mapping;

internal class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<AppUser, UserDto>()
            .ForMember(dest => dest.UserClaims, opt => opt.Ignore())
            .ForMember(dest => dest.RoleClaims, opt => opt.Ignore());
    }
}

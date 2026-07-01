using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;

namespace eCommerce.Core.Mappers;

public class ApplicationUserMappingToUserDtoProfile : Profile
{
    public ApplicationUserMappingToUserDtoProfile()
    {
        CreateMap<ApplicationUser, UserDTO>()
            .ForMember(dest=>dest.Email,opt=>opt.MapFrom(src=>src.Email))
            .ForMember(dest=>dest.UserID , opt =>opt.MapFrom(src=>src.UserID))
            .ForMember(des => des.PersonName, opt => opt.MapFrom(src => src.PersonName))
            .ForMember(des => des.Gender, opt => opt.MapFrom(src => src.Gender));

    }
}

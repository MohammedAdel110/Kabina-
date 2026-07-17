using AutoMapper;
using Kabina.Abstraction.DTOs;
using Kabina.Domain.Entities;

namespace Kabina.Services.Profiles;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(d => d.UserTypeCode, opt => opt.MapFrom(s => s.UserType.Code));
        
        CreateMap<CreateUserDto, User>()
            .ForMember(d => d.PasswordHash, opt => opt.Ignore())
            .ForMember(d => d.IsEmailVerified, opt => opt.MapFrom(s => false))
            .ForMember(d => d.IsActive, opt => opt.MapFrom(s => true))
            .ForMember(d => d.IsDeleted, opt => opt.MapFrom(s => false));

        CreateMap<UserPhoneNumber, UserPhoneNumberDto>();

        CreateMap<PickupRequest, PickupRequestDto>()
            .ForMember(d => d.StatusCode, opt => opt.MapFrom(s => s.PickupRequestStatus.Code));
            
        CreateMap<Job, JobDto>()
            .ForMember(d => d.StatusCode, opt => opt.MapFrom(s => s.JobStatus.Code));

        CreateMap<MaterialListing, MaterialListingDto>()
            .ForMember(d => d.StatusCode, opt => opt.MapFrom(s => s.ListingStatus.Code));
    }
}

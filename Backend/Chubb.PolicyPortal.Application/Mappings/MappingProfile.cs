using AutoMapper;
using Chubb.PolicyPortal.Application.DTOs;
using Chubb.PolicyPortal.Domain.Entities;

namespace Chubb.PolicyPortal.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Policy, PolicyDto>()
            .ForMember(dest => dest.PolicyHolderName, opt => opt.MapFrom(src => src.PolicyHolder != null ? $"{src.PolicyHolder.FirstName} {src.PolicyHolder.LastName}" : string.Empty));
            
        CreateMap<CreatePolicyDto, Policy>()
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => Domain.Enums.PolicyStatus.Pending)); // Default status on create

        CreateMap<UpdatePolicyDto, Policy>();
    }
}

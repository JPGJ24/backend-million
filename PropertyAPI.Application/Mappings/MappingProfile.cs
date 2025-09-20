using AutoMapper;
using PropertyAPI.Application.DTOs;
using PropertyAPI.Domain.Entities;

namespace PropertyAPI.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Property mappings
        CreateMap<Property, PropertyDto>()
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
            .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Details))
            .ForMember(dest => dest.Agent, opt => opt.MapFrom(src => src.Agent));
        
        CreateMap<CreatePropertyDto, Property>()
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
            .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Details))
            .ForMember(dest => dest.Agent, opt => opt.MapFrom(src => src.Agent));
        
        CreateMap<UpdatePropertyDto, Property>()
            .ForMember(dest => dest.Location, opt => opt.MapFrom(src => src.Location))
            .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.Details))
            .ForMember(dest => dest.Agent, opt => opt.MapFrom(src => src.Agent));

        // Location mappings
        CreateMap<Location, LocationDto>();
        CreateMap<LocationDto, Location>();

        // PropertyDetails mappings
        CreateMap<PropertyDetails, PropertyDetailsDto>();
        CreateMap<PropertyDetailsDto, PropertyDetails>();

        // Agent mappings
        CreateMap<Agent, AgentDto>();
        CreateMap<AgentDto, Agent>();

        // Owner mappings
        CreateMap<Owner, OwnerDto>();
        CreateMap<CreateOwnerDto, Owner>();
        CreateMap<UpdateOwnerDto, Owner>();

        // PropertyImage mappings
        CreateMap<PropertyImage, PropertyImageDto>();
        CreateMap<CreatePropertyImageDto, PropertyImage>();
        CreateMap<UpdatePropertyImageDto, PropertyImage>();

        // PropertyTrace mappings
        CreateMap<PropertyTrace, PropertyTraceDto>();
        CreateMap<CreatePropertyTraceDto, PropertyTrace>();
        CreateMap<UpdatePropertyTraceDto, PropertyTrace>();
    }
}

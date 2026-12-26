using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;

namespace CruxSuits.Services.Persons.Profiles;

public sealed class AddressTypeNameProfile : Profile
{
    public AddressTypeNameProfile()
    {
        CreateMap<AddressTypeNameRequest, AddressTypeName>(MemberList.Source)
            .ForMember(entity => entity.Id, options => options.Ignore())
            .ForMember(entity => entity.AddressTypeId, options => options.Ignore())
            .ForMember(entity => entity.AddressType, options => options.Ignore());
        CreateMap<UpdateAddressTypeNameRequest, AddressTypeName>(MemberList.Source)
            .ForMember(entity => entity.Id, options => options.Ignore())
            .ForMember(entity => entity.AddressTypeId, options => options.Ignore())
            .ForMember(entity => entity.LanguageId, options => options.Ignore())
            .ForMember(entity => entity.AddressType, options => options.Ignore());
        CreateMap<AddressTypeName, AddressTypeName>()
            .ForMember(entity => entity.AddressType, options => options.Ignore());
        CreateMap<AddressTypeName, AddressTypeNameResponse>();
    }
}

using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.Address;

namespace CruxSuits.Services.Persons.Profiles;

public sealed class AddressProfile : Profile
{
    public AddressProfile()
    {
        CreateMap<AddressRequest, Address>(MemberList.Source)
            .ForMember(address => address.Id, options => options.Ignore())
            .ForMember(address => address.PersonBaseId, options => options.Ignore())
            .ForMember(address => address.PersonBase, options => options.Ignore())
            .ForMember(address => address.AddressType, options => options.Ignore());
        CreateMap<UpdateAddressRequest, Address>(MemberList.Source).IncludeBase<AddressRequest, Address>();
        CreateMap<Address, AddressResponse>()
            .ForMember(response => response.LocalityName, options => options.Ignore());
    }
}

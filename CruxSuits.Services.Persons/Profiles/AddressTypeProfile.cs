using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.AddressType;

namespace CruxSuits.Services.Persons.Profiles;

public sealed class AddressTypeProfile : Profile
{
    public AddressTypeProfile()
    {
        string requestedLanguageId = null!;

        CreateMap<AddressTypeRequest, AddressType>(MemberList.Source);
        CreateMap<UpdateAddressTypeRequest, AddressType>(MemberList.Source)
            .ForMember(type => type.Id, options => options.Ignore());
        CreateMap<AddressType, AddressTypeResponse>()
            .ForMember(response => response.Name, options => options.MapFrom(source =>
                source.Names!
                    .Where(name => name.LanguageId == requestedLanguageId)
                    .Select(name => name.Name)
                    .FirstOrDefault()));
    }
}

using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.Organisation;

namespace CruxSuits.Services.Persons.Profiles;

public sealed class OrganisationProfile : Profile
{
    public OrganisationProfile()
    {
        CreateMap<OrganisationRequest, Organisation>(MemberList.Source);
        CreateMap<UpdateOrganisationRequest, Organisation>(MemberList.Source)
            .ForMember(destination => destination.Id, options => options.Ignore());
        CreateMap<Organisation, OrganisationResponse>();
    }
}

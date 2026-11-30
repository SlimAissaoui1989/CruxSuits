using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;

namespace CruxSuits.Services.Persons.Profiles
{
    public sealed class NaturalPersonProfile : Profile
    {
        public NaturalPersonProfile()
        {
            CreateMap<NaturalPersonRequest, NaturalPerson>(MemberList.Source);

            CreateMap<UpdateNaturalPersonRequest, NaturalPerson>(MemberList.Source)
                .ForMember(destination => destination.Id, options => options.Ignore());

            CreateMap<NaturalPerson, NaturalPersonResponse>();
        }
    }
}

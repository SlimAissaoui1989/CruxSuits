using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.Person;

namespace CruxSuits.Services.Persons.Profiles
{
    public sealed class PersonProfile : Profile
    {
        public PersonProfile()
        {
            CreateMap<PersonRequest, Person>(MemberList.Source);

            CreateMap<UpdatePersonRequest, Person>(MemberList.Source)
                .ForMember(destination => destination.Id, options => options.Ignore());

            CreateMap<Person, PersonResponse>();
        }
    }
}

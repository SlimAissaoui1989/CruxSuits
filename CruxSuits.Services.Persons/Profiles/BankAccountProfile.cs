using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.BankAccount;

namespace CruxSuits.Services.Persons.Profiles;

public sealed class BankAccountProfile : Profile
{
    public BankAccountProfile()
    {
        CreateMap<BankAccountRequest, BankAccount>(MemberList.Source)
            .ForMember(entity => entity.Id, options => options.Ignore())
            .ForMember(entity => entity.PersonBaseId, options => options.Ignore())
            .ForMember(entity => entity.PersonBase, options => options.Ignore())
            .ForMember(entity => entity.BankAccountType, options => options.Ignore());
        CreateMap<BankAccount, BankAccountResponse>();
    }
}

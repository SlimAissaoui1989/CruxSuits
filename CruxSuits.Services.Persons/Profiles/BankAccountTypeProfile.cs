using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;

namespace CruxSuits.Services.Persons.Profiles;

public sealed class BankAccountTypeProfile : Profile
{
    public BankAccountTypeProfile()
    {
        string requestedLanguageId = null!;

        CreateMap<BankAccountTypeRequest, BankAccountType>(MemberList.Source);
        CreateMap<BankAccountType, BankAccountTypeResponse>()
            .ForMember(response => response.Name, options => options.MapFrom(source =>
                source.Names!
                    .Where(name => name.LanguageId == requestedLanguageId)
                    .Select(name => name.Name)
                    .FirstOrDefault()));
    }
}

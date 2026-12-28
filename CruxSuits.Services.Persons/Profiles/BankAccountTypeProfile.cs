using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;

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
        CreateMap<BankAccountTypeNameRequest, BankAccountTypeName>(MemberList.Source)
            .ForMember(entity => entity.Id, options => options.Ignore())
            .ForMember(entity => entity.BankAccountTypeId, options => options.Ignore())
            .ForMember(entity => entity.BankAccountType, options => options.Ignore());
        CreateMap<UpdateBankAccountTypeNameRequest, BankAccountTypeName>(MemberList.Source)
            .ForMember(entity => entity.Id, options => options.Ignore())
            .ForMember(entity => entity.BankAccountTypeId, options => options.Ignore())
            .ForMember(entity => entity.LanguageId, options => options.Ignore())
            .ForMember(entity => entity.BankAccountType, options => options.Ignore());
        CreateMap<BankAccountTypeName, BankAccountTypeName>()
            .ForMember(entity => entity.BankAccountType, options => options.Ignore());
        CreateMap<BankAccountTypeName, BankAccountTypeNameResponse>();
    }
}

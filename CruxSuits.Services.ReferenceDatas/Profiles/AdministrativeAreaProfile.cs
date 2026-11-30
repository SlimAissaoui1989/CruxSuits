using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;

namespace CruxSuits.Services.ReferenceDatas.Profiles;

public sealed class AdministrativeAreaProfile : Profile
{
    public AdministrativeAreaProfile()
    {
        string requestedLanguageId = null!;

        CreateMap<AdministrativeAreaRequest, AdministrativeArea>();
        CreateMap<AdministrativeArea, AdministrativeAreaResponse>()
            .ForMember(destination => destination.Name, options => options.MapFrom(source =>
                source.Names
                    .Where(name => name.LanguageId == requestedLanguageId)
                    .Select(name => name.Name)
                    .FirstOrDefault() ?? "Unknown"));
        CreateMap<AdministrativeArea, AdministrativeAreaDetailsResponse>();
    }
}

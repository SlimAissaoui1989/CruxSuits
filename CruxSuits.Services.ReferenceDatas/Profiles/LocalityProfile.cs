using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;

namespace CruxSuits.Services.ReferenceDatas.Profiles;

public sealed class LocalityProfile : Profile
{
    public LocalityProfile()
    {
        string requestedLanguageId = null!;

        CreateMap<LocalityRequest, Locality>();
        CreateMap<Locality, LocalityResponse>()
            .ForMember(destination => destination.Name, options => options.MapFrom(source =>
                source.Names
                    .Where(name => name.LanguageId == requestedLanguageId)
                    .Select(name => name.Name)
                    .FirstOrDefault() ?? "Unknown"));
        CreateMap<Locality, LocalityDetailsResponse>();
    }
}

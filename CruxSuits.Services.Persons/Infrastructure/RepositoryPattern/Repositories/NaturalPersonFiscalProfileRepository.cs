using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories;

public class NaturalPersonFiscalProfileRepository(IPersonUnitOfWork unitOfWork, IMapper mapper)
    : PersonEntityRepository<NaturalPersonFiscalProfile, Guid>(unitOfWork, mapper), INaturalPersonFiscalProfileRepository
{
}

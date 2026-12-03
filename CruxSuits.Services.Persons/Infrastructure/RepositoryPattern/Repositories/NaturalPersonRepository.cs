using AutoMapper;
using System.Text.RegularExpressions;
using NaturalPersonEntity = CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities.NaturalPerson;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class NaturalPersonRepository : PersonBaseRepository<NaturalPersonEntity>, INaturalPersonRepository
    {
        // Accept Unicode letters/combining marks in each name part, separated only by spaces, apostrophes, or hyphens.
        private static readonly Regex ValidNamePattern = new(
            @"^[\p{L}\p{M}]+(?:[ '\u2019-][\p{L}\p{M}]+)*$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public NaturalPersonRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        public override Task<NaturalPersonEntity> AddAsync(NaturalPersonEntity entity, CancellationToken cancellationToken = default)
        {
            PrepareNaturalPerson(entity);
            return base.AddAsync(entity, cancellationToken);
        }

        public override Task<NaturalPersonEntity> UpdateAsync(NaturalPersonEntity entity, CancellationToken cancellationToken = default)
        {
            PrepareNaturalPerson(entity);
            return base.UpdateAsync(entity, cancellationToken);
        }

        private static void PrepareNaturalPerson(NaturalPersonEntity entity)
        {
            var firstName = entity.FirstName.Trim();
            var lastName = entity.LastName.Trim();

            entity.FirstName = firstName;
            entity.LastName = lastName;
            entity.DisplayName = $"{firstName} {lastName}";
        }
    }
}

using System;
using System.Linq;

namespace Adapting.Document.Services
{
    using Adapting.Common.Data;
    using Adapting.Document.Domain;
    using NHibernate;

    public class EntityTypeRefService : IEntityTypeRefService
    {
        private readonly IRepository<EntityTypeRef> EntityTypeRefRepository;

        public void Initialize()
        {
            throw new NotImplementedException();
        }

        public EntityTypeRefService(IRepository<EntityTypeRef> entityTypeRefRepository)
        {
            EntityTypeRefRepository = entityTypeRefRepository;
        }

        public IQueryable<EntityTypeRef> EntityTypesRef => EntityTypeRefRepository.FindAll();

        public IQueryOver<EntityTypeRef, EntityTypeRef> EntityTypesRefdQueryOver => EntityTypeRefRepository.FindAllQueryOver();

        public void DeleteEntityTypeRef(EntityTypeRef entityTypeRef)
        {
            EntityTypeRefRepository.Delete(entityTypeRef);
        }

        public EntityTypeRef GetEntityTypeRef(Guid id) => EntityTypeRefRepository.FindAll().FirstOrDefault(t => t.Id == id);
        public EntityTypeRef GetEntityTypeRef(string code) => EntityTypeRefRepository.FindAll().FirstOrDefault(t => t.Code == code);

        public EntityTypeRef SaveOrUpdateEntityTypeRef(EntityTypeRef entityTypeRef)
        {
            var savedEntityTypeRef = EntityTypeRefRepository.SaveOrUpdate(entityTypeRef);

            return savedEntityTypeRef;
        }
    }
}

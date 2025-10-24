using System;
using System.Linq;

namespace Adapting.Document.Services
{
    using Adapting.Common.Interfaces;
    using Adapting.Document.Domain;
    using NHibernate;

    public interface IEntityTypeRefService : IService
    {
        IQueryable<EntityTypeRef> EntityTypesRef { get; }

        IQueryOver<EntityTypeRef, EntityTypeRef> EntityTypesRefdQueryOver { get; }

        EntityTypeRef SaveOrUpdateEntityTypeRef(EntityTypeRef entityTypeRef);

        EntityTypeRef GetEntityTypeRef(Guid id);
        EntityTypeRef GetEntityTypeRef(string code);

        void DeleteEntityTypeRef(EntityTypeRef entityTypeRef);
    }
}

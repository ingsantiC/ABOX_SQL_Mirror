using Adapting.Common.Interfaces;
using Adapting.Document.Domain;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Services
{
    public interface IDocumentStatisticsService : IService
    {
        IEnumerable<DocumentModuleStats> GetAllStatistics();
        IList<EntityTypesToStats> GetAllEntityTypesToStats();
        EntityTypesToStats GetEntityTypesToStats(Guid id);
        void SaveEntityTypesToStats(EntityTypesToStats entityTypesToStats);
        void DeleteEntityTypesToStats(EntityTypesToStats entityTypesToStats);
        IQueryOver<DocumentModuleStats, DocumentModuleStats> GetAllStatisticsQueryOver();
    }
}

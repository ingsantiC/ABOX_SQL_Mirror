using System;
using System.Linq;

namespace Adapting.Document.Services
{
    using Adapting.Common.Data;
    using Adapting.Document.Domain;
    using NHibernate;
    using System.Collections.Generic;

    public class DocumentStatisticsService : IDocumentStatisticsService
    {
        public IRepository<DocumentModuleStats> DocumentStatsRepository { get; set; }
        public IRepository<EntityTypesToStats> EntityTypesToStatsRepository { get; set; }

        public DocumentStatisticsService(IRepository<DocumentModuleStats> documentStatsRepository, IRepository<EntityTypesToStats> entityTypesToStatsRepository)
        {
            DocumentStatsRepository = documentStatsRepository;
            EntityTypesToStatsRepository = entityTypesToStatsRepository;
        }

        public IEnumerable<DocumentModuleStats> GetAllStatistics()
        {
            return DocumentStatsRepository.FindAll();
        }

        public IQueryOver<DocumentModuleStats, DocumentModuleStats> GetAllStatisticsQueryOver()
        {
            return DocumentStatsRepository.FindAllQueryOver();
        }

        public IList<EntityTypesToStats> GetAllEntityTypesToStats()
        {
            return EntityTypesToStatsRepository.FindAll().ToList();
        }

        public EntityTypesToStats GetEntityTypesToStats(Guid id)
        {
            return EntityTypesToStatsRepository.FindAll().FirstOrDefault(x => x.EntityTypeId == id);
        }

        public void SaveEntityTypesToStats(EntityTypesToStats entityTypesToStats)
        {
            EntityTypesToStatsRepository.Save(entityTypesToStats);
        }

        public void DeleteEntityTypesToStats(EntityTypesToStats entityTypesToStats)
        {
            EntityTypesToStatsRepository.Delete(entityTypesToStats);
        }

        public void Initialize()
        {
            throw new NotImplementedException();
        }
    }
}

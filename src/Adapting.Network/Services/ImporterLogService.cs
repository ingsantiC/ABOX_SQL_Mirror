using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Network.Services
{

    using Common.Data;
    using Adapting.Core.ImporterLog;

    public class ImporterLogService : IImporterLogService
    {
        public IRepository<ImporterLog> ImporterLogRepository { get; set; }


        public void Initialize()
        {
            throw new NotImplementedException();
        }


        public ImporterLog GetImport(Guid id)
        {
            return ImporterLogRepository.Get(id);
        }
        public ImporterLog GetImport(string ImportId)
        {
            return ImporterLogRepository.FirstOrDefault(x=>x.ImportId==ImportId);
        }
        public ImporterLog SaveImport(ImporterLog import)
        {
            return ImporterLogRepository.SaveOrUpdate(import);
        }

        public ImporterLog UpdateImport(ImporterLog import)
        {
            return ImporterLogRepository.SaveOrUpdate(import);
        }

        public void DeleteImport(ImporterLog import)
        {
           ImporterLogRepository.Delete(import);
        }

        public IList<ImporterLog> FindAllImports()
        {
            return ImporterLogRepository.FindAll().ToList();
        }

        public IQueryable<ImporterLog> FindAllImportsIQueryable()
        {
            return ImporterLogRepository.FindAll();
        }

        public ImporterLog DeleteImport(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}

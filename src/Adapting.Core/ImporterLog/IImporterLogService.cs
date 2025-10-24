using System;
using System.Collections.Generic;
using System.Linq;

namespace Adapting.Core.ImporterLog
{
    using Common.Interfaces;

    public interface IImporterLogService : IService
    {
        ImporterLog GetImport(Guid id);
        ImporterLog GetImport(string ImportId);
        ImporterLog SaveImport(ImporterLog import);
        ImporterLog UpdateImport(ImporterLog import);
        ImporterLog DeleteImport(Guid id);
        IList<ImporterLog> FindAllImports();
        IQueryable<ImporterLog> FindAllImportsIQueryable();
    }
}

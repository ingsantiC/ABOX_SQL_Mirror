using System;
using System.Linq;

namespace Adapting.Document.Services
{
    using Adapting.Common.Interfaces;
    using Adapting.Document.Domain;
    using NHibernate;
    using System.Collections.Generic;

    public interface ITrdService : IService
    {
        IQueryable<Trd> Trds { get; }

        IQueryOver<Trd, Trd> TrdQueryOver { get; }

        Trd SaveOrUpdateTrd(Trd trd);

        Trd GetTrd(Guid id);
        Trd GetTrd(string code);

        Trd GetTrdByEntityRefId(Guid id);
        Trd GetTrdByEntityCompressRefId(Guid id);

        void DeleteVersion(Trd trd);

        IList<Trd> FindAllRootTrds(Guid versionId);
        IList<Trd> FindAllTrdByParent(Trd parentTrd);
        IList<Trd> FindAllTrdByTrdVersion(Guid versionId);
        void DeleteTrd(Trd trd);
    }
}

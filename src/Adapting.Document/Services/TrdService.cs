using Adapting.Common.Data;
using Adapting.Document.Domain;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Adapting.Document.Services
{
    public class TrdService : ITrdService
    {
        private readonly IRepository<Trd> TrdRepository;

        public void Initialize()
        {
            throw new NotImplementedException();
        }

        public TrdService(IRepository<Trd> trdRepository)
        {
            TrdRepository = trdRepository;
        }

        public IQueryable<Trd> Trds => TrdRepository.FindAll();

        public IQueryOver<Trd, Trd> TrdQueryOver => TrdRepository.FindAllQueryOver();

        public void DeleteVersion(Trd trd)
        {
            TrdRepository.Delete(trd);
        }

        public Trd GetTrd(Guid id) => TrdRepository.FindAll().FirstOrDefault(t => t.Id == id);
        public Trd GetTrd(string code) => TrdRepository.FindAll().FirstOrDefault(t => t.Code  == code );

        public Trd GetTrdByEntityRefId(Guid id) => TrdRepository.FindAll().FirstOrDefault(t => t.EntityRefId == id);
        public Trd GetTrdByEntityCompressRefId(Guid id) => TrdRepository.FindAll().FirstOrDefault(t => t.EntityCompressRefId == id);

        public Trd SaveOrUpdateTrd(Trd trd)
        {
            var savedTrd = TrdRepository.SaveOrUpdate(trd);

            return savedTrd;
        }

        public IList<Trd> FindAllRootTrds(Guid versionId)
        {
            return (from entity in TrdRepository.FindAll()
                    where entity.Parent == null && entity.TrdVersionId == versionId
                    select entity).ToList();
        }

        public IList<Trd> FindAllTrdByParent(Trd parentTrd)
        {
            return TrdRepository.FindAll().Where(x => x.Parent == parentTrd).ToList();
        }

        public void DeleteTrd(Trd trd)
        {
            if (trd != null)
            {
                TrdRepository.Delete(trd);
            }
        }

        public IList<Trd> FindAllTrdByTrdVersion(Guid versionId)
        {
            return TrdRepository.FindAll().Where(x => x.TrdVersionId == versionId).ToList();
        }
    }
}

using Adapting.Core.TempData;
using Adapting.Network.Utils;
using Castle.Core.Internal;

namespace Adapting.Network.Services
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Common.Attributes;
    using Common.Data;

    [Service]
    public class TemporalDataService : ITemporalDataService
    {
        private const string allUsersKey = "_all_";

        public void Initialize()
        {
            // TODO :: Completar la inicialización si es necesaria
        }

        public TemporalDataService(IRepository<TempData> temporalDataRepository)
        {
            this.TemporalDataRepository = temporalDataRepository;
        }

        private IRepository<TempData> TemporalDataRepository { get; set; }

        public TempData GetTemporalData(string code)
        {
            if (code.IsNullOrEmpty()) return null;
            var dataTemp = this.TemporalDataRepository.FindAll().FirstOrDefault(x => x.Code == code);
            if (dataTemp == null) return null;
            if (dataTemp.DateToExpire >= DateTime.Now.ToUniversalTime())
            {
                return dataTemp;
            }
            else
            {
                DeleteTemporalData(dataTemp);
            }
            return null;
        }

        public TempData GetTemporalData(Guid Id)
        {
            if (Id == Guid.Empty)  return null;
            var dataTemp = this.TemporalDataRepository.FindAll().FirstOrDefault(x => x.Id == Id);
            if (dataTemp == null) return null;
            if (dataTemp.DateToExpire >= DateTime.Now.ToUniversalTime())
            {
                return dataTemp;
            }
            else
            {
                DeleteTemporalData(dataTemp);
            }
            return null;
        }

        public void DeleteTemporalData(TempData tempData)
        {
            this.TemporalDataRepository.Delete(tempData);
        }

        public void SetTemporalData(string code, string value, DateTime dateToExpire, string description = "")
        {
            SetTemporalData(code, value, null, dateToExpire, description);
        }

        public void SetTemporalData(string code, string value, string username, DateTime dateToExpire, string description = "")
        {
            if (code.IsNullOrEmpty()) return;
            username = completeUsername(username);
            var tempData = GetTemporalData(code);
            if (tempData != null)
            {
                if (dateToExpire < DateTime.Now.ToUniversalTime()) return;

                tempData.DateToExpire = dateToExpire;
                tempData.DateModified = DateTime.Now.ToUniversalTime();
                tempData.Value = value;
            }
            else
            {
                tempData = new TempData()
                {
                    Code = code,
                    Value = value,
                    Username = username,
                    DateCreated = DateTime.Now.ToUniversalTime(),
                    DateModified = DateTime.Now.ToUniversalTime(),
                    DateToExpire = dateToExpire,
                    Description = description

                };
            }
            this.TemporalDataRepository.SaveOrUpdate(tempData);
        }

        public bool ExistTemporalData(string code)
        {
            return !code.IsNullOrEmpty() && this.TemporalDataRepository.FindAll().Any(x => x.Code == code && x.DateToExpire < DateTime.Now.ToUniversalTime());
        }

        private void DeleteAllTemporalDataExpired()
        {
            var dataTempList = this.TemporalDataRepository.FindAll().Where(x => x.DateToExpire < DateTime.Now.ToUniversalTime());
            foreach (var dataTemp in dataTempList)
            {
                this.TemporalDataRepository.Delete(dataTemp);
            }
        }

        public IQueryable<TempData> FindAllTemporalDatas(string username)
        {
            username = completeUsername(username);
            var all = completeUsername(allUsersKey);
            DeleteAllTemporalDataExpired();
            if (username.IsNullOrEmpty())
            {
                return this.TemporalDataRepository.FindAll().Where(x => x.DateToExpire >= DateTime.Now.ToUniversalTime() && x.Username == all);
            }
            return this.TemporalDataRepository.FindAll().Where(x => x.DateToExpire >= DateTime.Now.ToUniversalTime() && (x.Username == all || x.Username == username));
        }

        public IQueryable<TempData> FindAllTemporalDatasWithoutDomain(string username)
        {
            DeleteAllTemporalDataExpired();
            return this.TemporalDataRepository.FindAll().Where(x => x.DateToExpire >= DateTime.Now.ToUniversalTime() && (x.Username.Contains(username)));
        }

        public IQueryable<TempData> FindAllTemporalDatas()
        {
            return this.TemporalDataRepository.FindAll().Where(x => x.DateToExpire >= DateTime.Now.ToUniversalTime());
        }

        private string completeUsername(string username)
        {
            var result = username;
            if (username.IsNullOrEmpty()) username = allUsersKey;
            var domain = TemporalDatasUtils.Sessions.CurrentSiteView.Get().Domain;

            return string.Format("{0}_{1}", username, domain);
        }

    }
}

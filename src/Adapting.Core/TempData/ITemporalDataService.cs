using System;
using Adapting.Common.Interfaces;
using System.Linq;

namespace Adapting.Core.TempData
{
    public interface ITemporalDataService : IService
    {
        TempData GetTemporalData(string code);
        TempData GetTemporalData(Guid id);
        void SetTemporalData(string code, string value, DateTime dateToExpire, string description = "");
        void SetTemporalData(string code, string value, string username, DateTime dateToExpire, string description = "");
        void DeleteTemporalData(TempData code);
        bool ExistTemporalData(string code);
        IQueryable<TempData> FindAllTemporalDatas(string username);
        IQueryable<TempData> FindAllTemporalDatasWithoutDomain(string username);
        IQueryable<TempData> FindAllTemporalDatas();
    }
}

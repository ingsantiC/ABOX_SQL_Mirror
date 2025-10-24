using System;
using System.Linq;

namespace Adapting.Document.Services
{
    using Adapting.Common.Interfaces;
    using Adapting.Document.Domain;
    using Adapting.Document.Utils;
    using NHibernate;

    public interface ITrdVersionService : IService
    {
        IQueryable<TrdVersion> TrdVersions { get; }

        IQueryOver<TrdVersion, TrdVersion> TrdVersionsQueryOver { get; }

        TrdVersion SaveOrUpdateTrdVersion(TrdVersion trdVersion);

        TrdVersion GetTrdVersion(Guid id);
        TrdVersion GetTrdVersion(string versionLabel);

        ErrorResult ValidateExistingVersion(string version);

        ErrorResult ValidateVersion(string version);

        string GetNextVersionLabel(bool isMajor);

        void ActivateVersion(TrdVersion version);

        void DeleteVersion(TrdVersion trdVersion);

        //TrdValue

        IQueryable<TrdValues> TrdValues { get; }

        IQueryOver<TrdValues, TrdValues> TrdValuesQueryOver { get; }

        TrdValues SaveOrUpdateTrdValue(TrdValues trdValue);

        TrdValues GetTrdValue(Guid id);

        void DeleteTrdValue(TrdValues trdVersion);



        //TrdPermission

        IQueryable<TrdPermission> TrdPermission { get; }

        IQueryOver<TrdPermission, TrdPermission> TrdPermissionQueryOver { get; }

        TrdPermission SaveOrUpdateTrdPermission(TrdPermission trdPermission);

        TrdPermission GetTrdPermission(Guid id);

        void DeleteTrdPermission(TrdPermission trdPermission);

    }
}

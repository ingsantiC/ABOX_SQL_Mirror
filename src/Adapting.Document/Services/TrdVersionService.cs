using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace Adapting.Document.Services
{
    using Adapting.Common.Data;
    using Adapting.Document.Domain;
    using Adapting.Document.Utils;
    using NHibernate;

    public class TrdVersionService : ITrdVersionService
    {

        private IRepository<TrdVersion> TrdVersionRepository { get; set; }

        private IRepository<TrdValues> TrdValuesRepository { get; set; }

        private IRepository<TrdPermission> TrdPermissionRepository { get; set; }

        public TrdVersionService(IRepository<TrdVersion> trdVersionRepository, IRepository<TrdValues> trdValuesRepository, IRepository<TrdPermission> trdPermissionRepository)
        {
            TrdVersionRepository = trdVersionRepository;
            TrdValuesRepository = trdValuesRepository;
            TrdPermissionRepository = trdPermissionRepository;
        }

        public void Initialize()
        {
            throw new NotImplementedException();
        }

        public TrdVersionService(IRepository<TrdVersion> trdvr)
        {
            TrdVersionRepository = trdvr;
        }

        public IQueryable<TrdVersion> TrdVersions => TrdVersionRepository.FindAll();

        public IQueryOver<TrdVersion, TrdVersion> TrdVersionQueryOver => TrdVersionRepository.FindAllQueryOver();

        public IQueryOver<TrdVersion, TrdVersion> TrdVersionsQueryOver => throw new NotImplementedException();

        public TrdVersion GetTrdVersion(Guid id) => TrdVersionRepository.FindAll().FirstOrDefault(v => v.Id == id);
        public TrdVersion GetTrdVersion(string versionLabel) => TrdVersionRepository.FindAll().FirstOrDefault(v => v.VersionLabel == versionLabel);

        public TrdVersion SaveOrUpdateTrdVersion(TrdVersion trdVersion)
        {
            var savedTrdVersion = TrdVersionRepository.SaveOrUpdate(trdVersion);

            return savedTrdVersion;
        }

        public void DeleteVersion(TrdVersion trdVersion)
        {
            TrdVersionRepository.Delete(trdVersion);
        }

        public void ActivateVersion(TrdVersion version)
        {
            if (version != null)
            {
                TrdVersion previousActiveVersion = LastVersionActive();

                if (previousActiveVersion != null)
                {
                    previousActiveVersion.IsActive = false;
                    previousActiveVersion.IsValid = false;
                    previousActiveVersion.LastVersion = version.VersionLabel;

                    SaveOrUpdateTrdVersion(previousActiveVersion);
                }

                previousActiveVersion.IsActive = true;
                version.IsValid = true;
                version.ActivationDate = DateTime.Now.ToUniversalTime();
                SaveOrUpdateTrdVersion(version);
            }
        }

        private TrdVersion LastVersionActive()
        {
            return TrdVersions.OrderByDescending(x => x.DateCreated).Where(x => x.IsActive).FirstOrDefault();
        }

        public ErrorResult ValidateExistingVersion(string version)
        {
            var result = FirstVersionValidation(version);

            if (!string.IsNullOrEmpty(result))
            {
                return new ErrorResult { IsSuccess = false, Message = result };
            }

            result = ExistingVersionValidation(version);

            if (!string.IsNullOrEmpty(result))
            {
                return new ErrorResult { IsSuccess = false, Message = result };
            }

            return new ErrorResult { IsSuccess = true, Message = result };
        }

        public ErrorResult ValidateVersion(string version)
        {
            var result = FirstVersionValidation(version);

            return !string.IsNullOrEmpty(result) ? new ErrorResult { IsSuccess = false, Message = result } : new ErrorResult { IsSuccess = true, Message = result };
        }

        private string FirstVersionValidation(string version)
        {
            if (string.IsNullOrEmpty(version))
            {
                return "EmptyVersion";
            }

            const string pattern = @"^\w+(\.\w+)?$";
            var rgx = new Regex(pattern, RegexOptions.IgnoreCase);
            var isMatch = rgx.IsMatch(version);

            return !isMatch ? "WrongVersion" : string.Empty;
        }

        private string ExistingVersionValidation(string version)
        {
            var versionDocuments = TrdVersions;
            var existingVersions = versionDocuments.ToList();

            return existingVersions.Any(doc => string.Equals(doc.VersionLabel, version)) ? "RepeatedVersionError" : string.Empty;
        }

        public string GetNextVersionLabel(bool isMajor)
        {
            var latestDocumentVersion = GetLatestTrdVersion();
            var version = latestDocumentVersion?.VersionLabel ?? "0.0";

            var newVersion = string.Empty;

            if (version.Contains("."))
            {
                var versionParts = version.Split('.');

                if (isMajor)
                {
                    var majorVersionPart = versionParts[0];
                    newVersion = string.Concat(GetNextVersion(majorVersionPart), ".", versionParts[1]);
                }
                else
                {
                    var minorVersionPart = versionParts[1];
                    newVersion = string.Concat(versionParts[0], ".", GetNextVersion(minorVersionPart));
                }
            }
            else
            {
                if (isMajor)
                {
                    newVersion = GetNextVersion(version);
                }
                else
                {
                    newVersion = string.Concat(version, ".1");
                }
            }

            return newVersion;
        }

        public TrdVersion GetLatestTrdVersion()
        {
            return TrdVersions.OrderByDescending(v => v.DateCreated)?.FirstOrDefault();
        }

        private string GetNextVersion(string version)
        {
            var newVersion = string.Empty;
            var lastVersionDigits = GetLastVersionDigits(version);

            if (!string.IsNullOrEmpty(lastVersionDigits))
            {
                var versionWithoutNumberLength = version.Length - lastVersionDigits.Length;
                var digits = int.Parse(lastVersionDigits);
                newVersion = string.Concat(version.Substring(0, versionWithoutNumberLength), (digits + 1));
            }
            else
            {
                newVersion = string.Concat(version, "1");
            }

            return newVersion;
        }

        private string GetLastVersionDigits(string version)
        {
            var reverseVersion = ReverseString(version);

            StringBuilder lastDigits = new StringBuilder();

            for (int i = 0; i <= reverseVersion.Length - 1; i++)
            {
                if (Char.IsNumber(reverseVersion[i]))
                    lastDigits.Append(reverseVersion[i]);
                else
                    break;
            }

            return ReverseString(lastDigits.ToString());
        }

        private string ReverseString(string str)
        {
            var strArray = str.ToCharArray();
            Array.Reverse(strArray);
            return new string(strArray);
        }

        // TrdValues

        public TrdVersionService(IRepository<TrdValues> trdvvalue)
        {
            TrdValuesRepository = trdvvalue;
        }

        public IQueryable<TrdValues> TrdValues => TrdValuesRepository.FindAll();

        public IQueryOver<TrdValues, TrdValues> TrdValueQueryOver => TrdValuesRepository.FindAllQueryOver();

        public IQueryOver<TrdValues, TrdValues> TrdValuesQueryOver => throw new NotImplementedException();

        public TrdValues GetTrdValue(Guid id) => TrdValuesRepository.FindAll().FirstOrDefault(v => v.Id == id);

        public TrdValues SaveOrUpdateTrdValue(TrdValues trdValue)
        {
            var savedTrdValue = TrdValuesRepository.SaveOrUpdate(trdValue);

            return savedTrdValue;
        }

        public void DeleteTrdValue(TrdValues trdValue)
        {
            TrdValuesRepository.Delete(trdValue);
        }


        // TrdPermission

        public TrdVersionService(IRepository<TrdPermission> trdPermission)
        {
            TrdPermissionRepository = trdPermission;
        }

        public IQueryable<TrdPermission> TrdPermission => TrdPermissionRepository.FindAll();

        public IQueryOver<TrdPermission, TrdPermission> TrdPermissionQueryOver => TrdPermissionRepository.FindAllQueryOver();

        public TrdPermission GetTrdPermission(Guid id) => TrdPermissionRepository.FindAll().FirstOrDefault(v => v.Id == id);

        public TrdPermission SaveOrUpdateTrdPermission(TrdPermission trdPermission)
        {
            var savedTrdPermission = TrdPermissionRepository.SaveOrUpdate(trdPermission);

            return savedTrdPermission;
        }

        public void DeleteTrdPermission(TrdPermission trdPermission)
        {
            TrdPermissionRepository.Delete(trdPermission);
        }
    }
}

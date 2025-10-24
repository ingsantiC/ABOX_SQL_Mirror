namespace Adapting.Network.Models
{
    using System.Collections.Generic;
    using Core.Web.Models;

    public class CheckBasicsModel : BaseViewModel
    {
        public string NotifyTemplateId { get; set; }

        public IList<RepositoryPermission> RepositoryPermission { get; set; }

        public IList<FilterInformation> FilterInformation { get; set; }

        public IList<UserCheckBasic> UserChecks { get; set; }

        public SistemInformation SistemInformation { get; set; }

        public CheckBasicsModel()
        {
            this.RepositoryPermission = new List<RepositoryPermission>();
            this.UserChecks = new List<UserCheckBasic>();
        }
    }

    public class RepositoryPermission
    {
        public string RepositoryName { get; set; }

        public string ErrorMessage { get; set; }

        public bool IsSuccess { get; set; }
    }

    public class UserCheckBasic
    {
        public string CheckName { get; set; }

        public string ErrorMessage { get; set; }

        public bool IsSuccess { get; set; }
    }

    public class FilterInformation
    {
        public FilterInformation(string extension, bool isInstalled)
        {
            this.Extension = extension;
            this.IsInstalled = isInstalled;
        }

        public string Extension { get; private set; }

        public bool IsInstalled { get; private set; }
    }

    public class SistemInformation
    {
        public SistemInformation(double diskSize,double freeDiskSpace)
        {
            DiskSize = diskSize;
            FreeDiskSpace = freeDiskSpace;
        }

        public double DiskSize{get;private set;}

        public double FreeDiskSpace { get; set; }

        public double FreeDiskSpacePercent
        {
            get
            {
                var usedSpace = DiskSize - FreeDiskSpace;

                if (DiskSize != 0)
                {
                    var percent = 100 - ((usedSpace * 100) / DiskSize);
                    return percent;
                }
                return 0.0;
            }
        }

        public bool IsCorrectFreeDiskSpace
        {
            get
            {
                return  FreeDiskSpacePercent > 10; }
        }
    }
}

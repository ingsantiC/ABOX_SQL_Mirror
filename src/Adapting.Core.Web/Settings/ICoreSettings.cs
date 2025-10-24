namespace Adapting.Core.Web.Settings
{
    using System;

    public interface ICoreSettings : ISettings
    {
        Guid[] MenuConfig { get; set; }

        string MenuCode { get; set; }

        string ProductConfig { get; set; }

        string CurrentSiteViewName { get; set; }

        string CurrentTheme { get; set; }

        string AllowedModules { get; set; }

        string Culture { get; set; }

        string FileCategoryCodeGenerator { get; set; }

        string DownloadsCodeGenerator { get; set; }
    }
}

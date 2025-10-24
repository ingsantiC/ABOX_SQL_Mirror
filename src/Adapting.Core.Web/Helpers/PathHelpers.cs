namespace Adapting.Core.Web.Helpers
{
    using System;
    using System.Web;

    internal static class PathHelpers
    {
        public static string JoinVirtualPath(string basePath, string virtualPath)
        {
            if (!VirtualPathUtility.IsAppRelative(virtualPath))
            {
                throw new ArgumentException("Debe especificarse una ruta relativa", nameof(virtualPath));
            }

            return VirtualPathUtility.ToAbsolute(virtualPath, basePath);
        }

        public static string MapAbsolutePath(string baseApplicationPath, string absolutePath)
        {
            var systemPath = absolutePath.Replace("/", "\\");

            if (systemPath.StartsWith("\\"))
            {
                systemPath = systemPath.Remove(0, 1);
            }

            return baseApplicationPath + systemPath;
        }
    }
}

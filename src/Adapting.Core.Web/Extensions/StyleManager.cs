namespace Adapting.Core.Web.Extensions
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using Assets;
    using Web.Helpers;
    using System.Web.Mvc;

    public class StyleManager
    {
        private const string CssTagTemplate = "<link rel=\"stylesheet\" type=\"text/css\" href=\"{0}\" />\n";

        private readonly string rootVirtualPath;
        private readonly string rootPath;
        private readonly ICollection<string> scripts;
        private bool compress;
        private bool join;

        public StyleManager(IEnumerable<string> scriptVirtualPaths, string rootVirtualPath, string rootPath)
        {
            this.rootVirtualPath = rootVirtualPath;
            this.rootPath = rootPath;

            this.scripts = new List<string>();

            foreach (var name in scriptVirtualPaths)
            {
                scripts.Add(name);
            }
        }

        public StyleManager Compress()
        {
            this.compress = true;

            return this;
        }

        public StyleManager Join()
        {
            this.join = true;

            return this;
        }

        public MvcHtmlString Render()
        {
            var sb = new StringBuilder();

            if (this.join)
            {
                var repository = new AssetRepository();

                var absoluteScripts = from s in this.scripts select PathHelpers.MapAbsolutePath(rootPath, PathHelpers.JoinVirtualPath(rootVirtualPath, s));

                var asset = new Asset("text/css", absoluteScripts);

                var id = repository.Store(asset);

                sb.Append(CssTag(rootVirtualPath + "assets.axd?id=" + id));
            }
            else
            {
                foreach (var script in this.scripts)
                {
                    sb.Append(CssTag(PathHelpers.JoinVirtualPath(rootVirtualPath, script)));
                }
            }

            return new MvcHtmlString(sb.ToString());
        }

        private static string CssTag(string script)
        {
            return string.Format(CssTagTemplate, script);
        }

        
    }
}

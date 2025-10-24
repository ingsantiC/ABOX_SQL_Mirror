namespace Adapting.Core.Web.Extensions
{
    using System.Collections.Generic;
    using System.Text;
    using System.Web.Mvc;
    using Assets;
    using System.Linq;
    using Web.Helpers;

    public class ScriptManager
    {
        private const string ScriptTagTemplate = "<script type=\"text/javascript\" src=\"{0}\"></script>\n";

        private readonly string rootVirtualPath;
        private readonly string rootPath;
        private readonly ICollection<string> scripts;
        private bool compress = false;
        private bool join;

        public ScriptManager(IEnumerable<string> scriptVirtualPaths, string rootVirtualPath, string rootPath)
        {
            this.rootVirtualPath = rootVirtualPath;
            this.rootPath = rootPath;

            this.scripts = new List<string>();

            foreach (var name in scriptVirtualPaths)
            {
                scripts.Add(name);
            }
        }

        public ScriptManager Compress()
        {
            this.compress = true;

            return this;
        }

        public ScriptManager Join()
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

                var absoluteScripts = from s in this.scripts select PathHelpers.MapAbsolutePath(rootPath, PathHelpers.JoinVirtualPath("/", s));

                var asset = new Asset("application/x-javascript", absoluteScripts);

                var id = repository.Store(asset);

                sb.Append(ScriptTag(rootVirtualPath + "assets.axd?id=" + id));
            }
            else
            {
                foreach (var script in this.scripts)
                {
                    sb.Append(ScriptTag(PathHelpers.JoinVirtualPath(rootVirtualPath, script)));
                }
            }

            return new MvcHtmlString(sb.ToString());
        }

        private static string ScriptTag(string script)
        {
            return string.Format(ScriptTagTemplate, script);
        }
    }
}

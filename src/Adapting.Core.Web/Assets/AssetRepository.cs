namespace Adapting.Core.Web.Assets
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Text;

    public class AssetRepository
    {
        private readonly CacheManager cacheManager = new CacheManager();

        public string Store(Asset asset)
        {
            var id = this.GetId(asset);

            this.CheckInCache(asset, id);

            return id;
        }

        public AssetHolder Load(string id)
        {
            var asset = Asset.FromId(id);

            var holder = this.CheckInCache(asset, id);

            return holder;
        }

        private AssetHolder CheckInCache(Asset asset, string id)
        {
            var key = this.GetType().AssemblyQualifiedName + ":" + id;

            var holder = cacheManager.Get(key) as AssetHolder;

            if (holder == null)
            {
                var content = this.CreateContent(asset.Files);

                var fileArray = (from f in asset.Files select f).ToArray();

                holder = new AssetHolder(asset, content);

                cacheManager.Insert(key, holder, fileArray);
            }

            return holder;
        }

        private string CreateContent(IEnumerable<string> files)
        {
            var sb = new StringBuilder();

            foreach (var file in files)
            {
                if (string.IsNullOrWhiteSpace(file)) continue;
                var ext = Path.GetExtension(file);

                var minFile = file.Replace(ext, ".min" + ext);
                if (File.Exists(file) || File.Exists(minFile))
                {
                    StreamReader reader;

#if DEBUG
                    reader = File.OpenText(file);
#else
                    reader = File.Exists(minFile) ? File.OpenText(minFile) : File.OpenText(file);
#endif
                    sb.Append(reader.ReadToEnd());
                    sb.AppendLine();
                }
            }

            return sb.ToString();
        }

        private string GetId(Asset asset)
        {
            var sb = new StringBuilder();

            sb.Append(asset.ContentType + "|");

            foreach (var file in asset.Files)
            {
                sb.Append(Path.GetFileName(file) + "|");
            }

            var id = Encode(sb.ToString());

            return id;
        }

        private static string Encode(string target)
        {
            return Convert.ToBase64String(Encoding.UTF8.GetBytes(target));
        }
    }
}

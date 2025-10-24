namespace Adapting.Core.Web.Assets
{
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class Asset
    {
        public string ContentType { get; private set; }
        public IEnumerable<string> Files { get; set; }
        
        public Asset(string contentType, IEnumerable<string> files)
        {
            this.ContentType = contentType;
            this.Files = files;
        }

        public static Asset FromId(string id)
        {
            var tokens = Decode(id).Split('|');
            var files = new List<string>();

            for (var i =1; i<tokens.Length; i++)
            {
                files.Add(tokens[i]);
            }

            var asset = new Asset(tokens[0], files);

            return asset;
        }

        private static string Decode(string source)
        {
            return Encoding.UTF8.GetString(Convert.FromBase64String(source));
        }
    }
}

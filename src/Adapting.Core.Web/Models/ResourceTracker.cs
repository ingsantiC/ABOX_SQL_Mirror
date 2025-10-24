namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using System.Web;

    public class ResourceTracker
    {
        private const string ResourceKey = "__resources";

        private readonly List<string> resources;

        public ResourceTracker(HttpContextBase contextBase)
        {
            this.resources = (List<string>) contextBase.Items[ResourceKey];

            if (this.resources == null)
            {
                this.resources = new List<string>();
                contextBase.Items[ResourceKey] = this.resources;
            }
        }

        public void Add(string url)
        {
            url = url.ToLower();
            this.resources.Add(url);
        }

        public bool Contains(string url)
        {
            url = url.ToLower();
            return this.resources.Contains(url);
        }
    }
}
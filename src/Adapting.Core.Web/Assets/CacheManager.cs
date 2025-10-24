namespace Adapting.Core.Web.Assets
{
    using System.Web;
    using System.Web.Caching;

    public class CacheManager
    {
        public object Get(string key)
        {
            return HttpRuntime.Cache.Get(key);
        }

        public void Insert(string key, object value, params string[] files)
        {
            HttpRuntime.Cache.Insert(key, value, new CacheDependency(files), Cache.NoAbsoluteExpiration, Cache.NoSlidingExpiration);
        }
    }
}

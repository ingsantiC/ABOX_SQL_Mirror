namespace Adapting.Core.Web.Settings
{
    using System.Web;

    public class SessionContainer : ISessionContainer
    {
        public SessionContainer()
        {
            this.Session = new HttpContextWrapper(HttpContext.Current).Session;
        }

        public SessionContainer(HttpSessionStateBase session)
        {
            this.Session = session;
        }

        private HttpSessionStateBase Session { get; set; }

        public void Clear()
        {
            this.Session.Clear();
        }

        public void Remove(string key)
        {
            if (HasValue(key))
            {
                this.Session.Remove(key);
            }
        }

        public bool HasValue(string key)
        {
            return this.Session[key] != null;
        }

        public string GetValue(string key)
        {
            if (this.HasValue(key))
            {
                return this.Session[key].ToString();
            }

            return string.Empty;
        }

        public T GetValue<T>(string key)
        {
            if (this.HasValue(key))
            {
                return (T) this.Session[key];
            }

            return default(T);
        }

        public void SetValue(string key, object value)
        {
            this.Session[key] = value;
        }
    }
}
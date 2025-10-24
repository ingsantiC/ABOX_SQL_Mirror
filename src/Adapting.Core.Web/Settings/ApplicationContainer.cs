namespace Adapting.Core.Web.Settings
{
    using System.Web;

    public class ApplicationContainer : IApplicationContainer
    {
        public ApplicationContainer()
        {
            this.Application = new HttpContextWrapper(HttpContext.Current).Application;
        }

        public ApplicationContainer(HttpApplicationStateBase application)
        {
            this.Application = application;
        }

        private HttpApplicationStateBase Application { get; set; }

        public bool Exist(string key)
        {
            return this.Application[key] != null;
        }

        public string GetValue(string key)
        {
            return this.Application[key].ToString();
        }

        public T GetValue<T>(string key)
        {
            if (this.Exist(key))
            {
                return (T)this.Application[key];
            }

            return default(T);
        }

        public void SetValue(string key, object value)
        {
            this.Application[key] = value;
        }
    }
}
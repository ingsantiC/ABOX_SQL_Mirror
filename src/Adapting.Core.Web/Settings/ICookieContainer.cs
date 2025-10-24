namespace Adapting.Core.Web.Settings
{
    using System;

    public interface ICookieContainer
    {
        bool Exist(string key);

        string GetValue(string key);

        T GetValue<T>(string key);

        void SetValue(string key, object value, DateTime expires);

        void Remove(string key);
    }
}
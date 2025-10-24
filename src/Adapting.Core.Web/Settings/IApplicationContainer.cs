namespace Adapting.Core.Web.Settings
{
    public interface IApplicationContainer
    {
        bool Exist(string key);
        string GetValue(string key);
        T GetValue<T>(string key);
        void SetValue(string key, object value);
    }
}
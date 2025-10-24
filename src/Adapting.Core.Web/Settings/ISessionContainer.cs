namespace Adapting.Core.Web.Settings
{
    public interface ISessionContainer
    {
        bool HasValue(string key);

        string GetValue(string key);

        T GetValue<T>(string key);

        void SetValue(string key, object value);
        void Remove(string key);
        void Clear();
    }
}
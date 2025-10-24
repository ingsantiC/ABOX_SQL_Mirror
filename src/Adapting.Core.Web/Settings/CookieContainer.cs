namespace Adapting.Core.Web.Settings
{
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Globalization;
    using System.Text;
    using System.Web;
    using Common.Util;

    public class CookieContainer : ICookieContainer
    {
        private readonly HttpRequestBase request;
        private readonly HttpResponseBase response;

        public CookieContainer()
        {
            var httpContext = new HttpContextWrapper(HttpContext.Current);

            this.request = httpContext.Request;
            this.response = httpContext.Response;
        }

        public CookieContainer(HttpResponseBase response, HttpRequestBase request)
        {
            if (response == null)
            {
                throw new ArgumentNullException(nameof(response));
            }

            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            this.response = response;
            this.request = request;
        }

        public bool Exist(string key)
        {
            CheckIsNotEmpty(key, "key");

            return this.request.Cookies[key] != null;
        }

        public string GetValue(string key)
        {
            CheckIsNotEmpty(key, "key");

            HttpCookie cookie = this.request.Cookies[key];

            return cookie != null ? cookie.Value : null;
        }

        public T GetValue<T>(string key)
        {
            string val = this.GetValue(key);

            if (val.IsNullOrEmpty())
            {
                return default(T);
            }

            Type type = typeof(T);

            if (type.IsArray)
            {
                var array = ConvertToArray<T>(val);
                return (T)Convert.ChangeType(array, type);
            }

            bool isNullable = type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));

            if (isNullable)
            {
                type = new NullableConverter(type).UnderlyingType;
            }

            return (T)Convert.ChangeType(val, type, CultureInfo.InvariantCulture);
        }

        public void SetValue(string key, object value, DateTime expires)
        {
            CheckIsNotEmpty(key, "key");

            var strValue = CheckAndConvertValue(value);

            var cookie = new HttpCookie(key, strValue) { Expires = expires };

            try
            {
                if (Exist(key))
                {
                    this.request.Cookies.Set(cookie);
                }
                else
                {
                    this.response.Cookies.Add(cookie);
                }
            }
            catch (HttpException)
            {
                // No se ha podido guardar, no pasa nada
            }
        }

        public void Remove(string key)
        {
            CheckIsNotEmpty(key, "key");

            if (Exist(key))
            {
                HttpCookie cookie = this.request.Cookies[key];
                this.request.Cookies.Remove(cookie.Name);
            }
        }

        private static string CheckAndConvertValue(object value)
        {
            if (value == null)
            {
                return null;
            }

            if (value is string)
            {
                return value.ToString();
            }

            // only allow value types and nullable<value types>

            Type type = value.GetType();

            if (type.IsArray)
            {
                return ConvertListToString(value);
            }

            bool isTypeAllowed = false;

            if (type.IsValueType)
            {
                isTypeAllowed = true;
            }
            else
            {
                bool isNullable = type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
                if (isNullable)
                {
                    NullableConverter converter = new NullableConverter(type);
                    Type underlyingType = converter.UnderlyingType;

                    if (underlyingType.IsValueType)
                    {
                        isTypeAllowed = true;
                    }
                }
            }

            if (!isTypeAllowed)
            {
                throw new NotSupportedException("Only value types and Nullable<ValueType> are allowed!");
            }

            return (string)Convert.ChangeType(value, typeof(string), CultureInfo.InvariantCulture);
        }

        private static Array ConvertToArray<T>(string value)
        {
            Type type = typeof(T);
            var elementType = type.GetElementType();
            var values = value.Split('/');
            var variable = new ArrayList();

            for (int i = 0; i < values.Length; i++)
            {
                if (elementType == typeof(Guid) && values[i].IsGuid())
                {
                    variable.Add(new Guid(values[i]));
                }
                else
                {
                    if (!values[i].IsNullOrEmpty())
                    {
                        variable.Add(Convert.ChangeType(values[i], elementType));
                    }
                }
            }

            return variable.ToArray(elementType);
        }

        private static string ConvertListToString(object value)
        {
            var sb = new StringBuilder();

            foreach (var val in (IEnumerable)value)
            {
                if (string.IsNullOrEmpty(sb.ToString()))
                {
                    sb.Append(val);
                }
                else
                {
                    sb.AppendFormat("/{0}", val);
                }
            }

            return sb.ToString();
        }

        private static void CheckIsNotEmpty(string argument, string argumentName)
        {
            if (String.IsNullOrEmpty((argument ?? string.Empty).Trim()))
            {
                throw new ArgumentNullException(argumentName);
            }
        }
    }
}
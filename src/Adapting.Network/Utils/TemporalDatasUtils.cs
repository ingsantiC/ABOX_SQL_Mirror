using System.Linq;
using Adapting.Core.Portal;
using Adapting.Core.TempData;

namespace Adapting.Network.Utils
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Core.Web.Settings;
    using Castle.Core.Internal;
    using Microsoft.Practices.ServiceLocation;

    public static class TemporalDatasUtils
    {
        private static ITemporalDataService _tempDataService;

        private static ITemporalDataService TempDataService
        {
            get
            {
                if (_tempDataService != null)
                    return _tempDataService;
                return _tempDataService = ServiceLocator.Current.GetInstance<ITemporalDataService>();

            }
        }

        public static class Cookies
        {
            private static ICookieContainer Cookie
            {
                get { return ServiceLocator.Current.GetInstance<ICookieContainer>(); }
            }

            private static int GetDaysToExpireCookies()
            {
                var settings = ServiceLocator.Current.GetInstance<IGlobalSettings>();
                return settings.DaysToKeepCookies;
            }

            public static string GetCookieValue(string key)
            {
                return GetDaysToExpireCookies() <= 0 ? null : Cookie.GetValue<string>(key);
            }

            public static void SetCookieValue(string key, string value)
            {
                var daysToExpire = GetDaysToExpireCookies();
                daysToExpire = daysToExpire <= 0 ? 1 : daysToExpire;
                Cookie.SetValue(key, value, DateTime.Now.AddDays(daysToExpire));
            }
        }

        public static class Sessions
        {
            private static ISessionContainer Session
            {
                get { return ServiceLocator.Current.GetInstance<ISessionContainer>(); }
            }

            private static T GetSessionValue<T>(string key)
            {
                return Session.GetValue<T>(key);
            }

            private static void SetSessionValue(string key, object value)
            {
                Session.SetValue(key, value);
            }

            private static T GetSessionDictionaryValue<T>(string key, string userKey)
            {
                var dictionary = GetSessionValue<Dictionary<string, T>>(key);
                T result;
                if (dictionary != null && dictionary.TryGetValue(userKey, out result))
                {
                    return result;
                }
                return default(T);
            }

            private static void SetSessionDictionaryValue<T>(string key, string userKey, T value)
            {
                var dictionary = GetSessionValue<Dictionary<string, T>>(key) ?? new Dictionary<string, T>();

                if (dictionary.ContainsKey(userKey))
                {
                    dictionary[userKey] = value;
                }
                else
                {
                    dictionary.Add(userKey, value);
                }
                SetSessionValue(key,dictionary);
            }

            private static string GetSessionDBValue(string userkey, string username = "", bool withoutDaysToExpireCookies = false)
            {
                var usernameSite = string.Format("{0}_{1}", username, TemporalDatasUtils.Sessions.CurrentSiteView.Get().Domain);
                var tempResult = TempDataService.FindAllTemporalDatas().Where(x => x.Code.ToLower() == userkey.ToLower() && x.Username.ToLower() == usernameSite.ToLower());
                if (!tempResult.Any())
                {
                    return null;

                }
                LoadAllDBToSession(username, withoutDaysToExpireCookies);

                var result = GetSessionValue<string>(userkey);



                if (!result.IsNullOrEmpty()) return result;

                result = withoutDaysToExpireCookies ? DataBase.GetWithoutDaysToExpireCookies(userkey) : DataBase.Get(userkey);
                if (!result.IsNullOrEmpty())
                {
                    SetSessionValue(userkey, result);
                }


                return result;
            }

            private static void SetSessionDBValue(string userkey, string value, string username, string description, DateTime dateToExpire = new DateTime())
            {
                SetSessionValue(userkey, value);
                if (dateToExpire == new DateTime())
                {
                    DataBase.Set(userkey, value, username, description);
                }
                else
                {
                    DataBase.SetWithoutDaysToExpireCookies(userkey, value, username, dateToExpire, description);
                }                
            }

            private static void LoadAllDBToSession(string username, bool withoutDaysToExpireCookies = false)
            {
                const string keyLoaded = "isDBtoSessionLoaded";
                var isLoaded = GetSessionValue<bool>(keyLoaded);
                if (isLoaded) return;

                foreach (var tempData in DataBase.GetAllKeysDB(username, withoutDaysToExpireCookies))
                {
                    SetSessionValue(tempData.Key,tempData.Value);
                }
                SetSessionValue(keyLoaded,true);
            }

            /// <summary>
            /// Entidad por defecto para realizar busquedas simples por modulo y usuario.
            /// </summary>
            public static class SimpleSearchDefaultEntitySession
            {
                private const string Key = "defaultEntityByModuleSimpleSearch";

                public static string Get(string username, string module)
                {
                    return GetSessionDictionaryValue<string>(Key, GetUserKey(username, module));
                }

                public static void Set(string username, string module, string value)
                {
                    if (!username.IsNullOrEmpty() && !module.IsNullOrEmpty())
                    {
                        SetSessionDictionaryValue(Key, GetUserKey(username, module), value);
                    }
                }

                private static string GetUserKey(string username, string module)
                {
                    return string.Format("simpleSearch_{0}_{1}", username, module);
                }
            }

            /// <summary>
            /// Entidad por defecto para realizar busquedas simples por modulo y usuario.
            /// </summary>
            public static class CurrentSiteView
            {
                private const string Key = "currentSiteView";

                public static SiteView Get()
                {
                    var result = GetSessionValue<SiteView>(Key);
                    if (result != null) return result;

                    var siteService = ServiceLocator.Current.GetInstance<ISiteService>();
                    result = siteService.GetCurrentSiteView();

                    Set(result);
                    return result;
                }

                public static void Set(SiteView currentSiteView)
                {
                    if (currentSiteView != null)
                    {
                        SetSessionValue(Key, currentSiteView);
                    }
                }
            }

            /// <summary>
            /// Contiene los árboles 
            /// </summary>
            public static class TreeSession
            {
                public static string FolderBrowser = "folderBrowser";
                public static string DocumentTypes = "documentTypes";
                public static string CaseFolderTypes = "caseFolderTypes";
                public static string ContainerBrowser = "containerBrowser";
                public static string OrganizationBrowser = "organizationBrowser";

                public static StringBuilder Get(string browsername, string type)
                {
                    return Get(null, browsername, type);
                }

                public static StringBuilder Get(string username, string browsername, string type)
                {
                    var result = GetSessionDBValue(GetUserKey(username, browsername, type), username);
                    if (result.IsNullOrEmpty()) return null;
                    return new StringBuilder(result);
                }

                public static void Set(string browsername, StringBuilder value, string type)
                {
                    Set(null, browsername, value, type);
                }

                public static void Set(string username, string browsername, StringBuilder value, string type)
                {
                    if (!browsername.IsNullOrEmpty() && value != null)
                    {
                        SetSessionDBValue(GetUserKey(username, browsername, type), value.ToString(), username, GetDescription(username, browsername, type));
                    }
                }

                private static string GetUserKey(string username, string browsername, string type)
                {
                    return string.Format("{0}Tree_{1}_{2}_{3}", type, username ?? "ALL", browsername, GetUniquePath());
                }

                private static string GetDescription(string username, string browsername, string type)
                {
                    return string.Format("{0}Tree({1}) para el usuario {2} en el dominio {3}", type, browsername, username ?? "ALL", GetUniquePath());
                }
            }

            /// <summary>
            /// Contiene los menus a la izquierda 
            /// </summary>
            public static class MenuEntrySession
            {
                public static string Get(string username, Guid menuEntryId)
                {
                    return GetSessionDBValue(GetUserKey(username, menuEntryId), username);
                }

                public static void Set(string username, Guid menuEntryId, string value)
                {
                    if (!username.IsNullOrEmpty() && menuEntryId != Guid.Empty)
                    {
                        SetSessionDBValue(GetUserKey(username, menuEntryId), value, username, GetDescription(username, menuEntryId));
                    }
                }

                private static string GetUserKey(string username, Guid menuEntryId)
                {
                    return string.Format("menuEntry_{0}_{1}_{2}", username, menuEntryId, GetUniquePath());
                }

                private static string GetDescription(string username, Guid menuEntryId)
                {
                    return string.Format("MenuEntry({0}) para el usuario {1} en el dominio {2}", menuEntryId, username, GetUniquePath());
                }
            }

            /// <summary>
            /// Contiene los menus a la izquierda 
            /// </summary>
            public static class MenuSession
            {
                public static string Get(string username)
                {
                    return GetSessionDBValue(GetUserKey(username), username);
                }

                public static void Set(string username, string value)
                {
                    if (!username.IsNullOrEmpty())
                    {
                        SetSessionDBValue(GetUserKey(username), value, username, GetDescription(username));
                    }
                }

                private static string GetUserKey(string username)
                {
                    return string.Format("menu_{0}_{1}", username, GetUniquePath());
                }

                private static string GetDescription(string username)
                {
                    return string.Format("Menu para el usuario {0} en el dominio {1}", username, GetUniquePath());
                }
            }

            /// <summary>
            /// Listados en general de guids
            /// </summary>
            public static class ListOfGuids
            {
                public static string AboxRootfolders = "Aboxrootfolders";
                public static string AboxRootContainers = "Aboxrootcontainers";

                public static IEnumerable<Guid> Get(string username, string key)
                {
                    var guidstring = GetSessionDBValue(GetUserKey(username, key), username);
                    if (guidstring.IsNullOrEmpty()) return null;
                    var guids = guidstring.Split(',');
                    var result = new List<Guid>();
                    foreach (var guid in guids)
                    {
                        Guid guidr;
                        if (!Guid.TryParse(guid, out guidr)) continue;
                        if (!result.Contains(guidr)) result.Add(guidr);
                    }
                    return result.Count > 0 ? result : null;

                }

                public static void Set(string username, string key, IEnumerable<Guid> guids, string description = "not specified")
                {
                    var enumerable = guids as Guid[] ?? guids.ToArray();
                    if (!key.IsNullOrEmpty() && guids != null && enumerable.Any())
                    {
                        var guidstring = string.Join(",", enumerable);
                        SetSessionDBValue(GetUserKey(username, key), guidstring, username, GetDescription(username, description));
                    }
                }

                private static string GetUserKey(string username, string key)
                {
                    return string.Format("guids_{0}_{1}", username, key);
                }

                private static string GetDescription(string username, string descripcion)
                {
                    return string.Format("List of guids of {0} from {1}", username, descripcion.IsNullOrEmpty() ? "not specified" : descripcion);
                }
            }

            /// <summary>
            /// Almacera variables temporales en el servidor.
            /// </summary>
            public static class ServerVariables
            {
                public static string Get(string key, string username, bool withoutDaysToExpireCookies = true)
                {
                    return GetSessionDBValue(key, username, withoutDaysToExpireCookies);
                }

                public static void Set(string key, string value, string username, DateTime dateToExpire = new DateTime())
                {
                    if (!key.IsNullOrEmpty())
                    {
                        SetSessionDBValue(key, value, username, "Temporary variable", dateToExpire);
                    }
                }

                public static void Delete(string key)
                {
                    Session.Remove(key);
                    DataBase.Delete(key);
                }
            }

            private static string GetUniquePath()
            {
                var url = System.Web.HttpContext.Current.Request.Url;
                var result = "";

                if (GlobalSettings.Current.SiteViewMode == SiteView.PathMode)
                {
                    result = url.Segments[1].Replace("/", "");
                }
                else
                {
                    result = url.AbsoluteUri.Split('.')[0];
                }
                return result;
            }

        }

        private static class DataBase
        {
            private static ITemporalDataService _tempDataService;

            private static ITemporalDataService TempDataService
            {
                get
                {
                    if (_tempDataService != null)
                        return _tempDataService;
                    return _tempDataService = ServiceLocator.Current.GetInstance<ITemporalDataService>();

                }
            }

            private static int GetDaysToExpireCookies()
            {
                var settings = ServiceLocator.Current.GetInstance<IGlobalSettings>();
                return settings.DaysToKeepCookies;
            }

            public static string Get(string code)
            {
                if (GetDaysToExpireCookies() < 1) return null;
                var tempData = TempDataService.GetTemporalData(code);
                return tempData != null ? tempData.Value : null;
            }

            public static string GetWithoutDaysToExpireCookies(string code)
            {
                var tempData = TempDataService.GetTemporalData(code);
                return tempData != null ? tempData.Value : null;
            }

            public static void Set(string code, string value, string username, string description)
            {
                var days = GetDaysToExpireCookies();
                if (days == 0) return;
                days = days < 0 ? days * -1 : days;
                TempDataService.SetTemporalData(code, value, username, DateTime.Now.ToUniversalTime().AddDays(days), description);
            }
            public static void SetWithoutDaysToExpireCookies(string code, string value, string username, DateTime dateToExpire, string description)
            {
                TempDataService.SetTemporalData(code, value, username, dateToExpire.ToUniversalTime(), description);
            }
            public static void Delete(string code)
            {
                var tempData = TempDataService.GetTemporalData(code);
                if (tempData != null) TempDataService.DeleteTemporalData(tempData);
            }

            public static Dictionary<string, string> GetAllKeysDB(string username, bool withoutDaysToExpireCookies = false)
            {
                var result = TempDataService.FindAllTemporalDatas(username)
                    .AsEnumerable()  // Asegura que el procesamiento se haga en memoria después de traer los datos desde la base de datos
                    .GroupBy(x => x.Code)  // Agrupamos por Code
                    .ToDictionary(g => g.Key, g => g.First().Value);  // Tomamos el primer Value de cada grupo

                //var result = TempDataService.FindAllTemporalDatas(username).ToDictionary(x => x.Code, x => x.Value);
                return GetDaysToExpireCookies() < 1 && !withoutDaysToExpireCookies ? new Dictionary<string, string>() : result;
            }
        }
    }
}


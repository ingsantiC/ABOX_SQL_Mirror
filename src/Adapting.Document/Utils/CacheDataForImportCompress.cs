using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Utils
{
    class CacheDataForImportCompress
    {
        private static volatile CacheDataForImportCompress instance;
        private static object syncRoot = new object();

        private readonly IDictionary<string, object> CacheData;

        private CacheDataForImportCompress()
        {
            this.CacheData = new Dictionary<string, object>();
        }

        /// <summary>
        /// Obtiene una instancia de la caché de objetos.
        /// </summary>
        /// <value>La instancia de la caché.</value>
        public static CacheDataForImportCompress Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                        {
                            instance = new CacheDataForImportCompress();
                        }
                    }
                }

                return instance;
            }
        }

        /// <summary>
        /// Agrega elemento a la cache.
        /// </summary>
        public void AddData(string key, object ob)
        {
            try
            {
                if (string.IsNullOrEmpty(key))
                    return;

                if (CacheData.ContainsKey(key))
                {
                    CacheData.Remove(key);
                }

                CacheData.Add(key, ob);

            }
            catch (Exception ex)
            {
                throw new Exception($"Error caching data: {ex.Message}");
            }

        }

        /// <summary>
        /// Obtiene elemento a la cache.
        /// </summary>
        public object GetData(string key)
        {
            try
            {
                if (CacheData.TryGetValue(key, out object resultData))
                {
                    return resultData;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error caching data: {ex.Message}");
            }

            return null;
        }

        /// <summary>
        /// Elimina elemento a la cache.
        /// </summary>
        public void RemoveData(string key)
        {
            try
            {
                if (string.IsNullOrEmpty(key))
                    return;

                if (CacheData.ContainsKey(key))
                {
                    CacheData.Remove(key);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error caching data: {ex.Message}");
            }
        }

        /// <summary>
        /// Limpia la cache.
        /// </summary>
        public void ClearDatas()
        {
            try
            {
                CacheData.Clear();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error caching data: {ex.Message}");
            }
        }
    }
}

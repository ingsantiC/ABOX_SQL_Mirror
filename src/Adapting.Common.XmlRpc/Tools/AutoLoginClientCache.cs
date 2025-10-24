namespace Adapting.Common.XmlRpc.Tools
{
    using System;
    using System.Collections.Generic;
    using System.Security.Authentication;

    /// <summary>
    /// Mantiene una cache temporal de usuarios para que puedan hacer un autologin pasando un token en una url
    /// </summary>
    public class AutoLoginClientCache
    {
        private readonly TimeSpan sessionTimeout = new TimeSpan(24, 0, 0);

        private static volatile AutoLoginClientCache instance;
        private static object syncRoot = new object();

        private readonly IDictionary<string, ClientCacheData> clientSessions;

        /// <summary>
        /// Nombre del parámetro que se debe indicar en la url para hacer el autologin
        /// </summary>
        public static string ParameterName = "usertoken";

        private AutoLoginClientCache()
        {
            this.clientSessions = new Dictionary<string, ClientCacheData>();
        }

        /// <summary>
        /// Obtiene una instancia de la caché de tokens.
        /// </summary>
        /// <value>La instancia de la caché.</value>
        public static AutoLoginClientCache Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                        {
                            instance = new AutoLoginClientCache();
                        }
                    }
                }

                return instance;
            }
        }

        /// <summary>
        /// Valida si la sesión está vigente
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public bool IsValidSession(string sessionId)
        {
            if (!clientSessions.ContainsKey(sessionId))
            {
                return false;
            }

            var sessionDate = clientSessions[sessionId].LastUpdate;

            if (sessionDate.Add(sessionTimeout) < DateTime.Now)
            {
                return false;
            }

            // Actualiza el último acceso
            clientSessions[sessionId].LastUpdate = DateTime.Now;

            return true;
        }

        /// <summary>
        /// Obtiene el código del usuario que se ha indicado al iniciar la sesión.
        /// </summary>
        /// <param name="token">Id de la sesión</param>
        /// <returns>Código del usuario</returns>
        /// <exception cref="InvalidCredentialException">Esta excepción ocurre cuando el Id especificado no existe o ha caducado.</exception>
        public string GetSessionUser(string token)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            return clientSessions[token].UserName;
        }

        /// <summary>
        /// Añade una sesión a la caché de tokens
        /// </summary>
        /// <param name="sessionId"></param>
        /// <param name="userName"></param>
        public void AddSession(string sessionId, string userName)
        {
            if (!clientSessions.ContainsKey(sessionId))
            {
                clientSessions.Add(sessionId, new ClientCacheData {LastUpdate = DateTime.Now, UserName = userName});
            }
        }

        /// <summary>
        /// Elimina la sesión de la caché. De no llamarse al método, la sesión caducará cuando venza el timeout.
        /// </summary>
        /// <param name="sessionId">Id de la sesión.</param>
        public void RemoveSession(string sessionId)
        {
            if (clientSessions.ContainsKey(sessionId))
            {
                clientSessions.Remove(sessionId);
            }
        }

        private class ClientCacheData
        {
            public string UserName { get; set; }
            public DateTime LastUpdate { get; set; }            
        }       
    }
}

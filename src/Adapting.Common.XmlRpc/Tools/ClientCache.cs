namespace Adapting.Common.XmlRpc.Tools
{
    using System;
    using System.Collections.Generic;
    using System.Security.Authentication;

    /// <summary>
    /// Esta clase implementa una caché de Tokens de cliente que se puede usar para crear
    /// servicios web con XML-RPC usando autenticación simple.
    /// 
    /// Esta clase implementa un singleton thread-safe
    /// http://msdn.microsoft.com/en-us/library/ms998558.aspx
    /// </summary>
    public class ClientCache
    {
        private readonly TimeSpan sessionTimeout = new TimeSpan(12, 0, 0);

        private static volatile ClientCache instance;
        private static object syncRoot = new object();

        private readonly IDictionary<string, ClientCacheData> clientSessions;

        private ClientCache()
        {
            this.clientSessions = new Dictionary<string, ClientCacheData>();
        }

        /// <summary>
        /// Obtiene una instancia de la caché de tokens.
        /// </summary>
        /// <value>La instancia de la caché.</value>
        public static ClientCache Instance
        {
            get
            {
                if (instance == null)
                {
                    lock (syncRoot)
                    {
                        if (instance == null)
                        {
                            instance = new ClientCache();
                        }
                    }
                }

                return instance;
            }
        }

        private bool IsValidSession(string sessionId)
        {
            if (!clientSessions.ContainsKey(sessionId))
            {
                return false;
            }

            var sessionDate = clientSessions[sessionId].LastUpdate;
            
            // Comprobamos si no ha expirado la sesión
            if (sessionDate.Add(clientSessions[sessionId].SessionTimeout) < DateTime.Now)
            {
                return false;
            }

            // Actualiza el último acceso
            clientSessions[sessionId].LastUpdate = DateTime.Now;

            return true;
        }

        public void AddSession(string sessionId, string userName, AccessLevel level, string documentCode)
        {
            AddSession(sessionId, userName, level, documentCode, false);
        }

        /// <summary>
        /// Añade una sesión a la caché de tokens con los parámetros correspondientes.
        /// </summary>
        /// <param name="sessionId">Id de la sesión.</param>
        /// <param name="userName">Código del usuario autenticado.</param>
        /// <param name="level">Nivel de acceso.</param>
        /// <param name="documentCode">Código del documento, si aplica para el nivel especificado.</param>
        /// <param name="rememberMe">Indica si la sesión expirará en 30 min o más</param>
        [Obsolete("Usar el metodo AddSession(sessionId, userName, level, documentCode, rememberMe, deviceToLogin)")]
        public void AddSession(string sessionId, string userName, AccessLevel level, string documentCode, bool rememberMe)
        {
            AddSession(sessionId, userName, level, documentCode, rememberMe, "Dispositivo desconocido");
        }

        /// <summary>
        /// Añade una sesión a la caché de tokens con los parámetros correspondientes.
        /// </summary>
        /// <param name="sessionId">Id de la sesión.</param>
        /// <param name="userName">Código del usuario autenticado.</param>
        /// <param name="level">Nivel de acceso.</param>
        /// <param name="documentCode">Código del documento, si aplica para el nivel especificado.</param>
        /// <param name="rememberMe">Indica si la sesión expirará en 30 min o más</param>
        /// <param name="deviceToLogin">Indica el dispositivo desde el que se esta accediendo al servicio web</param>
        public void AddSession(string sessionId, string userName, AccessLevel level, string documentCode, bool rememberMe, string deviceToLogin)
        {
            if (!clientSessions.ContainsKey(sessionId))
            {
                var timeout = sessionTimeout;

                if (rememberMe)
                {
                    timeout = new TimeSpan(2, 0, 0, 0);
                }

                if(string.IsNullOrEmpty(deviceToLogin))
                {
                    deviceToLogin = "Dispositivo desconocido";
                }

                clientSessions.Add(sessionId, new ClientCacheData
                {
                    LastUpdate = DateTime.Now,
                    UserName = userName,
                    SessionTimeout = timeout,
                    Level = level,
                    EntityCode = documentCode,
                    DeviceToLogin = deviceToLogin
                });
            }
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
                clientSessions.Add(sessionId, new ClientCacheData
                                                  {
                                                      LastUpdate = DateTime.Now,
                                                      SessionTimeout = sessionTimeout,
                                                      UserName = userName
                                                  });
            }
        }

        /// <summary>
        /// Elimina la sesión de la caché. De no llamarse al método, la sesión caducará cuando venza el timeout.
        /// </summary>
        /// <param name="sessionId">Id de la sesión.</param>
        public void RemoveSession(string sessionId)
        {
            if (sessionId != null && clientSessions.ContainsKey(sessionId))
            {
                clientSessions.Remove(sessionId);
            }
        }

        /// <summary>
        /// Este método valida que el id de sesión (token) es válido. Debería llamarse cada vez que
        /// se pasa como parámetro dicho token.
        /// Además, este método actualiza el último uso del token de modo que no vencerá hasta transcurrido el timeout.
        /// </summary>
        /// <param name="token">Id de la sesión</param>
        /// <exception cref="InvalidCredentialException">Esta excepción ocurre cuando el Id especificado no existe o ha caducado.</exception>
        public void ValidateSession(string token)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }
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
        /// Obtiene el nivel de acceso de la sesión.
        /// </summary>
        /// <param name="token">El id de la sesión.</param>
        /// <returns>El nivel de acceso de esta sesión</returns>
        /// <exception cref="InvalidCredentialException">Esta excepción ocurre cuando el Id especificado no existe o ha caducado.</exception>
        public AccessLevel GetSessionLevel(string token)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            return clientSessions[token].Level;
        }

        /// <summary>
        /// Obtiene el dispositivo de acceso de la sesión indicada.
        /// </summary>
        /// <param name="token">El id de la sesión.</param>
        /// <returns>El nivel de acceso de esta sesión</returns>
        /// <exception cref="InvalidCredentialException">Esta excepción ocurre cuando el Id especificado no existe o ha caducado.</exception>
        public string GetSessionDeviceToLogin(string token)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            return clientSessions[token].DeviceToLogin;
        }

        /// <summary>
        /// Obtiene el código del documento de la sesión indicada.
        /// </summary>
        /// <param name="token">El id de la sesión.</param>
        /// <returns>El código del documento de la sesión.</returns>
        /// <exception cref="InvalidCredentialException">Esta excepción ocurre cuando el Id especificado no existe o ha caducado.</exception>
        public string GetSessionEntityCode(string token)
        {
            if (!IsValidSession(token) || string.IsNullOrEmpty(clientSessions[token].EntityCode))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            return clientSessions[token].EntityCode;
        }

        /// <summary>
        /// Añade un valor al diccionario interno.
        /// </summary>
        /// <param name="token">Un identificador válido de sesión.</param>
        /// <param name="key">La clave del valor a almacenar.</param>
        /// <param name="value">El valor a almacenar, como una cadena.</param>
        public void AddValue(string token, string key, string value)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            var data = clientSessions[token];

            if (data.Dictionary == null)
            {
                data.Dictionary = new Dictionary<string, string>();
            }

            if (data.Dictionary.ContainsKey(key))
            {
                data.Dictionary[key] = value;
            }
            else
            {
                data.Dictionary.Add(key, value);
            }
        }

        /// <summary>
        /// Obtiene el valor almacenado en el diccionario interno con la clave proporcionada.
        /// </summary>
        /// <param name="token">Un identificador válido de sesión.</param>
        /// <param name="key">La clave del valor a recuperar.</param>
        /// <returns>El valor a recuperar o una cadena vacía si no se ecuentra.</returns>
        public string GetValue(string token, string key)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            var data = clientSessions[token];

            if (data.Dictionary != null && data.Dictionary.ContainsKey(key))
            {
                return data.Dictionary[key];
            }

            return string.Empty;
        }

        /// <summary>
        /// Añade un valor al campo que después será actualizado en el documento.
        /// Si el valor es vacío, se eliminará de la colección
        /// </summary>
        /// <param name="token">The token.</param>
        /// <param name="fieldCode">The code field.</param>
        /// <param name="value">The value.</param>
        public void AddFieldValue(string token, string fieldCode, string value)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            var data = clientSessions[token];

            if (data.FieldValues == null)
            {
                data.FieldValues = new Dictionary<string, string>();
            }

            if (data.FieldValues.ContainsKey(fieldCode))
            {
                data.FieldValues[fieldCode] = value;
            }
            else
            {
                data.FieldValues.Add(fieldCode, value);
            }
        }

        /// <summary>
        /// Borrra el fieldValue de la colección de caché
        /// </summary>
        /// <param name="token"></param>
        /// <param name="fieldCode"></param>
        public void RemoveFieldValue(string token, string fieldCode)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            var data = clientSessions[token];

            if (data.FieldValues == null)
            {
                return;
            }

            if (data.FieldValues.ContainsKey(fieldCode))
            {
                data.FieldValues.Remove(fieldCode);
            }            
        }

        /// <summary>
        /// Obtiene los valores de los metadatos del documento asociado con la sesión actual.
        /// </summary>
        /// <param name="token">El id de la sesión.</param>
        /// <returns>Un diccionario con los pares clave valor como cadenas independientemente del tipo de dato.</returns>
        /// <exception cref="InvalidCredentialException">Esta excepción ocurre cuando el Id especificado no existe o ha caducado.</exception>
        public IDictionary<string, string> GetFieldValues(string token)
        {
            if (!IsValidSession(token))
            {
                throw new InvalidCredentialException("No está autorizado o la sesión ha caducado.");
            }

            var data = clientSessions[token];

            return data.FieldValues ?? new Dictionary<string, string>();
        }

        private class ClientCacheData
        {
            public string UserName { get; set; }
            public DateTime LastUpdate { get; set; }
            public TimeSpan SessionTimeout { get; set; }
            public AccessLevel Level { get; set; }
            public string EntityCode { get; set; }
            public IDictionary<string, string> FieldValues { get; set; }
            public IDictionary<string, string> Dictionary { get; set; }
            public string DeviceToLogin { get; set; }
        }

        /// <summary>
        /// Enumerado con los niveles de acceso que se permiten en el momento del login.
        /// </summary>
        public enum AccessLevel
        {
            /// <summary>
            /// Para solicitar acceso a dar de alta entidades
            /// </summary>
            Create,
            /// <summary>
            /// Para solicitar acceso a realizar consultas al gestor
            /// </summary>
            Query,
            /// <summary>
            /// Si se especifica un código de una entidad existente se permitirá el acceso a realizar cambios en dicha entidad
            /// </summary>
            Update
        }
    }
}

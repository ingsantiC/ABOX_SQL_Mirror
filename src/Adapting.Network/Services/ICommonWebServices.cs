using System;

namespace Adapting.Network.Services
{
    using Common.Interfaces;
    using Common.XmlRpc;

    public interface ICommonWebServices : IService
    {
        XmlRpcResult<int> IsValidSession(string token);

        [Obsolete("Usar el metodo AddSession(sessionId, userName, level, documentCode, rememberMe, deviceToLogin)")]
        XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe);

        XmlRpcResult<string> IniciaSesion(string usuario, string clave, string acceso, bool rememberMe, string deviceToLogin);

        XmlRpcResult<string> StartSesionByMail(string adminUsername, string adminPassword, string acceso, string email);

        XmlRpcResult<string> AutoLogIn(string token, string userToLogIn);

        XmlRpcResult<int> CierraSesion(string token);

        XmlRpcResult<string> ChangeSessionMode(string token, string access);

        XmlRpcResult<int> UpdateField(string token, string fieldCode, string value);

        XmlRpcResult<string> GetUserLanguage(string token);

        XmlRpcResult<string> GetConfigurationValue(string token, string section, string key);

        XmlRpcResult<int> SendMail(string token, string recipient, string subject, string body);

        /// <summary>
        /// Almacena en el repositorio temporal el username del usuario actual para después poder obtenerlo para auditoria
        /// Se trata de una solución de emergencia mientras no se consiga registrar los inicios de sesión desde webservice como IPrincipal
        /// </summary>
        void SetCurrentUserNameLog(string token, string code);
    }
}

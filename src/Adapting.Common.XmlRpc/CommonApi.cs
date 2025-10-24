namespace Adapting.Common.XmlRpc
{
    using System;
    using System.IO;
    using System.Reflection;
    using System.Text;
    using System.Threading;
    using System.Xml;
    using System.Xml.Serialization;

    /// <summary>
    /// Engloba las propiedades y funciones comunes a todos los webservice de abox
    /// </summary>
    public static class CommonApi
    {
        /// <summary>
        /// La fecha indica que capturadoras serán compatibles con esta versión
        /// </summary>
        public static string ServerIdentity = "[document][abox][2.5][27/07/2011][WSRELEASE:3]";

        /// <summary>
        /// 
        /// </summary>
        [Obsolete("Utilizar Create")]
        public static string CreateDocument
        {
            get { return "{AltasDocument}"; }
        }
        /// <summary>
        /// 
        /// </summary>
        [Obsolete("Utilizar Query")]
        public static string ViewDocument
        {
            get { return "{ConsultasDocument}"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public static string Create
        {
            get { return "{Create}"; }
        }
        /// <summary>
        /// 
        /// </summary>
        public static string Query
        {
            get { return "{Query}"; }
        }

        /// <summary>
        /// 
        /// </summary>
        public static string DefaultErrorCode = "-1";

        /// <summary />
        public static int DefaultIntErrorCode = -1;

        /// <summary>
        /// 
        /// </summary>
        public static string ModeKey = "__mode__";

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static XmlRpcResult<string> GetServerInfo()
        {
            var version = new AssemblyName(Assembly.LoadFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"bin\Adapting.Common.dll")).FullName).Version;

            var result = string.Format("DateTime={0};Culture={1};AboxVersion={2}", DateTime.Now, Thread.CurrentThread.CurrentCulture.Name, version);

            return new XmlRpcResult<string>
            {
                exitvalue = result,
                errormsg = string.Empty
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static XmlRpcResult<string> IdentServidor()
        {
            return new XmlRpcResult<string>
            {
                exitvalue = ServerIdentity,
                errormsg = string.Empty
            };
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exitValue"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static XmlRpcResult<T> XmlRpcResult<T>(T exitValue)
        {
            return XmlRpcResult(exitValue, string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="exitValue"></param>
        /// <param name="message"></param>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static XmlRpcResult<T> XmlRpcResult<T>(T exitValue, string message)
        {
            var result = new XmlRpcResult<T>
            {
                exitvalue = exitValue,
                errormsg = message
            };

            return result;
        }


        public static string Serialize<T>(T o)
        {
            return Serialize(o, true);
        }

        public static string Serialize<T>(T o, bool indent)
        {
            var xmlsb = new StringBuilder();
            var serializer = new XmlSerializer(typeof(T));

            var settings = new XmlWriterSettings { Encoding = Encoding.UTF8, OmitXmlDeclaration = true, Indent = indent };

            using (var xmlwriter = XmlWriter.Create(xmlsb, settings))
            {
                serializer.Serialize(xmlwriter, o);
            }

            return xmlsb.ToString().Replace("\r\n", string.Empty);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static string CreateToken()
        {
            return Guid.NewGuid().ToString("N");
        }
    }
}

namespace Adapting.Core.TestHelpers.Helpers
{
    using System;
    using System.IO;
    using System.Security.Principal;
    using System.Web;
    using System.Web.Hosting;

    /// <summary>
    /// De http://haacked.com/archive/2005/06/11/Simulating_HttpContext.aspx
    /// </summary>
    public class FakeHttpRequest : SimpleWorkerRequest
    {
        private readonly string host;

        /// <summary>
        /// Initializes a new instance of the <see cref="FakeHttpRequest"/> class.
        /// </summary>
        /// <param name="appVirtualDir">The app virtual dir.</param>
        /// <param name="appPhysicalDir">The app physical dir.</param>
        /// <param name="page">The page requested.</param>
        /// <param name="query">The query string.</param>
        /// <param name="output">The output writer.</param>
        /// <param name="host">The server name.</param>
        public FakeHttpRequest(string appVirtualDir, string appPhysicalDir, string page, string query, TextWriter output, string host)
            : base(appVirtualDir, appPhysicalDir, page, query, output)
        {
            if (string.IsNullOrEmpty(host))
            {
                throw new ArgumentNullException("host", "Host cannot be empty");
            }

            this.host = host;
        }

         public static void SetHttpContextWithFakeRequest(string host, string application)
         {
             var principal = new GenericPrincipal(new GenericIdentity("test"), new[] {"admin"});

             SetHttpContextWithFakeRequest(host, application, principal);
         }

        /// <summary>
        /// Sets the HTTP context with fake request.
        /// </summary>
        /// <param name="host">The server name.</param>
        /// <param name="application">The application.</param>
        public static void SetHttpContextWithFakeRequest(string host, string application, IPrincipal principal)
        {
            const string appVirtualDir = "/";
            const string appPhysicalDir = @"C:\Temp\";
            var page = application.Replace("/", string.Empty) + "default.aspx";
            var query = string.Empty;

            TextWriter output = null;

            var request = new FakeHttpRequest(appVirtualDir, appPhysicalDir, page, query, output, host);

            HttpContext.Current = new HttpContext(request)
                                      {
                                          User = principal
                                      };

        }

        /// <summary>
        /// Restores the HTTP context.
        /// </summary>
        public static void RestoreHttpContext()
        {
            HttpContext.Current = null;
        }

        /// <summary>
        /// Cuando se reemplaza en una clase derivada, devuelve el nombre del servidor local.
        /// </summary>
        /// <returns>Nombre del servidor local.</returns>
        public override string GetServerName()
        {
            return this.host;
        }

        /// <summary>
        /// Devuelve la ruta de acceso física correspondiente a la ruta de acceso virtual especificada.
        /// </summary>
        /// <param name="path">Ruta de acceso virtual.</param>
        /// <returns>
        /// Ruta de acceso física que corresponde a la ruta de acceso virtual especificada en el parámetro <paramref name="path"/>.
        /// </returns>
        public override string MapPath(string path)
        {
            return Path.Combine(this.GetAppPath(), path);
        }
    }
}

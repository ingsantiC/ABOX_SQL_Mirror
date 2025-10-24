namespace Adapting.Web
{
    using System;
    using System.ComponentModel.Composition;
    using System.ComponentModel.Composition.Hosting;
    using System.Data;
    using System.Data.SqlClient;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Hosting;
    using System.Web.Mvc;
    using System.Web.Routing;
    using Adapting.Core.Membership;
    using Castle.Windsor;
    using Common.Logging;
    using Common.Util;
    using Core.Web.ActionFilters;
    using Microsoft.Practices.ServiceLocation;
    using Network.Services;
    using NHibernate.Burrow;
    using Configuration = NHibernate.Cfg.Configuration;
    using Npgsql;

    internal class BootStrapper
    {
        public BootStrapper(ILogger log)
        {
            this.Logger = log;

            LoadApplicationData();            
        }

        private ILogger Logger { get; set; }

        internal void CreateTestData(Configuration cfg)
        {
            var connString = new BurrowFramework().BurrowEnvironment.Configuration.DBConnectionString(typeof(User));

            using (var conn = new SqlConnection(connString))
            {
                conn.Open();

                // TODO :: de momento utilizo la tabla de usuarios para comprobar si la estructura de la BD ya esta creada
                var da = new SqlDataAdapter("select * from users", conn);
                var ds = new DataSet();

                try
                {
                    da.Fill(ds);
                    var dr = ds.CreateDataReader();

                    if (!dr.HasRows)
                    {
                        throw new Exception("No hay datos en la BD");
                    }
                }
                catch (SqlException ex)
                {
                    // Si entro aquí quiere decir que no hay tablas en la BD, por tanto inicializo todo
                    Logger.Debug(string.Format("Error message: {0}", ex.Message));
                    var applicationService = ServiceLocator.Current.GetInstance<IApplicationService>();

                    Logger.Debug("Inicializando aplicación");
                    applicationService.Initialize();
                }
            }
        }

        internal void CreateTestDataPostgreSql(Configuration cfg)
        {
            var connString = new BurrowFramework().BurrowEnvironment.Configuration.DBConnectionString(typeof(User));

            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                // TODO :: de momento utilizo la tabla de usuarios para comprobar si la estructura de la BD ya esta creada
                var da = new NpgsqlDataAdapter("select * from dbo.users", conn);
                var ds = new DataSet();

                try
                {
                    // Execute the query and obtain a result set
                    da.Fill(ds);
                    var dr = ds.CreateDataReader();

                    if (!dr.HasRows)
                    {
                        throw new Exception("No hay datos en la BD");
                    }
                }
                catch (SqlException ex)
                {
                    // Si entro aquí quiere decir que no hay tablas en la BD, por tanto inicializo todo
                    Logger.Debug(string.Format("Error message: {0}", ex.Message));

                    var applicationService = ServiceLocator.Current.GetInstance<IApplicationService>();

                    Logger.Debug("Inicializando aplicación");
                    applicationService.Initialize();
                }
            }
        }

        internal void RegisterRoutes(RouteCollection routes)
        {
            // Ver http://weblogs.asp.net/rashid/archive/2009/04/03/asp-net-mvc-best-practices-part-2.aspx
            // Desactivar comprobación de existencia de ficheros
            //routes.RouteExistingFiles = true
            // Ignorar ficheros normales
            routes.IgnoreRoute("{file}.html");
            // Ignorar axd
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");
            // Ignorar svc
            routes.IgnoreRoute("{resource}.svc/{*pathInfo}");
            // Ignorar contenidos estáticos
            routes.IgnoreRoute("Content/{*pathInfo}");
            // Ignorar favicon
            routes.IgnoreRoute("{*favicon}", new { favicon = @"(.*/)?favicon.([iI][cC][oO]|[gG][iI][fF])(/.*)?" });

            routes.MapRoute(
                "Admin_elmah",
                "Core/elmah/{type}",
                new {action = "Index", controller = "Elmah", type = UrlParameter.Optional}
                );

            // Registramos modulos, contenidos y acciones
            routes.MapRoute(
                "Default",
                "{controller}/{action}/{id}",
                new { controller = "Home", action = "Index", id = string.Empty, area = "Network" },
                null,
                new[] { "Adapting.Network.Web.Controllers" }
                );

            routes.MapRoute("Login", "Login/{action}", new { controller = "Login", action = "Login", area = "Network" });

            routes.MapRoute("NotFound", "{*url}", new { controller = "Errors", action = "Http404", id = string.Empty, area = "Network" });


        }

        internal void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            GlobalFilters.Filters.Add(new ValidateLicenseAttribute());

            var filter = GlobalFilters.Filters.FirstOrDefault(f => f.Instance is HandleErrorAttribute);

            var handler = new CustomHandleErrorAttribute();

            if (filter != null)
            {
                GlobalFilters.Filters.Remove(filter.Instance);
            }

            GlobalFilters.Filters.Add(handler);

            var resourceNotFoundHandler = new HandleResourceNotFoundAttribute();
            GlobalFilters.Filters.Add(resourceNotFoundHandler);
        }

        internal CompositionContainer ComposeApplication(IWindsorContainer container, params string[] locations)
        {
            string path;

            if (HostingEnvironment.IsHosted)
            {
                path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin");
            }
            else
            {
                path = AppDomain.CurrentDomain.BaseDirectory;
            }

            var catalog = new AggregateCatalog();

            foreach (var location in locations)
            {
                catalog.Catalogs.Add(new DirectoryCatalog(path, location));
            }

            var mefContainer = new CompositionContainer(catalog);
            var batch = new CompositionBatch();

            batch.AddExportedValue(container);

            mefContainer.Compose(batch);

            return mefContainer;
        }

        private static void LoadApplicationData()
        {
            if (HttpContext.Current != null)
            {
                var app = HttpContext.Current.Application;

                var version = AssemblyUtils.GetAssemblyVersion(typeof(User).Assembly);

                var buildDate = AssemblyUtils.GetBuildDate(typeof(User).Assembly);

                app["version"] = version;
                app["buildDate"] = buildDate;
            }
        }
    }
}

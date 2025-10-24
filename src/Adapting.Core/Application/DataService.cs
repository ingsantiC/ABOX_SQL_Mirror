// <copyright file="DataService.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2009-04-24</date>
// <summary>DataService</summary>

namespace Adapting.Core.Application
{
    using System;
    using System.Collections.Generic;
    using System.Data.SqlClient;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using Common.Attributes;
    using Membership;
    using NHibernate.Burrow;

    [Service]
    public class DataService : IDataService
    {
        private const string ScriptPath = "Scripts";

        private readonly string path;

        public DataService()
        {
            var di = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            
            if (di.Parent != null && di.Parent.Name == "bin")
            {
                var binFolder = di.Parent;
                if (binFolder.Parent != null)
                {
                    this.path = Path.Combine(binFolder.Parent.FullName, ScriptPath);
                }
            }
            
            if(string.IsNullOrEmpty(this.path))
            {
                const string pathFormat = "{0}\\{1}\\";

                this.path = Directory.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin")) 
                    ? string.Format(CultureInfo.InvariantCulture, pathFormat, Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bin"), ScriptPath) 
                    : string.Format(CultureInfo.InvariantCulture, pathFormat, AppDomain.CurrentDomain.BaseDirectory, ScriptPath);
            }
        }

        public void Initialize()
        {
            // Inicialización
        }

        public void LoadBasicData()
        {
            this.LoadBasicData(false);
        }

        public void LoadBasicData(bool loadExamples)
        {
            this.RunScripts();

            foreach (var script in this.GetScripts("B*"))
            {
                RunSingleScript(script);
            }

            if (loadExamples)
            {
                foreach (var script in this.GetScripts("E*"))
                {
                    RunSingleScript(script);
                }
                
            }
        }

        public void RunScripts()
        {
            this.RunScripts(this.GetScripts("C*"), this.GetScripts("D*"));
        }

        public void RunScripts(IEnumerable<string> creationScripts, IEnumerable<string> deletionScripts)
        {
            // El borrado debe hacerse en orden inverso
            foreach (var script in deletionScripts.Reverse())
            {
                RunSingleScript(script);
            }

            // Y la creación en el orden proporcionado
            foreach (var script in creationScripts)
            {
                RunSingleScript(script);
            }
        }

        private static string GetSqlScript(string scriptPath)
        {
            if (File.Exists(scriptPath))
            {
                return File.ReadAllText(scriptPath);
            }

            throw new FileNotFoundException("No se encuentra el script SQL: {0}", scriptPath);
        }

        private static void RunSingleScript(string scriptName)
        {
            var connString = new BurrowFramework().BurrowEnvironment.Configuration.DBConnectionString(typeof(User));

            using (var conn = new SqlConnection(connString))
            {
                conn.Open();
                
                var tr = conn.BeginTransaction();

                new SqlCommand(GetSqlScript(scriptName), conn, tr).ExecuteNonQuery();

                tr.Commit();
            }
        }

        private IEnumerable<string> GetScripts(string searchPattern)
        {
            var scripts = new List<string>();
           
            if (Directory.Exists(this.path))
            {
                return Directory.GetFiles(this.path, searchPattern);
            }

            return scripts;
        }

    }
}
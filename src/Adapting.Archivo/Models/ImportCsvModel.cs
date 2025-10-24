using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Mvc;
using Adapting.Core.Web.Models;
using Adapting.Network.Web.Models;
using NHibernate.Validator.Engine;

namespace Adapting.Archivo.Models
{
    public class ImportCsvModel : BaseViewModel, IViewModel
    {
        public HttpPostedFileBase Csv { get; set; }
        public IList<string> ResultMessages { get; set; }
        public bool IsTest { get; set; }
        public int MoveOks { get; set; }
        /// <summary>
        /// Inicio de importación
        /// </summary>
        public int initImport { get; set; }
        /// <summary>
        /// Tamaño de indexación por lotes
        /// </summary>
        public int batchSizeImport { get; set; }
        /// <summary>
        /// Número de líneas en el archivo
        /// </summary>
        public int sizeodCSVImport { get; set; }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public ListInfo ListInfo { get; set; }
        public string FormAction { get; set; }
        public string[] Cultures { get; set; }
        public void Validate(Controller controller)
        {
            
        }
    }
}

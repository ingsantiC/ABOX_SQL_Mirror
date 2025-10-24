using Adapting.Core.Web.Models;
using Adapting.Network.Web.Models;
using NHibernate.Validator.Engine;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace Adapting.Document.Models
{
    public class ImportCompressViewModel : BaseViewModel, IViewModel
    {
        /// <summary>
        /// Token para identificar el cliente que esta importando
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Indica si se sobreescriben los usuarios existentes o no se permite si ya existe
        /// </summary>
        public bool overwrite { get; set; }

        /// <summary>
        /// Inicio de importación
        /// </summary>
        public int initImport { get; set; }

        /// <summary>
        /// Tamaño de indexación por lotes
        /// </summary>
        public int batchSizeImport { get; set; }

        /// <summary>
        /// Fichero xml con los registros a importar
        /// </summary>
        public Stream Xml { get; set; }
        public string XmlFileName { get; set; }
        public string XmlSize { get; set; }

        /// <summary>
        /// Listado de entidades
        /// </summary>
        public IDictionary<string, string> Entities { get; set; }

        /// <summary>
        /// Entidad seleccionada a importar
        /// </summary>
        public Type Entity { get; set; }

        public ListInfo ListInfo { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string FormAction { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public string[] Cultures { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            throw new NotImplementedException();
        }
    }
}

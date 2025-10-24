namespace Adapting.Network.Models
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Web;
    using System.Web.Mvc;
    using Common;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;    
    using NHibernate.Validator.Engine;
    using Web.Models;

    public class ImportModel<T, TId> : ImportModel where T : PersistentObjectWithTypedId<TId>, IEntityBase
    {
        public T Item { get; set; }
        public IEnumerable<T> Items { get; set; }
    }

    public class ImportModel : BaseViewModel, IViewModel
    {
        /// <summary>
        /// Indica si se sobreescriben los usuarios existentes o no se permite si ya existe
        /// </summary>
        public bool Overwrite { get; set; }

        /// <summary>
        /// Indica si se edita el expediente cuando está cerrado
        /// </summary>
        public bool UpdateClosed { get; set; }

        /// <summary>
        /// Fichero xml con los usuarios a importar
        /// </summary>
        public Stream Xml { get; set; }

        /// <summary>
        /// Obtiene los mensajes de error de la importación
        /// </summary>
        public IList<string> ResultMessages { get; set; }

        /// <summary>
        /// Inicio de importación
        /// </summary>
        public int initImport { get; set; }

        /// <summary>
        /// Tamaño de indexación por lotes
        /// </summary>
        public int batchSizeImport { get; set; }

        /// <summary>
        /// Lote actual
        /// </summary>
        public int lote { get; set; }

        /// <summary>
        /// Indica si se trata de una prueba de importación (validación previa a importar)
        /// </summary>
        public bool IsTest { get; set; }

        /// <summary>
        /// Indica si se trata del primer lote de la importación
        /// </summary>
        public bool IsFirst { get; set; }

        public IDictionary<string, string> Entities { get; set; }

        public IDictionary<string, string> AjaxEntities { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public Type Entity { get; set; }
        public string Id { get; set; }

        public ListInfo ListInfo { get; set;}

        /// <summary>
        /// Nombre del fichero xml
        /// </summary>
        public string xmlFileName { get; set; }

        /// <summary>
        /// Tamaño del fichero xml
        /// </summary>
        public string xmlSize { get; set; }

        public string FormAction
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public string[] Cultures
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            if (Entity == null)
            {
                controller.ModelState.AddModelError("entity", "Debe seleccionar una entidad para importar");
            }

            if (Xml == null || Xml.Length == 0)
            {
                controller.ModelState.AddModelError("xmlFile", controller.S("NoFileFound"));
            }
        }
    }
}

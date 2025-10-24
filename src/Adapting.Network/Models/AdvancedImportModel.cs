namespace Adapting.Network.Models
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Web;
    using System.Web.Mvc;
    using Adapting.Common.Culture;
    using Adapting.Core.ImporterLog;
    using Adapting.Network.Services;
    using Common;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Validator.Engine;
    using Web.Models;

    public class AdvancedImportModel<T, TId> : AdvancedImportModel where T : PersistentObjectWithTypedId<TId>, IEntityBase
    {
        public T Item { get; set; }
        public IEnumerable<T> Items { get; set; }
    }

    public class AdvancedImportModel : BaseViewModel, IViewModel
    {
        /// <summary>
        /// Indica el Id del ultimo  documento Importado
        /// </summary>
        public string LastId { get; set; }
        public string ImportId { get; set; }
        /// <summary>
        /// Indica el Id del ultimo  documento Importado
        /// </summary>
        /// 
        public ImporterLog importerLog { get; set; }
        public bool IsProcessed { get; set; }
        public bool final { get; set; }
        public int fin { get; set; }
        public int init { get; set; }
        public int batchsize { get; set; }
        public bool IsImportValid { get; set; }
        /// <summary>
        /// Indica el ImportId del ultimo  documento Importado
        /// </summary>
        public string LastImportId { get; set; }
        /// <summary>
        /// Indica si se sobreescriben los usuarios existentes o no se permite si ya existe
        /// </summary>
        public bool Overwrite { get; set; }

        /// <summary>
        /// Fichero xml con los usuarios a AdvancedImportar
        /// </summary>
        public Stream Xml { get; set; }

        /// <summary>
        /// Obtiene los mensajes de error de la AdvancedImportación
        /// </summary>
        public IList<string> ResultMessages { get; set; }

        /// <summary>
        /// Obtiene los mensajes completos de todos los lotes de la importación
        /// </summary>
        public string TotalResultMessages { get; set; }        

        /// <summary>
        /// Inicio de AdvancedImportación
        /// </summary>
        public int initAdvancedImport { get; set; }

        /// <summary>
        /// Tamaño de indexación por lotes
        /// </summary>
        public int batchSizeAdvancedImport { get; set; }

        /// <summary>
        /// Lote actual
        /// </summary>
        public int lote { get; set; }

        /// <summary>
        /// Indica si se trata de una prueba de AdvancedImportación (validación previa a AdvancedImportar)
        /// </summary>
        public bool IsTest { get; set; }
        
        public IDictionary<string, string> Entities { get; set; }

        public IDictionary<string, string> AjaxEntities { get; set; }
        public object value { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public Type Entity { get; set; }
        public string Id { get; set; }

        public ListInfo ListInfo { get; set;}

        /// <summary>
        /// Nombre del fichero xml
        /// </summary>
        public string xmlsize{ get; set; }

        public string xmlFileName { get; set; }

        public string FormAction
        { 
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }
       
        public virtual CultureString Body { get; set; }
        public virtual string IdTempFile { get; set; }
        public string[] Cultures { get; set ;   }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            if (Entity == null)
            {
                controller.ModelState.AddModelError("entity", "Debe seleccionar una entidad para AdvancedImportar");
            }

            if (Xml == null || Xml.Length == 0)
            {
                controller.ModelState.AddModelError("xmlFile", controller.S("NoFileFound"));
            }
        }
    }
    public class AdvancedImportValidateModel : BaseViewModel, IViewModel
    {
        public ICustomFieldService customfieldservice { get; set; }

        private ICustomFieldService CustomFieldService { get { return this.customfieldservice ?? (this.customfieldservice = ServiceLocator.Current.GetInstance<ICustomFieldService>()); } }

        public string ImportId { get; set; }

        public object value { get; set; }
        /// <summary>
        /// Fichero xml con los usuarios a AdvancedImportar
        /// </summary>
        public Stream Xml { get; set; }

        /// <summary>
        /// Obtiene los mensajes de error de la AdvancedImportación
        /// </summary>
        public IList<string> ResultMessages { get; set; }


        public IDictionary<string, string> Entities { get; set; }

        public IDictionary<string, string> AjaxEntities { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public Type Entity { get; set; }
        public string Id { get; set; }

        public ListInfo ListInfo { get; set; }

        public bool IsImportValid { get; set; }

        /// <summary>
        /// Nombre del fichero xml
        /// </summary>
        public string xmlFileName { get; set; }
        public string xmlsize { get; set; }
        public int fin { get; set; }
        public int init { get; set; }
        public int batchsize { get; set; }

        public string FormAction
        {
            get { throw new NotImplementedException(); }
            set { throw new NotImplementedException(); }
        }

        public virtual CultureString Body { get; set; }
        public virtual string IdTempFile { get; set; }
        public string[] Cultures { get; set; }

        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            if (Entity == null)
            {
                controller.ModelState.AddModelError("entity", "Debe seleccionar una entidad para AdvancedImportar");
            }

            if (Xml == null || Xml.Length == 0)
            {
                controller.ModelState.AddModelError("xmlFile", controller.S("NoFileFound"));
            }
        }

        public string GetEntityFromFieldName(string CodeEntity)
        {
            string result = string.Empty;

            if (!string.IsNullOrEmpty(CodeEntity))
            {
                var EntityType = CustomFieldService.FindAllEntityTypes().Where(x => x.Code == CodeEntity &&x.Entity.ToLower() == "document" && !x.IsLocked && !x.IsProtected).FirstOrDefault();
                if (EntityType != null)
                {
                    result = EntityType.Name.SingleString;
                }
                else
                {
                    result = CodeEntity;
                }
                
            }

            return result;
        }


    }
}

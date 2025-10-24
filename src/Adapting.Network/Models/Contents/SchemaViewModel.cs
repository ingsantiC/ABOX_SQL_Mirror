namespace Adapting.Network.Web.Models.Contents
{
    using System.Collections.Generic;
    using Core.Metadata;
    using Core.Web.Models;
    
    public class SchemaViewModel : ListViewModel<Schema>
    {
        public IList<Schema> Schemas { get; set; }

        public IList<Schema> OwnSchemas { get; set; }

        public IList<EntityTypeBase> Entities { get; set; }

        /// <summary>
        /// Obtiene o establece el nombre de la entidad a la que pertenece la sección
        /// </summary>
        public string EntityName { get; set; }

    }
}

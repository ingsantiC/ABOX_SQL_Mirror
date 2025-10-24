namespace Adapting.Core.Contents
{
    using Common;

    /// <summary>
    /// Representa una relación entre un contenido estático de origen y uno de destino
    /// </summary>
    public class ContentRelation : PersistentObject
    {
        /// <summary>
        /// Obtiene o establece el contenido estático de origen
        /// </summary>
        public virtual StaticContent Source { get; set; }

        /// <summary>
        /// Obtiene o establece el contenido estático de destino
        /// </summary>
        public virtual StaticContent Target { get; set; }

        /// <summary>
        /// Obtiene o establece el orden de aparición en un listado de documentos relacionados
        /// </summary>
        public virtual int Position { get; set; }

        /// <summary>
        /// Obtiene o establece el tipo de relacion asociado
        /// </summary>
        public virtual RelationType RelationType { get; set; }
        /// <summary>
        /// Obtiene o establece si el tipo de relacion viene del inactivo
        ///</summary>
        public virtual bool Relationinactive { get; set; }
        /// <summary>
        /// obtiene o establece el codigo de un ducmento inactivp
        /// </summary>
        public virtual string Code { get; set; }
    }
}
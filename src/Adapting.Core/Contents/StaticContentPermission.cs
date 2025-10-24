namespace Adapting.Core.Contents
{
    using Common;

    public class StaticContentPermission: PersistentObjectWithTypedId<string>
    {
        /// <summary>
        /// Obtiene o establece el contenido estatico sobre el que se consulta el permiso
        /// </summary>
        public virtual StaticContent StaticContent { get; set; }

    }
}

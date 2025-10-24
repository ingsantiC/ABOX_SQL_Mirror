namespace Adapting.Common.Interfaces
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Reflection;

    /// <summary>
    /// Debe ser implementada por los serializadores de entidades de abox.
    /// </summary>
    public interface IExportSerializer
    {
        /// <summary>
        /// Devuelve un string con el XML serializado de la entidad indicada
        /// </summary>
        /// <param name="target">Entidad de serializar</param>
        /// <returns>XML con la entidad serializada</returns>
        string Serialize(object target);

        ///<summary>
        /// Devuelve un string con el XML serializado de un listado de entidades especificado
        ///</summary>
        ///<param name="targets">Listado de entidades</param>
        ///<returns></returns>
        string SerializeList(object targets);

        ///<summary>
        /// Devuelve un string con el XML serializado, salvo las propiedades indicadas, de un listado de entidades especificado
        ///</summary>
        ///<param name="targets">Listado de entidades</param>
        ///<param name="excludedProperties">Propiedades de la entidad que no van a ser serializadas</param>
        ///<returns></returns>
        string SerializeList(object targets, IList<string> excludedProperties);

        ///<summary>
        /// Devuelve una lista de objetos con los items que se quieren exportar
        ///</summary>
        ///<returns></returns>
        IEnumerable<object> FindItems();
        IEnumerable<object> FindReferences(string caseFolderCode);

        ///<summary>
        /// Añade Filtros una vez realizadas las busquedas
        ///</summary>
        ///<param name="items"></param>
        IEnumerable<object> Filter(IEnumerable<object> items);

        /// <summary>
        /// Obtiene los articulos mediante filtros
        /// </summary>
        IQueryable<object> GetItems(Dictionary<string, string> filters);

        ///<summary>
        /// Devuelve el valor parseado para una exportación
        ///</summary>
        ///<param name="objValue"></param>
        ///<param name="item"></param>
        ///<param name="property"></param>
        ///<returns></returns>
        string ParseValue(object objValue, object item, PropertyInfo property);

        ///<summary>
        /// Cambia el nombre de la propiedad
        ///</summary>
        ///<param name="property">Propiedad a la que se quiere cambiar el nombre</param>
        ///<returns></returns>
        string XmlLabelName(PropertyInfo property);
    }
}

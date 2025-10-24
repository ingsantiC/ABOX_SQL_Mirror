using System.Text;

namespace Adapting.Network.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.Linq;
    using System.Web.Mvc;
    using Common;
    using Core.Metadata;
    using Core.Web.Extensions;

    public static class ListExtensions
    {
        public static string ToIdList<T, TId>(this IList<T> list) where T : PersistentObjectWithTypedId<TId>
        {
            var s = string.Empty;

            foreach (var o in list.Where(x => x != null))
            {
                s += o.Id + ",";
            }

            return s.TrimEnd(',');
        }

        public static string ToIdList<T>(this IList<T> list) where T : PersistentObject
        {
            var s = string.Empty;

            foreach (var o in list.Where(x => x != null))
            {
                s += o.Id + ",";
            }

            return s.TrimEnd(',');
        }

        /// <summary>
        /// Convierte un listado de strings en un string separado por comas. 
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static string ToString(this IEnumerable<string> list)
        {
            var sb = new StringBuilder();

            foreach (var s in list)
            {
                sb.AppendFormat("{0}, ", s);
            }

            return sb.ToString().TrimEnd(',');
        }

        /// <summary>
        /// Convierte un listado de strings en un string separado por un string. 
        /// </summary>
        /// <param name="list"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(this IEnumerable<string> list, string separator)
        {
            var sb = new StringBuilder();

            foreach (var s in list)
            {
                sb.AppendFormat("{0}{1} ", s, separator);
            }

            return sb.ToString().TrimEnd(separator.ToCharArray());
        }

        /// <summary>
        /// Crear un diccionario con donde la clave es el valor entero del Enum y valor es el valor de tipo string del Enum. 
        /// </summary>
        /// <typeparam name="T">Tipo del Enumerable</typeparam>
        /// <param name="controller">Controlador</param>
        /// <param name="module">Nombre del modulo del enumerable (para buscar la traducción)</param>
        /// <returns></returns>
        public static IDictionary<T, string> EnumToDictionary<T>(Controller controller, string module)
        {
            var enumtype = typeof(T);

            if (enumtype.BaseType != typeof(Enum))
                throw new ArgumentException("T must be of type System.Enum");

            var dict = new Dictionary<T, string>();

            var values = Enum.GetValues(enumtype);

            foreach (var val in values)
            {
                dict.Add((T)Enum.Parse(enumtype, val.ToString()), controller.Resource(string.Format("{0}, {1}", module, val.ToString())));
            }

            return dict;
        }

    }
}
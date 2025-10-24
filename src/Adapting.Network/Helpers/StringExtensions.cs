namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using System.Web;
    using System.Web.Routing;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Network.Helpers.Parsers;

    public static class StringExtensions
    {
        public static string ParseString(this HtmlHelper helper, String value, int stringLength)
        {
            return new StringParser().Parse(value, stringLength);
        }

        public static string ParseString(this HtmlHelper helper, String value)
        {
            return new StringParser().Parse(value);
        }


        /// <summary>
        /// Convierte una cadena de caracteres en un diccionario de parámetros  
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static RouteValueDictionary SplitParams(string parameters)
        {
            //Para refactorizar código
            return Adapting.Common.Util.StringExtensions.SplitParams(parameters);
        }

        public static string ParseArrayStringToString(this string[] value)
        {
            var sb = new StringBuilder();

            foreach (var s in value)
            {
                sb.AppendFormat("{0},", s);
            }

            return sb.ToString();
        }        

        /// <summary>
        /// Concatena en una misma cadena los nombres de las entidades traducibles, hasta una longitud determinada
        /// </summary>
        /// <param name="length">Longitud donde se cortará la cadena (-1 nunca se corta)</param>
        /// <returns>Una cadena con los nombres de entidades, cortada.</returns>
        public static string ConcatEntityNames<T>(this string name, IList<T> entities, int length) where T : ICultureStringEntity<Guid>
        {
            var names = string.Empty;

            foreach (var entity in entities)
            {
                names += string.Format("{0}, ", entity.Name.SingleString);
            }
            
            if (names.Length > 0)
            {
                names = names.Remove(names.Length - 2, 2);
            }

            if (names.Length > length && length != -1)
            {
                return names.Substring(0, length) + "...";
            }
            return names;
        }

        /// <summary>
        /// Concatena en una misma cadena los nombres de las entidades, hasta una longitud determinada
        /// </summary>
        /// <param name="length">Longitud donde se cortará la cadena (-1 nunca se corta)</param>
        /// <returns></returns>
        public static string ConcatCollectionNames<T>(this IList<T> entities, int length) where T : IEntity<Guid>
        {
            var names = string.Empty;
            foreach (var entity in entities)
            {
                names += string.Format("{0}, ", entity.Name);
            }

            if (names.Length > length && length != -1)
            {
                return names.Substring(0, length) + "...";
            }
            return names;
        }

        /// <summary>
        /// Concatena en una misma cadena los nombres de las entidades, hasta una longitud determinada
        /// </summary>
        /// <param name="length">Longitud donde se cortará la cadena (-1 nunca se corta)</param>
        /// <returns></returns>
        public static string ConcatCollectionNamesEntityId<T>(this IList<T> entities, int length) where T : IEntity<int>
        {
            var names = string.Empty;
            foreach (var entity in entities)
            {
                names += string.Format("{0}, ", entity.Name);
            }

            if (names.Length > length && length != -1)
            {
                return names.Substring(0, length) + "...";
            }
            return names;
        }
    }
}

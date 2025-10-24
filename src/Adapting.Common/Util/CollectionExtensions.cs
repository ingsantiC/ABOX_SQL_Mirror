namespace Adapting.Common.Util
{
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.Linq;
    using System.Linq.Expressions;
    using System.Text;
    using Interfaces;

    /// <summary>
    /// Métodos de extensión para colecciones.
    /// </summary>
    public static class CollectionExtensions
    {
        /// <summary>
        /// Determina si el enumerado está o no vacío.
        /// Mucho cuidado porque hay enumerados que solamente se pueden leer hacia adelante por lo que 
        /// este método hará desaparecer el primer elemento.
        /// Ver: http://ayende.com/Blog/archive/2010/06/10/checking-for-empty-enumerations.aspx
        /// Ver: http://haacked.com/archive/2010/06/10/checking-for-empty-enumerations.aspx
        /// </summary>
        /// <typeparam name="T">Tipo del enumerado</typeparam>
        /// <param name="items">Enumerado a comprobar.</param>
        /// <returns>
        /// 	<c>true</c> si el enumerado es nulo o está vacío; en otro caso, <c>false</c>.
        /// </returns>
        public static bool IsNullOrEmpty<T>(this IEnumerable<T> items)
        {
            return items == null || !items.Any();
        }

        /// <summary>
        /// Ejecuta la acción especificada para cada elemento de la colección
        /// </summary>
        /// <typeparam name="T">Tipo de elemento de la colección</typeparam>
        /// <param name="items">Elementos a iterar.</param>
        /// <param name="action">Acción a ejecutar.</param>
        public static void Each<T>(this IEnumerable<T> items, Action<T> action)
        {
            foreach (T local in items)
            {
                action(local);
            }
        }

        /// <summary>
        /// Devuelve la colección como un string separado por el separador.
        /// </summary>
        /// <param name="source">The source.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>Un string con todos los elementos</returns>
        public static string ToString(this IEnumerable source, string separator)
        {
            // A LINQ query to call ToString on each elements
            // and constructs a string array.
            string[] array =
                (from s in source.OfType<object>()
                 where s != null
                 select s.ToString())
                    .ToArray();

            // utilise builtin string.Join to concate elements with
            // customizable separator.
            return string.Join(separator, array);
        }

        /// <summary>
        /// Conviete un array de bytes a un string, por ejemplo para convertir Hashes a strings.
        /// </summary>
        /// <param name="byteArray">Array de bytes</param>
        /// <returns>String con la representación del array.</returns>
        public static string ToByteString(this byte[] byteArray)
        {
            var sb = new StringBuilder(byteArray.Length);

            for (var i = 0; i < byteArray.Length; i++)
            {
                sb.Append(byteArray[i].ToString("X2", CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }

        /// <summary>
        /// Convierte a una cadena separada por el separador una lista de la propiedad seleccionada en la expresión
        /// </summary>
        /// <typeparam name="T">Tipo del elemento de la lista</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="expression">The expression.</param>
        /// <param name="separator">The separator.</param>
        /// <returns>Lista separada por el separador</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static string ToStringList<T>(this IList<T> source, Expression<Func<T, object>> expression, string separator)
        {
            var info = ReflectionHelper.GetProperty(expression);

            var array = (from s in source
                         select info.GetValue(s, null).ToString()
                         ).ToArray();

            return string.Join(separator, array);
        }

        /// <summary>
        /// Convierte a una cadena separada por coma una lista de la propiedad seleccionada en la expresión
        /// </summary>
        /// <typeparam name="T">Tipo del elemento de la lista</typeparam>
        /// <param name="source">The source.</param>
        /// <param name="expression">The expression.</param>
        /// <returns>Lista separada por comas.</returns>
        [SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures")]
        public static string ToStringList<T>(this IList<T> source, Expression<Func<T, object>> expression)
        {
            return source.ToStringList(expression, ",");
        }

        /// <summary>
        /// Calcula todos los nodos padres de la entidad.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static IEnumerable<T> CalculateAllParents<T>(this T entity) where T : class, IComposite<T>
        {
            var list = new List<T>();

            if (entity!=null && entity.Parent != null)
            {
                list.Add(entity.Parent);
                list.AddRange(CalculateAllParents(entity.Parent));
            }

            return list;
        }
    }
}
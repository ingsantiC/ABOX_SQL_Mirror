// <copyright file="StringExtensions.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-10-30</date>
// <summary>String Extensions</summary>

namespace Adapting.Common.Util
{
    using System;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.Linq;
    using System.Text;
    using System.Text.RegularExpressions;
    using System.Web.Routing;

    /// <summary>
    /// Extensions to work with strings.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Sanitizes a string by converting to lowescase, removing accents and punctuation and
        /// replacing spaces by -.
        /// </summary>
        /// <param name="target">The srting to sanintize.</param>
        /// <returns>The sanitized string.</returns>
        public static string Sanitize(this string target)
        {
            var r = target.RemoveAccentsAndLowercase();
            
            // Esto se ha sacado de la función sanitize_title_with_dashes de wordpress
            r = Regex.Replace(r, @"&.+?;", String.Empty); // Entidades xml
            r = Regex.Replace(r, @"[^%a-z0-9 _-]", String.Empty); // Cualquier cosa que queda
            r = Regex.Replace(r, @"\s+", "-"); // Guiones, queda más legible

            r = r.Trim('-');

            return r;
        }

        /// <summary>
        /// Limpia un parámetro que se va a utlizar en una url, para que no contenga caracteres que podrían romper la url
        /// </summary>
        /// <param name="value">The srting to sanintize.</param>
        /// <returns>The sanitized string.</returns>
        public static string SanitizeUrlParam(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            const string defaultCharacter = "-";

            value = value.Replace("/", defaultCharacter);
            value = value.Replace("%", defaultCharacter);
            value = value.Replace("?", defaultCharacter);
            value = value.Replace("&", defaultCharacter);
            value = value.Replace(":", defaultCharacter);
            value = value.Replace("*", defaultCharacter);
            value = value.Replace("\"", defaultCharacter);

            if (value.EndsWith("."))
            {
                value = value.Substring(0, value.Length - 1);
            }
            return value;
        }

        /// <summary>
        /// Elimina los caracteres no permitidos en una url
        /// </summary>
        /// <param name="value">The url</param>
        /// <returns>The sanitized url</returns>
        public static string SanitizeUrl(this string value)
        {
            if (value == null)
                return null;

            var sb = new StringBuilder();

            foreach (char c in value.Normalize(NormalizationForm.FormD))
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString();
        }


        /// <summary>
        /// Elimina comillas de una cadena especificada. Para evitar problemas en la presentación.
        /// </summary>
        /// <param name="target">Cadena a limpiar.</param>
        /// <returns>Cadena sin comillas simples ni dobles.</returns>
        public static string RemoveQuotes(this string target)
        {
            target = target.Replace("\"", " ");

            target = target.Replace("'", " ");

            return target;
        }

        /// <summary>
        /// Convierte cadenas con palabras estilo CamelCase a palabras separadas por espacios.
        /// Por ejemplo: EstoEsUnEjemplo -> Esto Es Un Ejemplo
        /// </summary>
        /// <param name="target">La cadena a separar.</param>
        /// <returns>Una cadena con las palabras separadas.</returns>
        public static string SeparateWords(this string target)
        {
            return Regex.Replace(target, "([A-Z][a-z])", " $1").Trim();
        }

        /// <summary>
        /// Elimina los acentos de una cadena jugando con el Unicode.
        /// Ver: http://blogs.msdn.com/michkap/archive/2007/05/14/2629747.aspx
        /// </summary>
        /// <param name="target">The string to remove accents.</param>
        /// <returns>The string without accents.</returns>
        public static string RemoveAccents(this string target)
        {
            var c = target.Normalize(NormalizationForm.FormD);

            var sb = new StringBuilder();

            for (var ich = 0; ich < c.Length; ich++)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c[ich]);

                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c[ich]);
                }
            }

            return sb.ToString().Normalize(NormalizationForm.FormC);
        }
        
        /// <summary>
        /// Elimina acentos de convierte a minúsculas una cadena dada.
        /// </summary>
        /// <param name="target">Cadena a convertir.</param>
        /// <returns>La cadena en minúsculas y sin acentos.</returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static string RemoveAccentsAndLowercase(this string target)
        {
            return target.RemoveAccents().ToLowerInvariant();
        }

        /// <summary>
        /// Valida si un string puede hacer una cast a Guid
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsGuid(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            try
            {
                var guid = new Guid(value);
                return true;
            }
            catch (FormatException)
            {                
                return false;
            }
        }

        /// <summary>
        /// Valida si la cadena es un nombre de fichero válido
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool IsValidFileName(this string value)
        {
            return value.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) == -1;
        }

        /// <summary>
        /// Sustituye los caracteres \,/,:,*,",|,menor,mayor por _
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string SanitizeFileName(this string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return string.Empty;
            }

            const string defaultCharacter = "_";

            value = value.Replace("\\", defaultCharacter);
            value = value.Replace("/", defaultCharacter);
            value = value.Replace(":", defaultCharacter);
            value = value.Replace("*", defaultCharacter);
            value = value.Replace("<", defaultCharacter);
            value = value.Replace(">", defaultCharacter);
            value = value.Replace("\"", defaultCharacter);
            value = value.Replace("|", defaultCharacter);

            return value;
        }

        /// <summary>
        /// Hace un split de la cadena separada por comas, pero elimina cualquier elemento vacío.
        /// </summary>
        /// <param name="value">El valor a separar.</param>
        /// <param name="separator">Especifica el separador o separadores a usar.</param>
        /// <returns></returns>
        public static string[] SafeSplit(this string value, params char[] separator)
        {
            if (string.IsNullOrEmpty(value))
            {
                return new string[0];
            }

            var result = from split in value.Split(separator)
                         let trim = split.Trim()
                         where !string.IsNullOrEmpty(trim)
                         select trim;

            return result.ToArray();
        }

        /// <summary>
        /// Reemplaza las comillas de una cadena que va a mostrarse por Javascript
        /// </summary>
        /// <param name="value">La cadena a tratat.</param>
        /// <param name="quote">El caracter delimitador de cadena, ' o ".</param>
        /// <returns>Una cadena segura para usar en Javascript</returns>
        [SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Js")]
        public static string EscapeJs(this string value, char quote)
        {
            return value.Replace(quote.ToString(), "\\" + quote);
        }

        /// <summary>
        /// Elimina todos los tags HTML que aparecen en una cadena, reemplazandolos por espacios.
        /// </summary>
        /// <param name="value">La cadena con HTML a reemplazar.</param>
        /// <returns>Una cadena sin HTML</returns>
        public static string StripHtml(this string value)
        {
            return value.StripHtml(" ");
        }

        /// <summary>
        /// Elimina todos los tags HTML que aparecen en una cadena
        /// http://aliraza.wordpress.com/2007/07/05/how-to-remove-html-tags-from-string-in-c/
        /// </summary>
        /// <param name="value">La cadena con HTML a reemplazar.</param>
        /// <param name="replacement">Cadena que reemplazará a las cadenas que se eliminan.</param>
        /// <returns>Una cadena sin HTML</returns>
        public static string StripHtml(this string value, string replacement)
        {
            return value == null ? null : Regex.Replace(value, @"<(.|\n)*?>", replacement).Trim();
        }

        /// <summary>
        /// Hace una decodificación simple de HTML, simplemente para poder eliminar las etiquetas HTML
        /// y quitar los espacios forzados, de modo que luego se le pueda aplicar la función StripHtml().
        /// Es especialmente útil para comprobar si se ha introducido en blanco un texto en un editor
        /// HTML ya que generalmente se pone algo y la cadena realmente no está vacía. Habría que 
        /// realizar: var str = value.HtmlSimpleDecode().StripHtml("") y si el resultado es una cadena
        /// vacía se puede ignorar tranquilamente su contenido.
        /// 
        /// NOTA: Solamente elimina &amp;amp;, &amp;lt;, &amp;gt; y &amp;nbsp;
        /// </summary>
        /// <param name="value">El valor a reemplazar las entidades HTML.</param>
        /// <returns>Una cadena sin la mayoría de entidades HTML</returns>
        public static string HtmlSimpleDecode(this string value)
        {
            var result = value;

            if (!string.IsNullOrEmpty(result))
            {
                // Primero el &
                result = result.Replace("&amp;", "&");

                // Luego el resto de cosas
                result = result.Replace("&lt;", "<");
                result = result.Replace("&gt;", ">");
                result = result.Replace("&nbsp;", " ");
            }

            return result;
        }

        /// <summary>
        /// Esta función elimina las palabras clave de un string que representa la renderización de un contenido, es
        /// decir, después de aplicarle una plantilla.
        /// La función se emplea para eliminar las palabras clave que no se hayan podido sustituir.
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ReplaceRenderedKeywords(this string value)
        {
            var result = value;

            if (!string.IsNullOrEmpty(result))
            {
                return Regex.Replace(value, @"{\#[a-zA0-Z9$._]*\#}", string.Empty);
            }

            return result;
        }

        ///<summary>
        ///</summary>
        ///<param name="value"></param>
        ///<returns></returns>
        public static string HtmlSimpleEncode(this string value)
        {
            var result = value;

            if (!string.IsNullOrEmpty(result))
            {
                // Primero el &
                result = result.Replace("&", "&amp;");

                // Luego el resto de cosas
                result = result.Replace("<", "&lt;");
                result = result.Replace(">","&gt;");
            }

            return result;
        }

        /// <summary>
        /// Acorta una cadena a la longitud especificada.
        /// </summary>
        /// <param name="value">Cadena a tratar.</param>
        /// <param name="maxLength">Longitud máxima de la cadena.</param>
        /// <returns>Una cadena acortada.</returns>
        public static string Shorten(this string value, int maxLength)
        {
            const string separator = "...";

            if (value.Length < maxLength)
            {
                return value;
            }

            var half = (maxLength + separator.Length) / 2;

            var firstPart = value.Substring(0, half).TrimEnd();
            var secondPart = value.Substring(value.Length - half, half).TrimStart();

            return string.Format(CultureInfo.CurrentCulture, "{0}{1}{2}", firstPart, separator, secondPart);
        }

        /// <summary>
        /// Si no se encuentra la traducción en el recurso del worklfow, mostramos solo el string original
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string SanitizeWorkflow(this string value)
        {
            if (!value.IsNullOrEmpty() && value.StartsWith("Workflow, "))
            {
                return value.Remove(0, 10);
            }

            return value;
        }

        /// <summary>
        /// Indica si la cultura indicada es una cultura existente
        /// </summary>        
        public static bool IsValidCultureName(this string cultureName)
        {
            return CultureInfo.GetCultures(CultureTypes.SpecificCultures).Any(culture => culture.Name == cultureName);
        }


        ///<summary>
        /// Este método se utiliza para convertir una cadena separada con espacios a una cadena separada por guiones, quitando caracteres peligrosos.        
        ///</summary>
        ///<param name="value">Cadena a la que se va a sustituir los espacios por guiones</param>
        ///<returns></returns>
        public static string ConvertToAlias(this string value)
        {
            if (value.Length > 52)
            {
                value = value.Substring(0, 51);
            }

            return value.Sanitize().SanitizeUrlParam();
        }

        /// <summary>
        /// Convierte una cadena de caracteres en un diccionario de parámetros  
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public static RouteValueDictionary SplitParams(string parameters)
        {
            var routeParameters = new RouteValueDictionary();
            if (!string.IsNullOrEmpty(parameters))
            {
                string[] s = parameters.Split('&');
                foreach (string p in s)
                {
                    string[] keyValue = p.Split('=');
                    if (keyValue.Length > 1)
                    {
                        routeParameters.Add(keyValue[0], keyValue[1]);
                    }
                }
            }
            return routeParameters;
        }


        public  static  string RemoveJumpLine(this string value)
        {
            var result = value;

            if (!string.IsNullOrEmpty(result))
            {
                result = result.Replace("\n", string.Empty);
            }

            return result; 
        }

        public static string StripTabsAndNewlines(this string value)
        {
            int len = value.Length;
            var newChars = new char[len];

            int iFlagDif = 0;

            for (int i = 0; i < len; ++i)
            {
                char c = value[i];
                switch (c)
                {
                    case '\r':
                    case '\n':
                    case '\t':
                        newChars[i - iFlagDif] = ' ';
                        continue;
                    case '\0':
                        iFlagDif++;
                        continue;
                    default:
                        newChars[i - iFlagDif] = c;
                        break;
                }
            }
            var result = new string(newChars).ReplaceMultipleSpaces();
            return result.TrimEnd('\0');
        }

        public static string ReplaceMultipleSpaces(this string value)
        {
            const RegexOptions options = RegexOptions.None;
            Regex regex = new Regex("[ ]{2,}", options);
            return regex.Replace(value, " ");
        }

    }
}
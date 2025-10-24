namespace Adapting.Common.Validation
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Clase de apoyo para validación de tipos de datos.
    /// </summary>
    public static class ValidationHelpers
    {
        /// <summary>
        /// Determina si la cadena introducida es un email válido.
        /// </summary>
        /// <param name="email">Mail a comprobar.</param>
        /// <returns>
        /// 	<c>true</c> si la cadena introducida es un mail; en otro caso, <c>false</c>.
        /// </returns>
        public static bool IsEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return false;
            }

            const string strRegex = @"^([a-zA-Z0-9_\-\.]+)@((\[[0-9]{1,3}" +
                                    @"\.[0-9]{1,3}\.[0-9]{1,3}\.)|(([a-zA-Z0-9\-]+\" +
                                    @".)+))([a-zA-Z]{2,5}|[0-9]{1,3})(\]?)$";

            var re = new Regex(strRegex);

            return re.IsMatch(email);
        }

        /// <summary>
        /// Determina si la cadena introducida es una URL válida. Utilizar IsValidUrl si se quiere simplemente validar que es una url operativa.
        /// </summary>
        /// <param name="url">La cadena a comprobar.</param>
        /// <returns>
        /// 	<c>true</c> si la cadena introducida es una URL, en caso contrario <c>false</c>.
        /// </returns>
        [SuppressMessage("Microsoft.Design", "CA1054:UriParametersShouldNotBeStrings", MessageId = "0#")]
        public static bool IsUrl(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                return false;
            }

            const string strRegex = "^(https?://)"
                                    + "?(([0-9a-z_!~*'().&=+$%-]+: )?[0-9a-z_!~*'().&=+$%-]+@)?" //user@
                                    + @"(([0-9]{1,3}\.){3}[0-9]{1,3}" // IP- 199.194.52.184
                                    + "|" // allows either IP or domain
                                    + @"([0-9a-z_!~*'()-]+\.)*" // tertiary domain(s)- www.
                                    + @"([0-9a-z][0-9a-z-]{0,61})?[0-9a-z]\." // second level domain
                                    + "[a-z]{2,6})" // first level domain- .com or .museum
                                    + "(:[0-9]{1,4})?" // port number- :80
                                    + "((/?)|" // a slash isn't required if there is no file name
                                    + "(/[0-9a-z_!~*'().;?:@&=+$,%#-]+)+/?)$";

            var re = new Regex(strRegex);

            return re.IsMatch(url);
        }


        ///<summary>
        /// Valida que la url indicada es una url operativa (tiene una respuesta válida)
        ///</summary>
        ///<param name="url"></param>
        ///<param name="message"></param>
        ///<returns></returns>
        public static bool IsValidUrl(string url, out string message)
        {
            message = string.Empty;
            try
            {
            var request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.UserAgent = "Ozeki/C#-http-client";

            
                var response = (HttpWebResponse)request.GetResponse();

                if (response.StatusCode == HttpStatusCode.OK)
                {
                    return true;
                }

            }
            catch (WebException ex)
            {
                message = ex.Message;

                return false;
            }
            catch(UriFormatException ex)
            {
                message = ex.Message;

                return false;
            }  
            catch(NotSupportedException ex)
            {
                message = ex.Message;

                return false;
            }

            return false;
        }

        /// <summary>
        /// Comprueba si la extensión del fichero es alguna de las extensiones soportadas.
        /// </summary>
        /// <param name="fileName">Nombre completo del fichero (sin ruta).</param>
        /// <param name="supportedExtensions">Colección de extensiones soportadas.</param>
        /// <returns>
        ///     <c>true</c> si la extensión del fichero está en la lista, en caso contrario <c>false</c>.
        /// </returns>
        [SuppressMessage("Microsoft.Globalization", "CA1308:NormalizeStringsToUppercase")]
        public static bool IsSupportedExtension(string fileName, IEnumerable<string> supportedExtensions)
        {
            if (string.IsNullOrEmpty(fileName))
            {
                return false;
            }

            if (fileName.Contains("."))
            {
                var extension = Path.GetExtension(fileName);

                if (string.IsNullOrEmpty(extension))
                {
                    return false;
                }

                extension = extension.Remove(0, 1).ToLowerInvariant();

                return supportedExtensions.Any(ext => ext == extension);
            }

            return false;
        }

        /// <summary>
        /// Comprueba si el NIF/NIE/CIF pasado como párametro es un válido.
        /// </summary>
        /// <param name="nif">NIF/NIE/CIF a valida.r</param>
        public static bool IsValidNif(string nif)
        {
            const string validNifExpression = @"^[0-9]{8}[A-Z]{1}$";
            const string validNieExpression = @"^[XYZ]{1}[0-9]{7}[A-Z]{1}$";
            const string validCifExpression = @"^[A-W]{1}[0-9]{7}[A-Z0-9]{1}$";

            if (string.IsNullOrEmpty(nif))
            {
                return false;
            }

            nif = nif.ToUpperInvariant();

            if (!Regex.IsMatch(nif, validNifExpression) && !Regex.IsMatch(nif, validCifExpression) && !Regex.IsMatch(nif, validNieExpression))
            {
                return false;
            }

            // NIF Estándar
            if (Regex.IsMatch(nif, validNifExpression))
            {
                return ValidateNif(nif);
            }

            // NIEs
            if (Regex.IsMatch(nif, validNieExpression))
            {
                var substitutions = new[] { 'X', 'Y', 'Z' };

                var nie = nif;

                for (var i = 0; i < substitutions.Length; i++)
                {
                    if (nie[0] != substitutions[i])
                    {
                        continue;
                    }

                    nie = nie.Remove(0, 1).Insert(0, i.ToString(CultureInfo.InvariantCulture));

                    break;
                }

                return ValidateNif(nie);
            }

            // CIF Estándar y NIFs especiales
            if (Regex.IsMatch(nif, validCifExpression))
            {
                return ValidateCif(nif);
            }

            return false;
        }

        private static bool ValidateNif(string nif)
        {
            const string letters = "TRWAGMYFPDXBNJZSQVHLCKE";

            var pos = int.Parse(nif.Substring(0, 8), CultureInfo.InvariantCulture) % 23;

            var currentLetter = nif[8];
            var letter = letters[pos];

            return letter == currentLetter;
        }

        private static bool ValidateCif(string cif)
        {
            var magic = GetCifMagicNumber(cif);

            if (Regex.IsMatch(cif, @"^[KLM]{1}"))
            {
                return cif[8] == (char)(64 + magic);
            }

            if (Regex.IsMatch(cif, @"^[ABCDEFGHJNPQRSUVW]{1}"))
            {
                return cif[8] == (char)(64 + magic) || int.Parse(cif[8].ToString(), CultureInfo.InvariantCulture) == magic;
            }

            return false;
        }

        private static int GetCifMagicNumber(string cif)
        {
            var sum = 0;

            for (var i = 1; i < 8; i++)
            {
                if (i % 2 == 0)
                {
                    sum += int.Parse(cif[i].ToString(), CultureInfo.InvariantCulture);
                }
                else
                {
                    var aux = 2 * int.Parse(cif[i].ToString(), CultureInfo.InvariantCulture);

                    sum += (aux / 10) + (aux % 10);
                }
            }

            return (10 - sum % 10) % 10;
        }

        public static bool IsSupportedMimeType(string mimeType, IEnumerable<string> notSupportedMimeTypes)
        {
            if (string.IsNullOrEmpty(mimeType))
            {
                return false;
            }
            
            return !notSupportedMimeTypes.Any(x => x == mimeType);
        }
    }
}
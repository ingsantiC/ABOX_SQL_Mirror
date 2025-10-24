namespace Adapting.Network.Web.Helpers
{
    using System;
    using System.Web.Mvc;
    using Core.Web.Extensions.Helpers.Parsers;

    public static class DateTimeExtensions
    {
        /// <summary>
        /// Devuelve en una cadena el tiempo pasado o restante de o a una fecha en concreto
        /// en un formato amigable.
        /// </summary>
        /// <param name="date">Fecha</param>
        /// <returns>Cadena con la fecha parseada</returns>
        public static string ParseDate(this HtmlHelper helper, DateTime date)
        {
            return ParseDate(helper, date, DateTime.Now);
        }

        /// <summary>
        /// Devuelve en una cadena el tiempo pasado o restante de o a una fecha en concreto
        /// en un formato amigable.
        /// </summary>
        /// <param name="date">Fecha</param>
        /// <param name="format">Formato de la fecha</param>
        /// <returns>Cadena con la fecha parseada</returns>
        public static string ParseDate(this HtmlHelper helper, DateTime date, string format)
        {
            return new DateTimeParser().Parse(date, DateTime.Now, format);
        }

        /// <summary>
        /// Devuelve en una cadena el tiempo pasado o restante de o a una fecha en concreto
        /// en un formato amigable. Se usa internamente para testado y se le pasa la fecha de referencia
        /// para comprobar que funcionan los mensajes.
        /// </summary>
        /// <param name="helper"> </param>
        /// <param name="date">Fecha a comparar</param>
        /// <param name="referenceDate">Fecha de referencia</param>
        /// <returns>Cadena con la fecha parseada</returns>
        public static string ParseDate(this HtmlHelper helper, DateTime date, DateTime referenceDate)
        {
            // Anterior
            return new DateTimeParser().Parse(date, referenceDate);
        }
    }              
}
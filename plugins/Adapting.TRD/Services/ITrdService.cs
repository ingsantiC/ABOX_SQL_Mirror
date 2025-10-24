using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Common.Interfaces;
using Adapting.Core.Metadata;

namespace Adapting.TRD.Services
{
    public interface ITrdService : IService
    {
        /// <summary>
        /// Devuelve el valor por defecto de la TRD
        /// </summary>
        /// <param name="entityType">Codigo del tipo documental</param>
        /// <param name="metadata">Código del metadato</param>
        /// <param name="entity">document o casefolder</param>
        /// <returns>Valor por defecto o el código del metadato si no se encontro definición</returns>
        string GetValueFromTrd(EntityTypeBase entityType, string metadata, string entity);

        /// <summary>
        /// Indica si existe un archivo con fechas en Config/Calendars
        /// </summary>
        /// <param name="xmlFileName">Nombre del archivo</param>
        /// <returns>true/false</returns>
        bool ExistHolidaysFile(string xmlFileName);
        /// <summary>
        /// Suma días a una fecha inicial teniendo en cuenta un xml de días a no tener en cuenta.
        /// </summary>
        /// <param name="initialDate">Fecha inicial</param>
        /// <param name="daysToAdd">Días a añadir</param>
        /// <param name="xmlFileName">Nombre del archivo con los días a ignorar</param>
        /// <returns>Fecha final con los días sumados ignorando los días definidos en el xml</returns>
        DateTime AddDaysWithHolidays(DateTime initialDate, int daysToAdd, string xmlFileName);

    }
}

namespace Adapting.Common.Lucene
{
    /// <summary>
    /// Tipo de operador para búsquedas de fechas en Lucene
    /// </summary>
    public enum OperatorRelativeSearchType
    {
        /// <summary>
        /// Hoy
        /// </summary>
        Today,
        /// <summary>
        /// Esta semana
        /// </summary>
        ThisWeek,
        /// <summary>
        /// Este mes
        /// </summary>
        ThisMonth,
        /// <summary>
        /// Este año
        /// </summary>
        ThisYear,
        /// <summary>
        /// En
        /// </summary>
        In,
        /// <summary>
        /// Hace
        /// </summary>
        DaysAgo,
        /// <summary>
        /// En menos que
        /// </summary>
        InLessThan,
        /// <summary>
        /// Hace Menos de
        /// </summary>
        LessThanDaysAgo,
        /// <summary>
        /// En más que
        /// </summary>
        InMoreThan,
        /// <summary>
        /// Hace Más de
        /// </summary>
        MoreThanDaysAgo,
        /// <summary>
        /// Entre
        /// </summary>
        Between,
        /// <summary>
        /// Ayer
        /// </summary>
        Yesterday,
        /// <summary>
        /// Ahora
        /// </summary>
        Now,
        /// <summary>
        /// Lunes pasado
        /// </summary>
        LastMonday,
        /// <summary>
        /// Martes pasado
        /// </summary>
        LastTuesday,
        /// <summary>
        /// Miercoles pasado
        /// </summary>
        LastWednesday,
        /// <summary>
        /// Jueves pasado
        /// </summary>
        LastThursday,
        /// <summary>
        /// Viernes pasado
        /// </summary>
        LastFriday,
        /// <summary>
        /// Sabado pasado
        /// </summary>
        LastSaturday,
        /// <summary>
        /// Domingo pasado
        /// </summary>
        LastSunday,
        /// <summary>
        /// Ninguno
        /// </summary>
        None
    }
}

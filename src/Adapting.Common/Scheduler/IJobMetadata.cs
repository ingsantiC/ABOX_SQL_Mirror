namespace Adapting.Common.Scheduler
{
    using System;

    /// <summary>
    /// Metadatos descriptivos de un trabajo periódico
    /// </summary>
    public interface IJobMetadata
    {
        /// <summary>
        /// Frecuencia en la que se repetirá la tarea.
        /// </summary>
        JobFrequency Frequency { get; }

        /// <summary>
        /// Para la periodicidad por segundos, minutos y horas, cada cuántas unidades se realizarán.
        /// </summary>
        int Interval { get; }

        /// <summary>
        /// Para la periodicidad diaria, semanal y mensual, la hora a la que se realizará.
        /// </summary>
        int Hour { get; }

        /// <summary>
        /// Para la periodicidad diaria, semanal y mensual, el minuto a la que se realizará.
        /// </summary>
        int Minute { get; }

        /// <summary>
        /// Día de la semana para ejetutar la tarea en tareas semanales.
        /// </summary>
        DayOfWeek DayOfWeek { get; }

        /// <summary>
        /// Día del mes para ejecutar la tarea en tareas mensuales.
        /// </summary>
        int DayOfMonth { get; }
    }

    /// <summary>
    /// Intervalos para los que se puede especificar la periodicidad de un trabajo.
    /// 
    /// En general se indicará en otro parámetro el intervalo en segundos, minutos, horas, etc excepto
    /// para los casos de Weekly y Monthly que habrá que especificar el día de la semana o el mes y la hora
    /// a la que se disparará.
    /// </summary>
    public enum JobFrequency
    {
        /// <summary>
        /// Cada número de segundos especificado.
        /// </summary>
        Secondly,
        /// <summary>
        /// Cada número de minutos especificado.
        /// </summary>
        Minutely,
        /// <summary>
        /// Cada número de horas especificadas.
        /// </summary>
        Hourly,
        /// <summary>
        /// Cada número de días especificado.
        /// </summary>
        Daily,
        /// <summary>
        /// El día de la semana especificado. Adicionalmente se puede indicar la hora.
        /// </summary>
        Weekly,
        /// <summary>
        /// El día del mes especificado. Adicionalmente se puede indicar la hora.
        /// </summary>
        Monthly
    }
}

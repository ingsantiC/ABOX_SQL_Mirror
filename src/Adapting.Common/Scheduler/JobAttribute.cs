namespace Adapting.Common.Scheduler
{
    using System;
    using System.ComponentModel.Composition;
    using Quartz;

    /// <summary>
    /// Este atributo indica de MEF que exporte este elemento como un <see cref="IJob"/> de Quartz.
    /// </summary>
    [MetadataAttribute]
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    public sealed class JobAttribute : ExportAttribute, IJobMetadata
    {
        /// <summary>
        /// Inicializa una nueva instancia de la clase <see cref="JobAttribute"/>.
        /// 
        /// Es importante inicializar Interval (defecto 1) para las frecuencias por segundos, minutos u horas,
        /// Hour (defecto 3) y Minutos (def 0) para frecuencias Diarias, Semanales y Mensuales,
        /// DayOfWeek (def. Domingo) para frecuencias Semanales y DayOfMonth (def a 1) para frecuencias mensuales.
        /// </summary>
        /// <param name="frequency">Frecuencia en la que se repetirá la tarea.</param>
        public JobAttribute(JobFrequency frequency)
            : base(typeof(IJob))
        {
            this.Frequency = frequency;

            // Valores por defecto, para que no falle si no se especifica nada.
            this.Interval = 1;
            this.Hour = 3;
            this.Minute = 0;
            this.DayOfWeek = DayOfWeek.Sunday;
            this.DayOfMonth = 1;
        }

        /// <summary>
        /// Establece la frecuencia de la tarea.
        /// </summary>
        public JobFrequency Frequency { get; private set; }

        /// <summary>
        /// Para la periodicidad por segundos, minutos y horas, cada cuántas unidades se realizarán.
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// Para la periodicidad diaria, semanal y mensual, la hora a la que se realizará.
        /// </summary>
        public int Hour { get; set; }

        /// <summary>
        /// Para la periodicidad diaria, semanal y mensual, el minuto a la que se realizará.
        /// </summary>
        public int Minute { get; set; }

        /// <summary>
        /// Día de la semana para ejetutar la tarea en tareas semanales.
        /// </summary>
        public DayOfWeek DayOfWeek { get; set; }

        /// <summary>
        /// Día del mes para ejecutar la tarea en tareas mensuales.
        /// </summary>
        public int DayOfMonth { get; set; }
    }
}

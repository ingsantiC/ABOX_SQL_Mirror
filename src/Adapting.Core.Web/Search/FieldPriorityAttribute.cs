namespace Adapting.Core.Web.Search
{
    using System;

    public class FieldPriorityAttribute : Attribute
    {
        public int Priority { get; set; }

        /// <summary>
        /// Este atributo se usa para ordenar los criterios en el buscador avanzado. Donde 0 es el menos importante.
        /// </summary>
        /// <param name="priority"></param>
        public FieldPriorityAttribute(int priority)
        {
            this.Priority = priority;
        }
    }
}

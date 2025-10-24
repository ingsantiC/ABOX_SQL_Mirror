namespace Adapting.Network.Helpers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading;
    using System.Web.Mvc;
    using Common.Interfaces;
    using Microsoft.Web.Mvc;
    using Org.BouncyCastle.Asn1.Ocsp;

    public static class OrderingExtensions
    {
        /// <summary>
        /// Muestra los iconos para subir, arrastrar y bajar posiciones en el orden del listado.
        /// Las clases que usa "icon16x16" y "button" están en common.css
        /// </summary>
        /// <param name="helper">El helper html.</param>
        /// <param name="id">El id del elemento a mostrar.</param>
        /// <param name="position">La posición que ocupa el elemento en el listado.</param>
        /// <param name="count">El número total de elementos del listado.</param>
        /// <returns>Una colección de iconos.</returns>
        [Obsolete("Si en BD existieran huecos en el orden de los elementos, esta ordenación no funcionaría correctamente")]
        public static string OrderingButtons(this HtmlHelper helper, string id, int position, int count, int page=0, int pageSize=0)
        {
            var isFirst = position == 1;
            var isLast = position == count;

            if ((isFirst && isLast) || count == 1)
            {
                return string.Empty;
            }

            string pagination =  "/" + page + "-" + pageSize;
            if (page == 0 && pageSize == 0) pagination = string.Empty;

            return GetHtmlButtons(helper, isFirst, isLast, id, pagination).ToString();            
        }

        private static StringBuilder GetHtmlButtons(HtmlHelper helper, bool isFirst, bool isLast, string id, string parameters)
        {
            var sb = new StringBuilder();
            
            if (!isFirst)
            {
                // TOP
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_top.png", "Move top",
                                       new { onclick = "Move('Top', '" + id + "','" + parameters + "')", Class = "icon16x16 button" }));

                // UP
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_up.png", "Move up",
                                       new { onclick = "Move('Up', '" + id + "','" + parameters + "')", Class = "icon16x16 button" })); 
            }
            else
            {
                sb.Append("<span class=\"icon16x16\"></span><span class=\"icon16x16\"></span>");
            }

            sb.Append(helper.Image("~/Content/Images/draggable.png", "", new { Class = "icon16x16" }));

            if (!isLast)
            {
                // DOWN
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_down.png", "Move down",
                                       new { onclick = "Move('Down', '" + id + "','" + parameters + "')", Class = "icon16x16 button" }));

                // BOTTOM
                sb.Append(helper.Image("~/Content/Images/bullet_arrow_bottom.png", "Move bottom",
                                       new { onclick = "Move('Bottom', '" + id + "','"+parameters+"')", Class = "icon16x16 button" }));
            }
            else
            {
                sb.Append("<span class=\"icon16x16\"></span><span class=\"icon16x16\"></span>");
            }
            return sb;
        }

        /// <summary>
        /// Muestra los iconos para subir, arrastrar y bajar posiciones en el orden del listado.
        /// Las clases que usa "icon16x16" y "button" están en common.css
        /// </summary>
        /// <param name="helper">El helper html.</param>
        /// <param name="id">El id del elemento a mostrar.</param>
        /// <param name="element">Elemento del que se van a pintar los botones</param>
        /// <param name="elements">Elementos .</param>
        /// <returns>Una colección de iconos.</returns>
        public static string OrderingButtons(this HtmlHelper helper, string id, ISortable element, IEnumerable<ISortable> elements)
        {
            return OrderingButtons(helper, id, string.Empty, element, elements);
        }


        /// <summary>
        /// Muestra los iconos para subir, arrastrar y bajar posiciones en el orden del listado.
        /// Las clases que usa "icon16x16" y "button" están en common.css
        /// </summary>
        /// <param name="helper">El helper html.</param>
        /// <param name="id">El id del elemento a mostrar.</param>
        /// <param name="parameters">Parámetros extra que se necesiten</param>
        /// <param name="element">Elemento del que se van a pintar los botones</param>
        /// <param name="elements">Elementos .</param>
        /// <returns>Una colección de iconos.</returns>
        public static string OrderingButtons(this HtmlHelper helper, string id, string parameters, ISortable element, IEnumerable<ISortable> elements)
        {
            if (elements.Count() == 1)
            {
                return string.Empty;
            }

            var isFirst = element.IsFirst(elements);

            var isLast = element.IsLast(elements);

            return GetHtmlButtons(helper, isFirst, isLast, id, parameters).ToString();
        }

    }
}

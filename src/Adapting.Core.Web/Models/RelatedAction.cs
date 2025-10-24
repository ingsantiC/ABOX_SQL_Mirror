namespace Adapting.Core.Web.Models
{
    using System;
    using System.Web.Routing;
    
    /// <summary>
    /// Define los parámetros para crear un enlace a una acción relacionada con el contexto actual. Normalmente son las acciones que aparecerán 
    /// en el marco derecho de la web
    /// <seealso cref="IViewAction"/>/>
    /// </summary>
    public class RelatedAction : IViewAction
    {
        public string ActionName { get; set; }

        public string Action { get; set; }

        public RouteValueDictionary RouteValues { get; set; }

        public string EntityName { get; set; }

        public string Controller { get; set; }

        public string Parameters { get; set; }

        public string LinkAttributes { get; set; }

        public string IconName { get; set; }

        public string IconPath { get; set; }

        public string Area { get; set; }

        public RouteValueDictionary HtmlAttributes { get; set; }

        public string LinkName { get; set; }

        public string LinkUrl { get; set; }

        public bool Hidden { get; set; }

        public string Title { get; set; }

        /// <summary>
        /// Obtiene o establece el estilo del li en el que se pinta la acción
        /// </summary>
        public string CssClass { get; set; }

        public RelatedAction() { }

        [Obsolete("Utilizar nuevo constructor")]
        public RelatedAction(string actionName, string entityName, string controller, string action, string iconName)
        {
            this.ActionName = actionName;
            this.EntityName = entityName;
            this.Controller = controller;
            this.Action = action;
            this.IconName = iconName;
        }

        [Obsolete("Utilizar nuevo constructor")]
        public RelatedAction(string actionName, string entityName, string controller, string action, string parameters, string linkAttributes)
        {
            this.ActionName = actionName;
            this.EntityName = entityName;
            this.Controller = controller;
            this.Action = action;
            this.Parameters = parameters;
            this.LinkAttributes = linkAttributes;
        }

        [Obsolete("Utilizar nuevo constructor")]
        public RelatedAction(string actionName, string entityName, string controller, string action, string parameters, string linkAttributes, string iconName)
        {
            this.ActionName = actionName;
            this.EntityName = entityName;
            this.Controller = controller;
            this.Action = action;
            this.Parameters = parameters;
            this.LinkAttributes = linkAttributes;
            this.IconName = iconName;
        }

        /// <summary>
        /// Crea una instancia de <see cref="RelatedAction"/>
        /// </summary>
        /// <param name="linkName">Texto del enlace</param>
        /// <param name="linkUrl">Url del enlace</param>
        /// <param name="linkAttributes">Atributos html del enlace</param>
        /// <param name="iconName">Icono</param>
        /// <param name="hide">Define si el campo esta escondido por defecto</param>
        public RelatedAction(string linkName, string linkUrl, object linkAttributes, string iconName, bool hide = false)
        {
            this.LinkName = linkName;
            this.LinkUrl = linkUrl;
            this.HtmlAttributes = new RouteValueDictionary(linkAttributes);
            this.IconName = iconName;
            this.Hidden = hide;
        }

        /// <summary>
        /// Crea una instancia de <see cref="RelatedAction"/>
        /// </summary>
        /// <param name="linkName">Texto del enlace</param>
        /// <param name="linkUrl">Url del enlace</param>
        /// <param name="linkAttributes">Atributos html del enlace</param>
        /// <param name="iconName">Icono</param>
        /// <param name="title"></param>
        /// <param name="hide">Define si el campo esta escondido por defecto</param>
        public RelatedAction(string linkName, string linkUrl, object linkAttributes, string iconName, string title, bool hide = false)
        {
            this.LinkName = linkName;
            this.LinkUrl = linkUrl;
            this.HtmlAttributes = new RouteValueDictionary(linkAttributes);
            this.IconName = iconName;
            this.Hidden = hide;
            this.Title = title;
        }

        /// <summary>
        /// <see cref="RelatedAction(string,string,object,string)"/>
        /// </summary>
        /// <param name="linkName"></param>
        /// <param name="linkUrl"></param>
        /// <param name="iconName"></param>
        /// <param name="hide"></param>
        public RelatedAction(string linkName, string linkUrl, string iconName, bool hide = false)
        {
            this.LinkName = linkName;
            this.LinkUrl = linkUrl;
            this.HtmlAttributes = new RouteValueDictionary();
            this.IconName = iconName;
            this.Hidden = hide;
        }

        /// <summary>
        /// <see cref="RelatedAction(string,string,string,string,bool)"/>
        /// </summary>
        /// <param name="linkName"></param>
        /// <param name="linkUrl"></param>
        /// <param name="iconName"></param>
        /// <param name="title"></param>
        /// <param name="hide"></param>
        public RelatedAction(string linkName, string linkUrl, string iconName,string title, bool hide = false)
        {
            this.LinkName = linkName;
            this.LinkUrl = linkUrl;
            this.HtmlAttributes = new RouteValueDictionary();
            this.IconName = iconName;
            this.Hidden = hide;
            this.Title = title;
        }

    }
}
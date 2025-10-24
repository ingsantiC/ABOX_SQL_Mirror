namespace Adapting.Core.Web.Providers
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using Models;

    /// <summary>
    /// Representa las acciones disponibles según el tipo de entidad y su localización en la web.
    /// De momento se está utilizando, falta registrarlas por MEF. 
    /// Para hacerlas extensibles se está utilizando registro a eventos, aunque esta sería también una opción elegante de hacerlo (rendimiento??)
    /// </summary>
    public static class ViewActionRegistry
    {
        private static readonly IDictionary<Type, IList<ViewActionDescriptor>> Actions = new Dictionary<Type, IList<ViewActionDescriptor>>();

        public static void AddAction(Type entityType, ViewActionLocation location, IViewAction action)
        {
            if (!Actions.ContainsKey(entityType))
            {
                Actions[entityType] = new List<ViewActionDescriptor>();
            }

            Actions[entityType].Add(new ViewActionDescriptor(location, action));
        }

        public static IList<T> GetActions<T>(Type entityType, ViewActionLocation location) where T : IViewAction
        {
            var actions = (from entry in Actions where entry.Key == entityType select entry.Value).FirstOrDefault();

            if (actions == null)
            {
                return new List<T>();
            }

            var locatedActions =
                (from a in actions
                 where a.Location == location && a.Action.GetType().IsAssignableFrom(typeof (T))
                 select (T) a.Action).ToList();

            return locatedActions;
        }
    }    

    public class ViewActionDescriptor
    {
        public ViewActionDescriptor(ViewActionLocation location, IViewAction action)
        {
            this.Location = location;
            this.Action = action;
        }

        public ViewActionLocation Location { get; set; }
        public IViewAction Action { get; set; }
    }

    public enum ViewActionLocation
    {
        ListButton,
        ListDropDown,
        ListLeftTab,
        ListRightTab,
        ListRelated,
        FormButton,
        FormCancel,
        FormLeftTab,
        FormRightTab,
        FormRelated
    }
}

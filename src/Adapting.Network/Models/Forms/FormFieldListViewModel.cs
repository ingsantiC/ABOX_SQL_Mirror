namespace Adapting.Network.Models.Forms
{
    using System;
    using System.Web.Routing;
    using Core.Forms;
    using Core.Web.Models;

    public class FormFieldListViewModel : ListViewModel<FormField>
    {
        public Guid id { get; set; }
        public Form Form { get; set; }


        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "formId", this.Form.Id } };
        }
    }
}

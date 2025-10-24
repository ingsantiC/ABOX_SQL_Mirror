namespace Adapting.Document.Helpers
{
    using System.Web.Mvc;
    using System.Collections.Generic;
    using Common.Culture;
    using Common.Messaging;
    using Core.Forms;
    using System;

    public static class FormExtensions
    {
        public static string ViewFormFieldsValues(this HtmlHelper helper, FormField formField, string elementId)
        {
            return Network.Presentations.FormExtensions.ViewFormFieldsValues(helper, formField, elementId);
        }

        public static string ViewFormFieldsValues(this HtmlHelper helper, FormField formField, string elementId, IDictionary<Guid, TemplateFieldValue> formFieldsValues)
        {
            return Network.Presentations.FormExtensions.ViewFormFieldsValues(helper, formField, elementId, formFieldsValues);
        }

        public static string EditFormFieldsValues(this HtmlHelper helper, IList<CultureString> listValues, string type, string[] cultures)
        {
            return Network.Presentations.FormExtensions.EditFormFieldsValues(helper, listValues, type, cultures);
        }


    }
}

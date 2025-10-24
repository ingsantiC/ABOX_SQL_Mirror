namespace Adapting.Core.Web.ActionResults
{
    using System.Collections.Generic;
    using System.Web;
    using System.Web.Mvc;
    using Common.Providers;
    using Microsoft.Practices.ServiceLocation;
    using Models;

    public class MultipleXmlExportResult<T> : ActionResult
    {
        public readonly IEnumerable<T> items;

        private SerializerProvider serializerProvider;

        public MultipleXmlExportResult(IEnumerable<T> items)
        {
            this.items = items;
        }

        /// <summary>
        /// Enables processing of the result of an action method by a custom type that inherits from the <see cref="T:System.Web.Mvc.ActionResult" /> class.
        /// </summary>
        /// <param name="context">The context in which the result is executed. The context information includes the controller, HTTP content, request context, and route data.</param>
        public override void ExecuteResult(ControllerContext context)
        {
            var xml = this.BuildXml();

            HttpResponseBase response = context.HttpContext.Response;

            response.ContentType = ListFormat.Xml;

            response.AppendHeader("Content-Disposition", "attachment; filename=" + context.RouteData.Values["controller"] + ".xml");

            response.Write(xml);
        }

        private string BuildXml()
        {
            serializerProvider = ServiceLocator.Current.GetInstance<SerializerProvider>();

            var serializer = serializerProvider.GetSerializer<T>();

            return serializer.SerializeList(items);
        }
    }
}

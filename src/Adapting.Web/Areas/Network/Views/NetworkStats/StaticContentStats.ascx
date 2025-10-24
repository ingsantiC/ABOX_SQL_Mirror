<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Contents.StaticContentStatsViewModel>" %>

<h3><%=Html.Resource("Document, AccessLog") %>&nbsp; 

(<%= Html.ActionLink("Exportar entre fechas", "List", "StaticContentLog", new { area = "Network", filterstring = Model.Item.Code, module = Model.Module }, null) %>)
</h3>
    <%
    Html.Grid(Model.Stats)
        .Columns(column =>
                     {
                         column.For(p => p.User == null ? Html.Resource("Core, Anonymous") : p.User.FullName).Named(Html.Resource("Core, User"));
                         column.For(p => Html.ParseDate(p.Date.ToLocalTime())).Named(Html.Resource("Core, Date"));
                         column.For(p => p.Ip).Named("Ip");                                                          
                     })
        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", "No existen registros para este contenido"))
        .Render();
        %><br />
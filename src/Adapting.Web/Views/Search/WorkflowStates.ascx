<%@ Import Namespace="Adapting.Network.Models.Search"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<WorkflowCriteriaModel>" %>

<% if (Model.States.Any())
   { %>
 <%=Html.DropDownList("value_" + Model.criteria, Model.States, "Seleccione un valor...")%>
 <%}else { %>
 <b> No hay estados disponibles </b>
 <%} %>

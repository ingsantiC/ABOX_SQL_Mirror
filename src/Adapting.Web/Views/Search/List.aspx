<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models" %>

<%@ Page Language="C#" Inherits="System.Web.Mvc.ViewPage<GlobalSearchResultsModel>"
    MasterPageFile="~/Views/Shared/ThreeColumn.Master" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.search.listutils.js"))%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <% using (Html.BeginForm("Search", "Search", FormMethod.Post)) { %>

        <div id="Busqueda">
            <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module = Model.Module ?? "Network", entity = Model.Entity });%>
        </div>

    <% } %>

    <%var count = 0;%>

    <%if (string.IsNullOrEmpty(Model.Entity)) {%>
    
        <a name="inicioanclas"></a>

        <%= Html.Resource("Core, Found")%>:
        <ul id="menuanclas_busqueda">
        
            <%foreach (var model in Model.SearchResultModels) {%>
                <% count++; %>
                <li><a href="#<%=count%>"><%=Html.Resource(string.Format("{1}, {0}s", model.Entity, model.Module))%>(<%=model.Total%>)</a></li>
            <%}%>
        </ul>
    <%}%>

    <div id="Criteriosbusqueda">
        
        <%= Html.Resource("Core, SearchedFor") %>: <strong>
        <%= Model.SearchResultModels[0].Query %></strong>

        <%if (Model.SearchResultModels[0].Advanced){%>
            <%= Html.ActionLink(Html.Resource("Core, ModifySearch"), "AdvancedSearch", "Search", new { entities = Model.Entities, module = Model.SearchResultModels[0].Module, advanced = true, research = true, criterions = Model.SearchResultModels[0].Criterions, operations = Model.SearchResultModels[0].Operations, values = Model.SearchResultModels[0].Values, operatorValue = Model.SearchResultModels[0].OperatorValue, drwMetadata = Model.SearchResultModels[0].DrwMetadata, drwSpecificMetadata = Model.SearchResultModels[0].DrwSpecificMetadata, drwTypesSpecificMetadata = Model.SearchResultModels[0].DrwTypesSpecificMetadata }, new { Class = "vermas" })%>
        <%} %>

        <br />

    </div>

    <% count = 0; %>

    <%foreach (var model in Model.SearchResultModels){
          
          if (model.ResultViewName != null && (string.IsNullOrEmpty(Model.Entity) || Model.Entity == model.Entity)) {%>

              <%count++; %>
              <a name="<%=count %>"></a>

              <% Html.RenderPartial(model.ResultViewName, model);%><br />

              <%if (string.IsNullOrEmpty(Model.Entity)){%>
                  <a href="#inicioanclas">&uarr; Subir</a>
              <%}%>

            <br />
            <br />

        <%} %>

    <%} %>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.SearchResultModels[0].RelatedActions)%>
</asp:Content>

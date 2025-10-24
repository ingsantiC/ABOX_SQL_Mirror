<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.RequestFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Template" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js"}).Join().Compress().Render()%>
    
    <script type="text/javascript" src="<%= Url.Content("~/Content/Javascript/jquery.tokeninput.js") %>"></script>
    
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/token-input.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/token-input-mac.css") %>" type="text/css" />
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Css/token-input-facebook.css") %>" type="text/css" />

<script type="text/javascript">
    $(document).ready(function () {
        
        var docTypeJson = new Object();
        var docTypesJson = new Array();

        <% if(Model.Item != null && Model.Item.DocTypes != null) {
           foreach (var doctype in Model.Item.DocTypes)
           {%>
                docTypeJson = new Object();
                docTypeJson.id = "<%=doctype.Id%>";
                docTypeJson.name = "<%=doctype.Name.SingleString%>";
                docTypeJson.code = "<%=doctype.Code%>";
                docTypesJson.push(docTypeJson);
           <%}} %>

        $("#rqtypes").tokenInput("<%=Url.Action("SearchWithName","DocumentTypes")%>", {
            propertyToSearch: "name",
            searchDelay: 750,
            minChars: 3,
            hintText: "Escriba el tipo documental a añadir",
            noResultsText: "No hay resultados",
            searchingText: "Buscando...",
            preventDuplicates: true,
            resultsFormatter: function (item) {
                return "<li>" + item.name + " - <i>" + item.code + "</i>" + "</li>";
            },
            tokenFormatter: function (item) {
                return "<li>" + item.name + " - <i>" + item.code + "</i>" + "</li>";
            },
            onReady: function () {
                $("ul.token-input-list").css("padding-left", "0");
                $("ul.token-input-list").css("border-radius", "5px");
                $("ul.token-input-list").css("border", "1px solid");
            },
            prePopulate: JSON.parse(JSON.stringify(docTypesJson))
        });
    });
</script>
    

<%
    using (Html.BeginForm("Save", "RequestForm",new {area="Document"}, FormMethod.Post, new {  name = "form" }))
    {%>
    
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% if (!Model.IsNew())
       { %>
        <% = Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    
    <%= Html.HiddenFor(x => x.Id) %>

    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >    
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item,"Code",Html.Resource("Core, Code")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code ?? "", Url.Action("IsCodeAvaliable", "RequestForm"))%>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>                                               
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %></td>
                <td class="tcolumna2">
                    <%=Html.TextBox("name",Model.Item.Name) %>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    Autor del contenido
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<User, Guid>("hUsers", Url.Action("ShowPopupUsers", "Users", new { area="Network", singleResult = "true"}),
                                                      Html.Resource("Core, users"),
                                                      Model.Item != null && Model.Item.DefaultUser != null
                                                          ? new List<User> {Model.Item.DefaultUser}
                                                          : new List<User>(), DialogTypeResult.Label)%>
                    <%=Html.ValidationMessage("hUsers")%>
                        
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    Plantilla de la pagina
                </td>
                <td class="tcolumna2">
                    <% if (Model.AllTemplates != null && Model.AllTemplates.Any())
                       { %>
                        <%= Html.DropDownList("template", Model.AllTemplates) %>
                    <% } %>
                    <%= Html.ActionLink(Html.Resource("Core, GotoEntity",Html.Resource("Core, FormTemplates")), "List", "Templates", new { area="Network", type=TemplateType.Content, entity=TemplateEntity.RequestForm  }, null)%>
                    <%=Html.ValidationMessage("template")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    Tipos asociados
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("rqtypes","",new {type="text", id="rqtypes", size = "100%"})%>

                    <%--<% if (Model.Item.DocTypes != null && Model.Item.DocTypes.Any())
                       {%>
                          <%= Model.Item.DocTypes.Count %>&nbsp; (<%=Html.DrawEntityTypesWithLink(Model.Item.DocTypes,"Document")%>)
                        <%}
                       else { %> (<%= Html.Resource("Core, None") %>) <% } %>--%>
                </td>
            </tr>
        </table>
    </div>      
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("params", "") %>
        <%=Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit,"saveCloseMethod(\'" + Url.Action("List", "RequestForm") + "')")%>
    
        <%=Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"))%>        
        
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "RequestForm")%>
    </div>   
<%} %>
</asp:Content>
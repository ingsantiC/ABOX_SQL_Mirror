<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="System.Threading"%>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>


<asp:Content runat="server" ID="Head" ContentPlaceHolderID="Head"></asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">

    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
               
    <h2>Metadatos</h2><br/>
    <span style="margin-left: 0.5%">Encontrados <strong> <% Response.Write(Model.Items.Count()); %></strong> Metadatos. Buscando por: <strong> <% Response.Write(Model.SearchValue); %></strong> </span><br/> 
    <div style="margin-top: 10px" "ajaxGrid">
                    <% 
                        Html.Grid(Model.Items)
                            .Columns(column =>
                                         {
                                             column.For(
                                                 p =>
                                                 Html.EditViewLink(
                                                     string.IsNullOrEmpty(p.Name.ToString(Thread.CurrentThread.CurrentCulture.Name))
                                                         ? Html.Resource("Core, UnAvaliableTranslate",
                                                                         Thread.CurrentThread.CurrentCulture.Name)
                                                         : p.Name.SingleString, "Show", "Edit", "Fields",
                                                     new
                                                         {
                                                             Id = p.Id,
                                                             entity = Model.EntityName,
                                                             type = Model.EntityType,
                                                             sortable = Model.Sortable
                                                         })).Encode(false).HeaderAttributes(Class => "tcolumnagran", scope => "col")
                                                 .Named(Html.Resource("Core, Name"));
                                             column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                             column.For(p => Html.Resource("Core, " + p.Type)).Named(Html.Resource("Core, Format"));
                                             column.For(p => Html.ActionLink(p.Schema.Name.ToString(), "Show/" + p.Schema.Id, "Schemas") ).Named(Html.Resource("Core, Schema"));
                                             column.For(p => Html.Resource("Core, " + p.Schema.Entity)).Named(Html.Resource("Core, Category"));       
                                            
                                         })
                            .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", "No se encontraron metadatos."))
                            .Render();
                     %>
        </div>
        <br/>
        <a style="margin-left: 0.5%" href='javascript:history.go(-1)'> <%Response.Write(Html.Resource("Core, Back")); %> atrás</a>
       
    <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="Content4" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>



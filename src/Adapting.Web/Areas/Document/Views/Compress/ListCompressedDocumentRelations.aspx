<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumnCompress.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<CompressDocumentViewModel>
    " %>
    <%@ Import Namespace="Adapting.Core.Web.Settings" %>

    <asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
        <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/font-awesome/css/font-awesome.min.css") %>" type="text/css" />
        <style>
            .container-visor-basicData
            {
                width: 60em;
            }

            .highlight {
                background-color: yellow;
            }
            #resultRelations {
                display: flex;
            }
            .grid-relations {
                width: 100%;
            }
            .highlight {
                background-color: #E7D069 !important;
            }
        </style>
    </asp:Content>

    <asp:Content ID="ContentViewDocument" ContentPlaceHolderID="LocationWrapper" runat="server">
        <% Html.RenderPartial("Document", "DocumentCompressHeader", Model); %>
    </asp:Content>

    <asp:Content ID="ViewDocumentMainContent" ContentPlaceHolderID="MainContent" runat="server">

            
        <%= Html.Hidden("visorficha",Model.GetVisor(Url,Model.Item), new { Id = "visorFicha" }) %>
            <% using (Html.BeginForm("View", "Documents", FormMethod.Get, new {id = "form", name = "form"}))
                { %>
                <%= Model.TabsIncative(Html, Url, Model.Item.Id, "BasicData", "Metadata", "", true) %>
                    <div style="display: flex;">
                        <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>    

                        <div class="tab-content" id="tabBasicData" style="overflow:hidden; flex: 1; min-height: 650px;">
                            <div id="resultRelations">
                                <div class="grid-relations">
                                     <%
                                         Html.Grid(Model.Relations)
                                         .Columns(column =>
                                         {
                                             column.For(p => p.TargetId != Guid.Empty ? Html.ActionLink(p.Title, "ShowCompress", "Compress",new { Id = p.TargetId, SelectedTab = "BasicData" }, new { }) : MvcHtmlString.Create(p.Title)).Encode(false).Named(Html.Resource("Core, Name"));
                                             column.For(
                                                 p =>
                                                 p.RelationType != null ?
                                                 Html.Image(Url.Content("~/Content/Images/"+p.RelationType.Icon),Html.Resource("Document, "+p.RelationType.Name)):
                                                 p.IsBidirecctional
                                                     ? Html.Image(Url.Content("~/Content/Images/bidirectionallink.png"),Html.Resource("Document, Bidirectional"))
                                                     : Html.Image(Url.Content("~/Content/Images/unidirectionallink.png"),Html.Resource("Document, Unidirectional"))
                                               ).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Attributes(Style => "text-align: center").Encode(false).Named(Html.Resource("Document, RelationType"));
                                             column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                             column.For(p => p.NameType).Named(Html.Resource("Core, DocumentType"));
                                             column.For(p => p.Author).Named(Html.Resource("Core, Author"));
                                             column.For(p => p.DateCreated).Named(Html.Resource("Core, DateCreated"));
                                         })
                                         .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Relations").ToLower())))
                                         .Render();
                                    %>
                                </div>
                            </div>
                        </div> <!-- Fin #tabContent0 -->

                        <%= Model.CustomFields(Html,Model,"tabMetadata") %>
                        
                    </div>
            <% } %>

    </asp:Content>



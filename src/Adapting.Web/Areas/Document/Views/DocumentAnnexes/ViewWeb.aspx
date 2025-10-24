<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain"%>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewFlash.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentAnnexFormViewModel>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">
    <table style="margin-left: 0px;">
        <tr>
            <td>
               <div style="display:flex; align-items:center">
                    <%--Verifica si hay anexo previo--%>
                    <%if(Model.PreviousAnnex != Guid.Empty){%>
                         <%= Html.ImageActionLink(Url.Content("~/Content/Images/back.png"),Html.Resource("Document, back"),"ViewAndEditDocument","DocumentAnnexes",new { area = "Document", id = Model.PreviousAnnex, itemId = Model.Document.Id }) %>  
                    <%}else{%>
                         <%= Html.Image(Url.Content("~/Content/Images/back-stop.png"),Html.Resource("Document, back")) %>  
                     <% } %>
                    <%--fin--%>

                    &nbsp;<%= Model.CountPager %>&nbsp;

                    <%--Verifica si hay anexo posterior--%>
                    <%if(Model.NextAnnex != Guid.Empty){%>
                        <%= Html.ImageActionLink(Url.Content("~/Content/Images/forward.png"),Html.Resource("Document, forward"),"ViewAndEditDocument","DocumentAnnexes",new { area = "Document", id = Model.NextAnnex, itemId = Model.Document.Id }) %>  
                    <%}else{%>
                        <%= Html.Image(Url.Content("~/Content/Images/forward-stop.png"),Html.Resource("Document, forward")) %>  
                    <% } %> 
                    <%--fin--%>
                  
                    <h1 style="padding-right: 8px;padding-left: 8px;">
                         <%= Html.Resource("Document, SecondaryAnnex") %>: <%= Model.Item == null ? string.Empty : Model.Item.Name %>
                         <%= Html.ImageActionLink(Url.Content("~/Content/Images/downloadv.png"),"descarga","GetFile","File",string.Format("{0}: {1}",Html.Resource("Core, Download"), Model.Item == null ? string.Empty : Model.Item.Name),new { area = "Network", id = Model.Id, repository = Model.Item.RepositoryName })%>
                         (<%=Model.Item.Size.ParseFileSize()%>)
                   </h1>
                </div>
            </td>
            <td>
                <% if (DocumentSettings.Current.HasDocumentWorkflow && !string.IsNullOrEmpty(Model.Document.WorkflowState))
                    { %>
                    <span style="font-size: small;">
                        <strong>
                            <%= Html.Resource("Core, State") %>:
                            <%= Html.Resource("Workflow, " + Model.Document.WorkflowState).SanitizeWorkflow() %>
                        </strong>
                        <%= Html.ParseDate(Model.Document.WorkflowStateDate.ToLocalTime()) %>
                    </span>
                <% } %>
            </td>
            <td>
                <%=Html.ImageActionLink(Url.Content("~/Content/Images/cancel.png"), "", "New","DocumentAnnexes",Html.Resource("Core, Cancel"),new{itemId=Model.Document.Code}) %>
            </td>
        </tr>
    </table>

   
     <br/>
</asp:Content>


<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
        <script type="text/javascript">
            $(document).ready(function () {
                $('#framehtm').contents().find('body').html($('#TextContent').html());
            });
        </script>

        <div id="TextContent" style="display:none;">
            <pre><%= Model.PlainTextViewAndEdit %></pre>
        </div>

        <div align="center" id="plainText_doc">
            <iframe id="framehtm" width="100%" height="550" frameborder="1" align="middle"></iframe>
        </div>
</asp:Content>



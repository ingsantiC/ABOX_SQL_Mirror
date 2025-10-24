<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ViewFlash.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<DocumentAnnexFormViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="Content2" ContentPlaceHolderID="TitleDocument" runat="server">

    <table style="margin-left: 0px;">
        <tr>
            <td>
               <div style="display: flex; align-items: center;">
                  <%if(Model.PreviousAnnex != Guid.Empty){%>
                    <%= Html.ImageActionLink(Url.Content("~/Content/Images/back.png"),Html.Resource("Document, back"),"ViewAndEditDocument","DocumentAnnexes",new { area = "Document", id = Model.PreviousAnnex, itemId = Model.Document.Id }) %>  
                  <%}else{%>
                    <%= Html.Image(Url.Content("~/Content/Images/back-stop.png"),Html.Resource("Document, back")) %>  
                  <% } %>
                  
                     &nbsp;<%= Model.CountPager %>&nbsp;

                   <%if(Model.NextAnnex != Guid.Empty){%>
                    <%= Html.ImageActionLink(Url.Content("~/Content/Images/forward.png"),Html.Resource("Document, forward"),"ViewAndEditDocument","DocumentAnnexes",new { area = "Document", id = Model.NextAnnex, itemId = Model.Document.Id }) %>  
                   <%}else{%>
                    <%= Html.Image(Url.Content("~/Content/Images/forward-stop.png"),Html.Resource("Document, forward")) %>  
                   <% } %> 
               
                   <h1 style="padding-right: 8px;padding-left: 8px;">
                   <%= Html.Resource("Document, SecondaryAnnex") %>: <%= Model.Item == null ? string.Empty : Model.Item.Name %>
                   <%=Html.ImageActionLink(Url.Content("~/Content/Images/downloadv.png"),"descarga","GetFile","File",string.Format("{0}: {1}",Html.Resource("Core, Download"), Model.Item == null ? string.Empty : Model.Item.Name),new { area = "Network", id = Model.Id, repository = Model.Item.RepositoryName })%>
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
     <style type="text/css" media="screen"> 
			html, body	{ height:100%; }
			body { margin:0; padding:0; overflow:auto; }
        </style> 
    <div id="office_doc">
        <% if (Model.CreatedByForm)
           { %>
        <iframe src='<%= ("https://view.officeapps.live.com/op/embed.aspx?src=" + Uri.EscapeDataString(Url.Action("GetFileWithoutAuth", "File", new {id = Model.Item.Id, repository = "Document", tempAuthentication = Model.AuthorName, onlyShow = true, area = "Network"}, Request.Url.Scheme)) + "&wdStartOn=1&wdPrint=1&wdEmbedCode=0") %>' width='50%' height='700px' frameborder='0'></iframe>
        <% }
           else
           { %>
        <iframe src='<%= ("https://docs.google.com/viewer?url=" + Uri.EscapeDataString(Url.Action("GetFileWithoutAuth", "File", new {id = Model.Item.Id, repository = "Document", tempAuthentication = Model.AuthorName, onlyShow = true, area = "Network"}, Request.Url.Scheme)) + "&embedded=true") %>' width='70%' height='700px' frameborder='0'></iframe>
        <% } %>
    </div>
   
</asp:Content>



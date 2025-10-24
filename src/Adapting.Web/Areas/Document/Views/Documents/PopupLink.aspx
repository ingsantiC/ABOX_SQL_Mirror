<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
         
   <script type="text/javascript">

       $(document).ready(function () {

           var version = $("#version").val();
           var action = '<%=Url.Action("Show","Documents")%>';

           action = action + "/" + $("#Code").val();

           if (version != "" && version != undefined) {
               action = action + "?version=" + version;
               $("#mainFileViewLink").val($("#mainFileViewLink").val() + "?version=" + version);
           }

           var url;

           if ("<%=GlobalSettings.Current.SiteUrl%>" != "") {
               url = "<%=ViewContext.HttpContext.Request.Url.Scheme%>://<%=GlobalSettings.Current.SiteUrl%>" + "/";
           }
           else {
               url = "<%=ViewContext.HttpContext.Request.Url.Scheme%>://<%=ViewContext.HttpContext.Request.Url.Authority%>" + "/";
           }
           
           action = action.substring(1, action.lenght);

           $("#link").val(url + action);
           $("#link").select();

           var documentCode = $("#Code").val();

           if (documentCode != "" && documentCode != undefined) {

               var actionMainFile = '<%= Url.Action("GetFile", "Documents", new {area="Document"}) %>';
               actionMainFile = actionMainFile + "/" + documentCode;
               actionMainFile = actionMainFile.substring(1, action.lenght);

               if (version != "" && version != undefined) {
                   actionMainFile = actionMainFile + "?version=" + version;
               }

               var urlMainFile = url + actionMainFile;
               $("#mainFileLink").val(urlMainFile);
           }
       });

   </script>

</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">

        <%= Html.Label(Html.Resource("Document, DocumentCard")) %>: <br/>
        <%= Html.TextBox("link", string.Empty ,new {size="80"}) %>  <br/><br/>

        <%= Html.Label(Html.Resource("Document, DocumentMainFile"))%>: <br/>
        <%= Html.TextBox("mainFileLink", string.Empty, new {size="80"}) %> 
        
        <%
        //if (Html.IsVisibleViewAndEditMode(Model.ShowViewAndEdit))
            if (Html.IsVisibleViewAndEditMode(Model.Item))
        {%>
            <br/> <br/>
            <%= Html.Label(Html.Resource("Document, DocumentViewer")) %>:
            <br/>
            <%= Html.TextBox("mainFileViewLink", Html.GetMainFileViewLinkIfExist(Model.Item, true), new {size="80"}) %>            
        <%}%>

</asp:Content>

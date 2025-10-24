<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<FolderFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
   <script type="text/javascript">
       $(document).ready(function () {

           var action = '<%=Url.Action("Show","Folders")%>';

           action = action + "/" + $("#Code").val();

           var url = "http://<%= this.ViewContext.HttpContext.Request.Url.Authority %>" + action;

           $("#link").val(url);

           $("#link").select();
       });

   </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
        <%= Html.Label(Html.Resource("Document, FolderCard")) %>:
        <br/>
        <%= Html.TextBox("link", string.Empty ,new {size="80"}) %>
        <br/> <br/>
</asp:Content>

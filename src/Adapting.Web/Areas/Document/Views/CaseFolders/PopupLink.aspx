<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
   <script type="text/javascript">
       $(document).ready(function () {

           var action = '<%=Url.Action("Show","CaseFolders")%>';
           action = action + "/" + $("#Code").val();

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
       });

   </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
        <%= Html.Label(Html.Resource("Document, CaseFolderCard")) %>:
        <br/>
        <%= Html.TextBox("link", string.Empty ,new {size="80"}) %>
        <br/> <br/>
</asp:Content>

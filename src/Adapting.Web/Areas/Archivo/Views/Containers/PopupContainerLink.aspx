<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ScriptSetup" runat="server">
   <script type="text/javascript">
       $(document).ready(function () {

           var version = $("#version").val();

           var action = '<%=Url.Action("Show","Containers")%>';

           action = action + "/" + $("#Code").val();

           if (version != "" && version != undefined) {
               action = action + "?version=" + version;
           }

           var url = "http://<%= this.ViewContext.HttpContext.Request.Url.Authority %>" + action;

           $("#link").val(url);

           $("#link").select();

          

       });

   </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
        <%= Html.Label(Html.Resource("Archivo, ContainerCard")) %>:
        <br/>
        <%= Html.TextBox("link", string.Empty ,new {size="80"}) %>
              <br/> <br/>

       
</asp:Content>


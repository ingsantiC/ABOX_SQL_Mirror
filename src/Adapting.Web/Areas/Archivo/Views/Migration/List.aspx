<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerListViewModel>" %>



<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">   
<%= Html.AddScript(Url.Content("~/Content/Javascript/ui.datepicker-es.js"),
                           Url.Content("~/Content/Javascript/ListFunctions.js"), Url.Content("~/Content/Javascript/BrowserContainerLib.js"))%>
</asp:Content>


<asp:Content ID="TaskContent" ContentPlaceHolderID="MainContent" runat="server">


  <% using (Html.BeginForm("Load", "Migration", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
     {
         
         %>
      <div>
     <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>
                    <tr>
                        <td class="tcolumna1">
                            <label for="filterString"> Inicio registro</label>
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("index",Model.Index) %>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna1">
                            <label for="filterString"> Cantidad</label>
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("cantidad",Model.Cantidad) %>
                        </td>
                    </tr>
                   </tbody>
                   </table>
                     <%=Html.SubmitButton("import", Html.Resource("Core, Import"), new Dictionary<string, object>() { { "onclick", "$('#import').val('Importando...')" } })%>            
         
                   </fieldset>
    </div>

        <%--<% Model.Logs%>--%>
     <% } %>


</div>
    

</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="TaskActionsContent" runat="server">
  
</asp:Content>

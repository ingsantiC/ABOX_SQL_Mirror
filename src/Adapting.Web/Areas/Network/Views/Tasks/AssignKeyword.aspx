<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Contents" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
     <%=Html.Include().Scripts(new[] { "ListFunctions.js", "PopupsPermission.js" }).Join().Compress().Render()%>
    <%
        using (Html.BeginForm("AssignForKeyword", "Tasks", new { area = "Network"}, FormMethod.Post/*, new { name = "form", id="AssignKeyword" }*/))
        {%>
    
    <script type="text/javascript">
        $(document).ready(function () {
                $("#ClearKeywordCriteria").click(function () {

                    var strNone = '<%=Html.Resource("Core, None") %>';

                    $("#txtkeywords").text(strNone);
                    $("#keywords").val("");

                    return false;
                });
                $("#CancelBack > a").attr("href", "javascript:history.go(-1)");

                //$('#AssignKeyword').submit(function () {
                //        debugger
                //        javascript: history.go(-1)
                //        //AssignForKeyword($(this));
                    
                //    });
                //});
            //function AssignForKeyword(form) {

            //    var dataForm = new FormData(form[0]);
            //    debugger
            //    $.ajax({
            //        type: 'POST',
            //        url: AppConfig.baseUrl + 'Core/Tasks/AssignForKeyword',
            //        data: dataForm,
            //        dataType: 'json',
            //        success: function (data) {
            //            javascript: history.go(-1)
            //           /* $("button").parent().append("<span class= 'field-validation-error'> Al menos uno de los campos no debe estar vacio </span>")*/
            //        },
            //        error: function () {
            //            alert('Surgio un error');
            //        },
            //        cache: false,
            //        contentType: false,
            //        processData: false
            //    });
            //}
        });
    </script>
    <div><br/><%= Html.Resource("Core, AssignKeyword") %></div> <br/>

     <table class="grid">
          <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Keywords")%>:</td>
                <td class="tcolumna2">
                    <%= Html.ModalPopup<KeywordNetwork, Guid>("keywords", Url.Action("ShowKeywordsPopup", "KeywordsNetwork", new { entityTypeCode = ""}), Html.Resource("Document, Keywords"), Model.Keywords != null ? Model.Keywords : new List<KeywordNetwork>(), DialogTypeResult.Label)%>
                     <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Show", "Keywords", new { }, new { id = "ClearKeywordCriteria" })%>
                </td>
               <td class="tcolumna1"> <%= Html.CheckBox("DeleteKeywordsTask", false) %> <%= Html.Resource("Borrar palabras clave de las tareas") %></td>
             

            </tr>
         </table>
   
    <b>
    <%= Html.Resource("Core, Selected") %></b>
    <div id="Permisosseleccionados">
        <span id="picker-target-title"></span>
        <div style="min-height: 50px; min-width: 100px;" class="picker-target-list" id="picker-target-holder">
        </div>
        <%=Html.ValidationMessage("picker-target-holder")%>
    </div>

     <b><%= Html.Resource("Core, Tasks") %></b>
     <div id="TasksSelected" style="border: 1px solid; width: 96%; margin-bottom: 0.6em; min-height: 150px;">
        <ul><% foreach (var task in Model.Items)
           { %>
                <li><%= task.Name.SingleString %> (<%=task.SourceCode %>)</li>
           <% } %></ul>
    </div>
    <%if(Model.NotificationResults.Any()){%>
        <b>Resultado de las notificaciones: </b>
         <div id="NotificationResults" style="width: 96%; margin-bottom: 0.6em; min-height: 50px;">
            <ul>
             <% foreach (var result in Model.NotificationResults)
               { %>
                    <li><%= result %></li>
               <% } %>
              </ul>
        </div>
    <% } %>
    
    <p style="font-weight: bold;"><%=Html.CheckBox("notify", Model.Notify)%>   &nbsp; Notificar a usuarios.</p>

    <%= Html.Hidden("SelectedTaskCodes", Model.SelectedTaskCodes)%>
    <%= Html.Hidden("UrlBack", Model.UrlBack)%>
    <%= Html.Hidden("CaptureUrl", Model.CaptureUrl)%>
    <%--<%=Html.Button("ButtonContinue",Html.Resource("Core, Continue"),HtmlButtonType.Button) %>--%>
    <%= Html.SubmitButton("submitButton", Html.Resource("Core, Continue")) %>
    <span id="CancelBack"><%= Html.ActionLink(Html.Resource("Core, Cancel"), string.Empty)%></span>
    
    <%} %>
    <div id="popupUsers" title="Users">
    </div>
    <div id="popupRolesPermissions" title="Roles">
    </div>
    <div id="PopuphOrganizations" title="Organizations">
    </div>

</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>

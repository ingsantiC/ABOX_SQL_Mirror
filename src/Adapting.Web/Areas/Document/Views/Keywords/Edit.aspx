<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.KeywordFormViewModel>" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
    <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "Tabfunctions.js" }).Join().Compress().Render()%>
    
    <script type="text/javascript">
        $(document).ready(function() {
            $(window).keydown(function(event){
                if(event.keyCode == 13) {
                    event.preventDefault();
                    return false;
                }
            });
        });
        function checkErrors(saveClose, url) {
            if ($('#errorMsg').length) {
                alert("Revise los errores");
                event.preventDefault();
                return false;
            } else {
                if (saveClose) {
                    saveCloseMethod(url);
                } else {
                    $("#form").submit();
                }
            }
        }
    </script>

</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", "Keywords", new { }, FormMethod.Post, new { name = "form" }))
        {%>
    
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <%= Html.HiddenFor(x => x.Id) %>

    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% /*if (!Model.IsNew()) {*/%>
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Code")%>:</td>
                <td class="tcolumna2">
                    <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Keywords", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>
                    <%=Html.ValidationMessage("code")%>
                </td>       
            </tr>
            <%/*}*/%>
            <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Name", Html.Resource("Document, Keyword")) %></td>
                    <td class="tcolumna2">
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "name", value = Model.Item.Word ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <br />
                    <%=Html.ValidationMessage("name")%>                 
                    </td>
            </tr>
            
            <tr>
                    <td class="tcolumna1"><%= Html.Resource("Document, Definition")%></td>
                    <td class="tcolumna2">
                        <%= Html.LocalizedContent("definition", Model.Item.Definition, Model.Cultures)%>                       
                        <%= Html.ValidationMessage("definition")%>
                    </td>
            </tr> 
            
            <tr>
                    <td class="tcolumna1" style="width:100px;"> <%= Html.Resource("Document, EntityTypeFilter") %>: </td>
                    <td class="tcolumna2"> <%= Html.TextBox("entityTypeFilter", Model.Item.EntityTypeFilter) %>   <%--<%=Html.HelpTooltip("KeywordEntityTypeFilterHelp") %>--%>
                     <%=Html.HelpTooltip("KeywordFilterEntityType", 0)%> 
                    </td>

            </tr>
            
        </table>
    </div>
    <!-- Fin #tabBasicData -->
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("params", "") %>
        <%=Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, "checkErrors(true, \'" + Url.Action("List", "Keywords", new { }) + "')")%>
        <%=Html.Button("saveButton", Html.Resource("Core, SaveAndContinue"), HtmlButtonType.Submit, "checkErrors(false, \'" + Url.Action("List", "Keywords", new { }) + "')")%>
      
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Keywords", new { }, null)%>
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta">
    </div>
</asp:Content>


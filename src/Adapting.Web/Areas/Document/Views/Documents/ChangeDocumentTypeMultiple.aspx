<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentListViewModel>" %>

<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Metadata" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/PopupLib.js")) %>
<script type="text/javascript">
    
    function ChangeDocumentType() {
        
        $.ajax({

            type: "POST",
            url: AppConfig.baseUrl + 'Document/Documents/IsDocumentTypeLocked',
            data: "{id: '" + $('#hDocumentTypeId').val() + "' }",
            contentType: "application/json; charset=utf-8",
            dataType: "json",

            success: function (response) {

                if (response != "") {
                    alert(response);
                    return;
                } else {
                    if (confirm('<%=Html.Resource("Messages, AreYouSureChangeDocumentType") %>')) {
                        $("#form").submit();
                    }
                }
            }
        });
    }

    function ResetEntityType() {
        var urlToReset = '<%=Url.Action("MultipleEditDocumentType","Documents",new {resetEntityTypeTargetLevel=(Model.ResetEntityTypeTargetLevel+1),Area="Document",ids_check=string.Join(",", Model.Items.Select(doc => doc.Id.ToString()).ToList())})%>';
        window.location = urlToReset;
        return false;
    }
    
    function goToRootType() {
        var urlToReset = '<%=Url.Action("MultipleEditDocumentType","Documents",new { rootEntityTypeLevel = (Model.RootEntityTypeLevel+0), Area="Document",ids_check=string.Join(",", Model.Items.Select(doc => doc.Id.ToString()).ToList())})%>';
        window.location = urlToReset;
        return false;
    }
    
    $(document).ready(function ()
    {
        $("#resetTypes").click(ResetEntityType);
        $("#goToRootType").click(goToRootType);
    });
</script>
    <div id="Previsualizar">
        <a href="#" class="vermas"><%=Html.Resource("Core, Preview") %></a>
    </div>
    <%
        using (Html.BeginForm("MultipleChangeDocumentType", "Documents", FormMethod.Post, new { id = "form", name = "form" }))
        {
    %>
    
    <%var listId = string.Join(",", Model.Items.Select(doc => doc.Id.ToString()).ToList());%>
    
    <input id="ids_check" type="hidden" value="<%=listId%>" name="ids_check">
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core, BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            
            <tr>
                <td class="tcolumna1">
                    
                </td>
                <td class="tcolumna2">
                    
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, NewDocumentType") %>
                </td>
            
                <td class="tcolumna2">                                                
                    
                    <%= Html.ShowImage(Model.EntityTypeTarget.Image, FileRepository.ImageTypeRepository, Model.EntityTypeTarget.Name.SingleString, new Guid(DocumentType.DefaultDocTypeImageId))%>
                        
                    <%= Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes", new { id = (GlobalSettings.Current.AllowChangeEntityTypeUp) ? Model.EntityTypeTarget.Id : Guid.Empty, hasNotLinkedDocumentTypes = true }), Html.Resource("Core, SelectType"), Model.EntityTypeTarget, "730", "500")%>   
                    <%if (Model.EntityTypeTarget != null && Model.EntityTypeTarget.IsLocked)
                    {%>
                       <span id="imgLocked">
                       <%=Html.Image(Url.Content("~/Content/Images/doclocked.png"), Html.Resource("Document, BlockedDocumentType"))%>
                     </span>
                    <%} %> 
                    <% if (GlobalSettings.Current.AllowChangeEntityTypeUp && Model.CanEditContent && Model.EntityTypeTarget != null && Model.EntityTypeTarget.Parent != null && !Model.HasRelatedDocumentType)
                    {%>
                        <%= Html.ActionLink(string.Format("({0})", Html.Resource("Core, ResetType")), "#", null, new {id = "resetTypes"}) %>
                    <% } %>
                    
                    <% if (GlobalSettings.Current.AllowChangeEntityTypeUp && Model.CanEditContent && Model.EntityTypeTarget != null && Model.EntityTypeTarget.Parent != null && !Model.HasRelatedDocumentType)
                    {%>
                            <%= Html.ActionLink(string.Format("({0})", Html.Resource("Core, GoToRootType")), "#", null, new {id = "goToRootType"}) %>
                    <% } %>

                    <%= Html.ValidationMessage("hDocumentTypeId")%>
                </td>
                </tr>           
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveButton", Html.Resource("Document, ChangeDocumentType"), HtmlButtonType.Button, "javaScript:ChangeDocumentType();")%>
        <%--<%= Html.ActionLink(Html.Resource("Core, Cancel"),"Show","Documents",new{Id=Model.Item.Id},null)%>--%>
    </div>
    <%} %>
</asp:content>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderFormViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Controllers" %>
<%@ Import Namespace="Adapting.Document" %>
<asp:content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<script type="text/javascript">

    function ChangeDocumentType() {

        if (confirm('<%=Html.Resource("Messages, AreYouSureChangeDocumentProperties") %>')) {
            
                if ($("#RejectCode").css("display") == "none") {
                    $("#form").submit();
                } else {
                    alert("Revise los errores");
                }
        }
    }

    function success(el, visible) {
        $(el).attr("class", visible == "none" || visible ? "LocalizationValue" : "input-validation-error");
        $(el).siblings("#ApproveCode").css("display", visible == "none" || !visible ? "none" : "inline");
        $(el).siblings("#RejectCode").css("display", visible == "none" || visible ? "none" : "inline");
    }

    function CheckDocumentCode(input, negate, oldimput) {

        var folderCode = $(input).val();

        if (folderCode != null && folderCode != "") {
            if (folderCode == oldimput || folderCode == $("#code").val()) {
                success(input, false);
                return;
            }
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/Folders/ExistFolder",
                data: "folderCode=" + folderCode,
                success: function (data) {
                    if (negate ? data : !data) {
                        success(input, true);
                    } else {
                        success(input, false);
                    }
                }
            });
        } else {
            success(input, "none");
        }
    }

    function CheckVersionTrd(input, negate, oldimput) {

        var versionTrd = $("#NewVersionTrd").val();

        if (versionTrd != null && versionTrd != "") {
            if (versionTrd == oldimput || versionTrd == $("#trdVersion").val()) {
                success(input, false);
                return;
            }
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/Folders/ExistVersionTrd",
                data: "versionTrd=" + versionTrd,
                success: function (data) {
                    if (negate ? data : !data) {
                        success(input, true);
                    } else {
                        success(input, false);
                    }
                }
            });
        } else {
            success(input, "none");
        }
    }

    $(document).ready(function () {
        $("#NewFolderCode").focusout(function () {
            CheckDocumentCode(this, false, "<%=Model.Item.Code%>");
        });
        $("#NewParentCode").focusout(function () {
            CheckDocumentCode(this, true, "<%=Model.Item.Parent.Code%>");
        });
        $("#NewVersionTrd").focusout(function () {
            CheckVersionTrd(this, true, "<%=Model.Item.TrdVersionId.ToString()%>");
        });
        $("#NewTypeTrd").focusout(function () {
            CheckDocumentCode(this, true, $("#typeTrd").val());
        });
    });
</script>
    <div id="Previsualizar">
        <a href="#" class="vermas"><%=Html.Resource("Core, Preview") %></a>
    </div>
    <%
        using (Html.BeginForm("ChangeFolderPropertiesAction", "Folders", FormMethod.Post, new { id = "form", name = "form"}))
        {
    %>
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%= Html.Resource("Core, BasicData") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            
            <tr>
                <td class="tcolumna1">
                    <% =Html.Resource("Document, CurrentDocumentCode")%>
                </td>
                <td class="tcolumna2">
                    <% =Model.Item.Code%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <% =Html.Resource("Document, NewDocumentCode")%>
                </td>
                <td class="tcolumna2">                                                
                    <% =Html.TextBox("NewFolderCode",String.Empty,new {size = "50%", Class = "LocalizationValue"})%>
                    <% =Html.Image("~/Content/Images/approve.png", Html.Resource("Core, ApproveCode"), new { id = "ApproveCode", style="display: none;height:25px;width:25px;"}) %>
                    <span id ="RejectCode" style="display : none" class="field-validation-error"><% =Html.Resource("Core, RejectCode")%></span>
                    <!--=Html.Image("~/Content/Images/reject.png", , new { id = "RejectCode", style="display: none;height:25px;width:25px;"})-->
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, DateCreated") %></td>
                <td class="tcolumna2"><%=Html.DateTimePicker("NewDateCreated", Model.Item.DateCreated.ToLocalTime()) %> </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, CurrentEntity", Model.Item.Parent is CaseFolder ? Html.Resource("Document, ParentSerie") : Html.Resource("Document, ParentFolder"))%>
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Parent.Name%> [<%=Model.Item.Parent.Code%>]
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <% =string.Format("{0} {1}", Html.Resource("Core, Code"), Html.Resource("Core, ParentEntity", Html.Resource("Core, New")))%>
                </td>
                <td class="tcolumna2">            
                    <%= Html.HelpTooltip(Html.Resource("Core, ChangeParentPropertyOfFolderHelp"), 0, false,"Help1",Html.Resource("Core, ChangeParentPropertyOfFolderHelp"))%>
                    <% =Html.TextBox("NewParentCode",String.Empty,new {size = "50%", Class = "LocalizationValue"})%>                    
                    <% =Html.Image("~/Content/Images/approve.png", Html.Resource("Core, ApproveCode"), new { id = "ApproveCode", style="display: none;height:25px;width:25px;"}) %>
                    <span id ="RejectCode" style="display : none" class="field-validation-error"><% =Html.Resource("Core, InvalidCode")%></span>
                    <!--=Html.Image("~/Content/Images/reject.png", , new { id = "RejectCode", style="display: none;height:25px;width:25px;"})-->
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Version Trd Actual: ")%>
                </td>
                <td class="tcolumna2">
                   <%  var versiontrd=DocumentsController.GetTrdVersionId(Model.Item.TrdVersionId); %>
                     <%=Html.Resource(versiontrd)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Nueva version Trd:")%>
                </td>
                <td class="tcolumna2">            
                   
                    <%=Html.DropDownList("NewVersionTrd", Model.TrdVersionlist(), "Seleccionar version Trd", new {  Class = "LocalizationValue" })%>                    
                    <% =Html.Image("~/Content/Images/approve.png", Html.Resource("Core, ApproveCode"), new { id = "ApproveCode", style="display: none;height:25px;width:25px;"}) %>
                    <span id ="RejectCode" style="display : none" class="field-validation-error"><% =Html.Resource("Core, InvalidCode")%></span>
                    <!--=Html.Image("~/Content/Images/reject.png", , new { id = "RejectCode", style="display: none;height:25px;width:25px;"})-->
                </td>
            </tr>
            <% var isDoc = false; %>
            <% var entityTrd = DocumentsController.GetEntityTrd(Model.Item.Id, isDoc); %>
            <%if(Model.Item is CaseFolder){ %>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Tipo Trd Actual: ")%>
                </td>
                <td class="tcolumna2">
                     <%=Html.Resource(entityTrd)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Nueva Tipo Trd:")%>
                </td>
                <td class="tcolumna2">            
                   
                    <% =Html.TextBox("NewTypeTrd",String.Empty,new {size = "50%", Class = "LocalizationValue"})%>                    
                    <% =Html.Image("~/Content/Images/approve.png", Html.Resource("Core, ApproveCode"), new { id = "ApproveCode", style="display: none;height:25px;width:25px;"}) %>
                    <span id ="RejectCode" style="display : none" class="field-validation-error"><% =Html.Resource("Core, InvalidCode")%></span>
                    <!--=Html.Image("~/Content/Images/reject.png", , new { id = "RejectCode", style="display: none;height:25px;width:25px;"})-->
                </td>
            </tr>
            <%}%>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("code", Model.Item.Code)%>
        <%= Html.Hidden("id", Model.Item.Id)%>
        <%= Html.Hidden("trdVersion", Model.Item.TrdVersionId.ToString())%>
        <%= Html.Hidden("typeTrd", entityTrd)%>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, Save"), HtmlButtonType.Button)%>
        <a href="javascript:history.back()"><%=Html.Resource("Core, Cancel") %></a>
    </div>
    <%} %>
</asp:content>

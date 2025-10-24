<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.MasterListElementFormViewModel>" %>

<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<asp:Content ID="ContentMasterListHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
                           Url.Content("~/Content/Javascript/PopupLib.js"))%>
    
    <script type="text/javascript">
        $(document).ready(function () {
            if ($("#masterListCode").val() != "") {
                $("select[id='asociatedList'] > option[value='" + $("#MasterList").val() + "']").hide();
                if ($("#masterListNew").val() == "True") {
                    $("#MasterList").prop("disabled", true);
                }
            }
        });

        function validateMasterlist(obj) {
            $("select[id='asociatedList'] > option").each(function () {
                $(this).show();
            });
            if (obj.val() != "") {
                $("select[id='asociatedList'] > option[value='" + obj.val() + "']").hide();
            }
        }
        
        function validateasociatedList(obj) {
            $("select[id='MasterList'] > option").each(function () {
                $(this).show();
            });
            if (obj.val() != "") {
                $("select[id='MasterList'] > option[value='" + obj.val() + "']").hide();
            }
        }

        function isValidCode(inputId, validationUrl, message) {
            $.ajax({
                url: validationUrl,
                type: 'post',
                dataType: "json",
                data: 'masterListElementCode=' + $("#" + inputId).val() + '&masterListElementId=' + $("#Id").val() + '&masterListCode=' + $("#masterListCode").val(),
                success: function (data) {
                    $("#" + inputId).removeClass("input-validation-error");
                    $("#errorMsg").remove();
                    if (!data) {
                        $("#" + inputId).addClass("input-validation-error");
                        var errorCode = "<span class=\"field-validation-error\" id=\"errorMsg\">Ya existe un elemento con el mismo código en la lista maestra</span>";
                        $(errorCode).insertAfter("#" + inputId);
                    }
                }
            });
        }
    </script>

</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("Save", ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form" }))
        {%>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("masterListId", Model.MasterListId) %>
    <%= Html.Hidden("masterListCode",Model.Item.MasterList != null ? Model.Item.MasterList.Code : string.Empty) %>
    <%= Html.Hidden("masterListNew",Model.IsNew()) %>

    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData" class="selected">
                <%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>

    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, MasterList") %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("MasterList", new SelectList(Model.AllMasterList, "Id", "Name", Model.Item.MasterList != null ? Model.Item.MasterList.Id : Guid.Empty), Html.Resource("Core, SelectMasterList"),new {@onchange="validateMasterlist($(this))"})%>
                    <%= Html.HelpTooltip("MasterList", 0)%> 
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Code") %>
                    *:
                </td>
                <td class="tcolumna2">
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = "106" })%>
                    <%= Html.ValidationMessage("code")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Name") %>
                    *:
                </td>
                <td class="tcolumna2">
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "value", value = Model.Item.Value ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <%=Html.ValidationMessage("value")%>
                </td>
            </tr>    
            
            <tr>
                <td class="tcolumna1"><strong><%= Html.Label(Model.Item, "Description", Html.Resource("Core, Description"))%>:</strong></td> <td class="tcolumna2">
                    <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>                       
                    <%= Html.ValidationMessage("description")%>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Hidden") %>
                    :
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("isInactive", Model.Item.IsInactive)%>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, AsociatedList") %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.DropDownList("asociatedList", new SelectList(Model.AllMasterList, "Id", "Name", Model.Item.ChildList != null ? Model.Item.ChildList.Id : Guid.Empty), Html.Resource("Core, SelectMasterList"),new {@onchange="validateasociatedList($(this))"})%>
                    <%= Html.HelpTooltip("AsociatedList", 0)%> 
                </td>
            </tr>
        </table>
    </div>
    <br />

    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Model.Item.MasterList != null ? Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List","MasterListElements", new {masterListId=Model.Item.MasterList.Id}))):
            Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List","MasterListElements")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%= Model.Item.MasterList != null ? Html.ActionLink(Html.Resource("Core, Cancel"),"List","MasterListElements",new {masterListId= Model.Item.MasterList.Id},new{}):
            Html.ActionLink(Html.Resource("Core, Cancel"),"List","MasterListElements") %>
    </div>
    <%} %>
</asp:Content>

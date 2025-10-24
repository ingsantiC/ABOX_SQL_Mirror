<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.SiteViewViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Controllers" %>
<%@ Import Namespace="Adapting.Network" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>


<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <script src="<%= Url.Content("~/Content/Components/jquery-palette/jquery.miniColors.min.js") %>" type="text/javascript"></script>
    <link rel="stylesheet" href="<%= Url.Content("~/Content/Components/jquery-palette/jquery.miniColors.css")%> "type="text/css" />
    <script type="text/javascript">
        
        function savePublic(url) {
            $("#form").attr("action", url);
            $("#form").submit();
        }
        
        $(document).ready(function () {
            $("#allLanguages").change(function () {
                var checked = $(this).attr("checked");
                $(this).parents("td").find("input:checkbox").attr("checked", checked);
            });
            
            ShowColors();

            $("#theme").change(function () {
                $("#trSoftColor").hide();
                $("#trStrongColor").hide();

                ShowColors();
            });

        });

        // Muestra las paletas para elegir colores si la css lo admite
        function ShowColors() {
            var url = '<%=Url.Action("GetThemeColorTemplate","SiteViews") %>';
            $.ajax({
                url: url,
                type: 'post',
                dataType: "json",
                data: 'area=Core&themeName=' + $("#theme").val(),
                success: function (data) {
                    if (data != null && data != "") {
                        $("#trSoftColor").show();
                        $("#trStrongColor").show();

                        $(".color-picker").miniColors();
                    }
                }
            });
        }
    </script>
     <%
        using (Html.BeginForm(Model.FormAction, ViewContext.RouteData.GetRequiredString("controller"), FormMethod.Post, new { id = "form", enctype = "multipart/form-data" }))
        {
%>
    <%= Html.Hidden("theme",Model.Item.Theme) %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "MetaTitle", Html.Resource("Core, Title")) %>:
                </td>
                <td class="tcolumna2">
                    <%
                        Html.RenderAction("CreateLocalizationPopup", "Dialogs",
                                          new
                                              {
                                                  area = "Network",
                                                  labelName = "title",
                                                  value =
                                              Model.Item.MetaTitle ??
                                              new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""),
                                                  cultures = GlobalSettings.Current.AvailableCultures,
                                                  hideOtherCultures = false
                                              });
                    %>
                    <%= Html.ValidationMessage("MetaTitle") %>
                </td>
            </tr>
            
            <tr id="trSoftColor" <%= string.IsNullOrEmpty(Model.ColorTemplatePath) ? "style='display:none'" : string.Empty %>>
                <td class="tcolumna1">
                    Color
                </td>
                <td class="tcolumna2">
                    <%= Html.TextBox("strongThemeColor", Model.StrongThemeColor, new {@class = "color-picker"}) %>
                    <%= Html.Hidden("softThemeColor",
                                            string.IsNullOrEmpty(Model.SoftThemeColor)
                                                ? "#ffffff"
                                                : Model.SoftThemeColor) %>
                    <%= Html.HelpTooltip("ThemeColorHelp", 0) %>
                    <%= Html.ValidationMessage("color") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "DefaultLanguage", Html.Resource("Core,DefaultLanguage")) %>
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("defaultLanguage",
                                                  new SelectList(Model.Cultures, "Name", "DisplayName",
                                                                 Model.Item.DefaultLanguage),
                                                  Html.Resource("Core, SelectLanguage")) %>
                    <%= Html.ValidationMessage("defaultLanguage") %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Label(Model.Item, "Image", Html.Resource("Core, Logo")) %>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.Logo != null)
                       {	%>
                        <%=
                               Html.ShowImageWithDeleteLink(Model.Item.Logo != null ? Model.Item.Logo.Id : Guid.Empty,
                                                            NetworkModule.SiteViewLogoRepository, "SiteViews",
                                                            "DeleteLogo", Model.Item.Id.ToString(),
                                                            " " + Html.Resource("Core, Delete"), string.Empty,
                                                            Guid.Empty, "Network", string.Empty) %>
                    <% } %>
                    <input type="file" id="Logo" name="Logo" value="<%= Model.Item != null && Model.Item.Logo != null ? Model.Item.Logo.Id : Guid.Empty %>" />
                    <%= Html.ValidationMessage("Image") %>
                </td>
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("accept", Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel", Html.Resource("Core, Cancel")) %>
        <%= Html.Button("SavePublic", Html.Resource("Core, Save"), HtmlButtonType.Button, string.Format("javaScript:savePublic(\'{0}\');", Url.Action("UpdatePublic", new { Id = Model.Item.Id })))%>
        <%= Html.Button("SavePublicAndContinue", Html.Resource("Core, SaveAndContinue"), HtmlButtonType.Button, string.Format("javaScript:savePublic(\'{0}\');", Url.Action("UpdatePublic", new { Id = Model.Item.Id, Edit = true })))%>
        <%= Html.ActionLink(Html.Resource("Core,Cancel"),"","",new {onclick="javascript:history.back()"}) %>
    </div>
    <% }%>
</asp:Content>

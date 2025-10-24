<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Models.Membership" %>
<%@ Import Namespace="Adapting.Network.Models.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>


<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master"
    Inherits="System.Web.Mvc.ViewPage<UserPopupViewModel>" %>

<asp:Content ContentPlaceHolderID="ItemList" ID="UserListContent" runat="server">
    <script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.organization.filter.js") %>"></script>
    <script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.common.js") %>"></script>
    <script type="text/javascript">

        function applyfilter() {
            Search('<%=Model.SelectedIds%>', '<%=Model.LabelName%>', '<%=Url.Action("ShowPopupUsers","Users", new {singleResult="true"})%>');
        }

        $(document).ready(function () {
            $("#<%=Model.LabelName %>Filtros").keypress(function (e) {
            if (e.keyCode == $.ui.keyCode.ENTER) {
                 applyfilter();
            }
            });


            var organizationfilter = adapting.organization.filter;
            var url = AppConfig.baseUrl + "Users/GetOrganizationsFilter";


            $("#organizationFilter").live("input", function () {
                if ($("#organizationFilter").val() == "") {
                    $("#organization").val("");
                } else {
                    AutoComplete($("#organizationFilter"), $("#organization"), url);
                }
            });

            $("#organizationFilter" + '<%=Model.LabelName%>' + "").live("input", function () {
                if ($("#organizationFilter" +'<%=Model.LabelName%>'+"").val() == "") {
                    $("#organization"+ '<%=Model.LabelName%>' + "").val("");
                } else {
                    organizationfilter.onReady(url, "" + '<%=Model.LabelName%>' + "");
                }
            });
        });

    </script>

    <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
    <div id="<%= Model.LabelName %>Filtros" class="Filtros">
        <fieldset id="Filtroscampos1">
            <%= Html.Hidden("defaultOrganization", ((UserFilter) Model.Filter).DefaultOrganization) %>
            <%Html.RenderPartial("ListFilter", (UserFilter)Model.Filter); %>            
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "applyfilter();")%>
            <% if (!string.IsNullOrEmpty(((UserFilter)Model.Filter).FilterString) || ((UserFilter)Model.Filter).ShowFullFilter || ((UserFilter)Model.Filter).State != "enabled")
               {%>
            <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "', '" +  Model.LabelName + "','" + Url.Action("ShowPopupUsers", "Users", new {singleResult="true",defaultOrganization = ((UserFilter) Model.Filter).DefaultOrganization}) + "');$(\"#state\").val('');")%>
            <%} %>
            <a href="javascript:;" id="showFilters" class="vermas" <% if(((UserFilter)Model.Filter).ShowFullFilter){%>
                style="display: none" <%} %>>
                <%= Html.Resource("Core, MoreFilters") %></a> <a href="javascript:;" id="hideFilters"
                    class="vermenos" <% if(!((UserFilter)Model.Filter).ShowFullFilter){%> style="display: none"
                    <%} %>>
                    <%= Html.Resource("Core, HideFilters") %></a>
        </fieldset>
    </div>

    <div id="<%= Model.LabelName %>PopupListContent">
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Users"), true, Model.Filter.IsActive, true, Model.LabelName+ "Popup", string.Empty)%>
        <%Html.Grid(Model.PagedItems)
            .Columns(column =>
            {
                var urlActual = Request.UrlReferrer.LocalPath;

                column.For(p =>
                                  Html.CheckBox(Model.LabelName + "_" + p.Id, Model.Selected.Contains(p),
                                      new
                                      {
                                          value = p.UserName,
                                          Class = !GlobalSettings.Current.SelectInactiveUser ? (p.Enabled || urlActual.ToLower().Contains("core/tasks/list") ? "item_check" : "") : "item_check",
                                          onclick = !GlobalSettings.Current.SelectInactiveUser ? (p.Enabled || urlActual.ToLower().Contains("core/tasks/list") ? "validacion(this)" : null) : "validacion(this)",
                                          style = !GlobalSettings.Current.SelectInactiveUser ? (p.Enabled || urlActual.ToLower().Contains("core/tasks/list") ? "" : "pointer-events: none;") : "",
                                      }).ToHtmlString() +
                                  (p.Enabled ? "" :  Html.Image("~/Content/Images/reject.png", "Usuario inactivo, no se pueden crear tareas a usuarios inactivos").ToHtmlString())
                              )
                              .Named(Html.CheckBox("check_all", false, new { Class = "check_all", onclick = "validacion(this)" }).ToString() + " " + Html.Label("countCheckUsers", "(0)", new { id = "countCheckUsers" }))
                              .HeaderAttributes(new Hash(Class => "tcolumnamed", scope => "col")).Encode(false);


                column.For(
                  p =>
                  string.Format("<span id=\"line-"+Model.LabelName +"_{0}\">{1}</span>", p.Id, p.FullName)).
                  Named(Html.Resource("Core, Name")).Encode(false);

                column.For(
                  p => string.Format("<span>{0}</span>", p.UserName))
                  .Named(Html.Resource("Core, Username")).Encode(false);

                column.For(
                  p => string.Format("<span>{0}</span>", p.Email))
                  .Named(Html.Resource("Core, Email")).Encode(false);

                if (!string.IsNullOrEmpty(GlobalSettings.Current.FieldPopupsUserSelection))
                {
                    column.For(
              p => string.Format("<span>{0}</span>", Model.GetFieldValue(p,GlobalSettings.Current.FieldPopupsUserSelection,Html)))
              .Named(Model.MetadataTitle).Encode(false);
                }

                column.For(
                  p => string.Format("<span>{0}</span>", p.UserType.Name.SingleString))
                  .Named(Html.Resource("Core, UserType")).Encode(false);

                column.For(
                  p => string.Format("<span style='width: 150px; display:block;'>{0}</span>", string.Join(", ", p.Roles.Where(x => !x.Hidden))))
                  .Named(Html.Resource("Core, Roles")).Encode(false).HeaderAttributes(new Hash(style => "width : 150px"));

                column.For(
                  p => Html.Image("~/Content/Images/help.png",new {Id = p.Name}).ToHtmlString()+ " " + (p.AllowMailing
                        ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes"))
                        : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))))
                        .Named(Html.Resource("Core, receiveNotifications")).Encode(false).Attributes(data => new Hash(style => "text-align: center;", moredetails => "Document/Documents/GetMinUserInfo"));

            }).Attributes(new Hash (style => "table-layout: auto"))
                                        .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Users").ToLower())).Render(); %>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Users"), false, Model.Filter.IsActive, true, Model.LabelName+ "Popup", string.Empty)%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedList" ID="SelectedUserContent" runat="server">
    <div id="<%=Model.LabelName %>-picker-target-list" class="picker-target-list">
        <% foreach (var user in Model.Selected)
           {%>
        <span class="row" id="target-<%=Model.LabelName %>_<%= user.Id %>">
            <%= user.FullName %></span>
        <% } %>
    </div>
</asp:Content>

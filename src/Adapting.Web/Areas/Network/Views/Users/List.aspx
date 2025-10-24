<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Models.Membership" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<UserListViewModel>" %>

<%@ Import Namespace="Adapting.Network.Providers" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"), 
    Url.Content("~/Content/Javascript/jquery.autocomplete.min.js"),
    Url.Content("~/Content/javascript/adapting.organization.filter.js"),
    Url.Content("~/Content/javascript/adapting.common.js"),
    Url.Content("~/Content/javascript/jquery-ui-1.8.20.custom.min.js"))%>
    <script type="text/javascript">
          
        //contador de check
        function countChecked() {
            //para la lista de usuarios
            var countUser = $("#ListContent input:checked").length;
            if ($("input[name='toggle_check']").is(':checked')) {
                countUser = countUser - 1;
            }
            $("#countCheckUser").html("(" + countUser + ")");
        };

        $("input[type=checkbox]").live("click", countChecked);

        
        var organizationfilter = adapting.organization.filter;
        
        var url = AppConfig.baseUrl + "Users/GetOrganizationsFilter";        
        $("#organizationFilter").live("input", function () {
            
            if ($("#organizationFilter").val() == "") {
                $("#organization").val("");
            } else {
                organizationfilter.onReady(url);
            }
        });+

        $(document).ready(function () {

            const param = window.location.search;
            const pathName = window.location.pathname;

            $("#relatedAction-exportpdf > a ").hover(function () {
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

                if (param != "") {
                    let array = param.split('?')[1].split('&');
                    paramAux = array.filter(e => !e.includes('pageSize'))
                    paramAux = array.filter(e => !e.includes('page'))
                    paramAux = paramAux.join('&')

                    paramAux = paramAux.replace("&pageSize=0", "");
                    paramAux = paramAux.replace("pageSize=0", "");
                    paramAux = paramAux.replace("&pageSize=0#", "");
                    paramAux = paramAux.replace("pageSize=0#", "");

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=application%2Fpdf";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportpdf > a ").attr('href', urlLast);
                }
                else {

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=application%2Fpdf";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportpdf > a ").attr('href', urlLast);

                }
            });

            $("#relatedAction-print > a ").hover(function () {
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

                if (param != "") {

                    let array = param.split('?')[1].split('&');
                    paramAux = array.filter(e => !e.includes('pageSize'))
                    paramAux = array.filter(e => !e.includes('page'))
                    paramAux = paramAux.join('&')

                    paramAux = paramAux.replace("&pageSize=0", "");
                    paramAux = paramAux.replace("pageSize=0", "");
                    paramAux = paramAux.replace("&pageSize=0#", "");
                    paramAux = paramAux.replace("pageSize=0#", "");

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fhtml";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-print > a ").attr('href', urlLast);
                }
                else {
                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fhtml";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-print > a ").attr('href', urlLast);
                }

            });

            $("#relatedAction-exportcsv > a ").hover(function () {
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

                if (param != "") {
                    let array = param.split('?')[1].split('&');
                    paramAux = array.filter(e => !e.includes('pageSize'))
                    paramAux = array.filter(e => !e.includes('page'))
                    paramAux = paramAux.join('&')

                    paramAux = paramAux.replace("&pageSize=0", "");
                    paramAux = paramAux.replace("pageSize=0", "");
                    paramAux = paramAux.replace("&pageSize=0#", "");
                    paramAux = paramAux.replace("pageSize=0#", "");

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fplain";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportcsv > a ").attr('href', urlLast);
                }
                else {
                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fplain";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportcsv > a ").attr('href', urlLast);
                }
            });


            $("#relatedAction-exportXml > a ").hover(function () {
                let paramAux = '';
                var pageSizeValue = $("#DwlPager option:selected").text();
                var page = $(".pagination > strong").last().text();

                var pageValue = page.split('-')[0];
                var pageSizeValue = page.split('-')[1];

                if (param != "") {
                    let array = param.split('?')[1].split('&');
                    paramAux = array.filter(e => !e.includes('pageSize'))
                    paramAux = array.filter(e => !e.includes('page'))
                    paramAux = paramAux.join('&')

                    paramAux = paramAux.replace("&pageSize=0", "");
                    paramAux = paramAux.replace("pageSize=0", "");
                    paramAux = paramAux.replace("&pageSize=0#", "");
                    paramAux = paramAux.replace("pageSize=0#", "");

                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fxml";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportXml > a ").attr('href', urlLast);
                }
                else {
                    var urlLast = pathName + "?" + paramAux + "&Page=" + pageValue + "&PageSize=" + pageSizeValue + "&format=text%2Fxml";
                    urlLast = urlLast.replace("?&", "?");

                    $("#relatedAction-exportXml > a ").attr('href', urlLast);
                }
            });


        });
    </script>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%using (Html.BeginForm("Search", "Search", FormMethod.Get))
      {%>
    <div id="Busqueda">
        <%=Html.Hidden("module", "Core")%>
         <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module="Network", entity="User" });%>
    </div>
    <%}%>
    <%using (Html.BeginForm("List", "Users", FormMethod.Get))
      {%>
    <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
            
            <% if (!string.IsNullOrEmpty(((UserFilter)Model.Filter).FilterString) || ((UserFilter)Model.Filter).ShowFullFilter || ((UserFilter)Model.Filter).State!="enabled" || !string.IsNullOrEmpty(((UserFilter)Model.Filter).FilterEmail))
            { %>
                <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { paseSize = Model.ListInfo.PageSize})))%>
            <%} %>

            <a href="javascript:;" id="showFilters" class="vermas" <% if(((UserFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a>
            <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((UserFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>

        </fieldset>
    </div>
    <%}%>
    <%using (Html.BeginForm("List", "Users", FormMethod.Post, new { id = "form" }))
      { %>    
    <div id="ListContent">
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, /*Model.Items.Count()*/ 1, "Caccionesmultiples")%>
            <div class="Caccionesindependientes" moredetails="Core/Users/GetMinLicenseInfo">
            <% if (Model.CanNewUser)
{%>
                <%=Html.Button("newUser", Html.Resource("Core, NewEntity", Html.Resource("Core, User").ToLower()),
                                  HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                <%
}%>
                <%= Html.Resource("Core,LicenseInformation")%>
               <%=Html.Image("~/Content/Images/info.png", new {Id = ""})%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Users"), true, Model.Filter.IsActive)%>
        <%
            Html.Grid(Model.PagedItems)
               .Columns(column =>
                        {
                            column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll() + " " + Html.Label("countCheckUser", "(0)", new { id = "countCheckUser" })).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnamed")).CellCondition(x => !x.IsExcludedLicenseUser());
                            
                            column.For(p => !p.IsUneditableUser()
                                                   ? Html.EditViewLink(p.FullName, "Show", "Edit", "Users", new { Id = p.UserName })
                                                   : Html.ActionLink(p.FullName, "Show", "Users", new { Id = p.UserName }, null).ToHtmlString()
                                                   ).Encode(false).Named(Html.OrderbyLink<User>(Html.Resource("Core, Name"), x => x.FullName));
            column.For(p => p.Enabled 
                                                   ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Active")) 
                                                   : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, Inactive"))).Named(Html.Resource("Core, State"));
                            column.For(p => p.UserName).Named(Html.Resource("Core, Username"));

                            column.For(p => p.Email).Named(Html.Resource("Core, Email"));
                            column.For(p => p.AllowMailing 
                                                   ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) 
                                                   : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))
                                                   ).Encode(false).Named(Html.Resource("Core, receiveNotifications"));
                            column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime()))
                                .Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                            column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Attributes()
                                .Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                        })
               .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, Users").ToLower())))
               .Render();
        %>
        <div class="Caccioneslistado">
            <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, /* Model.Items.Count() */ 1, "Caccionesmultiples")%>
            <div class="Caccionesindependientes">
                        <% if (Model.CanNewUser)
{%>
                <%=Html.Button("newUser", Html.Resource("Core, NewEntity", Html.Resource("Core, User").ToLower()),
                                  HtmlButtonType.Button, "location.href='" + Url.Action("New") + "'")%>
                <%
}%>
            </div>
        </div>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Users"), false, Model.Filter.IsActive)%>
    </div>
    <%} %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>

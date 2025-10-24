<%@ Import Namespace="Adapting.Network.Web.Models.Membership"%>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<AuthorizedUserPopupViewModel>" %>

<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
    <script type="text/javascript">
        
        $(document).ready(function() {
            if ($("#type").length == 1) {
                if ($("#type").val() == "SendByMail") {
                   $("#message").html("<%=Html.Resource("Core, NotificationUserInfoWithoutPerm")%>");
                }
            }
            countChecked();
        });

        
        //contador de check
        function countChecked() {
            var check = $("#UserPopupListContent").find(':checkbox');
            var count = 0;
            check.each(function (index) {
                if ($(this).is(':checked')) {
                    count = count + 1;
                }
            });
            if ($("input[name='check_all']").is(':checked')) {
                count = count - 1;
            }
            $("#countCheckUsers").html("(" + count + ")");
        };
        
        $("input[type=checkbox]").live("click", countChecked);
    </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
    
    <% if (Model.Content != null){ %>
    <div class="info Cmessage" id="message"><%= Html.Resource("Core, NotificationUsersInfo") %></div>
    <% } %>

    <div id="UserFiltros" class="Filtros">

        <fieldset id="Filtroscampos1">
            
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%--<%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>--%>

            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','User','" + Url.Action("ShowAuthorizedUsersPopup", "Users",new{ content = Model.Content == null ? Guid.Empty : Model.Content.Id, type = Model.notifyType}) + "')")%>
            
            <% if (!string.IsNullOrEmpty(((UserFilter)Model.Filter).FilterString) || ((UserFilter)Model.Filter).ShowFullFilter || ((UserFilter)Model.Filter).State!="enabled" )
              {%>
                      <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','User','" + Url.Action("ShowAuthorizedUsersPopup", "Users", new { content = Model.Content == null ? Guid.Empty : Model.Content.Id, type = Model.notifyType }) + "');")%>
             <%} %>
        
              <a href="javascript:;" id="showFilters" class="vermas" <% if(((UserFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, MoreFilters") %></a>
              <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((UserFilter)Model.Filter).ShowFullFilter){%> style="display:none" <%} %>><%= Html.Resource("Core, HideFilters") %></a>
        
        </fieldset>

    </div>
    <%= Html.Hidden("content", Model.Content == null ? Guid.Empty : Model.Content.Id)%>
    <%= Html.Hidden("type", Model.notifyType)%>

    
    <div id="UserPopupListContent">
    
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Users"), true, Model.Filter.IsActive, true, "UserPopup", string.Empty)%>
        <% Html.Grid(Model.PagedItems)
        .Columns(column =>
                                     {
                                         column.For(
                                             p =>
                                             Html.CheckBox("hUsers_" + p.Id, Model.Selected.Contains(p),
                                                           new { value = p.UserName, Class = "item_check" }))
                                                            .Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString() + " " + Html.Label("countCheckUsers", "(0)", new { id = "countCheckUsers" })).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-hUsers_{0}\">{1}</span>", p.Id, p.FullName)).
                                             Named(Html.Resource("Core, Name")).Encode(false);

                                         column.For(p => p.Email).Named(Html.Resource("Core, Email"));
                                         column.For(p => p.AllowMailing ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, AllowMailing"));

                                         column.For(p => p.Roles.Count > 0 ? p.Roles.Where(x => !x.Hidden).Count() + " (" + Html.ConcatCollectionNamesEntityId(p.Roles.Where(x => !x.Hidden).ToList(), 20) + ")" : Html.Resource("Core, None")).Named(Html.Resource("Core, Roles")).Encode(false);
                                         column.For(p => p.Organizations.Count > 0 ? p.Organizations.Count + " (" + Html.ConcatCollectionNamesEntityId(p.Organizations, 20) + ")" : Html.Resource("Core, None")).Named(Html.Resource("Core, Organizations")).Encode(false);
                                     })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Users").ToLower()))
                                    .Render(); %>
        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Users"), false, Model.Filter.IsActive, true, "UserPopup", string.Empty)%>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">
    <div id="hUsers-picker-target-list" class="picker-target-list">
        <% foreach (var user in Model.Selected)
           {%>
        <span class="row" id="target-hUsers_<%= user.Id %>">
            <%= user.FullName %></span>
        <% } %>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <%
        var labelName = (!string.IsNullOrEmpty(Model.LabelName)) ? Model.LabelName : "users";
         %>
    <input name="Borrar" type="submit" onclick="javaScript: resetselectedtargets();"
        value="Borrar selección" />
</asp:Content>




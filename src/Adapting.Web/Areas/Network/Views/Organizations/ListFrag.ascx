<%@ Control Language="C#"  Inherits="System.Web.Mvc.ViewUserControl<OrganizationsListFragViewModel>" %>

<%@ Import Namespace="Adapting.Network.Models.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<script type="text/javascript">
    //var
    var organizationFilterEvents = adapting.extensions.popups.organization["custom-selection"]["organization-filter"].events;

    function applyfilter() {
        var check = sessionStorage.getItem('checkPopup');
        switch (check?.toLowerCase()) {
            case "true":
                organizationFilterEvents.applyFilter('<%=Model.LabelName%>', $('#Popup<%=Model.LabelName%>'), '<%=Url.Action("ListFrag", "Organizations", new { hideParentOrganization = true, SingleResult= true})%>');
                break;
            default:
                organizationFilterEvents.applyFilter('<%=Model.LabelName%>', $('#Popup<%=Model.LabelName%>'), '<%=Url.Action("ListFrag", "Organizations", new { hideParentOrganization = true})%>');
                break;
        }
       
    }

    
    $(document).ready(function () {
  
       
        var i = 0;
        function DisabledItemPopup() {
            if (i == 0) {
                i = 1;
                var id = setInterval(frametest, 1000);
                function frametest() {
                    var itemDisabled = JSON.parse(sessionStorage.getItem('item'));
                    itemDisabled.map((e) => {
                        tdParent = getFieldByIdOrName(e);
                        if (tdParent.length > 0) {
                            tdParent.css("pointer-events", "none");
                            tdParent.css("color", "rgb(204, 204, 204)");
                        }

                    });
                }
            }
        }
        DisabledItemPopup();


        function getFieldByIdOrName(idOrName) {
            field = $("#" + idOrName).parent().parent();
            return field;
        }

        $("#<%=Model.LabelName %>Filtros").keypress(function (e) {
            if (e.keyCode == $.ui.keyCode.ENTER) {
                applyfilter();
            }
        });

        $('#Popup<%=Model.LabelName%> .check_all').live("click", function () {

            $('#Popup<%=Model.LabelName%> .item_check').each(function () {
                var isChecked = $('#check_all').is(':checked');
                $(this).attr('checked', isChecked);
            });

            var isChecked = $('#check_all').is(':checked');

            if (isChecked == false) {
                $('#<%=Model.LabelName%>-picker-target-list').empty();
            }
            else {

                $('#<%=Model.LabelName%>-picker-target-list').empty();

                var obj = $('#<%=Model.LabelName%>PopupListContent').find('span');

                $.each(obj, function () {
                    if ($(this).attr('id')) {
                        var spanId = $(this).attr('id');
                        var id = spanId.substring(spanId.length, 5);

                        $('#<%=Model.LabelName%>-picker-target-list').append('<span id="target-' + id + '" class="row">' + $(this).text() + '</span>');
                    }
                });
            }

        });
        
    });

    
    //contador de check
    function countChecked() {
        var check = $("#Ccontenidocontenidopopup").find(':checkbox');
        var count = 0;
        check.each(function (index) {
            if ($(this).is(':checked')) {
                count = count + 1;
            }
        });
        if ($("input[name='check_all']").is(':checked')) {
            count = count - 1;
        }
        $("#countCheckOrg").html("(" + count + ")");
    }

    $("input[type=checkbox]").live("click", countChecked);
</script>
<h2>
    <% if (((OrganizationsFilter)Model.Filter).Parent != null)
    { %>
    <%= ((OrganizationsFilter)Model.Filter).Parent.Name%>
    <%} %>
</h2>
                <div id="<%=Model.LabelName %>Filtros" class="Filtros">
                        <%= Html.Hidden("idDisabled") %>
                    <fieldset id="Filtroscampos1">
                        <%Html.RenderPartial("ListFilter", Model.Filter); %>
                        <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            <%--Search('" + Model.SelectedIds + "','" + Model.LabelName + "','" + Url.Action("ShowPopupOrganizations", "Organizations") + "')--%>
                        <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "applyfilter();")%>
<%--            resetFilter('" + Model.SelectedIds + "','" + Model.LabelName + "','" + Url.Action("ShowPopupOrganizations", "Organizations") + "');$(\"#state\").val('enabled');--%>
                        <%if (Model.Filter.IsActive)
                              
                        {%>
                            <%=Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "organizationFilterEvents.resetFilter('"+ Model.LabelName + "',$('#Popup"+Model.LabelName+"'),'" + Url.Action("ListFrag", "Organizations", new { defaultOrganizationType = ((OrganizationsFilter)Model.Filter).DefaultOrganizationType }) + "');$(\"#state\").val('enabled');")%>
                        <%}%>
            
                        <a href="javascript:;" id="showFilters" class="vermas" <% if(((OrganizationsFilter)Model.Filter).ShowFullFilter){%> style="display: none" <%} %>> <%= Html.Resource("Core, MoreFilters") %></a> 
                        <a href="javascript:;" id="hideFilters" class="vermenos" <% if(!((OrganizationsFilter)Model.Filter).ShowFullFilter){%> style="display: none" <%} %>> <%= Html.Resource("Core, HideFilters") %></a>
                    </fieldset>
                </div>

<div id='<%=string.Format("{0}PopupListContent",Model.LabelName)%>'>
    <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Organizations"), true, Model.IsForPopup, true, string.Format("{0}Popup", Model.LabelName), string.Empty)%>
    <%
        Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
            .Columns(column =>
                            {
                                var urlActual = Request.UrlReferrer.LocalPath;
                                column.For(p => Html.CheckBox("check-"+Model.LabelName+"_" + p.Id, Model.Selected.Contains(p),
                                                                    new
                                                                        {
                                                                            value = Model.LabelName + "_" + p.Id,
                                                                            Class = p.Enabled  || urlActual.ToLower().Contains("search/advancedsearch") || urlActual.ToLower().Contains("core/savedsearches") ? "item_check" : "",
                                                                            style = p.Enabled  || urlActual.ToLower().Contains("search/advancedsearch") || urlActual.ToLower().Contains("core/savedsearches")  ? "" : "pointer-events: none;",
                                                                            onclick = p.Enabled  || urlActual.ToLower().Contains("search/advancedsearch") || urlActual.ToLower().Contains("core/savedsearches")   ? "validacion(this)" : null,
                                                                        })).Named(((!Model.SingleResult) ? Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString() : "") + " " + Html.Label("countCheckOrg", "(0)", new { id = "countCheckOrg" })).HeaderAttributes(new Hash(Class => "tcolumnamed", scope => "col")).Encode(false);
                                        column.For(
                                            p =>
                                            p.Enabled == true ? string.Format("<span id=\"line-"+Model.LabelName+"_{0}\">{1}</span>", p.Id, p.Name) : string.Format("<span id=\"line-"+Model.LabelName+"_{0}\">{1} (Inactivo)</span>", p.Id, p.Name)).
                                            Named(Html.Resource("Core, Name")).Encode(false);
                                column.For(p => p.Enabled ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Enabled"));
                                    }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Organizations").ToLower()))
                                .Render();
    %>
    <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Organizations"), false, Model.IsForPopup, true, string.Format("{0}Popup", Model.LabelName), string.Empty)%>
</div>

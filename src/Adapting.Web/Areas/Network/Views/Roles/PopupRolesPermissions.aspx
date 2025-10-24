<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Models.Membership" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<RolePopupViewModel>" %>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="scriptContent" runat="server">
    <% // Popup de roles específico para la asignación de permisos (Posibilidad de asignar roles a todos o a los registrados)%>
    <%= Html.Include().Scripts(new[] { "ListFunctions.js" }).Join().Compress().Render()%>
    <%= Html.Hidden("labelName",Model.LabelName)%>
    <%
        var allRole = (Model.AllRole != null) ? Model.AllRole.Id.ToString() : "__ALL__";
        var registeredRole = (Model.RegisteredRole != null) ? Model.RegisteredRole.Id.ToString() : "__REG__";
        %>
    <script type="text/javascript">

        $(document).ready(function () {
            if ($("#target-<%=Model.LabelName %>_<%=allRole%>").text() != "") {
                $("input[name='<%=Model.LabelName %>_<%=allRole%>']").attr('checked', true);
                $("input[name='<%=Model.LabelName %>_<%=registeredRole%>']").attr('checked', false);
                $("input[name='<%=Model.LabelName %>_selection']").attr('checked', false);

                $('#<%=Model.LabelName %>Filtros').hide();
                $('#<%=Model.LabelName %>PopupListContent').hide();
            }

            if ($("#target-<%=Model.LabelName %>_<%=registeredRole%>").text() != "") {
                $("input[name='<%=Model.LabelName %>_<%=registeredRole%>']").attr('checked', true);
                $("input[name='<%=Model.LabelName %>_<%=allRole%>']").attr('checked', false);
                $("input[name='<%=Model.LabelName %>_selection']").attr('checked', false);

                $('#<%=Model.LabelName %>Filtros').hide();
                $('#<%=Model.LabelName %>PopupListContent').hide();
            }

            if ($("#target-<%=Model.LabelName %>_<%=allRole%>").text() == "" && $("#target-<%=Model.LabelName %>_<%=registeredRole%>").text() == "") {
                $("input[name='<%=Model.LabelName %>_<%=allRole%>']").attr('checked', false);
                $("input[name='<%=Model.LabelName %>_<%=registeredRole%>']").attr('checked', false);
                $("input[name='<%=Model.LabelName %>_selection']").attr('checked', true);

                $('#<%=Model.LabelName %>Filtros').show();
                $('#<%=Model.LabelName %>PopupListContent').show();
            }
            countChecked();
        });

        //Función que se ejecuta cuando se marca/desmarca un radio button
        $(".item_radio").live("click", function () {

            var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

            var checked = $(this).attr("checked");
            var chkValue = $(this).val();

            if (chkValue == "<%=Model.LabelName %>_selection") { // Selección del radio "Seleccionar de la lista"
                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>Filtros').show();
                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>PopupListContent').show();

                $("input[name='<%=Model.LabelName %>_<%=allRole%>']").attr('checked', false);
                $("input[name='<%=Model.LabelName %>_<%=registeredRole%>']").attr('checked', false);

                selectedsdiv.find("#target-<%=Model.LabelName %>_<%=allRole%>").remove();
                selectedsdiv.find("#target-<%=Model.LabelName %>_<%=registeredRole%>").remove();
            }

            // Se ha seleccionado "Todos" o "Registrados"
            if (chkValue == "<%=Model.LabelName %>_<%=allRole%>" || chkValue == "<%=Model.LabelName %>_<%=registeredRole%>") {
                // borramos todos los seleccionados        
                var objs = $(this).parents("#Ccontenidocontenidopopup").find(".item_check");
                jQuery.each(objs, function (i, val) {
                    $(val).attr('checked', false);
                    selectedsdiv.find("#<%=Model.LabelName %>-target-" + val.id).remove();
                });

                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>Filtros').hide();
                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>PopupListContent').hide();

                // Desmarcar todos los checks q empiecen por "role_"
                $("input[id^='<%=Model.LabelName %>_']").attr('checked', false);
                $("#check_all").attr('checked', false);


                if (checked) {
                    if (chkValue == "<%=Model.LabelName %>_<%=allRole%>") {
                        selectedsdiv.find(".row").remove();

                        $("input[name='<%=Model.LabelName %>_<%=allRole%>']").attr('checked', true);
                        $("input[name='<%=Model.LabelName %>_<%=registeredRole%>']").attr('checked', false);
                        $("input[name='<%=Model.LabelName %>_selection']").attr('checked', false);
                        selectedsdiv.append('<span class="row" id="target-' + chkValue + '" >Todos </span> ');
                    }
                    else {
                        selectedsdiv.find(".row").remove();

                        $("input[name='<%=Model.LabelName %>_<%=registeredRole%>']").attr('checked', true);
                        $("input[name='<%=Model.LabelName %>_<%=allRole%>']").attr('checked', false);
                        $("input[name='<%=Model.LabelName %>_selection']").attr('checked', false);
                        selectedsdiv.append('<span class="row" id="target-' + chkValue + '" >Registrados </span> ');
                    }
                }
            }

        });
        
        //contador de check
        function countChecked() {
            var check = $("div[id*='PopupListContent']").find(':checkbox');
            var count = 0;
            check.each(function (index) {
                if ($(this).is(':checked')) {
                    count = count + 1;
                }
            });
            if ($("input[name='check_all']").is(':checked')) {
                count = count - 1;
            }
            $("#countCheckRoles").html("(" + count + ")");
        };

        $("input[type=checkbox]").live("click", countChecked);
    </script>
</asp:Content>
<asp:Content ContentPlaceHolderID="ItemList" ID="RolListContent" runat="server">
    <span id="all">
        <%
        var allRole = (Model.AllRole != null) ? Model.AllRole.Id.ToString() : "__ALL__";
        var registeredRole = (Model.RegisteredRole != null) ? Model.RegisteredRole.Id.ToString() : "__REG__";
        %>
        <%= Html.RadioButton(string.Format("{0}_{1}", Model.LabelName,allRole),
                                                            string.Format("{0}_{1}", Model.LabelName, allRole), 
                                new { Id = "roles", Class = "item_radio" })%>
        <%= Html.Resource("Core, AllUsers")%>
        <br />
    </span><span id="registered">
        <%= Html.RadioButton(string.Format("{0}_{1}", Model.LabelName, registeredRole),
                                                string.Format("{0}_{1}", Model.LabelName, registeredRole), 
                                    new { Id = "roles", Class = "item_radio" })%>
        <%= Html.Resource("Core, Registered") %>
        <br />
    </span><span id="selectedList">
        <%= Html.RadioButton(string.Format("{0}_selection",Model.LabelName), string.Format("{0}_selection",Model.LabelName), new { Id = "roles", Class = "item_radio" })%>
        Seleccionar de la lista
        <br />
    </span>
    <div id="hiddenCheks" style="display: none">
        <%= Html.CheckBox(string.Format("{0}_{1}", Model.LabelName, allRole), false, new { value = "Todos", Class = "item_hidden_check" })%>
        <%= Html.CheckBox(string.Format("{0}_{1}", Model.LabelName, allRole), false, new { value = "Registrados", Class = "item_hidden_check" })%>
    </div>
   <div id="<%= Model.LabelName %>Filtros" style="display: none;" class="Filtros listContentTemp">
        <fieldset id="Filtroscampos1">
            <% Html.RenderPartial("ListFilter", Model.Filter); %>
            <%= Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn) ? string.Format("{0},{1}", Model.ListInfo.SortColumn, Model.ListInfo.SortAscending.ToString().ToLower()) : "") %>
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','" + Model.LabelName + "','" + Url.Action("ShowPopupRolesPermissions", "Roles") + "')") %>
            <% if (Model.Filter.IsActive)
               { %>
            <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','" + Model.LabelName + "','" + Url.Action("ShowPopupRolesPermissions", "Roles", new {defaultUserType = ((RoleFilter) Model.Filter).DefaultUserType, idRoles = ((RoleFilter)Model.Filter).RolesForFilter == null ? string.Empty : string.Join(";",((RoleFilter)Model.Filter).RolesForFilter.Select(x=> x.Id.ToString()))}) + "')") %>
            <% } %>
        </fieldset>
    </div>
    <div id="<%=Model.LabelName %>PopupListContent" style="display: none;" class="listContentTemp">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), true, Model.Filter.IsActive, true, Model.LabelName + "Popup", string.Empty)%>
        <%
            Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                                     {

                                         column.For(p => Html.CheckBox(string.Format("{0}_{1}", string.IsNullOrEmpty(Model.LabelName) ? "role" : Model.LabelName, p.Id), Model.Selected.Contains(p),
                                                                       new { value = p.Name, Class = "item_check" })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString() +" "+ Html.Label("countCheckRoles", "(0)", new { id = "countCheckRoles" })).HeaderAttributes(new Hash(Class => "tcolumnamed", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-{2}_{0}\"><label for=\"{2}_{0}\">{1}</label></span>", p.Id, p.Name, string.IsNullOrEmpty(Model.LabelName) ? "role" : Model.LabelName)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                         column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                                         column.For(p => p.Name.ConcatEntityNames(p.UserTypes, 30)).Named(
                                             Html.Resource("Core, UserTypes")).Encode(false);
                                     }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Roles").ToLower()))
                                    .Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), false, Model.Filter.IsActive, true, Model.LabelName + "Popup", string.Empty)%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedList" ID="selectedContent" runat="server">
    <div id="<%=Model.LabelName %>-picker-target-list" class="picker-target-list">
        <% foreach (var role in Model.Selected)
           { %>
        <span class="row" id="target-<%= string.IsNullOrEmpty(Model.LabelName) ? "role" : Model.LabelName%>_<%= role.Id %>">
            <%= role.Name%></span>
        <%}%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:resetselectedtargets()" value="Borrar selección" />
</asp:Content>

<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Membership" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SinglePopupSelector.Master"
    Inherits="System.Web.Mvc.ViewPage<RolePopupViewModel>" %>

<asp:Content ContentPlaceHolderID="SpecificScriptSetup" ID="scriptContent" runat="server">
    <% // Popup de roles específico para la asignación de permisos (Posibilidad de asignar permisos a todos o a los registrados)%>

    <script type="text/javascript">

        $(document).ready(function() {
            if ($("#<%=Model.LabelName %>-target-role_1658fed5-ef2a-40cc-a322-29e170124793").text() != "") {
                $("input[name='role_1658fed5-ef2a-40cc-a322-29e170124793']").attr('checked', true);
                $("input[name='role_911843f4-c638-4e86-a466-2d7b043afc39']").attr('checked', false);
                $("input[name='role_selection']").attr('checked', false);

                $('#<%=Model.LabelName %>Filtros').hide();
                $('#<%=Model.LabelName %>PopupListContent').hide();
            }

            if ($("#<%=Model.LabelName %>-target-role_911843f4-c638-4e86-a466-2d7b043afc39").text() != "") {
                $("input[name='role_911843f4-c638-4e86-a466-2d7b043afc39']").attr('checked', true);
                $("input[name='role_1658fed5-ef2a-40cc-a322-29e170124793']").attr('checked', false);
                $("input[name='role_selection']").attr('checked', false);

                $('#<%=Model.LabelName %>Filtros').hide();
                $('#<%=Model.LabelName %>PopupListContent').hide();
            }

            if ($("#<%=Model.LabelName %>-target-role_1658fed5-ef2a-40cc-a322-29e170124793").text() == "" && $("#<%=Model.LabelName %>-target-role_911843f4-c638-4e86-a466-2d7b043afc39").text() == "") {
                $("input[name='role_1658fed5-ef2a-40cc-a322-29e170124793']").attr('checked', false);
                $("input[name='role_911843f4-c638-4e86-a466-2d7b043afc39']").attr('checked', false);
                $("input[name='role_selection']").attr('checked', true);

                $('#<%=Model.LabelName %>Filtros').show();
                $('#<%=Model.LabelName %>PopupListContent').show();
            }

        });

        //Función que se ejecuta cuando se marca/desmarca un radio button
        $(".item_radio").live("click", function() {

            var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

            var checked = $(this).attr("checked");
            var chkValue = $(this).val();

            if (chkValue == "role_selection") { // Selección del radio "Seleccionar de la lista"
                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>Filtros').show();
                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>PopupListContent').show();

                $("input[name='role_1658fed5-ef2a-40cc-a322-29e170124793']").attr('checked', false);
                $("input[name='role_911843f4-c638-4e86-a466-2d7b043afc39']").attr('checked', false);
                selectedsdiv.find("#<%=Model.LabelName %>-target-role_1658fed5-ef2a-40cc-a322-29e170124793").remove();
                selectedsdiv.find("#<%=Model.LabelName %>-target-role_911843f4-c638-4e86-a466-2d7b043afc39").remove();
            }

            // Se ha seleccionado "Todos" o "Registrados"
            if (chkValue == "role_1658fed5-ef2a-40cc-a322-29e170124793" || chkValue == "role_911843f4-c638-4e86-a466-2d7b043afc39") {
                // borramos todos los seleccionados        
                var objs = $(this).parents("#Ccontenidocontenidopopup").find(".item_check");
                jQuery.each(objs, function(i, val) {
                    $(val).attr('checked', false);
                    selectedsdiv.find("#<%=Model.LabelName %>-target-" + val.id).remove();
                });

                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>Filtros').hide();
                $(this).parents("#Ccontenidocontenidopopup").find('#<%=Model.LabelName %>PopupListContent').hide();
                
                // Desmarcar todos los checks q empiecen por "role_"
                $("input[id^='role_']").attr('checked', false);
                $("#check_all").attr('checked', false);


                if (checked) {
                    if (chkValue == "role_1658fed5-ef2a-40cc-a322-29e170124793") {
                        selectedsdiv.find(".row").remove();

                        $("input[name='role_1658fed5-ef2a-40cc-a322-29e170124793']").attr('checked', true);
                        $("input[name='role_911843f4-c638-4e86-a466-2d7b043afc39']").attr('checked', false);
                        $("input[name='role_selection']").attr('checked', false);
                        selectedsdiv.append('<span class="row" id="<%=Model.LabelName %>-target-' + chkValue + '" >Todos </span> ');
                    }
                    else {
                        selectedsdiv.find(".row").remove();
                        
                        $("input[name='role_911843f4-c638-4e86-a466-2d7b043afc39']").attr('checked', true);
                        $("input[name='role_1658fed5-ef2a-40cc-a322-29e170124793']").attr('checked', false);
                        $("input[name='role_selection']").attr('checked', false);
                        selectedsdiv.append('<span class="row" id="<%=Model.LabelName %>-target-' + chkValue + '" >Registrados </span> ');
                    }
                }
            }

        });
    </script>

</asp:Content>

<asp:Content ContentPlaceHolderID="ItemList" ID="RoleListContent" runat="server">
    <span id="all">
        <%= Html.RadioButton("role_1658fed5-ef2a-40cc-a322-29e170124793", "role_1658fed5-ef2a-40cc-a322-29e170124793", new { Id = "roles", Class = "item_radio" })%>
        <%= Html.Resource("Core, AllUsers")%>
        <br />
    </span>
    
    <span id="registered">
        <%= Html.RadioButton("role_911843f4-c638-4e86-a466-2d7b043afc39", "role_911843f4-c638-4e86-a466-2d7b043afc39", new { Id = "roles", Class = "item_radio" })%>
        <%= Html.Resource("Core, Registered") %>
        <br />
    </span>
    
    <span id="selectedList">
        <%= Html.RadioButton("role_selection", "role_selection", new { Id = "roles", Class = "item_radio" })%>
        Seleccionar de la lista
        <br />
    </span>
    
    <div id="hiddenCheks" style="display: none">
        <%= Html.CheckBox("role_1658fed5-ef2a-40cc-a322-29e170124793", false, new { value = "Todos", Class = "item_hidden_check" })%>
        <%= Html.CheckBox("role_911843f4-c638-4e86-a466-2d7b043afc39", false, new { value = "Registrados", Class = "item_hidden_check" })%>
    </div>
    
    <div id="<%=Model.LabelName %>Filtros" class="Filtros listContentTemp">
        <fieldset id="Filtroscampos1">
            <%Html.RenderPartial("ListFilter", Model.Filter); %>
            <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
            
            <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','" + Model.LabelName + "','" + Url.Action("ShowPopupRolesPermissions", "Roles") + "')")%>

            <%if (Model.Filter.IsActive)
              {%>
                <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','hRoles','" + Url.Action("ShowPopupRoles", "Roles") + "');$(\"#state\").val('enabled');")%>
            <%} %>
        </fieldset>
    </div>
    
    <div id="<%=Model.LabelName %>PopupListContent" class="listContentTemp">
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), true, Model.Filter.IsActive, true, Model.LabelName + "Popup", string.Empty)%>
        <%
            Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
                .Columns(column =>
                                             {

                                                 column.For(p => Html.CheckBox("role_" + p.Id, Model.Selected.Contains(p),
                                                                               new { value = p.Name, Class = "item_check" })).Named(Html.CheckBox("check_all", false, new { Class = "check_all" }).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                                 column.For(
                                                     p =>
                                                     string.Format("<span id=\"line-role_{0}\">{1}</span>", p.Id, p.Name)).
                                                     Named(Html.Resource("Core, Name")).Encode(false);
                                                 column.For(p => p.Name.ConcatEntityNames(p.UserTypes, 30)).Named(
                                                     Html.Resource("Core, UserTypes")).Encode(false);
                                             }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, Roles").ToLower()))
                                            .Render();
        %>
        <%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, Roles"), false, Model.Filter.IsActive, true, Model.LabelName + "Popup", string.Empty)%>
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="SelectedList" runat="server">
    <div id="<%=Model.LabelName %>-picker-target-list" class="picker-target-list">
        <% foreach (var role in Model.Selected)
           {%>
        <span class="row" id="target-<%=Model.LabelName %>_<%= role.Id %>">
            <%= role.Name %></span>
        <% } %>
    </div>
</asp:Content>

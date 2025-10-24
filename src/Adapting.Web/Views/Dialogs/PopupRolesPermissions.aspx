<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Models.Dialogs"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.UI.Pager"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<DialogViewModel<Role>>" %>
<%@ Import Namespace="Adapting.Network.Models.Dialogs"%>

<asp:Content ContentPlaceHolderID="ScriptSetup" ID="scriptContent" runat="server">
<% // Popup de roles específico para la asignación de permisos (Posibilidad de asignar roles a todos o a los registrados)%>

<script type="text/javascript">

    //Función que se ejecuta cuando se marca/desmarca un radio button
    $(".item_radio").live("click", function() {

        var checked = $(this).attr("checked");
        var chkValue = $(this).val();

        var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");


        if (chkValue == "role_selection") { // Selección del radio "Seleccionar de la lista"
            $('#rolesGrid').show();
            $("#role_1658fed5-ef2a-40cc-a322-29e170124793").attr('checked', false);
            $("#role_911843f4-c638-4e86-a466-2d7b043afc39").attr('checked', false);
            selectedsdiv.find("#target-role_1658fed5-ef2a-40cc-a322-29e170124793").remove();
            selectedsdiv.find("#target-role_911843f4-c638-4e86-a466-2d7b043afc39").remove();
        }

        // Se ha seleccionado "Todos" o "Registrados"
        if (chkValue == "role_1658fed5-ef2a-40cc-a322-29e170124793" || chkValue == "role_911843f4-c638-4e86-a466-2d7b043afc39") {
            // borramos todos los seleccionados        
            var objs = $(this).parents("#Ccontenidocontenidopopup").find(".item_check");
            jQuery.each(objs, function(i, val) {
                $(val).attr('checked', false);
                selectedsdiv.find("#target-" + val.id).remove();
            });

            $('#rolesGrid').hide();
            // Desmarcar todos los checks q empiecen por "role_"
            $("input[id^='role_']").attr('checked', false);
            $("#check_all").attr('checked', false);

                       
            if (checked) {
                if (chkValue == "role_1658fed5-ef2a-40cc-a322-29e170124793") {
                    selectedsdiv.find("#target-role_911843f4-c638-4e86-a466-2d7b043afc39").remove();
                    selectedsdiv.find("#target-role_1658fed5-ef2a-40cc-a322-29e170124793").remove();
                    $("#role_1658fed5-ef2a-40cc-a322-29e170124793").attr('checked', true);
                    selectedsdiv.append('<span class="row" id="target-' + chkValue + '" >Todos </span> ');
                }
                else {
                    selectedsdiv.find("#target-role_1658fed5-ef2a-40cc-a322-29e170124793").remove();
                    selectedsdiv.find("#target-role_911843f4-c638-4e86-a466-2d7b043afc39").remove();
                    $("#role_911843f4-c638-4e86-a466-2d7b043afc39").attr('checked', true);
                    selectedsdiv.append('<span class="row" id="target-' + chkValue + '" >Registrados </span> ');
                }
            }
        }

    });
</script>
</asp:Content>

<asp:Content ContentPlaceHolderID="PopupHeader" ID="RolesHeaderContent" runat="server">
    <%//=Html.Resource("Core, SelectListRoles") %>
</asp:Content>

<asp:Content ContentPlaceHolderID="ItemList" ID="RolListContent" runat="server">
<span id="all"><%= Html.RadioButton("roles", "role_1658fed5-ef2a-40cc-a322-29e170124793", new { Class = "item_radio" })%> <%= Html.Resource("Core, All") %> <br /></span>
<span id="registered"><%= Html.RadioButton("roles", "role_911843f4-c638-4e86-a466-2d7b043afc39", new { Class = "item_radio" })%> <%= Html.Resource("Core, Registered") %> <br /></span>
<span id="selectedList"><%= Html.RadioButton("roles", "role_selection", new { Class = "item_radio" })%> Seleccionar de la lista <br /></span>
  
  <div id="hiddenCheks" style="display:none">
    <%= Html.CheckBox("role_1658fed5-ef2a-40cc-a322-29e170124793", false, new { value = "Todos", Class = "item_hidden_check" })%>    
    <%= Html.CheckBox("role_911843f4-c638-4e86-a466-2d7b043afc39", false, new { value = "Registrados", Class = "item_hidden_check" })%>
  </div>
  
  <div id="rolesGrid" style="display:none">
<%
    Html.Grid(Model.All).Columns(column=>
                                     {

                                         column.For(p => Html.CheckBox("role_" + p.Id, Model.Selected.Contains(p),
                                                                       new { value = p.Name, Class = "item_check" })).Named(Html.CheckBox("check_all", false,new{Class="check_all"}).ToString()).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-role_{0}\"><label for=\"role_{0}\">{1}</label></span>", p.Id, p.Name)).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                     }).Empty(Html.Resource("Core, NoEntityFound",Html.Resource("Core, Roles").ToLower()))
                                    .Render();
     %>
</div>    
</asp:Content>

<asp:Content ContentPlaceHolderID="SelectedList" ID="selectedContent" runat="server">
    <div id="hRoles-picker-target-list" class="picker-target-list">
    <% foreach (var role in Model.Selected) { %>
    <span class="row" id="target-role_<%= role.Id %>" ><%= role.Name%></span>
    <%}%>
    </div>
</asp:Content>


<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="javaScript:resetselectedtargets()" value="Borrar selección" />
</asp:Content>

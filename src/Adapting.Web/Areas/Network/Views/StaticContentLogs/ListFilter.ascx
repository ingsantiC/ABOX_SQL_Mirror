<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Contents.UserStaticContentsFilter>" %>

<script type="text/javascript">
    var entitiesURL = '<%= Url.Action("GetEntities","Permissions") %>';
</script>

<%= Html.AddScript(Url.Content("~/Content/Javascript/DropDownModules.js")) %>

<%= Html.Hidden("pageSize", Model.PageSize) %>

<table id="filterTable" class="grid dosfields">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, Name")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("filterString") %>
            </td>
            <td class="tcolumna1">
                <label for="code">
                    <%= Html.Resource("Core, Code")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("Code") %>
            </td>
       </tr>

       <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"<%} %>>
            <td class="tcolumna1">
                <label for="">
                    <%= Html.Resource("Core, StartDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("dateInit", Model.DateInit != null ? Model.DateInit.Value : Model.DateInit)%>
            </td>
            <td class="tcolumna1">
                <label for="">
                    <%= Html.Resource("Core, EndDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("dateEnd", Model.DateEnd != null ? Model.DateEnd.Value : Model.DateEnd)%>
            </td>
        </tr>
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"<%} %>>
            <td class="tcolumna1">
                <label for="module">
                    <%= Html.Resource("Core, Module")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DropDownList("moduleFilter", new SelectList(Model.Modules, "Key", "Value", string.IsNullOrEmpty(Model.Module) ? "" : Model.Module), "Todos los módulos")%>
            </td>
            <td class="tcolumna1">
                <label for="entity">
                    <%= Html.Resource("Core, Entity")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.Hidden("entitySelected") %>
                <select id="entityFilter" name="entityFilter">
                </select>
            </td>
        </tr>
    </tbody>
</table>


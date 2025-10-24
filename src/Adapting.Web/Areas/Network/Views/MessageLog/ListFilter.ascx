<%@ Import Namespace="Adapting.Network.Web.Models.Portal" %>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<MessageLogFilter>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<script type="text/javascript">
    var entitiesURL = '<%= Url.Action("GetEntities","Permissions") %>';
</script>

<%= Html.Hidden("pageSize", Model.PageSize) %>
<table class="grid">
    <tbody>
        <tr>
            <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, Recipient") %></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("recipient") %>
            </td>
            <td class="tcolumna1">
                <label for="startDate">
                    <%= Html.Resource("Core, StartDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("startDate", Model.StartDate)%>
                &nbsp;
            </td>
            <td class="tcolumna1">
                <label for="endDate">
                    <%= Html.Resource("Core, EndDate")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.DateTimePicker("endDate", Model.EndDate)%>
                &nbsp;
            </td>
        </tr>
        <tr class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"
            <%} %>>
            <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, Sender")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("sender")%>
            </td>
             <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, SubCode")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("subject")%>
                &nbsp;
            </td>
             <td class="tcolumna1">
                <label for="filterString">
                    <%= Html.Resource("Core, Transport")%></label>
            </td>
            <td class="tcolumna2">
                <%= Html.TextBox("transport")%>
                &nbsp;
            </td>
            <tr  class="trAdvancedFilter" <% if(!Model.ShowFullFilter){%> style="display: none"
            <%} %>>
                <td class="tcolumna1">
                    <label for="filterString">
                        <%= Html.Resource("Core, Status")%></label>
                </td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("status", new List<SelectListItem>
                        {
                            new SelectListItem { Text = "Seleccionar..", Value = "" },
                            new SelectListItem { Text = "Ok", Value = "Ok" },
                            new SelectListItem { Text = "Error", Value = "Error" }
                        })
                    %>
                </td>
            </tr>
        </tr>
    </tbody>
</table>

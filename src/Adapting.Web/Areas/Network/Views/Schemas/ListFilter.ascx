<%@ Import Namespace="Adapting.Network.Models.Contents"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<SchemaFilter>" %>

    <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table id="filterTable" class="grid dosfields">
        <tbody>
            <tr>
                <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%></label></td>
                <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>
             </tr>
        </tbody>
    </table>
    <%= Html.Hidden("entity",Model.EntityName) %>
    


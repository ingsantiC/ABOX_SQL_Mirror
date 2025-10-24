<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Contents.StaticContentStatsFilter>" %>

 <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table id="filterTable" class="grid dosfields">
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, startDate")%></label></td>
            <td class="tcolumna2"><%= Html.DatePicker("startDate") %></td>
        
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, endDate")%></label></td>
            <td class="tcolumna2"><%= Html.DatePicker("endDate") %></td>
        </tr>            
       </tbody>
    </table>    
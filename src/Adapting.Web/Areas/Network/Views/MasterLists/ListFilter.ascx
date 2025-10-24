<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.Contents.MasterListFilter>" %>

   <%= Html.Hidden("pageSize", Model.PageSize) %>
    <table id="filterTable" class="grid dosfields">
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%=Html.Resource("Core, Name") %>/<%= Html.Resource("Core, Code")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>                  
        </tr>            
       </tbody>
    </table>       
    
    
      


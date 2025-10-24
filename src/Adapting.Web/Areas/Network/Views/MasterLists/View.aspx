<%@ Import Namespace="Adapting.Network.Models.Contents"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<MasterListFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="ContentMasterListHead" ContentPlaceHolderID="Head" runat="server">    
    
</asp:Content>
    
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">                
    <%= Html.Hidden("masterListId", Model.Item.Id) %>
    
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  

    <div id="tabBasicData" class="tab-content">
    
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Name") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Name%></td>
            </tr> 
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Code") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Code%></td>
            </tr>   
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
            <% } %>
        </table> 
    </div> <!-- Fin #tabBasicData -->                         
        
    <% Html.RenderPartial("ViewActions", Model); %>
        
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>
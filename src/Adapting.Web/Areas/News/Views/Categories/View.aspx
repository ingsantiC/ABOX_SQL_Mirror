<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.StaticContentCategoryFormViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">        
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <% if (!Model.IsNew())
       { %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>   
    
    <div id="tabBasicData" class="tab-content">
    
    <table class="grid">
        <tr>
             <td class="tcolumna1" style="width:100px;"><%=Html.Resource("News, Category") %>:</td>
             <td class="tcolumna2"><%= Model.Item.Title.SingleString%></td>
        </tr> 
        <tr>
             <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Code") %>:</td>
             <td class="tcolumna2"><%= Model.Item.Code%> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
        </tr>
        <% if (!string.IsNullOrEmpty(Model.Item.Description.SingleString))
        { %>
        <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Description") %>:</td>
                <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.Description.SingleString)%></td>
            </tr>        
        <%} %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, NumEntity", Html.Resource("News, Articles"))%>:</td>
            <td class="tcolumna2">
                <%= Html.ActionLink(Model.Item.Contents.Count.ToString(), "List", "Articles", new { searchCategory = Model.Item.Id }, null)%>
            </td>
        </tr>
    </table> 
    
    </div>
    
    <% Html.RenderPartial("ViewActions", Model); %>
        
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>


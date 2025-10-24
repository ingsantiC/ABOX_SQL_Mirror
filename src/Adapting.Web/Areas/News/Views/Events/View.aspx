<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.EventFormViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">        
    
    <%= Html.AddScript("~/Content/Javascript/TabFunctions.js")%>    
   
    <%= Html.CustomFieldTabs(null, Model.Item, false)%>  
    
    <div id="tabBasicData" class="tab-content">

    <table class="grid">    
        <tr>
            <td class="tcolumna1"><%=Html.Resource("News, Title")%>:</td>
            <td class="tcolumna2"><%= Model.Item.Title.SingleString%></td>
        </tr>      
        <% if (!string.IsNullOrEmpty(Model.Item.Location)){%>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Location") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Location%></td>
        </tr>
        <%} %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, StartDate") %>:</td>
            <td class="tcolumna2"><%= Model.Item.StartDate== null ? string.Empty : Model.Item.StartDate.Value.ToString() %></td>
        </tr>               
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, EndDate") %>:</td>
            <td class="tcolumna2"><%= Model.Item.EndDate == null ? string.Empty : Model.Item.EndDate.Value.ToString()%></td>
        </tr> 
        <% if (!string.IsNullOrEmpty(Model.Item.Contact)){%>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("News, ContactPerson") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Contact%></td>
        </tr>
        <%} %>
        <% if (!string.IsNullOrEmpty(Model.Item.Email)){%>
        <tr>
            <td class="tcolumna1">Email:</td>
            <td class="tcolumna2"><%= Model.Item.Email%></td>
        </tr>
        <%} %>
        <% if (!string.IsNullOrEmpty(Model.Item.Schedule)){%>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("News, EventSchedule")%></td>
            <td class="tcolumna2"><%= Model.Item.Schedule%></td>
        </tr>
        <%} %>
        <% if (!string.IsNullOrEmpty(Model.Item.Description.SingleString)){%>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Description")%></td>
            <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.Description.SingleString)%></td>
        </tr>
        <%} %>
    </table> 
    
    </div>
    
    <% Html.RenderPartial("ViewActions", Model); %>
        
</asp:Content>


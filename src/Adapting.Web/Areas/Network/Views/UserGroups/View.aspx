<%@ Import Namespace="Adapting.Network.Web.Models.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<UserGroupFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">        
    
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>
    
    <div id="tabBasicData" class="tab-content">
    
    <table class="grid">
        <tr>
            <td class="tcolumna1" style="width: 100px;"><%=Html.Resource("Core, Name")%>:</td>
            <td class="tcolumna2"><%= Model.Item.Name%></td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Code") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Code%> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
        </tr>
        <% if (!string.IsNullOrEmpty(Model.Item.Description))
           { %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Description")%>:</td>
            <td class="tcolumna2"><%= Model.Item.Description %></td>
        </tr>
        <%} %>
        <tr>
            <td class="tcolumna1" ><%=Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))%>:</td>
            <td class="tcolumna2">
                <a href="<%=Url.Action("List","Users", new{ filtered = "true", userGroup = Model.Item.Id.ToString()}) %>">
                    <span id="txtNumUsers"><%= Model.Item.Users.Count%></span>
                </a>                
            </td>
        </tr>     
    </table> 
    
    </div>
    
    <% Html.RenderPartial("ViewActions", Model); %>
   
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
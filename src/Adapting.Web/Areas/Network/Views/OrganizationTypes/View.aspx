<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="tabgrande selected"><%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>    
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="tabBasicData" class="tab-content">
    
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width:100px"><%= Html.Resource("Core, Name") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Name.SingleString %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Code") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Code %> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
            </tr>

            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Description %></td>
            </tr>
           
        </table>
    </div>
    <br />
    
    <% Html.RenderPartial("ViewActions", Model); %>
    
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>

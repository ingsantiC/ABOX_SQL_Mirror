<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.KeywordFormViewModel>" %>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>


<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">                
   
   <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
   <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  
    
    <div id="tabBasicData" class="tab-content">
    
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Code") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Code %></td>
            </tr>
            <tr>
                <td class="tcolumna1" ><%=Html.Resource("Document, Keyword") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Word.ToString(Thread.CurrentThread.CurrentCulture.Name)%></td>
            </tr> 
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Document, Definition") %>:</td>
                <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.Definition.ToString(Thread.CurrentThread.CurrentCulture.Name))%></td>
            </tr>
        </table>
    </div>
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
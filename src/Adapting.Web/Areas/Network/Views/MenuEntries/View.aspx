<%@ Import Namespace="Adapting.Network.Models.Portal"%>
<%@ Import Namespace="Adapting.Network.Controllers"%>
<%@ Import Namespace="Adapting.Core.Portal"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.MenuEntryViewModel>" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">        
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%= Html.Resource("Core, BasicData") %></a></li></ul>
    </div>    
    
    <div id="tabBasicData" class="tab-content">
    
    <table class="grid">
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, Name") %>:</td>
            <td class="tcolumna2"><%= Model.Item.Name %></td>
        </tr> 
        
        <%
        if (Model.Item.ChildEntries.Count > 0)
        {
        %>
        <tr>
            <td class="tcolumna1"><%=Html.Resource("Core, SubMenuEntries")%>:</td>
            <td class="tcolumna2"><ul>
            <%
                foreach (MenuEntry subEntry in Model.Item.ChildEntries)
                {
                    %>
                    <li><%= subEntry.Name%></li>
                    <%
                }
            %>
            </ul>
            </td>
        </tr>   
        <%} %>     
    </table>  
    </div>
              
    <% if (Model.CurrentMenu != null)
       { %>
        <%= Html.ActionLink<MenusController>(x => x.Show(new MenuFormViewModel()), "Ver menú")%> &nbsp;&nbsp;
    <%} %>
   
     <div id="Caccionesficha">            
        <%= Html.Button("buttonEdit", Html.Resource("Core,Edit"), HtmlButtonType.Button, "location.href='" + Url.Action("Edit", "MenuEntries", new { Id = Model.Item.Id }) + "'")%>
        <%= Html.Button("buttonDelete", Html.Resource("Core,Delete"), HtmlButtonType.Button, "if(confirm(\"" + Html.Resource("Core, AlertDelete") + "\")){location.href='" + Url.Action("Delete", "MenuEntries", new { Id = Model.Item.Id }) + "';}")%>
        <select onchange="form.submit();" name="" id="Select1">
            <option value="es-ES" selected="selected"><%=Html.Resource("Core,MoreActions")%></option>
            <option value="es-ES"><%=Html.Resource("Core,Duplicate")%></option>
            <option value="en-GB"><%=Html.Resource("Core,Cut")%></option>
            <option value="en-US"><%=Html.Resource("Core,Copy")%></option>
        </select>
        <%= Html.ActionLink<MenuEntriesController>(x => x.List(null), Html.Resource("Core,Cancel")) %>            
    </div>
</asp:Content>


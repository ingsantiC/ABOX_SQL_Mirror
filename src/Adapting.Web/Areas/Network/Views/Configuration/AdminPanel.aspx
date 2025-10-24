<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Portal.ConfigurationViewModel>" %>

<asp:Content ID="ContentUserHead" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),                       
                        Url.Content("~/Content/Javascript/EditFunctions.js"),                        
                        Url.Content("~/Content/Javascript/TabFunctions.js")
                        ) %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
<%
using (Html.BeginForm("AdminPanel","Configuration",new {area="Network"},FormMethod.Post))
    {
        %>
        <div class="tabs">
            <ul>
            <li id="liSystem"><a id="atabSystem" class="selected" onclick="ShowTab('tabSystem');return false;" href="#tabSystem">core</a></li>            
            <li id="liDocument"><a id="atabDocument" onclick="ShowTab('tabDocument');return false;" href="#tabDocument">document</a></li>
            <%if (Model.ConfigurationSections.ContainsKey("workflow") && Model.ConfigurationSections["workflow"].Count > 0)
              { %>
                <li id="liWorkflow"><a id="atabWorkflow" onclick="ShowTab('tabWorklfow');return false;" href="#tabWorkflow">workflow</a></li>
            <%} %>
             <%if (Model.ConfigurationSections.ContainsKey("cms") && Model.ConfigurationSections["cms"].Count > 0){%>
            <li id="liCMS"><a id="atabCMS" onclick="ShowTab('tabCMS');return false;" href="#tabCMS">webmanager</a></li>            
            <%} %>  
            <li id="liMail"><a id="atabMail" onclick="ShowTab('tabMail');return false;" href="#tabCMS"><%= Html.Resource("Core, MailService")%></a></li>
            <li id="liMailOut"><a id="atabMailOut" onclick="ShowTab('tabMailOut');return false;" href="#tabCMS"><%= Html.Resource("Core, MailOutService")%></a></li>
            </ul>    
        </div>
        <div id="tabSystem" class="tab-content visible_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["network"]); %>
        </div>
        <div id="tabDocument" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["document"]); %>
        </div>   
        <%if (Model.ConfigurationSections.ContainsKey("workflow") && Model.ConfigurationSections["workflow"].Count > 0)
          { %>
        <div id="tabWorkflow" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["workflow"]); %>
        </div>  
        <%} %>
        <%if (Model.ConfigurationSections.ContainsKey("cms") && Model.ConfigurationSections["cms"].Count > 0)
          { %>
        <div id="tabCMS" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["cms"]); %>
        </div>
         <%} %>
        <div id="tabMail" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["mailservice"]); %>
        </div>
        <div id="tabMailOut" class="tab-content hidden_tabcontent">
            <% Html.RenderPartial("Entries", Model.ConfigurationSections["mailoutservice"]); %>
        </div>
                            
            
        <br />
        <%= Html.AntiForgeryToken() %>
        <%= Html.SubmitButton("SubmitButton", Html.Resource("Core, SaveConfig"))%>
        <%
    }%>
</asp:Content>
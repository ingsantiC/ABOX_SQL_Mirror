<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.EventFormViewModel>" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "ui.datepicker-es.js" }).Join().Compress().Render()%>

<%
    using (Html.BeginForm("Save", ViewContext.RouteData.GetRequiredString("controller"),new {itemId=Model.Item.Article}, FormMethod.Post,  new { id = "form" }))
    {%>
    <%= Html.CustomFieldTabs(null, Model.Item, false)%>
    
    <%=Html.Hidden("itemId",Model.Item.Article.Id.ToString()) %> 
    <%= Html.HiddenFor(x => x.Id) %>
    <%=Html.Hidden("code", Model.Item.Code) %>

    <div id="tabBasicData" class="tab-content">
     
    <table class="grid">
         <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Title", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">           
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = Model.Item.Title ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <br />
                    <%=Html.ValidationMessage("title")%>
                    <%=Html.ValidationMessage("code")%>    
                </td>
            </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Label(Model.Item, "Location", Html.Resource("News, Location")) %>:</td>            
            <td class="tcolumna2">
                <%=Html.TextBox("location", Model.Item.Location, new { size = "60", maxlength = "255" })%>
                <%=Html.ValidationMessage("location")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Label(Model.Item, "StartDate", Html.Resource("News, StartDate")) %> *:</td>            
            <td class="tcolumna2">
                <%= Html.DateTimePicker("startDate", Model.Item.StartDate == DateTime.MinValue || Model.Item.StartDate == null ? "" : Model.Item.StartDate.ToString(), new object())%>
                <%=Html.ValidationMessage("startDate")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Label(Model.Item, "EndDate", Html.Resource("News, EndDate")) %> *:</td>            
            <td class="tcolumna2">
                <%= Html.DateTimePicker("endDate", Model.Item.EndDate == DateTime.MinValue || Model.Item.EndDate == null ? "" : Model.Item.EndDate.ToString())%>
                <%=Html.ValidationMessage("endDate")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Label(Model.Item, "Contact", Html.Resource("News, ContactPerson")) %>:</td>            
            <td class="tcolumna2">
                <%= Html.TextBox("contact", Model.Item.Contact, new { size = "60", maxlength = "255" })%>
                <%=Html.ValidationMessage("contact")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Label(Model.Item, "Email", Html.Resource("Core, Email"))%>:</td>            
            <td class="tcolumna2">
                <%= Html.TextBox("email", Model.Item.Email, new { size = "60", maxlength = "255" })%>
                <%=Html.ValidationMessage("email")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%=Html.Label(Model.Item, "Schedule", Html.Resource("News, EventSchedule"))%>:</td>            
            <td class="tcolumna2">
                <%= Html.TextBox("schedule", Model.Item.Schedule, new { size = "60", maxlength = "255" })%>
                <%=Html.ValidationMessage("schedule")%>
            </td>
        </tr>
        <tr>
            <td class="tcolumna1"><%= Html.Label(Model.Item, "Description", Html.Resource("Core, Description"))%>:</td>
             <td class="tcolumna2">
                 <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>                       
                 <%= Html.ValidationMessage("description")%>
             </td>
        </tr> 
    </table>
    
    </div>
    
     <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("params", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit,"saveCloseMethod(\'" + Url.Action("List", "Events", new {itemId=Model.Item.Article.Id }) + "')")%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"))%>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Events", new {itemId= Model.Item.Article.Id }, null)%>
    </div>


<%} %>
</asp:Content>

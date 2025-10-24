<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.FolderTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
               Url.Content("~/Content/Javascript/PopupLib.js"))%>    
   <%    
       using (Html.BeginForm("Save", "FolderTypes", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
   {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core,BasicData") %></a></li></ul>
    </div>
    
    <% if (!Model.IsNew()){ %>
        <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>    
    <%} %>
    
    <div id="tabBasicData" class="tab-content">    
        <table class="grid">
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">           
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "name", value = Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                <td class="tcolumna2">           
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable"), new { size = 106 })%>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr> 
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner))
               { %>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "IsProtected", Html.Resource("Core, Protected"))%>:
                    </td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("isProtected", Model.Item.IsProtected) %>&nbsp;                  
                        <%= Html.HelpTooltip("IsProtectedHelp", 0)%>                        
                    </td>                
                </tr>
                <%} else {%>
                    <%= Html.Hidden("isProtected", Model.Item.IsProtected) %>
                <%} %>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "OrderChildrenByDate", Html.Resource("Document, OrderChildrenByDate")) %>
                </td>
                    <td class="tcolumna2">
                        <%= Html.CheckBox("orderChildrenByDate", Model.Item.OrderChildrenByDate) %>&nbsp;                  
                        <%= Html.HelpTooltip("OrderChildrenByDateHelp", 0)%>                        
                    </td>   
            </tr>   
            <tr>         
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SmallFilledFolderImage", Html.Resource("Document, SmallFilledFolderImage"))%>
                </td>
                <td class="tcolumna2">
                <%=Html.DrawTypeImageByData("smallFilledFolderImage", "FolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, FolderType.SmallFilledFolderImage, FolderType.DefaultSmallFilledFolderImageSource, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LargeFilledeFolderImage", Html.Resource("Document, LargeFilledFolderImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("largeFilledFolderImage", "FolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty,FolderType.LargeFilledFolderImage, FolderType.DefaultLargeFilledFolderImageSource, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SmallEmptyFolderImage", Html.Resource("Document, SmallEmptyFolderImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("smallEmptyFolderImage", "FolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty,FolderType.SmallEmptyFolderImage, FolderType.DefaultSmallEmptyFolderImageSource, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LargeEmptyFolderImage", Html.Resource("Document, LargeEmptyFolderImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("largeEmptyFolderImage", "FolderTypes", "DeleteTypeImage", "Document", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, FolderType.LargeEmptyFolderImage, FolderType.DefaultLargeEmptyFolderImageSource, "")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                <td class="tcolumna2">           
                    <%=Html.TextArea("description", Model.Item.Description ?? "", new { cols = "106", rows = "4" })%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "subfolderStructure", Html.Resource("Document, SubfolderStructure")) %>:
                    <%= Html.HelpTooltip("SubfolderStructureHelp", 0)%> 
                </td>
                <td class="tcolumna2">
                    <%= Html.CheckBox("automatismDocuments", Model.Item.FolderAutomatismDocuments) %>&nbsp; <% Response.Write(Html.Resource("Document, Documents")); %> &nbsp;
                    <%= Html.CheckBox("automatismCasefolders", Model.Item.FolderAutomatismCasefolders) %>&nbsp; <% Response.Write(Html.Resource("Document, Casefolders")); %>
                </td>   
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.Hidden("params", "") %>
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "FolderTypes", new { entity = Model.Item.Entity })))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>        
	    <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "FolderTypes")%>
    </div>       
<%} %>

</asp:Content>

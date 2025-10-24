<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<UserGroupFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Models.Membership"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Web.Controllers"%>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

 <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "ListFunctions.js" }).Join().Compress().Render()%>

    <%
    using (Html.BeginForm("Save", "UserGroups", FormMethod.Post, new {id="form"}))
    {%>
       
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core, BasicData")%></a></li></ul>
    </div>
    
    <div id="tabBasicData" class="tab-content">
        <%= Html.HiddenFor(x => x.Id) %>
        <input type="hidden" name="listUsers" id="listUsers" />
        <table class="grid">
            <tbody>
                <tr>
                    <td class="tcolumna1" style="width:100px" ><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:</td>
                    <td class="tcolumna2">            
                        <%=Html.TextBox("name", Model.Item.Name ?? "", new{size=106})%>
                        <%=Html.ValidationMessage("name")%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:</td>
                    <td class="tcolumna2">
                        <!--% if (!Model.IsNew())
                           { %>
                             <--%= Model.Item.Code %>
                             <--%= Html.Hidden("code", Model.Item.Code) %>
                        <!--% }else{ %-->
                             <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "UserGroups", new { oldCode = Model.Item.Code ?? ""}), new { size = 106 })%>
                             <%= Html.ValidationMessage("code")%>                                 
                        <!--% } %-->                
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1" ><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                    <td class="tcolumna2">
                        <%=Html.TextArea("description", Model.Item.Description,5,103,null)%>
                        <%=Html.ValidationMessage("description")%>
                    </td>
                </tr> 
                <tr>
                    <td class="tcolumna1" ><%=Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))%>:</td>
                    <td class="tcolumna2">
                        <%= Html.ModalPopup<User, Guid>("hUsers", Url.Action("ShowPopupUsers", "Users"), Html.Resource("Core, Users"), Model.Item.Users)%>
                    </td>
                </tr>
            </tbody>                                              
        </table>
    </div>         
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "UserGroups")))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"))%>
	    <%= Html.ActionLink<UserGroupsController>(x => x.List(null),Html.Resource("Core, Cancel")) %>
    </div>  
<%} %>

    <div id="PopupUsers" title="Users"></div>

   

</asp:Content>
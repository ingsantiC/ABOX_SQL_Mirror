<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>
<asp:Content ID="FolderLocationContent" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <%= Html.SmartBrowser("smartBrowser", Model.IsNew() || !ViewData.ModelState.IsValid ? Model.Item.Parent : Model.Item, true) %>
    </div>
    <%--<% Html.RenderPartial("Document", "FolderHeader", Model.Item); %>--%>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"), 
                    Url.Content("~/Content/Javascript/PopupLib.js"),
                    Url.Content("~/Content/Javascript/ListFunctions.js"),
                    Url.Content("~/Content/Javascript/TabFunctions.js"))%>
    <%
        using (Html.BeginForm("SaveMultipleAddContainer", "Containers", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <% var entityTypeParent = (Adapting.Archivo.Domain.ContainerType) Model.Item.Parent.EntityType;
        var entityTypeItem = (Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType;
    if(entityTypeItem.AllowsDocuments)
    {%>  <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, true) %>
   <% }%>
    
    <% if (!Model.IsNew())
         { %>
            <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
        <%} %> 

    <%= Html.Hidden("isEdit", false)%>
    <%= Html.Hidden("hSaveAndContinue") %>
    <%= Html.Hidden("isNew", Model.IsNew()? 1:0)%>
    <%= Html.Hidden("currentContainer",Model.Item.Parent!= null ? Model.Item.Parent.Id : Guid.Empty) %>
    <%= Html.Hidden("Container", Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty)%>
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
             <tr>
                <td class="tcolumna1" style="width:100px;">
				<%=Html.Label(Model.Item, "ContainerType", Html.Resource("Archivo, ContainerType")) %>:</td>

                <td>
                    <%= Model.Item.EntityType != null ?
                                            Model.Item.EntityType.Name.SingleString + Html.Hidden("ContainerType", Model.Item.EntityType.Id) + Html.Hidden("codeType", Model.Item.EntityType.Code) :
                                Html.DropDownList("containerType", new SelectList(Model.AllContainerTypes, "Id", "Name.SingleString",
                                                      Model.Item.EntityType == null
                                                          ? Guid.Empty
                                                          : Model.Item.EntityType.Id)).ToString() %>
                     
                </td>
            </tr>
            <%if (Model.Item.EntityType!=null && Model.Item.Parent.EntityType!=null)
            {
                var containerType = (Adapting.Archivo.Domain.ContainerType) Model.Item.EntityType;
                var containerTypeParent = (Adapting.Archivo.Domain.ContainerType)Model.Item.Parent.EntityType;
                if (containerType.AllowsDocuments)
                {
                    if (!containerTypeParent.AllowsDocuments)
                    {%>			
            <tr>
                <td class="tcolumna1" style="width: 215px;">
                    <%=Html.Resource("Core, Organization")%> *
                </td>
                <td class="tcolumna2">
                   
                   
                      <%=Html.ModalPopupWithUniqueResult<Organization, Guid>("hOrganizations",
                                                                           Url.Action("ShowPopupOrganizations",
                                                                                      "Organizations",
                                                                              new { area = "Network", SingleResult = true, labelName = "hOrganizations" }), "",
                                                                           Model.Item.Organizations, "900", "600"
                                                                           )%>   
                   
                    <%=Html.ValidationMessage("hOrganizations")%>
                  </td>
            </tr>
            <% }
                    
                }
           } %>
            
            
            <% if (Model.Item.Parent != null || Model.IsNew())
               { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Archivo, Parent")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ImageActionLink(Html.ContainerSmallImage(Model.Item.Parent).ToString(), string.Empty, "Explore", "Containers", Model.ContainerHierarchy, Model.Item.Parent != null ? new { Id = Model.Item.Parent.Id, area = "Archivo" } : new { Id = Model.Item.Id, area = "Archivo" })%>
                    <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hContainerId", Url.Action("ShowPopupContainerSelection", "Containers", new { id = Model.Item.Parent.Id, newMode = Model.IsNew() ? true : false }), "Selección de carpeta padre", Model.Item.Parent, "250", "400")%>
                    <%= Html.ValidationMessage("parentContainer") %>
                    <%= Html.ValidationMessage("hContainerId")%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "capacity", Html.Resource("Archivo, Cantidad")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("capacity", Model.Capacity)%>
                    <%=Html.ValidationMessage("capacity")%>
                </td>
            </tr>

             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "prefix", Html.Resource("Archivo, PrefixName"))%>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("prefix", Model.Prefix)%>
                    <%=Html.ValidationMessage("prefix")%>
                     <%=Html.HelpTooltip("prefix", 0, true, "prefijo", Html.Resource("Archivo, Prefix"))%>
                    
                </td>
               
            </tr>


             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "firstCode", Html.Resource("Document, Code"))%>*:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("code", Model.PrefixCode, new {disabled = true}) %>
                     <%=Html.HelpTooltip("firstCode", 0, true, "codigo", Html.Resource("Archivo, FirstCode"))%>
                </td>
              </tr>

              <%--<tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, Separador") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.TextBox("separador", "")%>
                    <%=Html.ValidationMessage("separador")%>
                     <%=Html.HelpTooltip("separador", 0, true, "separa", Html.Resource("Archivo, SimboloSeparador"))%>
                </td>
            </tr>--%>

            <%-- <tr>
                 <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "prefix", Html.Resource("Archivo, Digits"))%>:
                </td>
                <td class="tcolumna2">
                  <%=Html.DropDownList("numdigito", new SelectList(Model.Digitos, "Key", "Value"))%>
                </td>
            </tr>--%>
            
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:
                </td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description, new{cols=103})%>
                    <%=Html.ValidationMessage("description")%>
                </td>
            </tr>
        </table>
        <br />
    </div>
    <%= Html.CustomFields(Model.Item.EntityType, Model.Item, true)%>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
               <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("Explore", "Containers", new { Id = Model.Id })))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>        
         <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), "Explore", "Containers", new { Id = Model.Item.Parent != null ? Model.Item.Parent.Code : string.Empty }, new { })%>
        
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta">
    </div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta">
    </div>
</asp:Content>

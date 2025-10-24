<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Archivo.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ContainerTypeFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 <%= Html.AddScript(Url.Content("~/Content/Javascript/EditFunctions.js"),
               Url.Content("~/Content/Javascript/PopupLib.js"),
               Url.Content("~/Content/Javascript/ContainersFunctions.js"))%>    
   <%    
       using (Html.BeginForm("Save", "ContainerTypes", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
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
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code"))%>:</td>
                <td class="tcolumna2">
                   <% if (!Model.Item.Code.Equals("RootContainerType"))
                       {%>
                    <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "ContainerTypes", new { oldCode = Model.Item.Code ?? string.Empty, actualId = Model.Item.Id }))%>
                    <%=Html.ValidationMessage("code")%>
                   <%} 
                    else
                       {%>
                        <%= Model.Item.Code %>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <%}%>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "CapacityContainer", Html.Resource("Archivo, CapacityContainer"))%>:</td>
                <td class="tcolumna2">           
                   <%=Html.TextBox("capacityContainer", Model.Item.CapacityContainer)%>
                    <%=Html.ValidationMessage("capacityContainer")%>
                </td>
            </tr> 
    
             <tr>                 
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "LinearMeters", Html.Resource("Medida en metros lineales (M/L)"))%>:
                    </td>
                    <td class="tcolumna2">
                        <%=Html.CheckBox("LinearMeters", Model.Item.LinearMeters, new{})%>  
                         <%= Html.HelpTooltip("LinearMeters", 0)%>  
                    </td> 
             
                                 
             </tr> 
 
             <tr>                 
                    <td class="tcolumna1">
                        <%=Html.Label(Model.Item, "AllowsDocument", Html.Resource("Archivo, AllowsDocuments"))%>:
                    </td>
                <% if (Model.IsNew()){ %>
                        <td class="tcolumna2">
                            <%= Html.CheckBox("AllowsDocument", Model.Item.AllowsDocuments, new{onchange="activarCantDocumentos(this)"})%>                  
                            <%= Html.HelpTooltip("AllowsDocument", 0)%>                       
                        </td>      
                    <%}else
                    {%>
                        <td class="tcolumna2">
                            <%=Html.CheckBox("AllowsDocument", Model.Item.AllowsDocuments, new { disabled = true })%>                  
                               
                        </td> 
                            
                    <%}%> 
                                 
             </tr>         
                <tr>
              <td class="tcolumna1"><%=Html.Label(Model.Item, "CapacityDocument", Html.Resource("Archivo, CapacityDocument"))%>:</td>
                <td class="tcolumna2">           
                   <%if (!Model.Item.AllowsDocuments)
                     {%>
                   <%=Html.TextBox("capacityDocument", Model.Item.CapacityDocument, new { disabled = true })%>
                   <% }
                     else
                    { %>
                      <%=Html.TextBox("capacityDocument", Model.Item.CapacityDocument)%>
                      <%=Html.ValidationMessage("capacityDocument")%>
                    <% } %>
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
                    <%=Html.Label(Model.Item, "SmallFilledContainerImage", Html.Resource("Archivo, SmallFilledContainerImage"))%>
                </td>
                <td class="tcolumna2">
                <%=Html.DrawTypeImageByData("smallFilledContainerImage", "ContainerTypes", "DeleteTypeImage", "Archivo", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage, Adapting.Archivo.Domain.ContainerType.DefaultSmallFilledContainerImageSource, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LargeFilledeContainerImage", Html.Resource("Archivo, LargeFilledContainerImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("largeFilledContainerImage", "ContainerTypes", "DeleteTypeImage", "Archivo", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Adapting.Archivo.Domain.ContainerType.LargeFilledContainerImage, Adapting.Archivo.Domain.ContainerType.DefaultLargeFilledContainerImageSource, string.Empty)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "SmallEmptyContainerImage", Html.Resource("Archivo, SmallEmptyContainerImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("smallEmptyContainerImage", "ContainerTypes", "DeleteTypeImage", "Archivo", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Adapting.Archivo.Domain.ContainerType.SmallEmptyContainerImage, Adapting.Archivo.Domain.ContainerType.DefaultSmallEmptyContainerImageSource, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LargeEmptyContainerImage", Html.Resource("Archivo, LargeEmptyContainerImage"))%>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawTypeImageByData("largeEmptyContainerImage", "ContainerTypes", "DeleteTypeImage", "Archivo", (Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, Adapting.Archivo.Domain.ContainerType.LargeEmptyContainerImage, Adapting.Archivo.Domain.ContainerType.DefaultLargeEmptyContainerImageSource, "")%>
                </td>
            </tr>
        </table>
    </div>
    <div id="Caccionesficha">
        <%= Html.Hidden("params", "") %>
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "")%>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", "ContainerTypes", new { entity = Model.Item.Entity })))%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>        
	    <%= Html.ActionLink(Html.Resource("Core,Cancel"),"List","ContainerTypes")%>



                                                                                                                
    </div>       
<%} %>

</asp:Content>

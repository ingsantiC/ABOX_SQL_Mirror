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
    <script type="text/javascript">

        function updateSignatura(code) {
            $.ajax({
                url: AppConfig.baseUrl + 'Archivo/Containers/IsCodeAvailable',
                type: 'post',
                dataType: 'json',
                data: 'code=' + code + '&oldCode=' + $("#codeOld").val(),
                success: function (data) {
                    if (!data[0]) {
                        $("#code").removeClass("input-validation-error");
                        $("#errorMsg").remove();
                        $("#code").addClass("input-validation-error");
                        var errorCode = "<span class=\"field-validation-error\" id=\"errorMsg\" >Código no válido</span>";
                        $(errorCode).insertAfter("#code");
                        $('#signatura>label').text(data[1]);
                    }
                    else {
                        $("#code").removeClass("input-validation-error");
                        $("#errorMsg").remove();
                        var signatura = $('#signatura>label').text();
                        var oldString = signatura.substring(signatura.lastIndexOf(">") + 1);

                        if (oldString != "") {
                            signatura = signatura.replace(oldString, code);
                        }
                        else {
                            signatura = code;
                        }

                        $('#signatura>label').text(signatura);
                    }
                }
            });
        }

        $(document).ready(function () {

            var MasterListTypeofBox =  <%=Model.Item.SelectBox%>;

            $("#MasterListTypeofBox option[value='" + MasterListTypeofBox + "']").attr("selected", true);
           

        });
    </script>
         <!--Add-->
   <!--Generar etiquetas-->
    <%if(!Model.IsNew())
      {%>
    <%--<%=Html.DrawPopupLabelOptions("popupLabelMetadataOptions", "javaScript:fCreateLabelForMetadata();",
                                                  "function(){$('#popupLabelMetadataOptions').dialog('close');}", true,
                                                  true)%>--%>
    <%=Html.Hidden("orgId")%>
     <%=Html.Hidden("code", Model.Item.Code)%>
     <% } %>
    <!--EndAdd-->
    <%
        using (Html.BeginForm("Save", "Containers", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>
    <%= Html.HiddenFor(x => x.Id) %>
    <%if (Model.Item.Parent != null)
      { %>
    <% var entityTypeParent = (Adapting.Archivo.Domain.ContainerType)Model.Item.Parent.EntityType;
       var entityTypeItem = (Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType;
       //var entityTypeItem = (Adapting.Archivo.Domain.ContainerType)Model.EntityType;
       //if ((Model.IsNew() && !entityTypeParent.AllowsDocuments && entityTypeItem.AllowsDocuments)  || (!Model.IsNew() && entityTypeItem.AllowsDocuments))
       if (entityTypeItem.AllowsDocuments)
           {%>
                <%= Html.CustomFieldTabs(Model.Item.EntityType, Model.Item, true) %>
        <% }%>
    <% } %>
    
    <%if (!Model.IsNew())
      { %>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <%} %>
    <%= Html.Hidden("hSaveAndContinue") %>
     <%= Html.Hidden("isEdit", true)%>
    <%= Html.Hidden("isNew", Model.IsNew()? 1:0)%>
    <%= Html.Hidden("currentContainer",Model.Item.Parent!= null ? Model.Item.Parent.Id : Guid.Empty) %>
    <%=Html.Hidden("Container",Model.Item.Id) %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <%if (Model.Item.Parent != null)
              { %>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Label(Model.Item, "ContainerType", Html.Resource("Archivo, ContainerType")) %>:
                </td>
                <td>
                  <%if (Model.Item.EntityType != null)
{ %>
                    <%=Html.ShowImageByEntity(Model.Item.EntityType.Id.ToString(),
                                              Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage,
                                              FileRepository.ImageTypeRepository,
                                              Adapting.Archivo.Domain.ContainerType.
                                                  DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)%>   
                  <% } %>
                     <%= Model.Item.EntityType != null ?
                               
                                Model.Item.EntityType.Name.SingleString + Html.Hidden("ContainerType", Model.Item.EntityType.Id) + Html.Hidden("codeType", Model.Item.EntityType.Code) :
                                Html.DropDownList("containerType", new SelectList(Model.AllContainerTypes, "Id", "Name.SingleString",
                                                      Model.Item.EntityType == null
                                                          ? Guid.Empty
                                                          : Model.Item.EntityType.Id)).ToString() %>
                </td>
            </tr>
            <%if (Model.Item.EntityType != null && Model.Item.Parent.EntityType != null)
              {
                  var containerType = (Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType;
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
                    <%if (Model.Item.Documents.Count == 0)
                      {%>
                    <%--  <%=Html.ModalPopupWithUniqueResult<Organization, Guid>("hOrganizations",
                                                                           Url.Action("ShowPopupOrganizations",
                                                                                      "Organizations",
                                                                                                          new { area = "Network", SingleResult = true, labelName = "hOrganizations" }), "",
                                                                           Model.Item.Organization, "900", "600"
                                                                           )%>      --%>
                    <%=Html.ModalPopup<Organization, Guid>("hOrganizations",
                                                                                     Url.Action("ShowPopupOrganizations", "Organizations", new
                                                                                     {
                                                                                         area = "Network",
                                                                                         singleResult = true,
                                                                                         labelName = "hOrganizations"
                                                                                        
                                                                                     }),
                                                              Html.Resource("Core, organizations"),
                                                              Model.Item.Organizations != null
                                                                  ? new List<Organization> { Model.Item.Organizations }
                                                                  : new List<Organization>())%>
                    <% }
                      else
                      { %>
                    <%=Html.Label(Model.Item.Organizations.Name)%>
                    <%=Html.Hidden("hOrganizations",Model.Item.Organizations.Id)%>
                    <%}%>
                    <%=Html.ValidationMessage("hOrganizations")%>
                </td>
            </tr>
            <%}
                    else
                    {
                        Html.Hidden("hOrganization", Model.Item.Parent.Organizations.Id);
                    }
                }
            } %>
            <% }
              else
              {%>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Archivo, ContainerType")%>:
                </td>
                <td>
                          
                    <%=Html.ActionLink(Model.Item.EntityType.Name.ToString(),
                                       "../../Archivo/ContainerTypes/Show/" + Model.Item.EntityType.Code)%>
                    <%=Html.Hidden("codeType", Model.Item.EntityType.Code)%>
                </td>
            </tr>
            <%}%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Title", Html.Resource("Core, Name")) %>:
                </td>
                <td class="tcolumna2">
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "title", value = Model.Item.Title ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <br />
                    <%=Html.ValidationMessage("title")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code")) %>:
                </td>
               <%-- <td class="tcolumna2">
                    <%= Html.Hidden("codeOld", Model.Item.Code) %>
                    <% if (Model.Item.Code != Container.InboxCode && Model.Item.Code != Container.RootCode)
                       {%>
                    <%=Html.TextBox("code", Model.Item.Code, new { onchange = "javaScript:updateSignatura(this.value)" })%>
                    <%--Url.Action("IsCodeAvailable", "Containers", new {oldCode = Model.Item.Code ?? string.Empty }), --%>
                   <%-- <%=Html.ValidationMessage("code")%>
                    <%}
                       else
                       {%>
                    <%= Model.Item.Code %>
                    <%= Html.Hidden("code", Model.Item.Code) %>
                    <%} %>
                </td>--%>
                <td class="tcolumna2">           
                   <%-- <% if (Model.IsNew())
                       { %>--%>
                        <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailableWithId", "Containers", new { code = Model.Item.Code ?? "", idActual = Model.Item.Id }))%>                        
                    <%--<%}else{ %>
                        <%= Model.Item.Code %>
                        <%= Html.Hidden("code", Model.Item.Code) %>
                    <%} %>--%>
                    <%= Html.Hidden("generatedCode", Model.Item.Code) %>
                    <%=Html.ValidationMessage("code")%>
                </td>
            </tr>
            <% if (Model.Item.Parent != null || Model.IsNew())
               { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Archivo, Parent")%>
                </td>
                <td class="tcolumna2" id="parent">
                   <%=Html.ShowImageByEntity(Model.Item.Parent.EntityType.Id.ToString(),
                                             Adapting.Archivo.Domain.ContainerType.SmallFilledContainerImage,
                                             FileRepository.ImageTypeRepository,
                                             Adapting.Archivo.Domain.ContainerType.
                                                 DefaultSmallFilledContainerImageSource, string.Empty, string.Empty)%>         
                    <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hContainerId", Url.Action("ShowPopupContainerSelection", "Containers", new { id = Model.Item.Parent.Id, newMode = Model.IsNew() }), "Selección de carpeta padre", Model.Item.Parent, "800", "500")%>
                    <%= Html.ValidationMessage("hContainerId")%>
                </td>
            </tr>
            <%} %>
            <%if (Model.Item.Parent != null)
              { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, RutaContainer") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.DrawContainerInheritance((Model.Item != null) ? Model.Item.Parent : null, "Containers")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Archivo, SignaturaTopografica") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.GetSignaturaTopografica(Model.Item)%>
                </td>
            </tr>
            <% } %>
             <%if (!Model.IsNew())
            {%>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, DateCreated")%>:
                    </td>
                    <td class="tcolumna2">
                        <%=Model.Item.DateCreated.ToLocalTime()%>
                    </td>
                </tr>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Core, DateModified")%>:
                    </td>
                    <td class="tcolumna2">
                        <%=Model.Item.DateModified.ToLocalTime()%>
                    </td>
                </tr>
            <% } %>

            <%if (((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).Name.SingleString == "Caja")
              {%>
            <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Tipo de caja")%>:
                    </td>
                    <td class="tcolumna2">
                            <%=Html.DropDownList("MasterListTypeofBox", Model.TypeBox ,new { @class="form-control"})%> 
                    </td>
                </tr>

            <% } %>
        
            <%if (((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).Name.SingleString.ToLower() != "caja" && ((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).LinearMeters)
                {%>
                <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Capacidad")%>:
                    </td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("capacityML", Model.Item.CapacityML)%>
                    </td>
                </tr>
                     
             <% } %>

            <%else if (((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).Name.SingleString.ToLower() != "caja" && !((Adapting.Archivo.Domain.ContainerType)Model.Item.EntityType).LinearMeters)
                {%>
             <tr>
                    <td class="tcolumna1">
                        <%=Html.Resource("Capacidad")%>:
                    </td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("capacityElem", Model.Item.CapacityElem)%>
                    </td>
                </tr>

             <% } %>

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
       
         <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"), new { onclick = "$(this).attr(\'disabled\', true);$(\"#hSaveAndContinue\").val(\"true\");$(\"#form\").submit()" })%>
       
       <%-- <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>--%>
        <%= Html.ActionLink(Html.Resource("Core,BackTo", Html.Resource("Document, Browser").ToLower()), "Explore", "Containers", new { Id = Model.Item.Parent != null ? Model.Item.Parent.Code : string.Empty }, new { })%>
    </div>
    <%} %>
    <div id="PopupFolderSelection" title="Seleccione una carpeta">
    </div>
    <div id="PopupFolderCopySelection" title="Seleccione una carpeta">
    </div>
</asp:Content>

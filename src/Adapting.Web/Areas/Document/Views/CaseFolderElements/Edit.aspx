<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderElementFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Metadata"%>
<%@ Import Namespace="Adapting.Common.Interfaces" %>

<asp:Content ContentPlaceHolderID="MainContent" ID="CaseFolderElementEditContent" runat="server">
 <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js"}).Join().Compress().Render()%>
    <script type="text/javascript">
        $(document).ready(function () {

            $("#compulsory").on('click', function () {
                if ($("#noCardinality").prop('checked')) {
                    alert("El hueco no puede ser obligatorio porque la cardinalidad esta definida sin límite.");
                    $(this).prop('checked', false);
                }
            });

            $("#noCardinality").on('click', function () {
                if ($("#compulsory").prop('checked')) {
                    alert("La cardinalidad no puede ser sin límite porque el hueco es obligatorio.");
                    $(this).prop('checked', false);
                } else {
                    $("#cardinality").prop('disabled', $(this).prop('checked'));
                }
            });

            $("#form").submit(function (event) {
                if ($("#noCardinality").prop('checked') && $("#compulsory").prop('checked')) {
                    alert("El hueco no puede ser obligatorio y a su vez sin límite en la cardinalidad");
                    $("#saveCloseButton").prop('disabled', false);
                    $("#saveButton").prop('disabled', false);
                    return false;
                }
                if ($("#cardinality").val() === '0') {
                    alert("La cardinalidad no puede ser 0");
                    $("#saveCloseButton").prop('disabled', false);
                    $("#saveButton").prop('disabled', false);
                    return false;
                }
                if ($("#noCardinality").prop('checked')) {
                    $("#cardinality").val("0");
                }
                return;
            });
        });
    </script>
<%
    using (Html.BeginForm("Save", "CaseFolderElements", FormMethod.Post, new { id = "form", name = "form", enctype = "multipart/form-data" }))
    {%>
    
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("position", Model.Item.Position) %>
    <%= Html.Hidden("caseFolderType",Model.Item.CaseFolderType.Id)%>
    <%= Html.Hidden("casefolderElementEdit",true)%>
    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core, BasicDates") %></a></li></ul>
    </div>
    
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "DocumentType", Html.Resource("Document, DocumentType"))%>:</td>
                <td class="tcolumna2">                   
                   <%=Html.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId", Url.Action("ShowPopupDocumentTypeSelection", "DocumentTypes"), Html.Resource("Core, SelectType"), Model.Item.DocumentType, "720", "500")%>
                   <%=Html.ValidationMessage("DocumentType")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">
                    <%=Html.TextBox("name", Model.Item.Name)%>
                    <%=Html.ValidationMessage("name")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code"))%>:</td>
                <td class="tcolumna2">
                    <%if (Model.IsCodeEditable)
                      {%>
                            <%=Html.UniqueCodeTextbox("code", Model.Item.Code,
                                                 Url.Action("IsCodeAvailable", "CaseFolderElements",
                                                            new {oldCode = Model.Item.Code ?? ""}))%>
                            <%=Html.ValidationMessage("code")%>
                        <%}
                        else
                      {%>
                            <%=Model.Item.Code%>
                            <%=Html.Hidden("code", Model.Item.Code)%>
                      <%}%>
                </td>
            </tr>
           <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Cardinality", Html.Resource("Core, Cardinality"))%>:</td>
                <td class="tcolumna2">
                    <%=Html.TextBox("cardinality", Model.Item.Cardinality == 0 ? "" : Model.Item.Cardinality.ToString(), Model.Item.Cardinality == 0 ? new { disabled = ""} : null)%>
                    <%=Html.CheckBox("noCardinality", Model.Item.Cardinality == 0)%>
                    Sin limite
                    <%=Html.ValidationMessage("cardinality")%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Mandatory", Html.Resource("Core, Compulsory"))%>:</td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("compulsory", Model.Item.Mandatory)%>        
                </td>
            </tr>
             <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Prerequisite", Html.Resource("Core, Prerequisite"))%>:</td>
                <td class="tcolumna2">
                    <%= Html.DropDownList("prerequisite", Model.CaseFolderElements, "Seleccione un elemento...") %>
                    <%= Html.HelpTooltip("CaseFolderElementPrerequisite", 0)%> 
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                <td class="tcolumna2">
                    <%=Html.TextArea("description", Model.Item.Description, new{cols=103})%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, WithoutCreationPermission") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<IEntity<Guid>, Guid>("hHiddenRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new { labelName = "hHiddenRoles", area = "Network" }), Html.Resource("Core, roles"), Model.Id == 0 ? new List<IEntity<Guid>>() : Model.Item.HideRoles, true)%>
                </td>
            </tr>
        </table>
    </div>    
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", new { CaseFolderTypeId = Model.Item.CaseFolderType.Id })), new { id = "saveCloseButton"})%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
	    <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", new { CaseFolderTypeId = Model.Item.CaseFolderType.Id})%>
    </div>
    <%
    }%>


</asp:Content>
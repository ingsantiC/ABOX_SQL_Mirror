<%@ Import Namespace="Adapting.Common.Interfaces" %>
<%@ Import Namespace="Adapting.Common.Culture" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Controllers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>

<asp:Content ContentPlaceHolderID="Head" ID="ContentHead" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"),
                Url.Content("~/Content/Javascript/ui.datepicker-es.js"),
                Url.Content("~/Content/Javascript/FieldsFunctions.js"),
                Url.Content("~/Content/Javascript/EditFunctions.js"),
                Url.Content("~/Content/Javascript/PopupLib.js"))%>
    <%= Html.AddScript("~/Content/Javascript/jquery.bgiframe.min.js") %>
    <script type="text/javascript">

        $(document).ready(function () {

            $("#fieldType").change(ChangeFieldFormat);

        });

        function ChangeFieldFormat(e) {
            var value = $(this).val();

            if (value != "") {
                $('#form').attr('action', '<%=Url.Action("ChangeFieldFormat") %>');
                $("#form").submit();
            }

        }

    </script>
    <script type="text/javascript">
        $(document).ready(function () {

            var Levelconfidentiality =  <%=Model.Item.LevelConfidentiality%>;

            console.log(Levelconfidentiality);
            $("#LevelConfidentiality option[value='" + Levelconfidentiality + "']").attr("selected", true);
            console.log(typeof (Levelconfidentiality));

        });

    </script>
</asp:Content>
<asp:Content ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm(Model.FormAction, ViewContext.RouteData.GetRequiredString("controller"), new { entity = Model.EntityName, type = Model.EntityType, sortable = Model.Sortable }, FormMethod.Post, new { id = "form", enctype = "multipart/form-data" }))
        {   
    %>
    <%= Html.CustomFieldTabs(null, null, false)%>
    <%//= Html.Hidden("entity", Model.EntityName) %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Schema") %>
                </td>
                <td class="tcolumna2">
                <%= Html.Hidden("schemaId",Model.Item.Schema.Id) %>
                    <%= Model.Item.Schema.Name.SingleString %>
                </td>
        </tr>
            <tr>
                <td class="tcolumna1">
                    <strong>
                        <%=Html.Label(Model.Item, "Format", Html.Resource("Core, Format")) %></strong>
                </td>
                <td class="tcolumna2">
                    <% if (Model.Item.Id == 0)
                       {%>
                        <%=Html.DropDownList("fieldType", Model.FieldTypes, Html.Resource("Core, SelectEntity", Html.Resource("Core, Format").ToLower()))%>
                        <%=Html.ValidationMessage("fieldType")%>
                    <%
                        }
                        else
                        {
                            %>
                            <%= Html.Resource("Core, " + Model.Item.Type) %>
                            <%= Html.Hidden("fieldType", Model.Item.Type)%>
                            <%
                        }%>
            </td>
        </tr>
        <tr>
                <td class="tcolumna1" style="width: 100px;">
                <%=Html.Label(Model.Item,"Code",Html.Resource("Core, Code")) %>
            </td>
            <td class="tcolumna2">           
                    <%if (Model.IsCodeEditable)
                    { %>
                        <%=Html.UniqueCodeTextbox("code", Model.Item.Code ?? "", Url.Action("IsCodeAvaliable", "Fields", new{}))%>
                        <%=Html.ValidationMessage("code")%>
                    <%}
                    else
                    {%>
                        <%=Model.Item.Code%>
                        <%=Html.Hidden("code", Model.Item.Code)%>
                    <%}%>
                </td>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>
                </td>
                <td class="tcolumna2">
                    <% Html.RenderAction<DialogsController>(x => x.CreateLocalizationPopup("name", Model.Item.Name ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), Model.Cultures, false)); %>
                    <br />
                    <%=Html.ValidationMessage("name") %>
                </td>
            </tr>
             <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Description", Html.Resource("Core, FieldHelp"))%>
                        <%= Html.HelpTooltip(Html.Resource("Core, HelpFieldHelp"), 0, false,"helpFieldHelp",Html.Resource("Core, HelpFieldHelp"))%>
                    </td>
                    <td class="tcolumna2">
                        <%= Html.LocalizedContent("description", Model.Item.Description, Model.Cultures)%>                       
                        <%= Html.ValidationMessage("description")%>
                    </td>
            </tr> 
            <%if (Model.IsSearchable)
              {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Searcheable", Html.Resource("Core, Searchable")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("searchable", Model.Item.Searchable)%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Compulsory", Html.Resource("Core, Compulsory")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("compulsory", Model.Item.Compulsory)%>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Featured", Html.Resource("Core, Featured")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("featured", Model.Item.Featured)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Compressible", Html.Resource("Core, Compressible")) %>
                </td>
                <td class="tcolumna2">
                    <%=Html.CheckBox("compressible", Model.Item.Compressible)%>
                </td>
            </tr>
           
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Visible") %>
                </td>
                <td class="tcolumna2">
                   <%=Html.ModalPopup<IEntity<Guid>, Guid>("hViewRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new { labelName = "hViewRoles" }), Html.Resource("Core, roles"), Model.Id == 0 ? new List<IEntity<Guid>>(){Model.AllRole} : Model.Item.ViewRoles, true)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Editable") %>
                </td>
                <td class="tcolumna2">
                    <%=Html.ModalPopup<IEntity<Guid>, Guid>("hEditRoles", Url.Action("ShowPopupRolesPermissions", "Roles", new { labelName = "hEditRoles" }), Html.Resource("Core, roles"), Model.Id == 0 ? new List<IEntity<Guid>>() { Model.AllRole } : Model.Item.EditRoles, true)%>
                   <br />
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "LevelConfidentiality", Html.Resource("Core, LevelConfidentiality"))%>
                </td>
                <td class="tcolumna2">
                        <% var ListOptions=CustomFieldExtensions.ConfidentialityType(); %>
                    <%=Html.DropDownList("LevelConfidentiality", ListOptions,new { @class="form-control"})%> 
                 </td> 
            </tr>
            
        </table>
        <% Html.RenderPartial(Model.Item.Type + "Field", Model); %>
    </div>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "")%>
        <%= Html.Hidden("accept",Html.Resource("Core, Accept")) %>
        <%= Html.Hidden("cancel",Html.Resource("Core, Cancel")) %>
        <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit,
                                      string.Format("javaScript:saveCloseMethod({0});",
                                                    Model.CurrentSchema != null
                                                        ?
                                                            "'" +
                                                                  Url.Action("List", new { schemaId = Model.CurrentSchema.Id, entity = Model.EntityName, type = Model.EntityType, sortable = Model.Sortable }) +
                                                            "'"
                                                        :
                                                            "'" + Url.Action("List") + "?schemaId=" + "'" + " + $(\'#schemaId\').val() + '&entity=" + Model.EntityName + "&sortable=" + Model.Sortable + "&type=" + Model.EntityType + "'"))
                                                       %>
            <%=Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue"))%>
            <%=Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Fields",
                            new { schemaId = Model.Item.Schema.Id, entity = Model.EntityName, type = Model.EntityType, sortable = Model.Sortable }, null)%>
    </div>
    <%} %>
</asp:Content>

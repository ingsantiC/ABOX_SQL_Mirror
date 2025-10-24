<%@ Import Namespace="Adapting.Network.Controllers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>


<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationFormViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js","ListFunctions.js","TabFunctions.js"}).Join().Compress().Render()%>

     
    <% using (Html.BeginForm("Save", "Organizations", FormMethod.Post, new { id = "form", enctype = "multipart/form-data" }))
    {%>
    <%= Html.HiddenFor(x => x.Id) %>
    <%= Html.Hidden("content", Model.Item.Content) %>
    <%= Html.CustomFieldTabs(Model.Item.OrganizationType, Model.Item.Content, true)%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
                <%if (Model.OrganizationTypes.Count > 0 && GlobalSettings.Current.HasOrganizationTypes)
                  { %>
                    <tr>
                        <td class="tcolumna1" style="width: 100px;">
                            <%=Html.Label(Model.Item, "OrganizationType", Html.Resource("Core, organizationType"))%>
                        </td>
                       <td class="tcolumna2">
                        <% if (Model.Item.OrganizationType == null) { %>
                            <%= Html.Hidden("parentId",Model.Item.Parent != null ? Model.Item.Parent.Id : Guid.Empty)%>
                            <%= Html.DropDownList("organizationType", 
                                new SelectList(Model.OrganizationTypes, "Id", "Name.SingleString", Model.Item.OrganizationType == null ? "" : Model.Item.OrganizationType.Id.ToString()), Html.Resource("Core, SelectEntity", Html.Resource("Core, Type").ToLower()),
                                                        new { onchange = string.Format("ChangeType(this.id,'{0}');", Url.Action("ChangeOrganizationType")) })%>
                            <%= Html.ValidationMessage("organizationType")%>
                    
                        <% } else { %>
                            <%= Model.Item.OrganizationType.Name.SingleString %>
                            <%= Html.Hidden("organizationType", Model.Item.OrganizationType.Id) %>
                        <% } %>
                        </td>         
                    </tr>
                <%}
                  else // Si solo hay un tipo, no lo mostramos
                  { %>
                <%= Html.Hidden("organizationType", Model.OrganizationTypes[0].Id) %>
                <% }

                if (Model.Item.OrganizationType != null)
                {%>
                    <tr>
                        <td class="tcolumna1" style="width: 100px;">
                            <%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name"))%>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("name", Model.Item.Name, new { size = 106 })%>
                            <%=Html.ValidationMessage("name")%>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code"))%>:</td>
                         <td class="tcolumna2" id="ContentCodeOrgan">           
                            <%if (Model.IsCodeEditable)
                            { %>
                                <%=Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Organizations", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>
                                <%=Html.ValidationMessage("code")%>
                            <%}
                            else
                            {%>
                                <a id='OrgCode' href="#" onclick ="CalculeCode()"><%=Model.Item.Code%></a>
                                <%=Html.Hidden("code", Model.Item.Code)%>

                            <%}%>
                             <%= Html.Hidden("generatedCode", Model.Item.Code) %>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna1">
                            <%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description"))%>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextArea("description", Model.Item.Description, new { cols = 103 })%>
                            <%=Html.ValidationMessage("description")%>
                        </td>
                    </tr>

                    <tr>
                        <td class="tcolumna1">
                            <%=Html.Label(Model.Item, "Enabled", Html.Resource("Core, State"))%>
                        </td>
                        <td class="tcolumna2">
                            <%=Html.CheckBox("enabled", Model.IsNew() || Model.Item.Enabled)%>
                            <%=Html.Resource("Core, Active")%>
                            <%=Html.ValidationMessage("enabled")%>
                        </td>
                    </tr>

                    <%if (Model.OrganizationGroups.Count > 0 && GlobalSettings.Current.HasOrganizationGroups)
                    {%>
                        <tr>
                            <td class="tcolumna1">
                                <%=Html.Resource("Core, OrganizationGroups")%>:
                            </td>
                            <td class="tcolumna2">
                                <%=Html.ValidationMessage("organizationGroups")%><br />
                                <%= Html.CheckBoxList("organizationGroups", Model.OrganizationGroups, Model.Item.OrganizationGroups)%>
                            </td>
                        </tr>
                    <%}%>
                    <tr>
                        <td class="tcolumna1">
                            <%=Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))%>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.ModalPopup<User, Guid>("hUsers", Url.Action("ShowPopupUsers", "Users",new {labelName = "hUsers" }), Html.Resource("Core, users"), Model.Item.Users, DialogTypeResult.Count)%>
                        </td>
                    </tr>
                     <% if (GlobalSettings.Current.HasOrganizationsHierarchy && Model.RootOrganization != Model.Item)
                        { %>
                            <tr>
                                <td class="tcolumna1">
                                    <%= Html.Resource("Core, ParentOrganization")%>
                                </td>
                                <td class="tcolumna2">                    
                                    <%--<%=Html.ModalPopupWithUniqueResult<Organization, Guid>("parentId", Url.Action("ShowPopupOrganizationSelection", "Organizations", new { selectedId = Model.Item.Id }), "Selección de organización", Model.Item.Parent ?? Model.RootOrganization, "250", "400")%>--%>                    
                                    <%=Html.ModalPopup<Organization, Guid>("parentId", Url.Action("ShowPopupOrganizations", "Organizations", new { area = "Network", singleResult = true, labelName="parentId" }),
                                    Html.Resource("Core, organizations"), new List<Organization> { Model.Item.Parent ?? Model.RootOrganization })%>
                                    <!--Html.Resource("Core, organizations"), Model.Item!=null?new List<Organization>{ Model.Item }:new List<Organization>())%-->
                                    <%=Html.ValidationMessage("parentId")%>
                                </td>
                            </tr>
                        <%}

                }%>

               
        </table>
    </div>
    <% // Mostramos los campos variables %>
    <%= Html.CustomFields(Model.Item.OrganizationType, Model.Item.Content, true)%>
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("selectedTab", Model.SelectedTab)%>
        <%if (!Model.HiddenSave)
          {%>
              <%= Html.Button("saveCloseButton", Html.Resource("Core, Save"), HtmlButtonType.Submit, string.Format("javaScript:saveCloseMethod(\'{0}\');", Url.Action("List", Model.Item.Parent != null ? new { parentId = Model.Item.Parent.Id } : null)))%>
          <%}%>
        <%= Html.SubmitButton("saveButton", Html.Resource("Core, SaveAndContinue")) %>
        <%if (!Model.HiddenSave)
          {%>
               <%= Html.ActionLink<OrganizationsController>(x => x.List(null), Html.Resource("Core,Cancel"))%>
          <%}else
          {%>
               <a href="javascript: history.go(-1)"><%=Html.Resource("Core,Cancel")%></a>
          <%}%>
       
    </div>
	<script type="text/javascript">

				$(document).ready(function () {

					$(".schema_table").css("width", "170vh");
					$(".schema_table").css("position", "relative");
					$(".schema_table").css("overflow", "auto");
					
                });

        function CalculeCode() {
            $.ajax({
                type: "post",
                url: AppConfig.baseUrl + "Core/Organizations/GetCode",
                dataType: "json",
                data: { parentCode: "<%= (Model.Item.Parent != null ? Model.Item.Parent.Code : string.Empty) %>", organizationTypeCode: "<%= (Model.Item.OrganizationType != null ? Model.Item.OrganizationType.Code: "") %>" },
                success: function (result) {

                    document.getElementById("OrgCode").remove();
                    const a = document.createElement('a');
                    a.setAttribute("id", "OrgCode");
                    a.textContent = result;
                    document.getElementById("ContentCodeOrgan").appendChild(a);
                },
                error: function (ee) {
                    console.log(ee);
                }
            })
        }

    </script>
    <%} %>
    
</asp:Content>

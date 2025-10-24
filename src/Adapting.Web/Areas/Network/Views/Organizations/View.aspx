<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Membership.OrganizationFormViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>

<asp:Content ID="HeadViewUser" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript("~/Content/Javascript/TabFunctions.js","~/Content/Javascript/ListFunctions.js")%>
   
   <script type="text/javascript">
       $(".CreateFolder").live("click", function () {
           alert("<%=Html.Resource("Core, OrganizationCreateFolders") %>");
       });
       $(document).ready(function () {
           var actionbox = document.querySelector("#contenedor div#envoltorio div#cuerpo div#Cmenu1 div.Cacciones ul");
           var li = document.createElement('li');
           li.id = "relatedAction-folder_small";
           li.innerHTML = "<a href=\"#\" onclick=\"javaScript:RequestConfirmation('Atención, esta acción de creación de estructura de carpeta no se puede deshacer, ¿desea continuar?','<%= Url.Action("CreateEntityHierarchy", "CreateEntityHierarchyFromOrganization",new {area = "CreateEntityHierarchyFromOrganization" , orgcode = Model.Item.Code})%>')\"><span class=\"Caccionesico\" style=\"background-image: url(<%=Url.Content("~/Content/Images/folder_small.png")%>);\"></span> Crear Jerarquia</a>";
           actionbox.appendChild(li);    

			// Selecciona el enlace por su clase
           $('.dynamic-link').each(function () {
               var href = $(this).attr('href');
               // Reemplaza "Core" por "Document" en el href
               var newHref = href.replace('/Core/', '/Document/');
               $(this).attr('href', newHref);
           });		   
       });
   </script>

</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">

    
    <%= Html.CustomFieldTabs(Model.Item.OrganizationType, Model.Item.Content, false)%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% if (GlobalSettings.Current.HasOrganizationTypes && Model.Item.OrganizationType != null && Model.OrganizationTypes.Count > 1)
               {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, OrganizationType")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.OrganizationType.Name.SingleString%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1" style="width: 100px;">
                    <%=Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Code") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Code%> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, DateCreated") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.DateCreated.ToLocalTime() %>
                </td>
            </tr>
	
	
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, VersionTrd") %>:</td>

                <% if (Model.Item.Content.TrdVersionId != Guid.Empty) { %>
                    <td class="tcolumna2">
                        <a href="<%= Url.Action("Show", "TrdVersions", new { Id = Model.Item.Content.TrdVersionId }) %>" class="dynamic-link">
                            <%= DocumentFormViewModel.ViewTrd(Model.Item.Content.TrdVersionId) %>
                        </a>
                    </td>
                <% } else { %>
                    <td class="tcolumna2"></td>
                <% } %>
            </tr>

            <%if (Model.Item.Parent != null && GlobalSettings.Current.HasOrganizationsHierarchy)
              { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.S("ParentOrganization") %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.ActionLink(Model.Item.Parent.Name, "Show", "Organizations", new { Id = Model.Item.Parent.Code }, null)%>
                </td>
            </tr>
            <%} %>
            <% if (!string.IsNullOrEmpty(Model.Item.Description))
               { %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Description") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Description%>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, State")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Enabled ? Html.Resource("Core, Active") : Html.Resource("Core, Inactive")%>
                </td>
            </tr>
            <%
                if (Model.Item.OrganizationGroups.Count > 0 && GlobalSettings.Current.HasOrganizationGroups)
                {%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, OrganizationGroups")%>:
                </td>
                <td class="tcolumna2">
                    <ul>
                        <%
                            foreach (var organizationGroup in Model.Item.OrganizationGroups)
                            {%>
                        <li>
                            <%=Html.ActionLink(organizationGroup.Name, "Show", "OrganizationGroups", new { Id = organizationGroup.Id }, null)%></li>
                        <%} %>
                    </ul>
                </td>
            </tr>
            <% }%>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, NumEntity", Html.Resource("Core, Users"))%>:
                </td>
                <td class="tcolumna2">
                    <a href="<%=Url.Action("List","Users", new{ organization = Model.Item.Id.ToString()}) %>">
                        <span id="txtNumUsers">
                            <%= Model.Item.Users.Count%></span> </a>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, Permissions")%>:
                </td>
                <td class="tcolumna2">
                    <a href="<%= Url.Action("Show", "Permissions", new { organizationId = Model.Item.Id })%>">
                        <%= Html.Resource("Core, View") + " " + Html.Resource("Core, Permissions").ToLower() %></a>
                </td>
            </tr>
             <tr>
                    <td class="tcolumna1"><%= Html.Resource("Core, AllowEditTrd") %>:</td>
                   <td class="tcolumna2">
                            <% 
                                if (Model != null && Model.Item != null && !string.IsNullOrEmpty(Model.Item.AllowEditTrd)) 
                                {
                                    string url = string.Empty;
                                    string[] parts = Model.Item.AllowEditTrd.Split('|');
                                    Guid idOrg;

                                    // Verifica que tenga al menos 3 partes
                                    if (parts.Length >= 3)
                                    {
                                        for (int i = 0; i < parts.Length; i++)
                                        {
                                            if (i == 2 && Guid.TryParse(parts[i], out idOrg))
                                            {
                                                // Genera el enlace al folder
                                                url += Html.ActionLink(Adapting.Network.Models.Membership.OrganizationFormViewModel.ViewOrganization(idOrg), "Show", "Organizations", new { Id = idOrg }, null);
                                            }
                                            else
                                            {
                                                url += parts[i] + (i < parts.Length - 1 ? "|" : "");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        url = "Formato inválido";
                                    }
                                    %>
                                        <%= url %>
                                    <% 
                                } 
                            %>
                        </td>
                 </tr>
            </tr>
        </table>
        <%=Html.CustomFeaturedFields(Model.Item.OrganizationType, Model.Item.Content, false)%>
    </div>
    <!-- Fin #tabBasicData -->
    <% // Mostramos los campos variables %>
    <%= Html.CustomFields(Model.Item.OrganizationType, Model.Item.Content, false) %>
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>
<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>

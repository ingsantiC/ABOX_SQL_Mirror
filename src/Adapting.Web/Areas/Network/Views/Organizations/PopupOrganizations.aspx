<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models.Membership" %>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<OrganizationPopupViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<asp:Content ID="scripts" ContentPlaceHolderID="ScriptSetup" runat="server">
    <%= Html.Include().Scripts(new[] { "jquery-ui-treeview.js","jquery.treeview.async.js", "ListFunctions.js",
                                        "adapting.common.url.utils.js", 
                                        "adapting.extensions.popups.organization.custom-selection.js" }).Join().Compress().Render()%>

    <script type="text/javascript">
        var customOrganizationSelectionN = adapting.extensions.popups.organization["custom-selection"];
        $(document).ready(function () {
            var isSingleResult=<%=Model.SingleResult.ToString().ToLower() %>,
                mainPopup = $("#Popup<%=Model.LabelName %>"),
                popupOrganizationExplorer = customOrganizationSelectionN["organization-explorer"],
                popupOrganizationsTree = customOrganizationSelectionN["organizations-tree"],
                organizationExplorerItemCheckEvent = popupOrganizationExplorer.events.itemCheck('<%=Model.LabelName%>', mainPopup,isSingleResult),
                organizationTreeItemClickEvent = popupOrganizationsTree.events.itemClick('<%=Model.LabelName%>', mainPopup),

                organizationExplorerItemsCheckSelector = mainPopup.find(".item_check"),
                popupTreeElementsSelector = mainPopup.find('#Cexplorador .Organization a'),
                itemsSelectedSelector = mainPopup.find(".row"),
                closeFunction = function (event, ui) {
                    organizationExplorerItemsCheckSelector.die("click", organizationExplorerItemCheckEvent);
                    popupTreeElementsSelector.die("click", organizationTreeItemClickEvent);
                    itemsSelectedSelector.die("click", selectedRowClickEvent);
                    mainPopup.unbind("dialogclose", closeFunction);
                },
                selectedRowClickEvent = function () {
                    customOrganizationSelectionN.deleteTarget(this);
                };

            //evento cerrar el popup
            mainPopup.bind("dialogclose", closeFunction);
            //evento click a elemento en el arbol
            popupTreeElementsSelector.live("click", organizationTreeItemClickEvent);

            //evento click en los elementos seleccionados
            itemsSelectedSelector.live("click", selectedRowClickEvent);

            //evento click en elemento del explorador de carpetas
            organizationExplorerItemsCheckSelector.live("click", organizationExplorerItemCheckEvent);
            
            //$('#<%=Model.LabelName %>-listFrag').load('<%=Url.Action("ListFrag","Organizations", new { hideParentOrganization = true,selectedIds=Model.SelectedIds,labelName=Model.LabelName}) %>');
            
            if(isSingleResult) {
                $('.Organization').click(function() {
                    $('#OrganizationDataBaseLinkMaxValue-picker-target-list').empty();
                });
            }
        });

        function toggleElement(element) {
            customOrganizationSelectionN["organizations-tree"].events.toggleItem(element);
        }
    </script>
</asp:Content>

<asp:Content ID="BodyContent" ContentPlaceHolderID="ContentBody" runat="server">
    <%=Html.Hidden(Model.LabelName+"_selectedIds",Model.SelectedIds) %>
    <%= Html.Hidden("singleResult", Model.SingleResult) %>
    <%= Html.Hidden("organizationType", ((OrganizationsFilter)Model.Filter).OrganizationType) %>
<!--CheckListPopup-->
    <div id="Ccontenidocontenidopopup">
        <div id="Cexplorador">
            <h2><%= Html.Resource("Document, Browser") %></h2>
            <%=Html.RenderTree<Organization, Guid>("browser", "tipodoc", "filetree treeview-famfamfam", "Organizations", "ListFrag", GlobalSettings.Current.ExplorerMaxLevel, Model.RootParents, c => c.Name, ((OrganizationsFilter)Model.Filter).SelectedParentsOrganizations, true)%> 
           <%-- <%= Html.RenderFolderTree(string.Format("{0}popupbrowser",Model.Prefix), "folder", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.Roots, c => ("<a href='" + Url.Action("Explore", "Browser", new { area = "Document", Id = c.Code }) + "'>" + c.Name + "</a>"), x=>x==Model.ExceptionFolder || x.IsArchived || x.IsClosed,false)%>--%>
        </div>
        <div id="Ctextocontenido" class="explorador">
            <div id="<%=Model.LabelName %>-listFrag">
                <%Html.RenderPartial("ListFrag", Model.OrganizationsListFragViewModel); %>
            </div>
            
             <div id="Popupseleccionados">
                <div id="<%=Model.LabelName %>-picker-target-list" class="picker-target-list">
                    <% foreach (var organization in Model.Selected)
                       { %>
                        <span class="row" id="target-<%=Model.LabelName %>_<%= organization.Id %>"><%= organization.Name%></span>
                     <%}%>
                </div>
            </div> 

            <input name="Borrar" type="submit" onclick="customOrganizationSelectionN.resetselectedtargets();" value="Borrar selección" />
        </div>
    </div>
</asp:Content>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master" Inherits="System.Web.Mvc.ViewPage<PermissionReportModel>" %>

<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<%@ Import Namespace="Adapting.Core.Contents" %>

<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <style type="text/css">
        #PermisionsReport .Total
        {
            color: Red;
        }
        .TotalLeyenda
        {
            background-color: Red;
            color: Red;
        }
        #PermisionsReport .Modify
        {
            color: Orange;
        }
        .ViewAndEditLeyenda
        {
            background-color: Orange;
            color: Red;
        }
        #PermisionsReport .Access
        {
            color: Green;
        }
        .ViewLeyenda
        {
            background-color: Green;
            color: Red;
        }
        #PermisionsReport .None
        {
            color: Gray;
        }
        .NothingLeyenda
        {
            background-color: Gray;
            color: Red;
        }
        .tdleyenda
        {
            display: block;
            height: 15px;
            vertical-align: middle;
            width: 15px;
        }
        
        
    </style>

    <%= Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "PermissionReportLib.js", "ListFunctions.js" }).Join().Render()%>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData">1.
                <%=Html.Resource("Document, SelectEntity")%></a> </li>
            <li><a href="#tabBasicData" id="a1" class="selected">2.
                <%=Html.Resource("Document, PermissionsReport")%></a> </li>
        </ul>
    </div>
    <div id="tabBasicData" class="tab-content">
        <%= Html.Hidden("entityName", Model.SelectedEntityName) %>
        <%= Html.Hidden("entityId", Model.SelectedEntity.Id) %>
        
        <div id="Criteriospermisos">
            &nbsp;&nbsp;<%=Html.Resource("Document, PermissionsReportHeader") %> &nbsp; <%=string.Format("<strong>{0}</strong>:<strong>{1}</strong>",Html.Resource(string.Format("Core, {0}",Model.SelectedEntityName)),Model.SelectedEntity.Name) %>
            
        </div>
        <h3>
            Arbol de Carpetas</h3>
        <hr />

        <div>
            <%= Html.RenderPermissionsReportTree<INode, Guid>("PermisionsReport", "folder", "filetree treeview-famfamfam", Model.RootFolders, c => c.Name, Model.SelectedEntity, GlobalSettings.Current.ExplorerMaxLevel)%>
        </div>

        <hr />
        <div style="width:96.3%;">
            <table id="leyenda">
                <tbody>
                    <tr>
                        <td scope="row">
                            <strong>Leyenda:</strong>
                        </td>
                        <td>
                            <table border="1">
                                <tbody>
                                    <tr>
                                        <td class="tdleyenda NothingLeyenda">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td>
                            No visible
                        </td>                        
 
                        <td>
                            <table>
                                <tbody>
                                    <tr>
                                        <td class="tdleyenda ViewLeyenda">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                       <td>
                            Visible
                        </td>                        

                        <td>
                            <table>
                                <tbody>
                                    <tr>
                                        <td class="tdleyenda ViewAndEditLeyenda">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td>
                            Visible y Editable
                        </td>                        

                        <td>
                            <table>
                                <tbody>
                                    <tr>
                                        <td class="tdleyenda TotalLeyenda">
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </td>
                        <td>
                            Control total
                        </td>                        
                    </tr>
                </tbody>
            </table>
        </div>        
    </div>

        <%=Html.ActionLink(Html.Resource("Core, Cancel"), "SelectEntity", "PermissionReport", new { area = "Document" }, null)%>    
    
</asp:Content>

<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Page Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<CaseFolderElementFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ContentPlaceHolderID="MainContent" ID="CaseFolderElementViewContent" runat="server">

    <div class="tabs">
        <ul><li><a href="#tabBasicData" id="atabBasicData" class="selected"><%=Html.Resource("Core, BasicDates") %></a></li></ul>
    </div>
    <div id="tabBasicData" class="tab-content">    
        <table class="grid" >
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Label(Model.Item, "Name", Html.Resource("Core, Name")) %>:</td>
                <td class="tcolumna2">
                    <%=Model.Item.Name%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Code", Html.Resource("Core, Code"))%>:</td>
                <td class="tcolumna2">
                    <%= Model.Item.Code %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Cardinality", Html.Resource("Core, Cardinality"))%>:</td>
                <td class="tcolumna2">
                    <%= Model.Item.GetCardinalityText %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Mandatory", Html.Resource("Core, Compulsory"))%>:</td>
                <td class="tcolumna2">
                    <%=Model.Item.Mandatory ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>        
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "DocumentType", Html.Resource("Document, DocumentType"))%>:</td>
                <td class="tcolumna2">
                    <%=Model.Item.DocumentType.Name.SingleString %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Prerequisite", Html.Resource("Core, Prerequisite"))%>:</td>
                <td class="tcolumna2">
                    <%= Model.Item.Prerequisite != null ? Model.Item.Prerequisite.Name : string.Empty %>
                    
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Label(Model.Item, "Description", Html.Resource("Core, Description")) %>:</td>
                <td class="tcolumna2">
                    <%=Model.Item.Description %>
                </td>
            </tr>
            
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Core, WithoutCreationPermission")%>
                </td>
                <td class="tcolumna2">
                    <ul><% if (Model.Item.HideRoles.Count > 0)
                           {
                               foreach (Role role in Model.Item.HideRoles)
                               {
                        %>
                            <li>
                                <%= role.Name %></li>
                        <%
                                }
                            }
                           else
                           {
                               Html.Resource("Core, None");
                           }
                        %>
                    </ul>
                </td>
            </tr>
        </table>
    </div> 
    <%= Html.Hidden("CaseFolderTypeId", Model.Item.CaseFolderType.Id)%>
    <% Html.RenderPartial("ViewActions", Model); %>   
</asp:Content>

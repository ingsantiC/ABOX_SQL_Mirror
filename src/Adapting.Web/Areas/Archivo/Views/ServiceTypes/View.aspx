<%@ Import Namespace="Adapting.Archivo.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<ServiceTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    
    <%= Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <%= Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="tabBasicData" class="tab-content">
        <table>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Name") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Name.SingleString %></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Code")%>:</td>
                <td class="tcolumna2"><%= Model.Item.Code %>
                  <%=Html.IdentificationInformationExpander("additionalIdentificationInformation", Model.Item.Id)%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description")%>:</td>
                <td class="tcolumna2"><%= Model.Item.Description %></td>
            </tr>
                       <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Workflow") %>:</td>
                <td class="tcolumna2">
                     <% if (Model.Item.AssociatedWorkflow != null && Model.Item.AssociatedWorkflow.WorkflowFile != null)
                        { %>
                            <%=Html.ActionLink(Model.Item.AssociatedWorkflow.WorkflowFile.Name, "Show", "Workflow", new { area = "Network", Id = Model.Item.AssociatedWorkflow.Id }, new { })%>
                     <% } else { %>
                            <%= Html.Resource("Workflow, NoWorkflow")%>
                     <% } %>
                 </td>
            </tr>
        </table>
    </div>
    <% Html.RenderPartial("ViewActions", Model); %>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>

<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Core.Contents"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.DocumentTypeFormViewModel>" %>

<%@ Import Namespace="Adapting.Core.Membership" %>

<asp:Content ID="FolderLocationContent" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <label>
            Ubicación:</label>

        <%= Html.SmartBrowser("smartBrowser",Model.Item.Parent, false) %>
    </div>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, Name") %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Name.SingleString %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, Code")%>:
                </td>
                <td class="tcolumna2">
                    <strong><%= Model.Item.Code %></strong> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%>
                </td>
            </tr>
            <%if(Model.Item.Class!= null && Model.Item.Class.Id != Guid.Empty) { %>
              <tr>
                <td class="tcolumna1">
                    <%=Html.Label(Model.Item, "Class", Html.Resource("Core, Class")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Class.Name%> (<%= Model.Item.Class.Mode%>)
                </td>
            </tr>   
            <%} %>

            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, VersionTrd") %>:</td>

                <%if (Model.Item.TrdVersionId != Guid.Empty) { %>
                        <td class="tcolumna2"><%=Html.ActionLink(DocumentFormViewModel.ViewTrd(Model.Item.TrdVersionId),"Show","TrdVersions",new {Id= Model.Item.TrdVersionId}, new {})%> </td>
                <%}else{ %>
                    <td class="tcolumna2"></td>
                <%}%>
            </tr>

            <tr>
                <td class="tcolumna1">
                     <%=Html.Label(Model.Item, "IsLocked", Html.Resource("Document, Locked")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.IsLocked ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>   
            <% if (DocumentSettings.Current.HasRecords){ %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Document, Record")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Record ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr> 
            <%}%> 
            <%if (DocumentSettings.Current.HasVersions)
              {%>     
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, Versionable")%>:
                </td>
                <td class="tcolumna2">
                    <%=Model.Item.Versionable ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>  
            <%}%>
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
             <% } %>
            <tr>
                <td class="tcolumna1">
                     <%=Html.Label(Model.Item, "OnlyForms", Html.Resource("Document, OnlyForms")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.OnlyForms ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>   
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, Description")%>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.Description %>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Document, DefaultFolder") %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.FolderLink(Model.Item.DefaultFolder) %>
                </td>
            </tr> 
            <%if (Model.Item.Parent != null)
              { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Core, ParentType") %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.ActionLink(Model.Item.Parent.Name.SingleString, "Show", new { Id = Model.Item.Parent.Id })  %>
                </td>
            </tr>
            <%} %>
            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, Icon")%>:
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImage(Model.Item.Image, FileRepository.ImageTypeRepository, Model.Item.Name.SingleString, new Guid(DocumentType.DefaultDocTypeImageId)) %>
                </td>
            </tr>
             <tr>
                <td class="tcolumna1"><%=Html.Resource("News, Template")%>:</td>
                <td class="tcolumna2"><%=(Model.Item.Template == null ? string.Format("{0} ({1})",Html.Resource("Core, Inherit"),Model.ShowTemplate) : Model.Item.Template.Name)%> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("News, Template")%>&nbsp;<%=Html.Resource("Core, ListSummary")%>:</td>
                <td class="tcolumna2"><%=(Model.Item.ListSummaryTemplate == null ? string.Format("{0} ({1})",Html.Resource("Core, Inherit"),Model.ShowListSummaryTemplate) : Model.Item.ListSummaryTemplate.Name)%> </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("News, Template")%>&nbsp;<%=Html.Resource("Core, MailingSummary")%>:</td>
                <td class="tcolumna2"><%=(Model.Item.MailingSummaryTemplate == null ? string.Format("{0} ({1})",Html.Resource("Core, Inherit"),Model.ShowMailingSummaryTemplate) : Model.Item.MailingSummaryTemplate.Name)%> </td>
            </tr>
            <% if (DocumentSettings.Current.HasDocumentWorkflow){ %>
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
            <%} %>

             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, AllowEditTrd") %>:</td>
               <td class="tcolumna2">
                            <% 
                                if (Model != null && Model.Item != null && !string.IsNullOrEmpty(Model.Item.AllowEditTrd)) 
                                {
                                    string url = string.Empty;
                                    string[] parts = Model.Item.AllowEditTrd.Split('|');
                                    Guid idDocType;

                                    // Verifica que tenga al menos 3 partes
                                    if (parts.Length >= 3)
                                    {
                                        for (int i = 0; i < parts.Length; i++)
                                        {
                                            if (i == 2 && Guid.TryParse(parts[i], out idDocType))
                                            {
                                                // Genera el enlace al folder
                                                url += Html.ActionLink(DocumentTypeFormViewModel.ViewDocType(idDocType), "Show", "DocumentTypes", new { Id = idDocType }, null);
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
    </div>
    <% Html.RenderPartial("ViewActions", Model); %>
    <br />
</asp:Content>
<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>  
</asp:Content>
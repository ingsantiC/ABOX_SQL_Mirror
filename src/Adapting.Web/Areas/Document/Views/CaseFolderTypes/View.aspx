<%@ Import Namespace="Adapting.Document"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.CaseFolderTypeFormViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>

<asp:Content ID="FolderLocationContent" ContentPlaceHolderID="LocationWrapper" runat="server">
    <div id="Ubicacion">
        <label>
            Ubicación:</label>

        <%= Html.SmartBrowser("smartBrowser", Model.Item.Parent, false) %>
    </div>
</asp:Content>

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
                <td class="tcolumna2"><%= Model.Item.Code %> <%= Html.IdentificationInformationExpander("additionalIdentificationInformation",Model.Item.Id)%></td>
            </tr>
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
            <tr>
                <td class="tcolumna1">
                     <%=Html.Label(Model.Item, "IsStorageType", Html.Resource("Document, StorageType")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.IsStorageType ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
                </td>
            </tr>
            <tr>
                <td class="tcolumna1"><%= Html.Resource("Document, OrderChildrenByDate") %>:</td>
                <td class="tcolumna2"><%= Model.Item.OrderChildrenByDate ? Html.Resource("Core, yes") : Html.Resource("Core, no") %>&nbsp;                  
                                        <%= Html.HelpTooltip("OrderChildrenByDateHelp")%>  
                </td>
             </tr>
            <tr>
                <td class="tcolumna1">
                     <%=Html.Label(Model.Item, "AreHoldersBeforeDocuments", Html.Resource("Document, PlaceHoldersBeforeDocuments")) %>:
                </td>
                <td class="tcolumna2">
                    <%= Model.Item.AreHoldersBeforeDocuments ? Html.Resource("Core, Yes") : Html.Resource("Core, No")%>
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
            <% if (User.IsInRole(Role.SuperUser) || User.IsInRole(Role.Partner)) {%>
             <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, protected") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsProtected ? Html.Resource("Core, yes") : Html.Resource("Core, no") %></td>
             </tr>
             <% } %>

             <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, SmallFilledFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, CaseFolderType.SmallFilledCaseFolderImage, FileRepository.ImageTypeRepository, CaseFolderType.DefaultSmallFilledFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, LargeFilledFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, CaseFolderType.LargeFilledCaseFolderImage, FileRepository.ImageTypeRepository, CaseFolderType.DefaultLargeFilledFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, SmallEmptyFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString(): string.Empty,CaseFolderType.SmallEmptyCaseFolderImage, FileRepository.ImageTypeRepository, CaseFolderType.DefaultSmallEmptyFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1">
                    <%=Html.Resource("Document, LargeEmptyFolderImage")%>
                </td>
                <td class="tcolumna2">
                    <%= Html.ShowImageByEntity((Model.Item != null) ? Model.Item.Id.ToString() : string.Empty, CaseFolderType.LargeEmptyCaseFolderImage, FileRepository.ImageTypeRepository, CaseFolderType.DefaultLargeEmptyFolderImageSource, string.Empty, string.Empty)%>
                </td>
            </tr>

            <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Description")%>:</td>
                <td class="tcolumna2"><%= Model.Item.Description %></td>
            </tr>
             <%if (Model.Item.Parent != null)
              { %>
            <tr>
                <td class="tcolumna1">
                    <%= Html.Resource("Document, ParentSerie") %>:
                </td>
                <td class="tcolumna2">
                    <%= Html.ActionLink(Model.Item.Parent.Name.SingleString, "Show", new { Id = Model.Item.Parent.Id })  %>
                </td>
            </tr>
            <%} %>
            <% if (DocumentSettings.Current.HasCaseFolderWorkflow){ %>
           <tr>
                <td class="tcolumna1"><%= Html.Resource("Core, Workflow") %>:</td>
                <td class="tcolumna2">
                     <% if (Model.Item.AssociatedWorkflow != null && Model.Item.AssociatedWorkflow.WorkflowFile != null)
                        { %>
                            <%=Html.ActionLink(Model.Item.AssociatedWorkflow.Name.SingleString, "Show", "Workflow", new { area = "Network", Id = Model.Item.AssociatedWorkflow.Id }, new { })%>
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
                                    Guid idcfType;

                                    // Verifica que tenga al menos 3 partes
                                    if (parts.Length >= 3)
                                    {
                                        for (int i = 0; i < parts.Length; i++)
                                        {
                                            if (i == 2 && Guid.TryParse(parts[i], out idcfType))
                                            {
                                                url += Html.ActionLink(CaseFolderTypeFormViewModel.ViewCfType(idcfType), "Show", "CaseFolderTypes", new { Id = idcfType }, null);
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
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions)%>  
</asp:Content>

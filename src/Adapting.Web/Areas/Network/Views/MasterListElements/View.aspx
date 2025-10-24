<%@ Import Namespace="Adapting.Network.Models.Contents"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<MasterListElementFormViewModel>" %>

<asp:Content ID="ContentMasterListHead" ContentPlaceHolderID="Head" runat="server">    
    <script type="text/javascript" src="<%= Url.Content("~/Content/Javascript/adapting.extensions.additionalIdentificationInformationExpander.js") %>"></script>
</asp:Content>
    
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">

    <%= Html.Hidden("masterListId", Model.Item.Id) %>
    
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>  

    <div id="tabBasicData" class="tab-content">
    
        <table class="grid">
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Reference") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Code%>
                    <span>
                        <span
                            id="additionalIdentificationInformationTrigger"
                            onclick="adapting.extensions.additionalIdentificationInformationExpander.onClickExpander(this)"
                            title="<%=Html.Resource("Core, AdditionalIdentificationInformation")%>">
                        </span>
                        <span style="display:none; margin-left: 3px;" id="additionalIdentificationInformationBlock">
                            <strong>ID:</strong>
                            <%=Model.Item.Id.ToString() %>
                        </span>
                    </span>
                </td>
            </tr> 
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, MasterList") %>:</td>
                <td class="tcolumna2"><%= Model.Item.MasterList == null ? Html.Resource("Core, None") : Html.EditViewLink(Model.Item.MasterList.Name, "Show", "Edit", "MasterLists", new { Id = Model.Item.MasterList.Id }, false) %></td>
            </tr> 
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Name") %>:</td>
                <td class="tcolumna2"><%= Model.Item.Value.SingleString%></td>
            </tr> 
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Description") %>:</td>
                <td class="tcolumna2"><%= HttpUtility.HtmlDecode(Model.Item.Description.ToString())%></td>
            </tr>
            <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, Hidden") %>:</td>
                <td class="tcolumna2"><%= Model.Item.IsInactive ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No")) %></td>
            </tr> 
             <tr>
                <td class="tcolumna1"><%=Html.Resource("Core, AsociatedList") %>:</td>
                <td class="tcolumna2"><%= Model.Item.ChildList == null ? Html.Resource("Core, None") : Html.EditViewLink(Model.Item.ChildList.Name, "Show", "Edit", "MasterLists", new { Id = Model.Item.ChildList.Id }, false) %></td>
            </tr>   
        </table> 
    </div> <!-- Fin #tabBasicData -->                         
        
    <% Html.RenderPartial("ViewActions", Model); %>
        
    <script type="text/javascript">
        $(document).ready(function () {
            var additionalIdentificationInformationExpander = adapting.extensions.additionalIdentificationInformationExpander;
            $('#additionalIdentificationInformationTrigger').html(additionalIdentificationInformationExpander.imagePlus);
        })
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="OtherActionsContent" runat="server"> 
     <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>
</asp:Content>

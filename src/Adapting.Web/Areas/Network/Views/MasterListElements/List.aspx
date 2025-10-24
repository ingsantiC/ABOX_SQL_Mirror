<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.MasterListElementListViewModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"), Url.Content("~/Content/Javascript/OrderFunctions.js"))%>

    <script type="text/javascript" language="javascript">
        controller = "MasterListElements";
        area = "Core";
    </script>

    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="" class="tab-content">
        <div class="listadoentabs">
            <%using (Html.BeginForm("MultipleDelete", "MasterListElemets", FormMethod.Post, new { id = "form" }))
              { %>
            <%= Html.Hidden("masterListId", Model.MasterList != null ? Model.MasterList.Id.ToString() : string.Empty ) %>
            <div id="ListContent">
            <div class="Caccioneslistado">                
                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                    <% if(Model.MasterList != null )
                        {%>
                           <%=  Html.Button("newMasterListElement",
                                        Html.Resource("Core, NewEntity",
                                                      Html.Resource("Core, MasterListElement").ToLower()),
                                        HtmlButtonType.Button,
                                        "location.href='" +
                                        Url.Action("New", "MasterListElements", new {masterListId = Model.MasterList.Id}) +
                                        "'")%>
                        <%}
                       else
                       {%>
                        <%=  Html.Button("newMasterListElement",
                                        Html.Resource("Core, NewEntity",
                                                      Html.Resource("Core, MasterListElement").ToLower()),
                                        HtmlButtonType.Button,
                                        "location.href='" +
                                        Url.Action("New", "MasterListElements") +
                                        "'")%>
                       <%}%>
                </div>
            </div>
            
            <div id="ajaxGrid">
                 <%Html.RenderPartial("Grid", Model); %>
            </div>
            
            <div class="Caccioneslistado">
                <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                <div class="Caccionesindependientes">
                    <% if(Model.MasterList != null)
                       {%>
                    <%= Html.Button("newMasterListElement", Html.Resource("Core, NewEntity",
                                                                         Html.Resource("Core, MasterListElement").
                                                                             ToLower()), HtmlButtonType.Button,
                                                           "location.href='" +
                                                           Url.Action("New", "MasterListElements",
                                                                      new {masterListId = Model.MasterList.Id}) + "'") %>
                    <% }else
                       {%>
                    <%= Html.Button("newMasterListElement", Html.Resource("Core, NewEntity",
                                                                         Html.Resource("Core, MasterListElement").
                                                                             ToLower()), HtmlButtonType.Button,
                                                           "location.href='" +
                                                           Url.Action("New", "MasterListElements") + "'") %>
                    <% } %>
                </div>
            </div>
            </div>
            <%} %>

            <br />
            <br />
        </div>
    </div>
    <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%= Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>
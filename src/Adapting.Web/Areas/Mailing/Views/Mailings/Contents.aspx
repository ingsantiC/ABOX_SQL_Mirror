<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/TwoColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<Adapting.Mailing.Models.MailingContentsListViewModel>" %>

<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Mailing.Controllers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Mailing.Models" %>
<%@ Import Namespace="Adapting.Mailing.Domain" %>
<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"), Url.Content("~/Content/Javascript/ContentsAreaFunctions.js"))%>
    <script type="text/javascript">
        var deleteAlert = '<%=Html.Resource("Core,AlertDelete") %>';

        function NextStep(step) {

            $("#FormStep").val(step);
        }

        function SaveAndPreview() {

            $("#Preview").val(true);

        }

    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="LocationWrapper" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="MainContent" runat="server">
    <div class="tabs">
        <ul>
            <li><a href="#tabBasicData" id="atabBasicData">1.
                <%=Html.Resource("Core, BasicData")%></a> </li>
            <li><a href="#tabBasicData" id="atabSelectCertificate">2.
                <%=Html.Resource("Mailing, MailList")%></a> </li>
            <li><a href="#tabBasicData" id="atabshowContents" class="selected">3.
                <%=Html.Resource("Mailing, ShowContents")%></a> </li>
            <li><a href="#tabBasicData" id="a1">4.
                <%=Html.Resource("Mailing, SendConfirmation")%></a> </li>
        </ul>
    </div>
    <%using (Html.BeginForm("SaveContents", "Mailings", FormMethod.Post, new { id = "form", name = "form" }))
      {%>
    <%=Html.Hidden("Id",Model.Item.Id) %>
    <div id="tabBasicData" class="tab-content">
        <div id="Criteriospermisos" style="margin-left: 15px; padding-left: 15px;">
            <%=Html.Resource("Mailing, MailingContentsSummary", Url.Action("SelectContents", "ContentsCollector", new { Area = "Network", confirmationAction = "ConfirmContentsCollector", sourceAction = "ShowContents", sourceArea = "Mailing", sourceController = "Mailings", sourceContent = Model.Id, TargetUrl = Url.Action("Explore", "Browser", new { Area = "Document" }) }))%>
        </div>
        <div class="Contents">
        </div>
        <div class="Areas">
            <!-- Contenidos de la zona NONE -->
            <div id="Area_None" class="area">
                <h4 class="ui-widget-header">
                    <%=Html.Resource("Mailing, AreaDescriptionNone") %>
                </h4>
                 <%=Html.Hidden("areasContents_None")%>
                 <div class="draganddropMessage">
                 <%=Html.Resource("Mailing, NoneContents")%>
                 </div>
                <ul class="contentArea ui-group-helper">
                    <%foreach (var presentation in Model.NoneAreaContents)
                      {%>
                    <li id="<%=presentation.ContentRelation.Target.Id%>" class="ui-widget-content">
                        <%= Html.ImageActionLink("~/Content/Images/delete.png", Html.Resource("Core, Delete"), "DeleteContent", "Mailings", Html.Resource("Core, Delete"), new { id = Model.Id, contentId = presentation.ContentRelation.Id }, new { Class = "deleteContentbtn" })%>
                        <%=presentation.PresentationString %>
                    </li>
                    <%} %>
                </ul>
            </div>
            <h2>
                Zonas</h2>
            <%foreach (var groupedContent in Model.GroupedContents)
              {%>
            <div id="Area_<%=groupedContent.Key%>" class="area">
                <h4 class="ui-widget-header">
                    <%=Html.Resource(string.Format("Mailing, AreaDescription{0}",groupedContent.Key)) %>
                </h4>
                <%=Html.Hidden(string.Format("areasContents_{0}", groupedContent.Key))%>
                <div class="draganddropMessage">
                     <%=Html.Resource("Mailing, DragandDropContents") %>
                </div>
                <ul class="contentArea ui-group-helper">
                    <%foreach (var presentation in groupedContent.Value)
                      {%>
                    <li id="<%=presentation.ContentRelation.Target.Id%>" class="ui-widget-content">
                        <%= Html.ImageActionLink("~/Content/Images/delete.png", Html.Resource("Core, Delete"), "DeleteContent", "Mailings", Html.Resource("Core, Delete"), new { id = Model.Id, contentId = presentation.ContentRelation.Id }, new { Class = "deleteContentbtn" })%>
                        <%=presentation.PresentationString %>
                    </li>
                    <%} %>
                </ul>
            </div>
            <%} %>
        </div>
    </div>
    <%
          if (Model.Preview && ViewData.ModelState.IsValid)
          {%>
    <script type="text/javascript">
        $(document).ready(function () {
            window.open('<%=Url.Action("Preview", "Mailings", new {Id = Model.Id}) %>', 'Preview', 'width=1024,height=600,scrollbars=yes');
        });
    </script>
    <% }%>
    <div id="Caccionesficha">
        <%=Html.Hidden("FormStep")%>
        <%=Html.Hidden("Preview")%>
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Button("gotoMailist", "< " + Html.Resource("Mailing, GotoMaillist"), HtmlButtonType.Submit, string.Format("javaScript:NextStep(\'{0}\');", (int)MailingFormStep.MailList))%>
        <%= Html.Button("save", Html.Resource("Core, Save"), HtmlButtonType.Submit)%>
        <%= Html.Button("saveAndPreview", Html.Resource("Mailing, SaveAndPreview"), HtmlButtonType.Submit, string.Format("javaScript:SaveAndPreview();"))%>
        <%= Html.Button("newContentsCollector", Html.Resource("Core, CreateContentsCollector"), HtmlButtonType.Button, "location.href='" + Url.Action("SelectContents", "ContentsCollector", new { Area = "Network", confirmationAction = "ConfirmContentsCollector", sourceAction = "ShowContents", sourceArea = "Mailing", sourceController = "Mailings", sourceContent = Model.Id, TargetUrl=Url.Action("Explore","Browser",new{Area="Document"}) }) + "'")%>
        <%= Html.Button("gotoMailist", Html.Resource("Mailing, GotoSendConfirmation") + " >", HtmlButtonType.Submit, string.Format("javaScript:NextStep(\'{0}\');", (int)MailingFormStep.SendConfirmation))%>        
        <%= Html.ActionLink<MailingsController>(x => x.List(null),Html.Resource("Core,Cancel")) %>
    </div>
    <%}%>
</asp:Content>

<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.TagModel<Document,Guid>>" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Domain" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.js"))%>
<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.america.extensions.tab.js"))%>

<script type="text/javascript">
    $(document).ready(function () {
        if ($("#txthDocumentTypeId").text() == "Ninguno") {
            $("#txthDocumentTypeId").text("Todos");
        }
    });
    var tagUtil = adapting.america.extensions.tab.massiveLabel;
</script>

<%= Html.DrawPopupLabelOptions("popupLabelOptionsDocument",
            "(function(firstPosition,elementsAmount){ " +
                        "tagUtil.actionToExectute('" + Url.Action("MultipleLabeled", "CustomTags", new { area = "Network", Id = "", entity = "document"}) + "',firstPosition,elementsAmount);" +
                    "$('#popupLabelOptionsDocument').dialog('close');"+
        "})",
         "function(){$('#popupLabelOptionsDocument').dialog('close');}", true, false)%>

<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Documents"),true, false)%>
    <div class="Caccioneslistado">
        <%if (Model.Items.Count() > 0)
          {%>
        <div class="Caccionesmultiples">
            <!--antiguo boton-->
            <!--Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),HtmlButtonType.Button, "javaScript:DownloadFile('true');") -->
            
            <!--Change-->
    <!--Extension para etiquetado-->
            <%= Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),
            HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labeledSelected,$('#ListContent').find(':checkbox.item_check:checked'),'popupLabelOptionsDocument');")%>
<!--EndChange-->
            <% if (Model.IsLabeled)
               { %>
            <%= Html.Button("UndoSelectedLabeledButton", Html.Resource("Core, UndoSelectedLabeled"), HtmlButtonType.Button, "javaScript:UndoLabeled('true');")%>
            <% } %>
        </div>
        <% } %>
        <div class="Caccionesindependientes">
            <%if (Model.Items.Count() > 0)
              {%>
            <!--antiguo boton-->
            <!--Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),HtmlButtonType.Button, "javaScript:DownloadFile('false');") -->
            
            <!--Change-->
    <!--Extension para etiquetado-->
            <%= Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),
            HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labelAll,$('#ListContent').find(':checkbox.item_check'),'popupLabelOptionsDocument');")%>
<!--EndChange-->
            <% if (Model.IsLabeled)
               { %>
            <%= Html.Button("UndoLabeledButton", Html.Resource("Core, UndoAllLabeled"), HtmlButtonType.Button, "javaScript:UndoLabeled('false');")%>
            <% } %>
            <% } %>
        </div>
    </div>
    <%
            Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
               .Columns(column =>
                        {
                            column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                            column.For(p => Html.EditViewLink(p.Title.SingleString, "Show", "Edit", "Documents", new { Id = p.Id, area = "Document" })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => x.Title.SingleString));
                            column.For(p => p.Folder.Title.SingleString).Named(Html.Resource("Document, Folder"));
                            column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime()))
                                .Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                            column.For(p => Html.ParseDate(p.DateModified.ToLocalTime()))
                                .Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                        })
               .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, Documents").ToLower())))
               .Render();
    %>
    <div class="Caccioneslistado">
        <%if (Model.Items.Count() > 0)
          {%>
        <div class="Caccionesmultiples">
            <!--boton antiguo-->
            <!--Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),HtmlButtonType.Button, "javaScript:DownloadFile('true');") -->

            <!--Change-->
    <!--Extension para etiquetado-->
            <%= Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),
            HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labeledSelected,$('#ListContent').find(':checkbox.item_check:checked'),'popupLabelOptionsDocument');")%>
<!--EndChange-->
            <% if (Model.IsLabeled)
               { %>
            <%= Html.Button("UndoSelectedLabeledButton", Html.Resource("Core, UndoSelectedLabeled"), HtmlButtonType.Button, "javaScript:UndoLabeled('true');")%>
            <% } %>
        </div>
        <% } %>
        <div class="Caccionesindependientes">
            <%if (Model.Items.Count() > 0)
              {%>
            <!--boton antiguo-->
            <!--Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),HtmlButtonType.Button, "javaScript:DownloadFile('false');")-->
            
            <!--Change-->
    <!--Extension para etiquetado-->
            <%= Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),
            HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labelAll,$('#ListContent').find(':checkbox.item_check'),'popupLabelOptionsDocument');")%>
<!--EndChange-->
            <% if (Model.IsLabeled)
               { %>
            <%= Html.Button("UndoLabeledButton", Html.Resource("Core, UndoAllLabeled"), HtmlButtonType.Button, "javaScript:UndoLabeled('false');")%>
            <% } %>
            <% } %>
        </div>
    </div>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, Documents"), false, false)%>
    <%  } %>
</div>
<br />

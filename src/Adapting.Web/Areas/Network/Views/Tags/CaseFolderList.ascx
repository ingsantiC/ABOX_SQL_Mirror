<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<TagModel<CaseFolder,Guid>>" %>

<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.common.js"))%>
<%= Html.AddScript(Url.Content("~/Content/Javascript/adapting.america.extensions.tab.js"))%>

<script type="text/javascript">
    $(document).ready(function () {
        if ($("#txthCaseFolderTypeId").text() == "Ninguno") {
            $("#txthCaseFolderTypeId").text("Todos");
        }
        var tagUtil = adapting.america.extensions.tab.massiveLabel;
    })
</script>
<%= Html.DrawPopupLabelOptions("popupLabelOptionsCaseFolder",
            "(function(firstPosition,elementsAmount){ " +
                            "tagUtil.actionToExectute('" + Url.Action("MultipleLabeled", "CustomTags", new { area = "Network", Id = "", entity = "caseFolder" }) + "',firstPosition,elementsAmount);" +
                        "$('#popupLabelOptionsCaseFolder').dialog('close');" +
        "})",
             "function(){$('#popupLabelOptionsCaseFolder').dialog('close');}", true, false)%>
<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolders"),true, false)%>
    <div class="Caccioneslistado">

            <%if (Model.Items.Count() > 0)
              {%>
                      <div class="Caccionesmultiples">
            <!--boton antiguo-->
            <!-- Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),HtmlButtonType.Button, "javaScript:DownloadFile('true');") -->
    
            <!--Change-->
            <!--Extension para etiquetado-->
                    <%= Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),
                    HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labeledSelected,$('#ListContent').find('input:checkbox.item_check:checked'),'popupLabelOptionsCaseFolder');")%>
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
            <!-- Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),HtmlButtonType.Button, "javaScript:DownloadFile('false');") -->
            
            <!--Change-->
            <!--Extension para etiquetado-->
            <%= Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),
                HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labelAll,$('#ListContent').find(':checkbox.item_check'),'popupLabelOptionsCaseFolder');")%>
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
                            column.For(p => Html.ActionLink(p.Title.SingleString, "Show", "CaseFolders", new { Id = p.Id, area = "Document" }, new { })).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => x.Title.SingleString));
                            column.For(p => Html.Resource("Core, NumEntity", Html.Resource("Document, Document"))).Action(
                                    p =>
                                    {%>
    <td>
        <a href="<%=Url.Action("Explore","Browser",new{id=p.Id.ToString(),area="Document" }) %>">
            <%= p.Documents.Count%></a>
    </td>
    <%});
                        column.For(p => Html.Resource("Core, NumEntity", Html.Resource("Document, Folder"))).Action(
                                p =>
                                {%>
    <td>
        <a href="<%=Url.Action("Explore","Browser",new{id=p.Id.ToString(),area="Document" }) %>">
            <%= p.Folders.Count%></a>
    </td>
    <%});

                             column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime()))
                                 .Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                             column.For(p => Html.ParseDate(p.DateModified.ToLocalTime()))
                                 .Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, CaseFolders").ToLower())))
           .Render();
    %>
    <div class="Caccioneslistado">

            <%if (Model.Items.Count() > 0)
              {%>
              <div class="Caccionesmultiples">
            <!--Boton antiguo-->
            <!-- Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),HtmlButtonType.Button, "javaScript:DownloadFile('true');") -->
            
            <!--Change-->
            <!--Extension para etiquetado-->
            <%= Html.Button("DownloadSelectedFileButton", Html.Resource("Core, LabeledSelected"),
                HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labeledSelected,$('#ListContent').find(':checkbox.item_check:checked'),'popupLabelOptionsCaseFolder');")%>
            <!--Change-->
            <% if (Model.IsLabeled)
               { %>
                    <%= Html.Button("UndoSelectedLabeledButton", Html.Resource("Core, UndoSelectedLabeled"), HtmlButtonType.Button, "javaScript:UndoLabeled('true');")%>
            <% } %>
        </div>
           <% } %>

        <div class="Caccionesindependientes">
            <%if (Model.Items.Count() > 0)
              {%>
            <!--Boton antiguo-->
            <!-- Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),HtmlButtonType.Button, "javaScript:DownloadFile('false');") -->
            
            <!--Change-->
            <!--Extension para etiquetado-->
            <%= Html.Button("DownloadFileButton", Html.Resource("Core, LabelAll"),
            HtmlButtonType.Button, "javaScript:tagUtil.openLabelOptionsPopup(tagUtil.labelAll,$('#ListContent').find(':checkbox.item_check'),'popupLabelOptionsCaseFolder');")%>
            <!--Change-->
            <% if (Model.IsLabeled)
               { %>
                    <%= Html.Button("UndoLabeledButton", Html.Resource("Core, UndoAllLabeled"), HtmlButtonType.Button, "javaScript:UndoLabeled('false');")%>
            <% } %>

           <% } %>
        </div>
    </div>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolders"), false, false)%>
    <%  } %>
</div>
<br />

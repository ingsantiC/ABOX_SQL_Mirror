<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Models" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<MultipleTransitionModel<CaseFolder,Guid>>" %>
<div id="ListContent">
    <%
        if (Model.Items != null)
        {%>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolders"),true, false)%>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("RunSelectedEvaluateGuardTransitions", Html.Resource("Workflow, RunSelectedEvaluateGuardTransitions"), HtmlButtonType.Button, "javascript:EvaluateGuardTransitions('true');")%>
          <%=Html.Button("RunAllEvaluateGuardTransitions", Html.Resource("Workflow, RunAllEvaluateGuardTransitions"), HtmlButtonType.Button, "javascript:EvaluateGuardTransitions('false');")%>
          <%=Html.Button("RunSelectedTransitions", Html.Resource("Workflow, RunSelectedTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('true');")%>
          <%=Html.Button("RunAllTransitions", Html.Resource("Workflow, RunAllTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('false');")%>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%
        Html.Grid(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
           .Columns(column =>
                    {
                        column.For(p => Html.CheckThis(p.Id, !p.IsClosed)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                        column.For(p => (p.IsClosed) ? Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Closed")) : null).Named("").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                        column.For(p => Html.ActionLink(p.Title.SingleString, "Show", "CaseFolders", new { Id = p.Id, area = "Document" }, new{})).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Title"), x => x.Title.SingleString));
                        column.For(p => p.EntityType.Name.SingleString).Named(Html.Resource("Core, Type"));
                        column.For(p => p.Folder.Title.SingleString).Named(Html.Resource("Document, Folder"));
                        column.For(p => Html.Resource("Workflow, " + p.WorkflowState)).Named(Html.Resource("Core, State"));
                        column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));

                        if (Model.EntityTransitionFailInfoResult != null)
                            column.For(p =>
                                string.Format("{0} {1}",

                                    Html.Image(Model.EntityTransitionFailInfoResult[p.Id] == string.Empty ?
                                        Url.Content("~/Content/Images/approve.png") :
                                        Url.Content("~/Content/Images/reject.png")),

                                    Model.EntityTransitionFailInfoResult[p.Id] == string.Empty ?
                                        "" :
                                        Model.EntityTransitionFailInfoResult[p.Id])

                                ).Named(Html.Resource("Workflow, Result")).Encode(false);

                        if (Model.TransitionResults != null)
                            column.For(p =>
                                string.Format("{0} {1}",

                                    Html.Image(Model.TransitionResults.First(x => x.Content.Id == p.Id).Result.IsSuccess ?
                                        Url.Content("~/Content/Images/approve.png") :
                                        Url.Content("~/Content/Images/reject.png")),

                                    Model.TransitionResults.First(x => x.Content.Id == p.Id).Result.IsSuccess ?
                                        "" :
                                        Model.TransitionResults.First(x => x.Content.Id == p.Id).Result.Message)

                                ).Named(Html.Resource("Workflow, Result")).Encode(false);
                                                
                    })
           .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, CaseFolders").ToLower())))
           .Render();
    %>
    <div class="Caccioneslistado">
        <div class="Caccionesmultiples">
            <%=Html.Button("RunSelectedEvaluateGuardTransitions", Html.Resource("Workflow, RunSelectedEvaluateGuardTransitions"), HtmlButtonType.Button, "javascript:EvaluateGuardTransitions('true');")%>
          <%=Html.Button("RunAllEvaluateGuardTransitions", Html.Resource("Workflow, RunAllEvaluateGuardTransitions"), HtmlButtonType.Button, "javascript:EvaluateGuardTransitions('false');")%>
          <%=Html.Button("RunSelectedTransitions", Html.Resource("Workflow, RunSelectedTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('true');")%>
          <%=Html.Button("RunAllTransitions", Html.Resource("Workflow, RunAllTransitions"), HtmlButtonType.Button, "javascript:ExecuteTransitions('false');")%>
        </div>
        <div class="Caccionesindependientes">
        </div>
    </div>
    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Document, CaseFolders"), false, false)%>
    <%  } %>
</div>
<br />

<%=Html.Hidden("report", Model.ReportCode) %>

<script type="text/javascript">

    $(document).ready(function () {
        $('#Cmenu1').append('<%= Html.DrawRelatedActionBox(Model.RelatedActions)%>');
    });

    function generateReport() {
        
        if ($('#report').val() == "") {
            alert("No se ha parametrizado el código del informe, Comuníquese con el administrador");
            return;
        }

        $('body').append(

        "<form id='generateReport' method='post' action='" + AppConfig.baseUrl + "AboxReport/AboxReports/ExternalPreviewFromMultipleTransitions" + "'>" +
            "<input id='reportCode' type='hidden' name='reportCode' value='" + $('#report').val() + "'></input>" +
            "<input id='idsa' type='hidden' name='idsa' value='" + '<%=Model.ids%>' + "'></input>" +
            "<input id='results' type='hidden' name='results' value='" + '<%=Model.results%>' + "'></input>" +
        "</form>"

        );

        $('#generateReport').submit();
    }

</script>

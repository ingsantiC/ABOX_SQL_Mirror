<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Domain.Compress" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<DocumentRelationListViewModel>" %>

<script type="text/javascript">
        $(document).ready(function() {

            $('#form').on('keyup keypress', function(e) {
                var keyCode = e.keyCode || e.which;
                if (keyCode === 13) { 
                    e.preventDefault();
                    return false;
                }
            });

            function filterTable() {
                //split the current value of searchInput
                var data = $("#searchInput")[0].value.split(" ");
                var dataAnd = $("#searchInput")[0].value.split("+");
                var andOr = $("#searchInput")[0].value.indexOf("+");
                var or = $("#searchInput")[0].value.indexOf(" ");
                //create a jquery object of the rows
                var jo = $("table[isDataBody='true'] > tbody > tr");
                if (this.value == "") {
                    jo.show();
                    return;
                }
                //hide all the rows
                jo.hide();
                //Recusively filter the jquery object to get results.
                jo.filter(function(i, v) {
                    var $t = $(this);
                    var flag = true;

                    if (andOr > -1 && or > -1) {
                        var andValue = $("#searchInput")[0].value.substring(0, $("#searchInput")[0].value.indexOf(" "));
                        var orValue = $("#searchInput")[0].value.substring(andValue.length, $("#searchInput")[0].value.length);
                        var arrayAndValue = andValue.trim().split("+");
                        var arrayOrValue = orValue.trim().split(" ");
                        for (var c = 0; c < arrayAndValue.length; ++c) {
                            if ($t.text().toLowerCase().indexOf(arrayAndValue[c].toLowerCase()) == -1) {
                                flag = false;
                            }                            
                        }
                        if (flag) return flag;
                        for (var c = 0; c < arrayOrValue.length; ++c) {
                            if ($t.text().toLowerCase().indexOf(arrayOrValue[c].toLowerCase()) > -1) {
                                return true;
                            }
                        }                        
                        return flag;
                    }

                    if (andOr > -1) {
                        for (var c = 0; c < dataAnd.length; ++c) {
                            if ($t.text().toLowerCase().indexOf(dataAnd[c].toLowerCase()) == -1) {
                                flag = false;
                            }
                        }
                        return flag;
                    }
                    if (or > -1 || (!(andOr > -1) && !(or > -1))) {                        
                       for (var d = 0; d < data.length; ++d) {
                           if ($t.text().toLowerCase().indexOf(data[d].toLowerCase()) > -1) {
                               return true;
                            }
                                //return $(this).text().toLowerCase().indexOf(this.value.toLowerCase()) > -1;
                                /*if ($t.is(":contains('" + data[d] + "')")) {
                        return true;
                    }*/
                        }                        
                          return false;
                    }                    
                })
                    //show the rows that match.
                    .show();
            }

            $("#searchInput").keyup(function(e) {
                var key = e.which;
                var filterIsEmpty = $("#searchInput").val() != null && $("#searchInput").val() == "";
                if (key == 13 || filterIsEmpty) filterTable();
            }).focus(function() {
                this.value = "";
                $(this).css({
                    "color": "black"
                });
                $(this).unbind('focus');
            }).css({
                "color": "#C0C0C0"
            });
        });
    </script>

<strong>&nbsp; &nbsp; Filtrar:</strong> <%=Html.TextBox("searchInput")%> <br/>
<%
    Html.Grid(Model.GridItems.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
    .Columns(column =>
    {
        column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));

        column.For(p => p.Relationinactive ? Html.EditViewLink(p.Title, "Show", "Edit", "Documents", new { Id = p.Code })
        :  Html.ActionLink(p.Title, "Show", "Documents", new { Id = p.Code, Area = "Document", version = p.VersionLabel }, null).ToString()
        ).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Encode(false).
        Named(Html.OrderbyLink<ContentRelation>(Html.Resource("Document, Title"), x => x.Position.ToString()));
        column.For(
                    p =>
                    p.RelationType != null ?
                    Html.Image(Url.Content("~/Content/Images/"+p.RelationType.Icon),Html.Resource("Document, "+p.RelationType.Name)):
                    p.IsBidirecctional
                        ? Html.Image(Url.Content("~/Content/Images/bidirectionallink.png"),Html.Resource("Document, Bidirectional"))
                        : Html.Image(Url.Content("~/Content/Images/unidirectionallink.png"),Html.Resource("Document, Unidirectional"))
                  ).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Attributes(Style => "text-align: center").Encode(false).
                  Named(Html.Resource("Document, RelationType"));

        // Muestra icono si el documento esta bloqueado
        column.For(p =>
        Html.Image(Url.Content("~/Content/Images/doclocked.png"),p.LockedBy . ToLower() != this.ViewContext.HttpContext.User.Identity.Name.ToLower() ?
        string.Format("Documento bloqueado por el usuario {0}", p.LockedBy) : "Usted esta bloqueando este documento")).
        HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsLocked).Encode(false);

        // Muestra icono si el documento esta archivado          
        column.For(p => Html.Image(Url.Content("~/Content/Images/archive.png"), Html.Resource("Document, archived"))).
        HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).CellCondition(x => x.IsArchived).Encode(false);
        column.For(p => p.Code).Named(Html.OrderbyLink<ContentRelation>(Html.Resource("Core, Code"), x=>x.Target !=null? x.Target.Code:x.Code  ));
        column.For(p => p.EntityType).Named(Html.OrderbyLink<Document>(Html.Resource("Document, DocumentType"), x => x.EntityType.Name.ToString()));
        column.For(p => p.Author).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Author"), x => x.Author));
        if (DocumentSettings.Current.HasDocumentWorkflow)
        {
            column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.OrderbyLink<Document>(Html.Resource("Core, State"), x => x.WorkflowState, "document")).CellCondition(p => !string.IsNullOrEmpty(p.WorkflowState));
        }
        if (DocumentSettings.Current.HasVersions)
        {
            column.For(p => p.IsRecord ? Html.Image(Url.Content("~/Content/Images/record.png"), Html.Resource("Document, Record")).ToString() : p.VersionLabel).Named(Html.Resource("Document, Version")).Encode(false);
        }
        column.For(p => p.IsRelationinactive  ).Encode(false).Named(Html.OrderbyLink(Html.Resource("Document, RelationInactive"),"IsRelationinactive"));

        column.For(p => Html.ParseDate(p.DateCreated)).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));

    })
    .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Relations").ToLower())))
    .Attributes(isDataBody => "true")
    .Render();
%>
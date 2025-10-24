using System.Web;
using Adapting.Core.Contents;
using Adapting.Core.Web.Settings;

namespace Adapting.Document.Helpers
{
    using System.Text;
    using System.Web.Mvc;
    using Core.Metadata;
    using Core.Web.Extensions;
    using Microsoft.Web.Mvc;
    using System;
    using Microsoft.Web.Mvc.Html;
    using Models;
    using Adapting.Document.Domain;
    using System.Web.Mvc.Html;
    using System.Collections.Generic;
    using Adapting.Document.Services;
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Document.Utils;

    public static class FilterDocumentsExtensions
    {
       
        public static MvcHtmlString RenderFormDocumentFilter(this HtmlHelper helper, DocumentFilter model, string baseUrl)
        {
            var sb = new StringBuilder();

            sb.AppendFormat("<form method=\"get\" action=\"{0}Document/Documents/RenderList\">", baseUrl);

            sb.Append("<div id=\"Filtros\">");
            sb.Append("<fieldset id=\"Filtroscampos1\">");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderEndFormDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("</fieldset>");
            sb.Append("</div>");
            sb.Append("</form>");

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderDocumentFilter(this HtmlHelper helper, DocumentFilter model, string baseUrl, bool render)
        {
            var sb = new StringBuilder();

            sb.Append(RenderFormDocumentFilter(helper, model, baseUrl));

            sb.Append(helper.Hidden("pageSize", model.PageSize));

            sb.Append("<table class='grid'>");
            sb.Append("<tbody>");

            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderNameDocumentFilter(helper, model));
            sb.Append("</tr>");

            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderEntityTypeDocumentFilter(helper, model,baseUrl));
            sb.Append(RenderStateDocumentFilter(helper, model));
            sb.Append(helper.Hidden("isRecord", false));
            sb.Append("</tr>");

            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderCreateDateDocumentFilter(helper, model));
            sb.Append(RenderAuthorDocumentFilter(helper, model));
            sb.Append("</tr>");

            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderUpdateDateDocumentFilter(helper, model));
            sb.Append(RenderModeDocumentFilter(helper, model));
            sb.Append("</tr>");

            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderTrdVersionIdDocumentFilter(helper, model));
            sb.Append("</tr>");

            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderWorkflowDocumentFilter(helper, model, baseUrl));
            sb.Append("</tr>");
            
            sb.AppendFormat("<tr class='trAdvancedFilter' {0}>", model.ShowFullFilter ? string.Empty : "style='display: none'");
            sb.Append(RenderParentFolderDocumentFilter(helper, model));
            if (GlobalSettings.Current.UseRecycleBin)
            {
                sb.Append(RenderRemovedDocumentFilter(helper, model));
            }
            sb.Append("</tr>");

            sb.Append("</tbody>");
            sb.Append("</table>");

            sb.Append(RenderDocumentButtonsFilter(helper, model, model.PageSize, model.IsActive, render));
            sb.Append(RenderDocumentLinksFilter(helper, model, model.PageSize));

            sb.Append(RenderEndFormDocumentFilter(helper, model));

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderWorkflowDocumentFilter(this HtmlHelper helper, DocumentFilter model, string baseUrl)
        {
            var sb = new StringBuilder();

            sb.Append("<script type=\"text/javascript\">");
            sb.Append("$(document).ready(function () {");

            sb.Append("$(\"#workflow\").change(function () {");

            var action = string.Format("{0}Browser/GetWorkflowStates",baseUrl);

            sb.AppendFormat("var url = '{0}';", action);
            sb.Append("$.ajax({");
            sb.Append("url: url,");
            sb.Append("type: 'post',");
            sb.Append("dataType: \"json\",");
            sb.Append("data: 'area=Document&statesWithStateName=true&idWorkflow=' + $(this).val(),");
            sb.Append("success: function (data) {");

            var resource1 = helper.Resource("Core, SelectEntity", helper.Resource("Workflow, WorkflowState"));

            sb.AppendFormat("var selectText = '{0}';",resource1);

            sb.Append("$(\"#workflowState\").empty();");
            sb.Append("$(\"#workflowState\").append(\"<option value=''>\" + selectText + \"</option>\");");
            sb.Append("$.each(data, function (i, val) {");
            sb.Append("$(\"#workflowState\").append(\"<option value='\" + val.Id + \"'>\" + val.Name + \"</option>\");");
            sb.Append("});");
            sb.Append("}");
            sb.Append("});");

            sb.Append("});");

            sb.Append("});");

            sb.Append("</script>");
            
            sb.Append("<td class=\"tcolumna1\">");
            sb.Append("<label for=\"\">");
            sb.Append(helper.Resource("Document, StateOfWorkflow"));
            sb.Append("</label>");
            sb.Append("</td>");
            sb.Append("<td class=\"tcolumna2\" colspan=\"3\">");
            sb.Append(helper.DropDownList("workflow",
                                          new SelectList(model.AllWorkflows, "Id", "Name.SingleString",
                                                         model.Workflow != null ? model.Workflow.Id.ToString() : ""),
                                          helper.Resource(helper.Resource("Core, SelectEntity",
                                                                          helper.Resource("Workflow, DocumentWorkflow")))));
            sb.AppendFormat("<span id=\"FilterWorkflowStates\">, {0}", helper.Resource("Workflow, StateIsEqualTo"));
            sb.Append(helper.DropDownList("workflowState", new SelectList(model.AllTraslatedStates, "Value.StateName", "Key", model.State != null ? model.State.StateName : ""), helper.Resource(helper.Resource("Core, SelectEntity", helper.Resource("Workflow, WorkflowState"))),null,null,false,null,null,null,"max-width:200px"));
            sb.Append("</span>");
            sb.Append("</td>");


            return new MvcHtmlString(sb.ToString());
        }



        public static MvcHtmlString RenderAuthorDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class=\"tcolumna1\">");
            sb.Append("<label for=\"state\">");
            sb.Append(helper.Resource("Document, Author"));
            sb.Append("</label>");
            sb.Append("</td>");
            sb.Append("<td class=\"tcolumna2\">");
            sb.Append(helper.TextBox("author", model.Author));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderStateDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class=\"tcolumna1\">");
            sb.Append("<label for=\"state\">");
            sb.Append(helper.Resource("Core, State"));
            sb.Append("</label>");
            sb.Append("</td>");
            sb.Append("<td class=\"tcolumna2\">");
            sb.Append(helper.DropDownList("state", new SelectList(model.States, "key", "value", model.DocumentState), "Seleccione estado"));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }
        public static MvcHtmlString RenderModeDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();
            sb.Append("<td class=\"tcolumna1\">");
            sb.Append("<label for=\"mode\">");
            sb.Append(helper.Resource("Core, Mode"));
            sb.Append("</label>");
            sb.Append("</td>");
            sb.Append("<td class=\"tcolumna2\">");
            sb.Append(helper.DropDownList("mode", new SelectList(model.ModeAll, "key", "value", model.Mode), "Seleccione un modo"));
            sb.Append("</td>");
           
            return new MvcHtmlString(sb.ToString());
        }
        public static MvcHtmlString RenderTrdVersionIdDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();
            sb.Append("<td class='tcolumna1'>");
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(" &nbsp;");
            sb.Append("</td>");

            sb.Append("<td class=\"tcolumna1\">");
            sb.Append("<label for=\"\">");
            sb.Append(helper.Resource("Core, VersionTrd"));
            sb.Append("</label>");
            sb.Append("</td>");
            sb.Append("<td class=\"tcolumna2\" colspan=\"3\">");
            //Construccion de Select TRD

            var trdVersion = ServiceLocator.Current.GetInstance<ITrdVersionService>();
            var dicTrdVersions = new Dictionary<Guid, string>();

            foreach (var item in trdVersion.TrdVersions)
            {
                if (item.IsActive || ToolsTrdVersion.HasBeenActivated(item.Id))
                {
                    dicTrdVersions.Add(item.Id, item.IsActive ? $"{item.VersionLabel} \U0001F7E2" : $"{item.VersionLabel}");
                }
            }

            sb.Append(helper.DropDownList("listTrd", new SelectList(dicTrdVersions, "key", "value", model.TrdVersionSelected), "Seleccionar version Trd"));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderDocumentButtonsFilter(this HtmlHelper helper, DocumentFilter model, int pageSize, bool isActive, bool render)
        {
            var sb = new StringBuilder();

            //sb.Append(helper.Hidden("orderBy", !string.IsNullOrEmpty(model.ListInfo.SortColumn)?string.Format("{0},{1}",model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")

            sb.Append(helper.Button("ApplyFilter", helper.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, ""));

            if (isActive)
            {
                var urlHelper = new UrlHelper(helper.ViewContext.RequestContext);

                sb.Append(helper.Button("Remove",
                                        helper.Resource("Core, ResetFilter"),
                                        HtmlButtonType.Button,
                                        string.Format("location.href='{0}'", urlHelper.Action("ResetFilter", new { pageSize = pageSize, render = render }))
                                        ));
            }

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderDocumentLinksFilter(this HtmlHelper helper, DocumentFilter model, int pageSize)
        {
            var sb = new StringBuilder();

            var displayShowFilter = model.ShowFullFilter ? "style=\"display:none\"" : string.Empty;
            var displayHideFilter = model.ShowFullFilter ? string.Empty : "style=\"display:none\"";

            sb.AppendFormat("<a href=\"javascript:;\" id=\"showFilters\" class=\"vermas\" {1}>{0}</a>", helper.Resource("Core, MoreFilters"), displayShowFilter);
            sb.AppendFormat("<a href=\"javascript:;\" id=\"hideFilters\" class=\"vermenos\" {1}>{0}</a>", helper.Resource("Core, HideFilters"), displayHideFilter);


            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderNameDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='filterString'>");
            sb.Append("Asunto</label>");
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.TextBox("filterString", model.FilterString));
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderEntityTypeDocumentFilter(this HtmlHelper helper, DocumentFilter model, string baseUrl)
        {
            var sb = new StringBuilder();

        

            sb.Append(helper.Include().Scripts(new[] { "PopupLib.js" }).Join().Compress().Render());

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='entityType'>");
            sb.AppendFormat("{0}</label>", helper.Resource("Document, DocumentType"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append("<Select id=\"uidDocumentType\"  class=\"form-control\" name=\"uidDocumentType\">");
            sb.Append(string.Format("<option value=\"{0}\">{1}</option>", 0, "Igual a"));
            sb.Append(string.Format("<option value=\"{0}\">{1}</option>", 1, "Contiene"));
            sb.Append("</Select>");
            sb.Append(" &nbsp;");
            sb.Append(helper.TextBox("filterDocumentType", model.FilterDocumentType, new{ style = "display:none" }));
            sb.Append("<span id=\"PopupDocumentType\"  >");
            var action = string.Format("{0}Document/DocumentTypes/ShowPopupDocumentTypeSelection", baseUrl);

            sb.Append(helper.ModalPopupWithUniqueResult<EntityTypeBase, Guid>("hDocumentTypeId",
                                                                              action,
                                                                               helper.Resource("Core, SelectType"), model.DocumentType,
                                                                              "730", "500").ToHtmlString());
            sb.Append("<span>");
            sb.Append(" &nbsp;");
            sb.Append("<a href=\"#\" id=\"ClearDocumentType\">Limpiar</a>");
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }


        public static MvcHtmlString RenderCreateDateDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='dateCreated'>");
            sb.AppendFormat("{0}</label>", helper.Resource("Core, DateCreated"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.Resource("Core, for"));
            sb.Append(helper.DateTimePicker("minimumCreationDate", model.MinimumCreationDate));
            sb.Append("-");
            sb.Append(helper.Resource("Core, to"));
            sb.Append(helper.DateTimePicker("maximumCreationDate", model.MaximumCreationDate));
            sb.Append(" &nbsp;");
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderUpdateDateDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();

            sb.Append("<td class='tcolumna1'>");
            sb.Append("<label for='dateModified'>");
            sb.AppendFormat("{0}</label>", helper.Resource("Core, DateModified"));
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.Resource("Core, for"));
            sb.Append(helper.DateTimePicker("minimumModificationDate", model.MinimumModificationDate));
            sb.Append("-");
            sb.Append(helper.Resource("Core, to"));
            sb.Append(helper.DateTimePicker("maximumModificationDate", model.MaximumModificationDate));
            sb.Append(" &nbsp;");
            sb.Append("</td>");

            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderParentFolderDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();
            
            /*<td class="tcolumna2">
                <%--borrar en la version 2.8 <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { id = Model.Parent != null ? Model.Parent.Id : Guid.Empty, newMode = false }), Html.Resource("Document, SelectParentFolder"), Model.Parent, "250", "400")%> --%>
                <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                new { id = Model.Parent == null ? Guid.Empty : Model.Parent.Id, newMode = false, popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }),
                                                                Html.Resource("Document, SelectParentFolder"), Model.Parent, "900", "400")%>
                <br /><%= Html.CheckBox("includeSubFolders", Model.IncludeSubfolders) %> <%= Html.Resource("Document, IncludeSubfolders") %>
            </td>               
            <td class="tcolumna1">
                <label for="state"><%= Html.Resource("Document, Completed")%></label>
            </td>
            <td class="tcolumna2">                
                <%= Html.RadioButton("isCompleted", "true", Model.IsCompleted) %> <%= Html.Resource("Core, Yes") %>
                <%= Html.RadioButton("isCompleted", "false", Model.IsCompleted)%> <%= Html.Resource("Core, No") %>                
                <%= Html.RadioButton("isCompleted", string.Empty, Model.IsCompleted)%> <%= Html.Resource("Core, All") %>
            </td>  */
            sb.Append("<td class=\"tcolumna1\" style=\"display:none\">");
            sb.Append("<label for=\"state\">");
            sb.Append(helper.Resource("Document, ParentFolder"));
            sb.Append("</label>");
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2' style=\"display:none\">");
            //borrar en la version 2.8 <%=Html.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", Url.Action("ShowPopupFolderSelection", "Folders", new { id = Model.Parent != null ? Model.Parent.Id : Guid.Empty, newMode = false }), Html.Resource("Document, SelectParentFolder"), Model.Parent, "250", "400")%>
            var url = new UrlHelper(HttpContext.Current.Request.RequestContext);
            sb.Append(helper.ModalPopupWithUniqueResult<INode, Guid>("hFolderId", url.Action("ShowPopupFolderSelectionWithFilter", "Folders",
                                new { id = model.Parent == null ? Guid.Empty : model.Parent.Id, newMode = false, popupHolderSelector = false, allowOnlyFolders = true, SimpleCaseFolderResult = true, prefix = "hFolderId", popupName = "hFolderId" }),
                                                                helper.Resource("Document, SelectParentFolder"), model.Parent, "900", "400"));
            sb.Append(helper.CheckBox("includeSubFolders", model.IncludeSubfolders));
            sb.Append(helper.Resource("Document, IncludeSubfolders"));
            sb.Append(" &nbsp;");
            sb.Append("<a href=\"#\" id=\"ClearFolderParent\">Limpiar</a>");
            sb.Append("</td>");
            return new MvcHtmlString(sb.ToString());
        }

        public static MvcHtmlString RenderRemovedDocumentFilter(this HtmlHelper helper, DocumentFilter model)
        {
            var sb = new StringBuilder();
            sb.Append("<td class=\"tcolumna1\">");
            sb.Append("<label for=\"removed\">");
            sb.Append(helper.Resource("Core, ReclyceBinMoved"));
            sb.Append("</label>");
            sb.Append("</td>");
            sb.Append("<td class='tcolumna2'>");
            sb.Append(helper.CheckBox("includeRemoved", model.IncludeRemoved));
            sb.Append("</td>");
            return new MvcHtmlString(sb.ToString());
        }


    }
}

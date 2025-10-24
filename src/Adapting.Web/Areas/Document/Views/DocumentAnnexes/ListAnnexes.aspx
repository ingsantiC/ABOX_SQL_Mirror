<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Contents" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Core.Membership" %>



<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    Inherits="System.Web.Mvc.ViewPage<DocumentAnnexListViewModel>" %>


<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">
      <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>
</asp:Content>
<asp:Content ID="ContentListAnnexes" ContentPlaceHolderID="MainContent" runat="server">

      <div id="tabBasicData" class="tab-content">
        <div id="listadoentabs">
                <%using (Html.BeginForm("MultipleDelete", "DocumentAnnexes", FormMethod.Post, new { id = "form", name = "form" }))
                  {%>

                  <%=Html.Hidden("page")%>
                  <%=Html.Hidden("pageSize")%>

                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.PagedItems.TotalItems, "Caccionesmultiples") %>
                </div>
                    <% if (GlobalSettings.Current.UseRecycleBin)
                        {%>
                        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Anexos"), true, true)%>
                            <% Html.Grid(Model.PagedItems)
                                .Columns(column =>
                                {
                                    if (Model.IsSelectable)
                                    {
                                        column.For(p => "<span class='notdraggablezone'>" + Html.CheckThis(p.Id) + "</span>").Named(Html.CheckAll("listadoentabs")).Encode(false);
                                    }

                                    column.For(p => string.Format("<span id=\"{0}\"></span>", p.Id)).Named("").HeaderAttributes(new Hash(Class => "tcolumnapeq")).Encode(false);

                                    column.For(p => this.ViewContext.HttpContext.User.IsInRole(Role.Admin) || this.ViewContext.HttpContext.User.IsInRole(Role.Partner) || this.ViewContext.HttpContext.User.IsInRole(Role.SuperUser) ?
                                                 Html.FileImageActionLink(p, "GetFile", "File", new { area = "Network", id = p.Id, repository = p.RepositoryName }, true) : Html.Image(MimeHelper.MimeTypeImageSource(p.MimeType))).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");

                                    column.For(p => p.Name.ToString()).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Name"),"Name"));

                                    column.For(p => !p.AuthorName.IsNullOrEmpty()
                                                     ? string.Format("{0}", Html.ActionLink(p.AuthorName, "Show", "Users", new { Id = p.AuthorName, Area = "Network" }, null) ) : "").Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, Author"), "AuthorName"));

                                    column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));

                                    column.For(p => p.NumberOfPages).Named(Html.OrderbyLink(Html.Resource("Document, NumberOfPages"),  "NumberOfPages"));

                                    column.For(p => p.Size.ParseFileSize()).Named(Html.OrderbyLink(Html.Resource("Core, Size"), "Size"));

                                    column.For(p => p.Parent != null ? Model.GetSourceAnnex(p.Parent.Id) : Model.GetSourceAnnex(Guid.Empty)).Named(Html.Resource("Core, SourceCode"));
                                })
                            .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, AnnexesSecondary").ToLower())))
                            .Render();
                         %>
                       <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Anexos"), true, true)%>
                    <% }%>
                <%}%>
        </div>
    </div>

   
</asp:Content>

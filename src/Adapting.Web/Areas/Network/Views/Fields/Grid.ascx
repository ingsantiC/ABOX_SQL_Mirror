<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers"%>
<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
<%@ Import Namespace="Adapting.Common.Interfaces" %>
 <script type="text/javascript">
     $(document).ready(function() {
         $(".item_check").click(function() {
             $(this).parents("tr").toggleClass("gridrow_selected");
         });
     });
 </script>
 
       <%
        Html.Grid(Model.Items)
            .Columns(column =>
                         {
                             column.For(p => p.Position.ToString()).Named("#").Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq")); ;
                             column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                             column.For(
                                 p =>
                                 Html.EditViewLink(
                                     string.IsNullOrEmpty(p.Name.ToString(Thread.CurrentThread.CurrentCulture.Name))
                                         ? Html.Resource("Core, UnAvaliableTranslate",
                                                         Thread.CurrentThread.CurrentCulture.Name)
                                         : p.Name.SingleString, "Show", "Edit", "Fields",
                                     new
                                         {
                                             Id = p.Id,
                                             entity = Model.EntityName,
                                             type = Model.EntityType,
                                             sortable = Model.Sortable
                                         })).Encode(false).HeaderAttributes(
                                 new Hash(Class => "tcolumnagran", scope => "col"))
                                 .Named(Html.Resource("Core, Name"));
                             column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                             column.For(p => Html.Resource("Core, " + p.Type)).Named(Html.Resource("Core, Format"));
                             column.For(p => p.Schema.Name.ToString()).Named(Html.Resource("Core, Schema"));
                             column.For(p => Html.Resource("Core, " + p.Schema.Entity)).Named(Html.Resource("Core, Category"));
                             column.For(p => p.Compulsory ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Compulsory"));
                             column.For(p => p.Searchable ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Searchable"));
                             column.For(p => p.Featured ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Featured"));
                             column.For(p => p.Compressible ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Encode(false).Named(Html.Resource("Core, Compressible"));
                             column.For(p => Html.OrderingButtons(p.Id.ToString(), p, Model.Items.Cast<ISortable>())).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));
                         })
            .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoFields")))
            .Render();
                     %>

<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="Adapting.Network.Helpers"%>

<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.News.Models.EventListViewModel>" %>

<%@ Import Namespace="Adapting.News.Domain" %>

<%@ Import Namespace="Adapting.Common.Interfaces" %>
 <script type="text/javascript">
     $(document).ready(function () {

         $(".item_check").click(function () {

             $(this).parents("tr").toggleClass("gridrow_selected");

         });
     });
 
 </script>
                       
        <%
         Html.Grid(Model.Items)
             .Columns(column =>
                          {
                              column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll()).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));
                              
                              column.For(p => Html.EditViewLink(p.Name, "Show", "Edit", "Events", new { Id = p.Id, itemId = p.Article.Id })).Encode(false).Named(Html.OrderbyLink<Event>(Html.Resource("Core, Name"), x => x.Name));
                              
                              column.For(p => p.StartDate).Named(Html.OrderbyLink(Html.Resource("News, StartDate"),"StartDate"));
                              column.For(p => p.EndDate).Named(Html.OrderbyLink(Html.Resource("News, EndDate"),"EndDate"));
                              column.For(p => Html.OrderingButtons(p.Id.ToString(), "&itemId=" + Model.Article.Id, p, Model.Items.Cast<ISortable>())).Encode(false).HeaderAttributes(new Hash(style => "width:15%"));
                          })
                          .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("News, Events").ToLower()))
                          .Render();
           %>
        
       

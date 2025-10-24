<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Tasks" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    
    <script type ="text/javascript">

        var table = document.getElementById('ListContentTaskAbox').childNodes[0].nextSibling.children[1].children;
        var array = Array.from(table);
        array.map((element, i) => {

            element.firstChild.innerHTML = (i = i + 1);

        });

    </script>

    <div id="ListContentTaskAbox">

        <%Html.Grid(Model.Items).Columns(column => {

                                    column.For(p => "").Named("#").HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                    column.For(p => Html.ActionLink(p.Name.SingleString, "Show", "Tasks", new { Id = p.Id }, new { }) ).Named(Html.Resource("Core, Name")).Encode(false);
                                    column.For(p => p.DateCreated).Named(Html.Resource("Core, DateCreated")).Encode(false);
                                    column.For(p => p.Category != null ? p.Category.Name.SingleString : string.Empty).Named(Html.Resource("Core, Category")).Encode(false);
                                    column.For(p => p.UserCreator).Named(Html.Resource("Core, Author")).Encode(false);

                                }).Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoTasks"))).Render(); %>

    </div>
    

</asp:Content>
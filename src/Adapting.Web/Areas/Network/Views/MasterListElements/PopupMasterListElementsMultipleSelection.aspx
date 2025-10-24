<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import Namespace="MvcContrib.UI.Grid"%>
<%@ Import Namespace="MvcContrib.Pagination"%>

<%@ Page Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.Contents.MasterListElementPopupViewModel>" %>

<%@ Import Namespace="Adapting.Network.Models.Contents" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ItemList" runat="server">
     
    <script type="text/javascript">
        $("#filterString").keyup(function(event){
            if(event.keyCode == 13){
                $("button[name=ApplyFilter]").click();
            }
        });
         </script>

   <div id="<%=Model.PopupName %>Filtros" class="Filtros">
    <fieldset id="<%=Model.PopupName %>Filtroscampos1">
      <%= Html.Hidden("pageSize") %>
    <table id="filterTable" class="grid dosfields">
        <tbody>
        <tr>
            <td class="tcolumna1"><label for="filterString"><%= Html.Resource("Core, Name")%> /<%= Html.Resource("Core, Code")%></label></td>
            <td class="tcolumna2"><%= Html.TextBox("filterString") %></td>                  
        </tr>            
       </tbody>
    </table> 
      <%=Html.Hidden("orderBy", !string.IsNullOrEmpty(Model.ListInfo.SortColumn)?string.Format("{0},{1}",Model.ListInfo.SortColumn,Model.ListInfo.SortAscending.ToString().ToLower()):"")%>
      <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Button, "Search('" + Model.SelectedIds + "','" + Model.PopupName + "','" + Url.Action("ShowPopupMasterListElementMultipleSelection", "MasterListElementsExtension", new { masterListId = Model.MasterList == null ? string.Empty : Model.MasterList.Id.ToString(), popupName = Model.PopupName }) + "')")%>
      <% if (!string.IsNullOrEmpty(((MasterListElementFilter)Model.Filter).FilterString))
      {%>
            <%= Html.Button("RemoveFilter", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, "ResetFilter('" + Model.SelectedIds + "','" + Model.PopupName + "','" + Url.Action("ShowPopupMasterListElementMultipleSelection", "MasterListElementsExtension", new { masterListId = Model.MasterList == null ? string.Empty : Model.MasterList.Id.ToString(), popupName = Model.PopupName }) + "');")%>
      <%} %>
     
    </fieldset>
   </div>
   
<div id="<%=Model.PopupName%>PopupListContent">
<%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, MasterListElement"), true, Model.Filter.IsActive, true, string.Format("{0}Popup",Model.PopupName), string.Empty)%>

<%Html.Grid(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize))
        .Columns(column=>
                                     {
                                         column.For(
                                             p =>
                                             !p.IsInactive || Model.IsPartnerOrSuper ? Html.CheckBox("user_" + p.Code, Model.Selected.Contains(p),
                                                           new{value = p.Code,Class = "item_check"}) : null)
                                                            .HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                                        column.For(p => string.Format("<span id=\"code-element_{0}\">{1}</span>", p.Id, p.Code))
                                            .Named(Html.Resource("Core, Code")).Encode(false);
                                         column.For(
                                             p =>
                                             string.Format("<span id=\"line-user_{0}\">{1}</span>", p.Code, !p.IsInactive ? p.Value.SingleString : string.Format("{0} ({1})", p.Value.SingleString, Html.Resource("Core, Inactive")))).
                                             Named(Html.Resource("Core, Name")).Encode(false);
                                         column.For(p => p.IsInactive ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Named(Html.Resource("Core, Hidden"));
                                    })
                                    .Empty(Html.Resource("Core, NoEntityFound", Html.Resource("Core, MasterListElements").ToLower()))
                                    .Render(); %>
                                    
<%=Html.ExtendedPager(Model.All.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("Core, MasterListElement"), false, Model.Filter.IsActive, true, string.Format("{0}Popup", Model.PopupName), string.Empty)%>


</div>

</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="SelectedList" runat="server">

<div id="<%= Model.PopupName %>-picker-target-list" class="picker-target-list">
<% foreach (var masterListElement in Model.Selected) {%>
    <span class="row" id="target-user_<%= masterListElement.Code %>"><%= masterListElement.Value.SingleString %></span>
<% } %>
</div>
</asp:Content>

<asp:Content ContentPlaceHolderID="SelectedComands" ID="SelectedComandsContent" runat="server">
    <input name="Borrar" type="submit" onclick="$('#<%= Model.PopupName %>-picker-target-list').empty();$('.item_check').attr('checked',false)" value="Borrar selección" />
</asp:Content>

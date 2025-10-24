<%@ Import Namespace="Adapting.Network.Web.Models.Dialogs"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<SelectorPopupViewModel>" %>

<label id="txt<%= Model.ItemName %>"><%= Model.Names ?? Html.Resource("Core, None") %></label>

<%= Html.Hidden(Model.ItemName, Model.Ids) %>           

(<a href="javascript:;" onclick="openDialogPopup('<%= Model.ItemName %>');return false;"><%=Html.Resource("Core, Edit") %></a>)

<div id="Popup<%= Model.ItemName %>" title="<%= Model.Title %>"></div>
<script type="text/javascript">
    buildPopup('<%= Model.ItemName %>', '<%= Model.Result %>', '<%= Model.PopupUrl %>');
</script>
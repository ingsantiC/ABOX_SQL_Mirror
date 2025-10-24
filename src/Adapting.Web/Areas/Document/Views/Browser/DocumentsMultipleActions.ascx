<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<BrowserViewModel>" %>

<script type="text/javascript">
    function RequestActionConfirmation(message, action) {
        if (CheckSelectedItems()) {
            if (confirm(message)) {
                SubmitFormAction(action);
            }
        }
        else {
            alert('<%= Html.Resource("Core, NoItemSelected") %>');
        }
    }

    function ExecuteDocumentAction(action) {

        if (CheckSelectedItems()) {
        
            if (action.indexOf("CopyTo") != -1 || action.indexOf("MoveTo") != -1) {

                $("#form").attr("action", action);

                $('#PopupFolderSelection').dialog("open");


            }
            else {
                SubmitFormAction(action);
            }
            
        }
        else {
            $("select[id=moreMultipleActions]").val('');
            alert('<%= Html.Resource("Core, NoItemSelected") %>');
        }

    }

    function SubmitFormAction(action) {
        $('#form').attr("action", action);
        $('#form').submit();
    }
</script>
<div>
    <%
        foreach (var action in Model.ButtonActions)
        {%>
            <%=Html.Button(action.Action + "Button", action.ActionName, HtmlButtonType.Button,
                                            !action.HasMessage
                                                ? string.Format("javaScript:RequestActionConfirmation('{0}','{1}');",
                                                                action.Message,
                                                                Url.Action(action.Action, action.RouteValues))
                                                : string.Format("javaScript:ExecuteAction('{0}')",
                                                                Url.Action(action.Action, action.RouteValues)))%>
        <%} %>
        
        <%
        if (Model.DropDownActions!=null &&  Model.DropDownActions.Count>0)
        {
            var dictionary = new Dictionary<string, string>();

            foreach (var action in Model.DropDownActions)
            {
                //TODO: Falta buscar una forma de ejecutar acciones con confirmación desde el combo. 

                dictionary.Add(Url.Action(action.Action, action.RouteValues), action.ActionName);
            }
            %>

            <%=Html.DropDownList("moreMultipleActions", new SelectList(dictionary, "key", "value"), Html.Resource("Core, MoreActions"),
                                                              new { onchange = "javascript:ExecuteDocumentAction(this.value);" })%>
        <%} %>
</div>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Web.Models.Contents.FieldViewModel>" %>
    
    
 <asp:Content runat="server" ID="Head" ContentPlaceHolderID="Head">
    
     <%=Html.Include().Scripts(new[] { "ListFunctions.js", "OrderFunctions.js" }).Join().Compress().Render()%>

    <script type="text/javascript" language="javascript">
        controller = "Fields";
        area = "Core";

        $(document).ready(function () {
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Core/" + controller + "/Grid",
                data: "schemaId=" + $("#schemaId").val() + "&entity=<%=Model.EntityName%>&sortable=<%=Model.Sortable%>&type=<%=Model.EntityType%> ",
                dataType: "html",
                success: function (msg) {
                    $("#ajaxGrid").append(msg);
                }
            });
        });

        $(document).ready(function () {

            $("#PopupFolderCopySelection").dialog({
                modal: true,
                open: LoadPopupSchemas,
                autoOpen: false,
                height: 666,
                width: 913,
                buttons: {
                    cancel: function () {
                        $(this).dialog('close');
                    },
                    accept: function () {
                        var obj = $("#PopupFolderCopySelection .row");
                        var id;
                        var ids = "";

                        if (obj.length > 0) {
                            var val = obj[0];
                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            $("#schemaId").val(id);
                            $('#form').submit();
                        }
                        $(this).dialog('close');
                    }
                }
            });
        });

        function LoadPopupSchemas() {
           
            $('.ui-dialog-buttonpane button:contains(cancel)').html($("#cancel").val());
            $('.ui-dialog-buttonpane button:contains(accept)').html($("#accept").val());

            $.get(AppConfig.baseUrl + "Core/Schemas/ShowSchemasPopup", { entity: $("#entity").val(), singlePopup: true }, function (data) {
                $("#PopupFolderCopySelection").html(data);
            });

        }
        </script>

 </asp:Content>   

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <div id="" class="tab-content">
        <div class="listadoentabs">
            <%using (Html.BeginForm("MultipleDelete", "Fields", FormMethod.Post, new { id = "form" }))
              { %>
            <%= Html.Hidden("schemaId", Model.CurrentSchema == null ? "" : Model.CurrentSchema.Id.ToString() ) %>
            <%= Html.Hidden("entity", Model.EntityName) %>
            <div id="ListContent">
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    <div class="Caccionesindependientes">
                        <%= Html.Button("newField", Html.Resource("Core, NewEntity", Html.Resource("Core, Metadata").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New", "Fields", new { schemaId = Model.CurrentSchema != null ? Model.CurrentSchema.Id : 0, entity=Model.EntityName, type=Model.EntityType, sortable=Model.Sortable}) + "'")%>
                    </div>
                </div>
                <div id="ajaxGrid">
                </div>
                <div class="Caccioneslistado">
                    <%= Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples") %>
                    <div class="Caccionesindependientes">
                        <%= Html.Button("newField", Html.Resource("Core, NewEntity", Html.Resource("Core, Metadata").ToLower()), HtmlButtonType.Button, "location.href='" + Url.Action("New", "Fields", new { schemaId = Model.CurrentSchema != null ? Model.CurrentSchema.Id : 0, entity = Model.EntityName, type = Model.EntityType, sortable = Model.Sortable }) + "'")%>
                    </div>
                </div>
                <%} %>
            </div>
        </div>
    </div>
    <div id="PopupFolderCopySelection" title="<%= Html.Resource("Core, SelectSchema ") %>">
    </div>
    <% Html.RenderPartial("ViewEntitySuperiorActions", Model); %>
</asp:Content>
<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="UserActionsContent" runat="server">
    <%=Html.DrawRelatedActionBox(Model.RelatedActions) %>
</asp:Content>

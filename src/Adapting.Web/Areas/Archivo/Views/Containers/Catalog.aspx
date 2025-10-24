

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/Site.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerViewModel>" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>

<asp:Content ID="BrowserHeader" ContentPlaceHolderID="masterHead" runat="server">
    <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"))%>
</asp:Content>
<asp:Content ID="Content5" ContentPlaceHolderID="ContentWrapper" runat="server">

    <script type="text/javascript">
        $(document).ready(function() {
            $(function() {

                $("#ajaxLoader").ajaxStart(function() {
                    $(this).show();
                });
                $("#ajaxLoader").ajaxStop(function() {
                    $(this).hide();
                });
            });

            $("#leftbrowser").treeview({
                url: AppConfig.baseUrl + "Catalog/GetChildContents",
                currentfolder: "<%=Model.Item.Id %>"
            });
            
            $("#PopupFamilySelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadPopupFamily,
                autoOpen: false,
                height: 530,
                width: 350,
                position: "top",
                buttons: {
                    Cancel: function() {
                        $(this).dialog('close');
                    }
                }
            });

        });
        
        function ChangeFolder() {
            $('#PopupFamilySelection').dialog("open");
        }

    </script>

    <div id="Ccontenidocontenido3columnas">
        <div id="Cexplorador" class="Cexploradorcatalogo">
            <h2>
                Explorador</h2>
            <ul id="leftbrowser" class="filetree treeview-famfamfam">
            </ul>
            <div style="display: none; width: 100%; text-align: center;" id="ajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" /></div>
        </div>
        <div id="Ctextocontenido" class="explorador">
            <div id="Ubicacion">
            </div>
            <%if (Model.Item.Parent != null)
              {%>
            <h2>
                <%=Html.ActionLink(Model.Item.Name, "Show", "Containers", new { Id = Model.Item.Id }, new { })%>
                (<%=Html.ActionLink(Html.Resource("Core, Edit").ToLower(), "Edit", "Containers", new { Id = Model.Item.Id }, new { })%>)
            </h2>
            <%}
              else
              {%>
            <h2>
                <%=Html.Label(Model.Item,"NombreContenedor",Model.Item.Name)%>
            </h2>
            <%}%>
            <%using (Html.BeginForm("MultipleDelete", "Containers", FormMethod.Post, new { id = "form" }))
              { %>
            <%=Html.Hidden("currentFamily", Model.Item.Id)%>
            <%=Html.Hidden("destinationFamily")%>
            <div id="familyListContent">
                <div id="Subcarpetas">
                    <h3>
                        Familias</h3>
                    <div class="Subcarpetasacciones">
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, 1,
                                               "Subcarpetasaccionesmultiples")%>
                        <div class="Subcarpetasaccionesindependientes">
                            <%=Html.Button("newFamily","Nueva familia",HtmlButtonType.Button, string.Format("location.href=\"{0}\"", Url.Action("New", "Containers", new { parentId = Model.Item.Id })))%>
                        </div>
                    </div>
                    <%Html.RenderPartial("SubContainersList", Model); %>
                </div>
                
            </div>

            <%} %>
        </div>
    </div>
    <div id="PopupFamilySelection" title="Seleccione una familia">
    </div>
</asp:Content>
<asp:Content ContentPlaceHolderID="MenuPlaceHolder" ID="CatalogMenuContent" runat="server">
    <div id="Cmenu1">
        <%=Html.DrawActionBox(Url, Model.RelatedActions)%>
    </div>
</asp:Content>

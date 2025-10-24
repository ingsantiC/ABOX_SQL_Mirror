<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>





<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<DocumentAnnexListViewModel>" %>


<asp:Content ID="Content2" ContentPlaceHolderID="ContentBody" runat="server">
    <div id="PopupAnnexForComent" style="height:100%; display:flex; flex-direction:column; justify-content:space-between">
        <div id="gridAnnex">
            <% Html.Grid(Model.Items)
                .Columns(column =>
                {
                    column.For(p => Html.CheckThis(p.Id)).Named("").HeaderAttributes(new Hash(Class => "tcolumnapeq")).Encode(false);
                    column.For(p => Html.FileImageActionLink(p, "Show", "DocumentAnnexes", new { id = p.Id, itemId = p.Parent.Id}, true)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                    column.For(p => p.Name.ToString()).Named(Html.Resource("Core, Name")).Encode(false);
                    column.For(p => p.AuthorName).Named(Html.Resource("Document, Author"));    
                    column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.Resource("Core, DateCreated"));
                    column.For(p => p.NumberOfPages).Named(Html.Resource("Document, NumberOfPages"));
                    column.For(p => p.Size.ParseFileSize()).Named(Html.Resource("Core, Size"));

                }).Empty(string.Format("<p class='empty' style='text-align: center;font-size: 15px; opacity:0.4; padding-bottom: 2px;'>No hay anexo secundario</p>")).Render();%>
        </div>

        <div id="Popupseleccionados">
            <div id="PrefijoList" class="picker-target-list"></div>
       </div>

        <script type="text/javascript">
            //Evento se dispara en cada input de tipo checkbox
            $("input:checkbox").on('click', function () {

                //Tomamos el Id del checkbox clickeado + el div padre  + el nombre del checkbox clickeado
                var chkId = $(this).attr("value");
                var selectedsdiv = $(this).parents("#PopupAnnexForComent").find(".picker-target-list");
                var selectedName = $(this).parent().parent().find("td")[2];

                var $box = $(this);

                //Si esta checked se añade el span con los datos
                if ($box.is(":checked")) {
                    selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $(selectedName).text() + ' </span> ');
           

                    var group = "input:checkbox[name='" + $box.attr("name") + "']";
    
                    $(group).prop("checked", false);
                    $(".row").remove();
                    $box.prop("checked", true);
                    selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $(selectedName).text() + ' </span> ');

                    $(".row").on("click", function () {
                        console.log("2")
                        deletetarget(this);
                    });
                } else {
                    
                    $box.prop("checked", false);
                    $(".row").remove();
                }
            });


            //Función para borrar un item seleccionado
            function deletetarget(p) {
                var thisId = $(p).attr("Id");
                var Id = thisId.substring(7, thisId.length);
                
                $(p).parents("#PopupAnnexForComent").find("#" + Id).attr("checked", false);
                $(p).parents("#PopupAnnexForComent").find("#check_all").attr('checked', false);
                $(p).remove();
            }
        </script>
    </div>
</asp:Content>
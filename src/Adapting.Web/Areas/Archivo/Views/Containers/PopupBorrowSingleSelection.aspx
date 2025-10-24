<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<dynamic>" %>

<asp:Content ID="Content2" ContentPlaceHolderID="ScriptSetup" runat="server">
    <%=Html.Include().Scripts(new[] {"jquery-ui-treeview.js", "jquery.treeview.async.js", "jquery-1.7.0.min.js","jquery.autocomplete.min.js","BrowserContainerLib.js"}).Join().Compress().Render()%>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentBody" runat="server">
    
<script type="text/javascript">
    $(document).ready(function () {

        $.ajax({
            url: '<%=Url.Action("GetAllServices","Services")%>',
            cache: false,
            success: function (jsondata) {
                if (jsondata != "") {
                    $("#txtBorrow").autocomplete(jsondata, {
                        parse: function (data) {
                            var rows = new Array();
                            for (var i = 0; i < data.length; i++) {
                                rows[i] = { data: data[i], value: data[i].Name, result: data[i].code };
                            }
                            return rows;
                        },
                        select: function (event, ui) {
                            alert("entro");
                            $("#idBorrow").val(ui.item.value);
                        },
                        formatItem: function (item) {
                            return item.name + " (" + item.code + ")";
                        },
                        formatMatch: function (item) {
                            return item.code + " " + item.name;
                        },
                        formatResult: function (item) {
                            return item.name + " (" + item.code + ")";;
                        },
                        placeHolder: "code/name",
                        matchContains: true,
                        delay: 40,
                        autofill: true,
                        selectFirst: false,
                        highlight: false,
                        width: 342,
                        multiple: false
                    });
                }
            }
        });
    });
</script>

<div>
    <%=Html.TextBox("txtBorrow","",new {placeholder = "Code/Name",style="width:200px"}) %>
    <%-- lo deseable seria guardar en el campo oculto el id del prestamo seleccionado, pero 
        por alguna razon el select: del autocomplete no hace caso--%>
    <%=Html.Hidden("idBorrow") %>
</div>

</asp:Content>



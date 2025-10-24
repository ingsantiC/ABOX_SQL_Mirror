<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Network.Web.Models.Membership" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings"%>
<%@ Import Namespace="MvcContrib.UI.Grid.ActionSyntax" %>
<%@Import Namespace=" Adapting.Network.Models.Membership" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.BaseContactListViewModel>" %>
<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
        <script type="text/javascript" src="//cdn.datatables.net/1.12.1/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="../../../../Content/Css/datatable.css"/>

    <%=Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js")) %>
    <script type="text/javascript">
        $(document).ready(function (){
            var resume_table = document.getElementsByClassName("grid")[1];
            console.log(resume_table);
            const table = $(resume_table).DataTable({
                "language": {
                    "url": "//cdn.datatables.net/plug-ins/1.10.16/i18n/Spanish.json"
                }
            });
            console.log(table);
            var url = window.location.origin;
            var contact = $("#baseContactType option:selected").val();
            var link = url + "/" + contact + "/" + contact + "/new/";          
            console.log(link);
 
            $("#baseContactType").change(function () {
                link = url + "/" + this.value + "/" + this.value + "/new/";
                console.log(link);   
            });
            $(".new").click(function () {
                window.location.href = link;
            });
            $(".delete").click(function () {
                var count = $("#countCheckUser")[0].innerHTML;
                count = count.replace("(", "").replace(")", "");
                console.log(count);
                if (count == 0) {
                    alert("Seleccione una o mas casillas de verificacion para continuar");
                    return;
                }
                var resp = window.confirm("Desea ccontinuar esta operacion?");
                if (!resp) {
                    return;
                }
                var valores = "";
                for (var i =1, row; row = resume_table.rows[i]; i++) {
                    col = row.cells[0];
                    var check = $(col).find("input[type=checkbox]")[0];
                    console.log(check);
                    if (check.checked) {
                        console.log(check.value);
                        valores = valores + check.value+";";
                    }
                    //for (var j = 0, col; col = row.cells[j]; j++) {
                    // console.log(`Txt: ${col.innerText} \tFila: ${i} \t Celda: ${j}`);
                    //}
                }
                console.log(valores);
                MultipleDelete(valores, contact);
            });
//            borrado multiple
            function MultipleDelete(valors, ContactType) {
                let dataJson = '{"valors": "' + valors + '","ContactType":"' + ContactType + '"}';
                console.log(dataJson);
                let sendData = JSON.parse(dataJson);
                console.log(sendData, dataJson);
                $.ajax({
                    url: '<%=Url.Content("~/Core/BaseContact/MultipleDelete") %>',
                    dataType: 'json',
                    type: 'POST',
                    data: sendData,
                    success: function (value) {
                        window.location.reload();
                    },
                    error: function (xhr, status, error) {
                        //   var err = eval("(" + xhr.responseText + ")");
                        console.log(xhr);
                        // alert("Ha ocurrido un error ");
                        alert(error);
                    }
                });
            }
        });
        //contador de check
        function countChecked() {
            //para la lista de usuarios
            var countUser = $("#ListContent input:checked").length;
            if ($("input[name='toggle_check']").is(':checked')) {
                countUser = countUser - 1;
            }
            $("#countCheckUser").html("(" + countUser + ")");
        };
        $("input[type=checkbox]").live("click", countChecked);
    </script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
 
    <%using (Html.BeginForm("Search", "Search", FormMethod.Get))
      {%>
            <div id="Busqueda">
                    <%=Html.Hidden("module", "Core")%>
                    <% Html.RenderAction("LoadSearchBox", "Search", new { area = "Network", module="Network", entity="User" });%>
            </div>
    <%}%>
    <% var contact = Model.Filter as BaseContactFilter;
        Model.PagedItems = Model .Items .AsPagination(Model .ListInfo.Page, Model.ListInfo.PageSize);
     %>
     <%using (Html.BeginForm("List", "BaseContact", FormMethod.Get))
       {%>
            <div id="Filtros">
                <fieldset id="Filtroscampos1">
                    <% Html.RenderPartial("ListFilter", Model.Filter); %> 
                    <%= Html.Button("ApplyFilter", Html.Resource("Core, ApplyFilter"), HtmlButtonType.Submit, "")%>
                    <%if (Model.Filter.IsActive)
                    { %>
                        <%= Html.Button("Remove", Html.Resource("Core, ResetFilter"), HtmlButtonType.Button, string.Format("resetFilter();location.href='{0}'", Url.Action("ResetFilter", new { paseSize = Model.ListInfo.PageSize})))%>
                    <%} %>      
                </fieldset>
            </div>
    <%}%>
    <div id="ListContent">
        <div class="Caccionesindependientes">
            
            <%= Html.Button("new","Nuevo contacto", HtmlButtonType.Button,"", new{  @class="new" } )%>
            <%= Html.Button("Delete","Eliminar contacto", HtmlButtonType.Button,"",new{  @class="delete" } )%>
       </div> 
<%--        <%=Html.ExtendedPager(Model.PagedItems,contact.BaseContactType, true, false)%>--%>
        <% Html.Grid(Model.Items).Columns(column =>{
                column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll() +" "+ Html.Label("countCheckUser", "(0)", new { id = "countCheckUser" })).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnamed"));
                column.For(p => Html.ActionLink(p.Name + " " +p.LastName , "Show", new { Id = p.Id, area = p.GetType().Name, Controller = p.GetType().Name })+" "+ Html.ActionLink("(Editar contacto)" , "Edit", new { Id = p.Id, area = p.GetType().Name, Controller = p.GetType().Name })).Named(Html.OrderbyLink<BaseContact>(Html.Resource("Core, Name"), x => x.Name)).Encode (false);
                column.For(p => p.Code).Named(Html.Resource("Core, Code"));
                column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated"));
                column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified"));
                column.For(p => p.Email).Named(Html.Resource("Core, Email"));
                column.For(p => p.Enabled ? Html.Image("~/Content/Images/approve.png", Html.Resource("Core, Yes")) : Html.Image("~/Content/Images/reject.png", Html.Resource("Core, No"))).Named(Html.Resource("Core, Enabled"));
            }).Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Core, ContactDataBaseLink").ToLower()))).Render(); %>
        <div class="Caccionesindependientes">
            <%= Html.Button("new","Nuevo contacto", HtmlButtonType.Button,"",new{  @class="new" } )%> 
            <%= Html.Button("Delete","Eliminar contacto", HtmlButtonType.Button,"",new{  @class="delete" } )%>
        </div>
<%--        <%=Html.ExtendedPager(Model.PagedItems, contact.BaseContactType , false, false)%>--%>
    </div>
   
</asp:Content>

<%@ Import Namespace="Adapting.Network.Controllers" %>
<%@ Import Namespace="Adapting.Core.Membership" %>

<%@ Page Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<User>" %>

<div id="Edatos">
    <ul>
        <li>
            <%= Html.ActionLink(string.Format("{0} {1}", Model.FirstName, Model.LastName),"Edit","Account",new { area = "Network", Id = Model.Id }, null) %></li>
    </ul>
</div>
<ol>
    <li><%= Html.ActionLink<LoginController>(c => c.Logout(), Html.Resource("Core, SignOut"), null)%></li>
</ol>


<% bool exist = LoginController.IsExistReference();
    if (exist)
    {%>
<% Html.RenderPartial("NotificacitionImport"); %>
<% }  %>


<script>
    //ControlTabs();
    
    $(document).ready(function () {
        $.each($("#ModuleTabs > li > ul > li > ul"), function (i, v) {
            var liCount = $(v).find("li").length;
            if (liCount > 38) {
                $(v).css({
                    "overflow-y": "scroll",
                    "overflow-x": "hidden",
                    "height": "450px"
                });
                $("li a", v).css({
                    "font-size": "9.7px"
                });
            }
        });
  
    });

    function ControlTabs() {
        var currentDomain = window.location.hostname;
        var fechaActual = new Date();
        var limit = 30;
        if (window.localStorage) {
            var diaActual = fechaActual.getDate();
            var mesActual = fechaActual.getMonth() + 1;
            var anioActual = fechaActual.getFullYear();
            var fechaActualString = diaActual + '/' + mesActual + '/' + anioActual;

            var clavesLocalStorage = Object.keys(localStorage);
            clavesLocalStorage.forEach(function (clave) {
                if (clave.includes("tabCount_")) {
                    var fechaAlmacenada = clave.split("_")[1];
                    if (fechaAlmacenada !== fechaActualString) {
                        localStorage.removeItem(clave);
                        console.log("Se eliminó la entrada correspondiente al día anterior:", clave);
                    }
                }
            });

            var tabCount = parseInt(localStorage.getItem('tabCount_' + fechaActualString + "_" + currentDomain)) || 0;
            tabCount++;
            localStorage.setItem('tabCount_' + fechaActualString + "_" + currentDomain, tabCount);

            window.addEventListener('beforeunload', function () {
                tabCount = parseInt(localStorage.getItem('tabCount_' + fechaActualString + "_" + currentDomain)) || 0;
                if (tabCount > 0) {
                    tabCount--;
                    localStorage.setItem('tabCount_' + fechaActualString + "_" + currentDomain, tabCount);
                }
            });

            if (tabCount > limit) {
                alert("Señor usuario(a) has superado el limite permitido por el aplicativo en pestañas(3 pestañas maximas) se guardara el registro del intento de apertura para la 4 pestaña.");
                setTimeout(() => {
                    window.location.href = 'about:blank';
                    window.close();
                    localStorage.setItem('tabCount_' + fechaActualString + "_" + currentDomain, limit);
                }, 300);
            }
        }
        else {
            console.warn('El navegador no admite localStorage. No se puede realizar un seguimiento de las pestañas.');
        }
    }

    function DisplaySchema(id) {
        var estilo = $('#sec-table-' + id).css('display');
        if (estilo == 'none') {
            $('#sec-table-' + id).removeClass('hidden_schema_table');
            $('#sec-table-' + id).addClass('visible_schema_table');
            $('#cap-' + id).removeClass();
            $('#cap-' + id).toggleClass('desplegado');
            $('#cap-' + id).prop('disabled', true);
        }
        else {
            $('#sec-table-' + id).removeClass('visible_schema_table');
            $('#sec-table-' + id).addClass('hidden_schema_table');
            $('#cap-' + id).removeClass();
            $('#cap-' + id).toggleClass('despliega');
            $('#cap-' + id).prop('disabled', false);
        }
    }


</script> 

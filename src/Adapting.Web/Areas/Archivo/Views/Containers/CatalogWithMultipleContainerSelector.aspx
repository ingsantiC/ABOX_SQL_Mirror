<%@ Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerViewModel>" %>

<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Models" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>


<%--Este popup muestra los documentos de un expediente en el explorador en popups--%>
<asp:Content ContentPlaceHolderID="ScriptSetup" ID="ScriptSetup" runat="server">
     <%=Html.AddScript(Url.Content("~/Content/JavaScript/jquery-ui-treeview.js"),
            Url.Content("~/Content/JavaScript/jquery.treeview.async.js"),
            Url.Content("~/Content/JavaScript/ListFunctions.js"),
            Url.Content("~/Content/JavaScript/ContainersFunctions.js"),
            Url.Content("~/Content/JavaScript/PopupSelectContainerLib.js"),
            Url.Content("~/Content/JavaScript/BrowserContainerLib.js"))%>
    <script type="text/javascript">
    <% var numSeleccionados = 0; %>
        $(document).ready(function () {
            
            $(".item_check").unbind("click").live("click", function () {
                var checked = $(this).attr("checked");
                var chkId = $(this).attr("value");

                if (chkId.indexOf('<%=Model.Prefix%>') >= 0) {

                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

                    if (checked) {

                        $(this).attr("checked", true);
                        
                        // Este código se encarga de verificar si el documento esta almacenado en un contenedor
                        var url2 = '<%=Url.Action("IsContainerAvaibleToBorrow","Services",new {area="Archivo"}) %>';
                        $.getJSON( url2,
                                   { serviceId: '<%=Model.Service!=null? Model.Service.Code : string.Empty%>',
                                          containerId: $(this).attr("id"),
                                          prefix: '<%=Model.Prefix%>' 
                                    },                                  
                                         function (data) {

                                        if (data[0].isOk == false) {
                                            $("#" + chkId).removeAttr("checked");
                                            alert("Este contenedor/expediente no esta disponible para prestar porque " + data[0].mensaje);

                                        } else {
                                            if ($("span[id=" + chkId+"]").length == 0) {
                                                $(this).attr("checked", true);
                                                selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data[0].code + ' - ' + $("#line-" + chkId).text() + ' </span> ');

                                                $("#numSel").attr("value", parseInt($("#numSel").val()) + 1);
                                                document.getElementById('numSeleccionados').innerHTML = $("#numSel").val();
                                                //  selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');
                                            }
                                        }
                                    });
                                    
                    }
                    else {
                        selectedsdiv.find("#" + chkId).remove();

                        let numSel = parseInt($("#numSel").val());

                        if (numSel > 0) {
                            $("#numSel").attr("value", numSel - 1);
                        }
                        document.getElementById('numSeleccionados').innerHTML = $("#numSel").val();
                    }
                }
            });


            $("#<%=Model.Prefix%>popupbrowser a").live("click", function () {
                var url = $(this).attr("href");

                var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                var popupContent;


                var holderSelector = $("#holderSelectorPopup").val();
                var prefixVal = '<%=Model.Prefix%>';

                if (popupContents.length > 0) {
                    popupContent = popupContents[0];
                }
                else {
                    popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                }

                var operatorval = "?";

                if (url.indexOf("?") != -1) {

                    operatorval = "&";
                }

                url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal;

                $(popupContent).load(url + " #popupContent", { popupContainerMultiResult: true, relationsPopup: true, prefix: prefixVal });

                return false;
            });


            $(".ajaxExplore").live("click", function () {

                var url = $(this).attr("href");

                var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                var popupContent;

                var holderSelector = $("#holderSelectorPopup").val();
                var prefixVal = '<%=Model.Prefix%>';

                if (popupContents.length > 0) {
                    popupContent = popupContents[0];
                }
                else {
                    popupContent = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");
                }


                var operatorval = "?";

                if (url.indexOf("?") != -1) {

                    operatorval = "&";
                }

                url = url + operatorval + "popupHolderSelector=" + holderSelector + "&prefix=" + prefixVal;

                $(popupContent).load(url + " #popupContent", { relationsPopup: true, selectedContainer: $("#Id").val() });

                return false;
            });


            $(function () {

                $("#PopupajaxLoader").ajaxStart(function () {
                    $(this).show();
                });
                $("#PopupajaxLoader").ajaxStop(function () {
                    $(this).hide();
                });
            });

        });

        function resetselectedtargets() {
            $(".picker-target-list > .row").each(function () {
                deletetarget(this);
                $("#numSel").attr("value", 0);
                        document.getElementById('numSeleccionados').innerHTML = 0;
            });
        }

        function deletetarget(p) {
            var thisId = $(p).attr("Id");
            var Id = thisId.substring(7, thisId.length);
            $("#" + thisId).attr("checked", false);
            $(p).parents("#Ccontenidocontenidopopup").find("#" + Id).attr("checked", false);
            $(p).parents("#Ccontenidocontenidopopup").find("#check_all").attr('checked', false);
            $(p).remove();

            let numSel = parseInt($("#numSel").val());

            if (numSel > 0) {
                $("#numSel").attr("value", numSel - 1);
            }
                        document.getElementById('numSeleccionados').innerHTML = $("#numSel").val();
        }
        
        $(".row").live("click", function () {
                deletetarget(this);
            });

        function addContainerByCode() {
            var documentExactCode = $('#exactContainerCode').val();

            var url2 = '<%=Url.Action("GetSimpleContainer","Containers",new {area="Archivo"}) %>';
            $.getJSON(url2,
                                   { serviceCode: '<%=Model.Service!=null? Model.Service.Code : string.Empty%>',
                                       containerCode: documentExactCode
                                   },
                function (data) {
                    var chkId = '<%=Model.Prefix %>_' + data.id,
                            selectedsdiv,
                            chkIdSelector = $('#' + chkId);

                    if (data != '') {
                        console.log(data);
                        if (data.code == 'NoOk')
                            alert("Este contenedor no esta disponible para prestar por que " + data.name);
                        else {
                            if ($('#target-' + chkId).length == 0 && $("span[id=" + chkId + "]").length == 0) {
                                chkIdSelector.attr("checked", true);
                                chkIdSelector.closest("tr").addClass("gridrow_selected");
                                selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                                selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data.code + ' - ' + data.name + ' </span> ');
                                $("#numSel").attr("value", parseInt($("#numSel").val()) + 1);
                                document.getElementById('numSeleccionados').innerHTML = $("#numSel").val();
                            }
                        }

                    }
                });
        }
    </script>

    
</asp:Content>
<asp:Content ContentPlaceHolderID="ContentBody" ID="BodyContent" runat="server">
    <div id="Ccontenidocontenidopopup">
        <div id="Cexplorador">
            <h2>
            <%= Html.Resource("Document, Browser") %></h2>
            <%= Html.Hidden("browserHasCaseFolders",true)%>
             <%= Html.RenderContainerTree(string.Format("{0}popupbrowser", Model.Prefix), "container", "filetree treeview-famfamfam", GlobalSettings.Current.ExplorerMaxLevel, Model.RootContainers, c => ("<a href='" + Url.Action("Explore", "Containers", new { area = "Archivo", Id = c.Id }) + "'>" + c.Name + "</a>"), Model.SelectedPathContainer, Model.ExcludeContainers)%>
        </div>
        <div id="Ctextocontenido" class="explorador">

             <div style = "background-color:#E9F3F9; color:#2E6E9E; padding:5px; margin-bottom:5px;" class ="explorador">
             <p style="padding-bottom:0px; color:#2E6E9E;">Restricciones para prestar contenedores: </p>
                <ul style="margin:12px;">
                    <li>No estar prestado</li>        
                    <li>Permita documentos</li>
                    <li>No tener documentos prestados en un servicio diferente a este.</li>              
                    <li>Contenedores hijos o sus documentos no pueden estar prestados en un servicio diferente a este.</li>
                </ul>
            </div>
            <div id="popupContent">
                <%=Html.Hidden("containerSelected",Model.Item.Id) %>                
                <h2>
                    <%=Model.Item.Name %></h2>
                <div id="Busqueda">
                </div>
                <div id="Ubicacion">
                 <%=Html.SmartBrowserContainer("smartBrowser",Model.Item,false,true)%>
                </div>
                <div id="folderListContent">
                    <div id="Subcarpetas">
                        <h3>SubContenedores</h3>     
                         <%
    Html.Grid(Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize).Where(x => x.GetType() == typeof(Container) && x.IsArchived == false)).Columns(column =>
                        {

                                column.For(p => Html.CheckThis(string.Format("{0}_{1}", Model.Prefix, p.Id))).Attributes(new Func<object, object>[] { Class => "checksubcarpeta" })
                                .Encode(false);
                                column.For(p => Html.SubcontainerImageLink(p, true)).Attributes(new Func<object, object>[] { Class => "imagensubcarpeta" }).DoNotEncode();

                                column.For(p => Html.SubcontainerInformationLink(p, true,Model.Prefix)).Attributes(new Func<object, object>[] { Class => "nombresubcarpeta" }).DoNotEncode();

                        })
           .RenderUsing(new SubContainerGridRenderer())
           .Empty("Sin contenedores")
           .Render();
                        %>
                      <%=Html.ExtendedPager(Model.Childrens.AsPagination(Model.ContainerPageInfo.Page, Model.ContainerPageInfo.PageSize),
                                        Html.Resource("Archivo, container"), false, false, "container")%>
                    </div>

                    <div>
                        <h3><%=Html.Resource("Core, CaseFolders") %></h3>     
                         <%
                             Html.Grid(Model.ResultContents.AsPagination(Model.DocumentPageInfo.Page, Model.DocumentPageInfo.PageSize)).Columns(column =>
                             {

                                 column.For(p => Html.CheckThis(string.Format("{0}_{1}", Model.Prefix, p.Id))).Attributes(new Func<object, object>[] { Class => "checksubcarpeta", Style => "padding-right: 0; width: 20px;" })
                                 .Encode(false);

                                 column.For(p => Model.GetTitleCaseFolder(Url, p)).Attributes(new Func<object, object>[] { Class => "nombresubcarpeta" }).Encode(false);
                             })
                            .Empty("Sin expedientes")
                            .Render();
                        %>
                      <%=Html.ExtendedPager(Model.ResultContents.AsPagination(Model.DocumentPageInfo.Page, Model.DocumentPageInfo.PageSize),
                                        Html.Resource("Core, CaseFolders"), false, false, "document")%>
                    </div>
                </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
             <h3> Seleccionados:  <span id="numSeleccionados">0</span> </h3>
                <%=Html.Hidden("numSel", 0) %> 
            <div id="Popupseleccionados">
                <div id="<%=Model.Prefix%>-picker-target-list" class="picker-target-list">
                </div>
            </div>

            <%--Buscador por código--%>
             <div style="margin-left: 5px;">
                <b style="border-left-width: 1px;"><%=Html.Resource("Core, ExactCode") %>: </b>
                <%=Html.TextBox("exactContainerCode", "", new { style = "margin-left: 8px;" })%>
                <input type="submit" name="addExactCode" onclick="javaScript:addContainerByCode();" value="<%=Html.Resource("Core, AddEntity",new object[]{""}) %>"/>               
                <input type="submit" name="Borrar" onclick="javaScript:resetselectedtargets();" value="<%=Html.Resource("Core, ClearSelectedElements") %>"/> 
            </div>
                    
        </div>
    </div>
    <%=Html.Hidden("browserHasCaseFolders", true)%>
</asp:Content>

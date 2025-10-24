<%@Page Language="C#" MasterPageFile="~/Views/Shared/SelectPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Archivo.Models.ContainerViewModel>" %>

<%@ Import Namespace="Adapting.Archivo.Domain" %>
<%@ Import Namespace="Adapting.Archivo.Helpers" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>


<%--Este popup muestra los contenedores y permite escoger solo uno--%>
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
            
            $(".item_check").live("click", function () {
                var checked = $(this).attr("checked");
                var chkId = $(this).attr("value");
                var chkIdSelector=$('#' + chkId);
                
                if (chkId.indexOf('<%=Model.Prefix%>') >= 0) {

                    var selectedsdiv = $(this).parents("#Ccontenidocontenidopopup").find(".picker-target-list");

                    if (checked) {

                        $(this).attr("checked", true);
                        
                        // Este código se encarga de verificar si el documento esta almacenado en un contenedor
                        var url2 = '<%=Url.Action("GetSimpleContainerP","Containers",new {area="Archivo"}) %>';
                        $.getJSON( url2,
                                   { containerCode: chkId
                                    },                                  
                                         function (data) {
                           
//                                        if (data[0].isOk == false) {
//                                            $("#" + chkId).removeAttr("checked");
//                                            alert("Este contenedor no esta disponible para prestar porque " + data[0].mensaje);

//                                        } else {

                                            selectedsdiv.empty();
                                             var elementsContainer = chkIdSelector.parents("#popupContent");
                                             elementsContainer.find(".item_check").attr("checked", false);
                                             
                                            chkIdSelector.attr("checked", true);
                                            selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data.code + ' - '+ $("#line-" + chkId).text() + ' </span> ');

//                                            $("#numSel").attr("value", parseInt($("#numSel").val()) + 1);
//                                            document.getElementById('numSeleccionados').innerHTML = $("#numSel").val();
//                                            //  selectedsdiv.append('<span class="row" id="target-' + chkId + '" >' + $("#line-" + chkId).text() + ' </span> ');
//                                        }
                                    });
//                                    
                    }
                    else {
                        selectedsdiv.find("#" + chkId).remove();
                    }
                }
            });


            $("#<%=Model.Prefix%>popupbrowser a").live("click", function () {
                var url = $(this).attr("href");

                var popupContents = $(this).parents("#Ccontenidocontenidopopup").find("#popupContent");

                var popupContent;


                var holderSelector = $("#holderSelectorPopup").val();
                var prefixVal = 'ContainerMultipleSelection';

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
                var prefixVal = 'ContainerMultipleSelection';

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
        }
        
        $(".row").live("click", function () {
                deletetarget(this);
            });

        function addContainerByCode() {
            var documentExactCode = $('#exactContainerCode').val();

            var url2 = '<%=Url.Action("GetSimpleContainerP","Containers",new {area="Archivo"}) %>';
            $.getJSON(url2,
                                   { containerCode: documentExactCode
                                   },
                function (data) {
                    var chkId = '<%=Model.Prefix %>_' + data.id,
                            selectedsdiv,
                            chkIdSelector = $('#' + chkId);

                    if (data!= '') {
                        if (data.code == 'NoOk')
                            alert("Este contenedor no existe");
                        else {
                            if ($('#target-' + chkId).length == 0) {
                                chkIdSelector.closest("tr").addClass("gridrow_selected");
                                selectedsdiv = $('#<%=Model.Prefix %>-picker-target-list');
                                selectedsdiv.empty();
                                var elementsContainer = chkIdSelector.parents("#popupContent");
                                elementsContainer.find(".item_check").attr("checked", false);
                                             
                                chkIdSelector.attr("checked", true);
                                selectedsdiv.append('<span class="row" id="' + chkId + '" >' + data.code + ' - ' + data.name + ' </span> ');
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
                </div>
            </div>
            <div style="display: none; width: 100%; text-align: center;" id="PopupajaxLoader">
                <br />
                <img src="<%= this.ResolveUrl("~/Content/Images/ajax-loader.gif") %>" alt="loading" />
            </div>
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
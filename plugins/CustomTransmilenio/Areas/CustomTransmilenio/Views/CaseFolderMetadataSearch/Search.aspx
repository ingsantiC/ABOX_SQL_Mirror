<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="MvcContrib.Pagination" %>
<%@ Import Namespace="Adapting.CustomTransmilenio.Controllers" %>



<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.CustomTransmilenio.Models.CaseFolderMetadataSearchModel>" %>

<%--<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">--%>
<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">
    <%= Html.Include().Scripts(new[] { "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupSelectFolderLib.js", "BrowserFolderLib.js" }).Join().Compress().Render()%>

    <script type="text/javascript">
        var ids = [];
        var param = window.location.search;
        $(document).ready(function () {
            var officeValue = $("#ValueProductionOffice").val();
            if (officeValue != "") {
                $.ajax({
                    type: "POST",
                    url: AppConfig.baseUrl + "CustomTransmilenio/CaseFolderMetadataSearch/EntityList" ,
                    data: "officeProd=" + officeValue,
                    dataType: "json",
                    cache: false,
                    completed: $("#ajaxLoader").hide(),
                    success: function (result) {
                        debugger
                        $("#filaEntity").remove();
                        $(".gridMetadata").append(result);


                        $.ajax({
                            type: "POST",
                            url: AppConfig.baseUrl + "CustomTransmilenio/CaseFolderMetadataSearch/EntityListSub",
                            data: "casefolderType=" + entitySelected,
                            dataType: "json",
                            cache: false,
                            completed: $("#ajaxLoader").hide(),
                            success: function (result) {
                                debugger
                                $("#filaEntitySub").remove();
                                $(".gridMetadata").append(result);

                            },
                            error: function (error) {
                                alert("Disculpe, ha ocurrido un error interno");
                            }
                        });
                    },
                    error: function (error) {
                        alert("Disculpe, ha ocurrido un error interno");
                    }
                });
                
            }


            debugger
            $("#MetaCodeCaseFolderSub").attr("value", "");
            $("#MetaCodeCaseFolder").attr("value", "");



            $(document).on('change', '#OrganizationList', function (event) {
                debugger
                $("#filaEntity").remove();
                $("#filaEntitySub").remove();
                var accionSelect = $("#OrganizationList option:selected").val()
                if (accionSelect != "") {
                    $.ajax({
                        type: "POST",
                        url: AppConfig.baseUrl + "CustomTransmilenio/CaseFolderMetadataSearch/EntityList",
                        data: "officeProd=" + accionSelect,
                        dataType: "json",
                        cache: false,
                        completed: $("#ajaxLoader").hide(),
                        success: function (result) {
                            debugger
                            $(".gridMetadata").append(result);
                            $.ajax({
                                type: "POST",
                                url: AppConfig.baseUrl + "CustomTransmilenio/CaseFolderMetadataSearch/EntityListSub",
                                data: "casefolderType=" + entitySelected,
                                dataType: "json",
                                cache: false,
                                completed: $("#ajaxLoader").hide(),
                                success: function (result) {
                                    debugger
                                    $("#filaEntitySub").remove();
                                    $(".gridMetadata").append(result);

                                },
                                error: function (error) {
                                    alert("Disculpe, ha ocurrido un error interno");
                                }
                            });
                        },
                        error: function (error) {
                            alert("Disculpe, ha ocurrido un error interno");
                        }
                    });
                   // $("#filaEntity").css("display", "contents");
                }
                else {
                    $("#filaEntity").css("display", "none");
                }
             
            });



            $(document).on('change', '#EntityList', function (event) {
                debugger
                var accionSelect = $("#EntityList option:selected").val()
                if (accionSelect != "") {
                    $.ajax({
                        type: "POST",
                        url: AppConfig.baseUrl + "CustomTransmilenio/CaseFolderMetadataSearch/EntityListSub",
                        data: "casefolderType=" + accionSelect,
                        dataType: "json",
                        cache: false,
                        completed: $("#ajaxLoader").hide(),
                        success: function (result) {
                            $("#filaEntitySub").remove();
                            $(".gridMetadata").append(result);
                           
                        },
                        error: function (error) {
                            alert("Disculpe, ha ocurrido un error interno");
                        }
                    });
                    // $("#filaEntity").css("display", "contents");
                }
                else {
                    $("#filaEntitySub").css("display", "none");
                }

            });


            $(document).on('change', '#acciones', function (event) {
                var accionSelect = $("#acciones option:selected").val();
                if (accionSelect != "#") {
                    if ($("#ListContent input:checkbox:checked").length == 0) {

                        alert("<%=Html.Resource("Core, NoItemSelected")%>");
                        $("#acciones option[value='#']").attr("selected", true);
                        return false;
                    }

                    $.ajax({
                        type: "POST",
                        url: AppConfig.baseUrl + "CustomTransmilenio/CaseFolderMetadataSearch/" + accionSelect,
                        data: "ids=" + $("#Items").val() + "&objeto=" + $("#ValueObjeto").val() + "&office=" + $("#ValueProductionOffice").val(),
                        dataType: "json",
                        cache: false,
                        completed: $("#ajaxLoader").hide(),
                        success: function (result) {
                            var response = result;
                            window.location = AppConfig.baseUrl + 'CustomTransmilenio/CaseFolderMetadataSearch/Download?fileGuid=' + response.FileGuid
                                + '&filename=' + response.FileName;
                            $("#acciones option[value='#']").attr("selected", true);
                        },
                        error: function (error) {
                            alert("Disculpe, ha ocurrido un error interno");
                        }
                    });
                }
               
            });


            //LLENAR SELECT DE ORGANIZACIONES
            var columnvalue =  "<%=Model.ProductionOffice%>"
            $("#OrganizationList option[value='" + columnvalue + "']").attr("selected", true);


            //Evento se dispara en cada input de tipo checkbox
            $("input:checkbox").on('click', function () {
                //Tomamos el Id del checkbox clickeado 
                var chkId = $(this).attr("value");
                var $box = $(this);

                //Si esta checked se añade el id al input oculto
                if ($box.is(":checked")) {
                   
                    ids.push(chkId);
                    $('#Items').attr('value', ids)

                    $box.prop("checked", true);
                    return;
                } else {
                    ids = ids.filter(x => x != chkId);
                    $box.prop("checked", false);
                    $('#Items').attr('value', ids);
                    return;
                }

            });

            $("#toggle_check").on('click', function () {

                var $box = $(this);
                ids = [];

                if ($box.is(":checked")) {

                    var obj = $("#ListContent > .grid > tbody > tr");
                    jQuery.each(obj, function (i, val) {
                        ids.push($(val).attr('documentid'));
                    });

                    $('#Items').attr('value', ids)

                }
                else {

                    $('#Items').attr('value', ids)

                }
                

                return;
                
            });
            

            //_-------------------

            var CountCaseFolder = <%=Model.listCaseFolderCount%>
            var dateInitial = $("#maximumCreationDate").val();
            if (dateInitial == "") {
									 
                //Año
                year = new Date().getFullYear();
                //Mes
                var mes = new Date().getMonth() + 1
                month = (mes < 10 ? '0' : '') + mes;
                //Día
                day = (new Date().getDate() < 10 ? '0' : '') + new Date().getDate();

                hour = new Date().getHours();

                minutes = (new Date().getMinutes() < 10 ? '0' : '') + new Date().getMinutes();

                var fecha = day + "/" + month + "/" + year + " " + hour + ":" + minutes;
                $("#maximumCreationDate").datepicker("setDate", fecha);
                $("#maximumCreationDate").attr("value", fecha);

            }
			// guardar en el localStorage el valor del check
            var base = AppConfig.baseUrl;
            let booleano = sessionStorage.getItem('Version');

            booleano == "true" ? document.getElementById('CaseFolderClosed').checked = !!booleano : document.getElementById('CaseFolderClosed').checked = !booleano;

            function checked() {

                let check = document.getElementById('CaseFolderClosed').checked;
                sessionStorage.setItem('Version', check);

            }
			 // mensaje de error, campos vacios
            $("#Btnbuscar").click(function (e) {
                checked()
                if ($("#maximumCreationDate").val() == "" || $("#minimumCreationDate").val() == "" || $("#ValueProductionOffice").val() == "" ) {
                    $(".field-validation-error").remove();
                    $("button").parent().append("<span class= 'field-validation-error'> Existen campos obligatorios vacios </span>")
                    return false;
                }

            });


            $("#Btnbuscar").submit(function () {
                $("#Btnbuscar").prop("disabled", true);

            });
			 $("#Btnbuscar").click(function (e) {
                $("#Btnbuscar").removeAttr("disabled", false);
                $("#form").attr("action", base + "CustomTransmilenio/CaseFolderMetadataSearch/Search");
            });


            $("#moreMultipleActions").change(function (e) {
                $("#Btnbuscar").removeAttr("disabled", false);
               
            });

            $("#ReportFuid").click(function () {
                $("#formlist").submit();
            });

            $("#Objeto").change(function (e) {
                var Text = $("#Objeto").val();
                $("#ValueObjeto").attr("value", Text);
            });


            $("#OrganizationList").change(function (e) {
                $("#Btnbuscar").removeAttr("disabled", false);

            });
            //$("#Objeto").change(function (e) {
            //    var Text = $("#Objeto").val();
            //    $("#ReportFuid").attr("href", base + "CustomTransmilenio/CaseFolderMetadataSearch/ReportFuid" + param + "&Objeto=" + Text);
            //});

            //let field = param.includes("metaValue_0");
            //if (field && CountCaseFolder != null & CountCaseFolder > 0) {
            //    $("#ReportFuid").attr("href", base + "CustomTransmilenio/CaseFolderMetadataSearch/ReportFuid" + param);
            //}

			// href a imagenes				  
            $("#reportImg").attr("src", base + "Content/Images/exportcsv.png");

			 // limpiar bool
            var paramLocation = window.location.href;
            $("#Clean1").click(function (e) {
                $("#metaValue_1").attr("checked", false);
                paramLocation = paramLocation.replace("&metaValue_1=true", "")
                paramLocation = paramLocation.replace("&metaValue_1=false", "")
                history.pushState(null, "", param);
                return false;
            });
            $("#Clean2").click(function (e) {
                $("#metaValue_2").attr("checked", false);
                paramLocation = paramLocation.replace("&metaValue_2=true", "")
                paramLocation = paramLocation.replace("&metaValue_2=false", "")
                history.pushState(null, "", param);
                return false;
            });
            $("#Clean3").click(function (e) {
                $("#metaValue_3").attr("checked", false);
                paramLocation = paramLocation.replace("&metaValue_3=true", "")
                paramLocation = paramLocation.replace("&metaValue_3=false", "")
                history.pushState(null, "", param);
                return false;
            });

            var url = AppConfig.baseUrl + "CaseFolderMetadataSearch/GetOrganizationsFilter";

            $("#ProductionOffice").live("input", function () {
                if ($("#ProductionOffice").val() == "") {
                    $("#ValueProductionOffice").val("");
                } else {

                    AutoComplete($("#ProductionOffice"), $("#ValueProductionOffice"), url);

                }
            });

            var urlentity = AppConfig.baseUrl + "CaseFolderMetadataSearch/GetEntityTypeFilter";

            $("#EntityType").live("input", function () {
                if ($("#EntityType").val() == "") {
                    $("#MetaCodeCaseFolder").val("");
                } else {
                    var office = $("#ValueProductionOffice").val();
                    AutoCompleteEntity($("#EntityType"), $("#MetaCodeCaseFolder"), urlentity, office);

                }
            });

			// autocompletar de metadatos de organizaciones											   
            $("#OrgValue_1").live("input", function () {
                if ($("#OrgValue_1").val() == "") {
                    $("#metaValueOrg1").val("");
                } else {

                    AutoComplete($("#OrgValue_1"), $("#metaValueOrg1"), url);

                }
            });

            $("#OrgValue_2").live("input", function () {
                if ($("#OrgValue_2").val() == "") {
                    $("#metaValueOrg2").val("");
                } else {

                    AutoComplete($("#OrgValue_2"), $("#metaValueOrg2"), url);

                }
            });

            $("#OrgValue_3").live("input", function () {
                if ($("#OrgValue_3").val() == "") {
                    $("#metaValueOrg3").val("");
                } else {

                    AutoComplete($("#OrgValue_3"), $("#metaValueOrg3"), url);

                }
            });


            // autcompletado de los metadatos de organizaciones												   
            function AutoCompleteEntity(inputOrg, inputHidden, url, idOrg) {
                $(inputOrg).autocomplete({
                    // Carga el resultado de lo digitado en el metadato
                    source: function (request, response) {

                        $.ajax({
                            url: url,
                            type: 'post',
                            dataType: "json",

                            data: {
                                orgCode: $(inputOrg).val(),
                                officeProd: idOrg,
                                organizationTypeRolelink: ""
                                
                            },

                            success: function (data) {

                                /* $(".ui-autocomplete").css('background-color', 'white');*/

                                // Si hay organizaciones que comiencen con la cadena digitada
                                if (data != "") {
                                    response($.map(data, function (item) {

                                        return {
                                            label: item.name + " (" + item.code + ")",
                                            value: item.name,
                                            val: item.id
                                        };
                                    }));
                                    // Si NO hay organizaciones que comiencen con la cadena digitada
                                } else {
                                    $(".ui-autocomplete").hide();
                                    if ($(inputOrg).val() == "") {
                                        $(inputHidden).val("");
                                    }
                                }
                            }
                        });
                    },

                    // Al seleccionar una de las organizaciones
                    select: function (event, ui) {
                        $(".ui-autocomplete").hide();
                        if ($(inputOrg).val() != "") {
                            $(inputHidden).attr("value", ui.item.val);
                        }
                    },
                    delay: 750,
                    minLength: 3
                });
            }

			// autcompletado de los metadatos de organizaciones												   
            function AutoComplete(inputOrg, inputHidden, url) {
                $(inputOrg).autocomplete({
                    // Carga el resultado de lo digitado en el metadato
                    source: function (request, response) {

                        $.ajax({
                            url: url,
                            type: 'post',
                            dataType: "json",

                            data: {
                                orgCode: $(inputOrg).val(),
                                organizationTypeRolelink: ""
                            },

                            success: function (data) {

                                /* $(".ui-autocomplete").css('background-color', 'white');*/

                                // Si hay organizaciones que comiencen con la cadena digitada
                                if (data != "") {
                                    response($.map(data, function (item) {

                                        return {
                                            label: item.name + " (" + item.code + ")",
                                            value: item.name,
                                            val: item.id
                                        };
                                    }));
                                    // Si NO hay organizaciones que comiencen con la cadena digitada
                                } else {
                                    $(".ui-autocomplete").hide();
                                    if ($(inputOrg).val() == "") {
                                        $(inputHidden).val("");
                                    }
                                }
                            }
                        });
                    },

                    // Al seleccionar una de las organizaciones
                    select: function (event, ui) {
                        $(".ui-autocomplete").hide();
                        if ($(inputOrg).val() != "") {
                            $(inputHidden).attr("value", ui.item.val);
                        }
                    },
                    delay: 750,
                    minLength: 3
                });
            }

            var selectTrdVersion = "<%=Model.TrdVersionValue%>";
            $("#TrdVersion option[value='" + selectTrdVersion + "']").attr("selected", true);

        });


        //SELECT ORGANIZATION

        $(document).on('change', '#OrganizationList', function (event) {
            $('#ValueProductionOffice').attr("value", $(this).val());
            $('#MetaCodeCaseFolder').attr("value", "");
            $('#MetaCodeCaseFolderSub').attr("value", "");
        });

        $(document).on('change', '#EntityList', function (event) {
            $('#MetaCodeCaseFolder').attr("value", $(this).val());
            $('#MetaCodeCaseFolderSub').attr("value", "");


        });

        $(document).on('change', '#EntityListSub', function (event) {
            $('#MetaCodeCaseFolderSub').attr("value", $(this).val());

        });



        $(document).on('change', '#OrganizationList', function (event) {
            debugger
            if ($(this).val() == "") {
                $("#filaEntitySub").remove();
                $("#filaEntity").remove();
                $("#MetaCodeCaseFolder").attr("value", "");
                $("#MetaCodeCaseFolderSub").attr("value", "");
            }

        });



        //Función para borrar un item seleccionado
        function deletetarget(p) {
            debugger
            var thisId = $(p).attr("Id");
            $('#Items').removeAttr('value', thisId);
        }

        //contador de check
        function countChecked() {
            //para la lista de expedientes
            if ($("input[name='toggle_check']").is(':checked')) {
                $("#countCheckCaseFolder").parent().attr("style", "width: 40px");
                $("#countCheckCaseFolder").attr("style", "display:");
                $("#countCheckCaseFolder").html("(" + ($("#ListContent input:checked").length - 1) + ")");
            } else {
                if ($("#ListContent input:checked").length <= 0) {
                    $("#countCheckCaseFolder").attr("style", "display:none");
                    $("#countCheckCaseFolder").parent().removeAttr("style");
                } else {
                    $("#countCheckCaseFolder").parent().attr("style", "width: 40px");
                    $("#countCheckCaseFolder").removeAttr("style");
                    $("#countCheckCaseFolder").html("(" + $("#ListContent input:checked").length + ")");
                }
            }
        };
        
        $("input[type=checkbox]").live("click", countChecked);
        
    </script>   	
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%using (Html.BeginForm("Search", "CaseFolderMetadataSearch", new { controller = "CaseFolderMetadataSearch" }, FormMethod.Get, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>

    <fieldset>
        <legend><%=Html.Resource("Core, SearchItem", Html.Resource("Core, Metadatas")) %></legend>
        <div>
            <table class="gridMetadata">
                <br />
                <tr><span><%=Html.Resource("CustomTransmilenio, HeaderCustomTransmilenio")%></span>
                </tr>
				<tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Core, Name") %></td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("metaValue_0", null, new { style = "width:220px" })%>
						 <%=Html.Hidden("Items")%>
                         <%=Html.Hidden("ValueObjeto")%>					
                            <%=Html.Hidden("MetaCodeCaseFolderSub")%>							 
                         <%=Html.Hidden("MetaCodeCaseFolder")%>	
                        
                    </td>
                </tr>
                
                
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Core, DateCreated")%>* :</td>
                    <td class="tcolumna2">                        
                        <%=Html.DateTimePicker("minimumCreationDate", Model.MinimumCreationDate ?? DateTime.Today)%>
                        <%=Html.Resource("Core, To") %>
                        <%=Html.DateTimePicker("maximumCreationDate", Model.MaximumCreationDate)%>
																  
                    </td>
                </tr>	

                  <%if (Model.TrdVersion != null)
                    { %>
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Document, TrdVersionId")%>:</td>
                    <td class="tcolumna2">
                         <%=Html.DropDownList("TrdVersion", Model.SelectTrdVersion(), new { @class = "form-control" })%>
                    </td>
                </tr>
                <%} %>

                 <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%= Html.Resource("CustomTransmilenio, ProductionOffice")%>*:</td>
                    <td class="tcolumna2">
                        <% var ListOptions=CaseFolderMetadataSearchController.OrganizationList(); %>
                        <%=Html.DropDownList("OrganizationList", ListOptions , "Seleccionar",new { @class="form-control"})%>
                       <%-- <%=Html.TextBox("ProductionOffice",Model.GetOrganizationFromFieldName(Model.ProductionOffice) , new { style = "width:400px" })%>--%>
                       <%=Html.Hidden("ValueProductionOffice", Model.ProductionOffice)%>
                    </td>
                </tr>

                <tr id="filaEntity" style="display:none">
                    <td class="tcolumna1" style="vertical-align: middle"><%= Html.Resource("Document, CaseFolderType")%>:</td>
                    <td class="tcolumna2">
                        <select id="EntityList" style="height:20px">
                            
                         </select>
                        
                    </td>
                </tr>

                 <tr id="filaEntitySub" style="display:none">
       
                    <td class="tcolumna1" style="vertical-align: middle"><%= Html.Resource("Document, CaseFolderType").Replace("Serie", "Subserie")%>:</td>
                    <td class="tcolumna2">
                        <select id="EntityListSub" style="height:20px">
                            
                         </select>
                    </td>
                </tr>
						   
               <%if (Model.Meta_1 != null)
                    { %>
				
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Model.Meta_1.Name.SingleString%>:</td>
                    <td class="tcolumna2">
                        <%if (Model.Meta_1.Type.ToLower() == "contactdatabaselink")
                             { %>
                               
                         <%=Model.DrawSearchHtml(Html,Model.Meta_1, Model, "metaValue_1")%>
                                <%=Html.Hidden("id_1", Model.Meta_1.Id)%>
                                <%=!Model.Meta_1.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_1.Description.SingleString, 0, false, "helpFieldHelp1", "") : MvcHtmlString.Empty%>
                               
                        <%} %>
                         <% else if (Model.Meta_1.Type.ToLower() == "boolean")
                             { %>
                                <%= Html.RadioButton("metaValue_1", "true", Model.Meta_1.Id) %> <%= Html.Resource("True") %>
                                <%= Html.RadioButton("metaValue_1", "false", Model.Meta_1.Id) %> <%= Html.Resource("False") %>
								<%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Search", "CaseFolderMetadataSearch", new { }, new { id = "Clean1" })%>																																			   
                                <%=Html.Hidden("id_1", Model.Meta_1.Id)%>
                                <%=!Model.Meta_1.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_1.Description.SingleString, 0, false, "helpFieldHelp1", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <% else if (Model.Meta_1.Type.ToLower() == "customorganizationdatabaselink")
                             { %>
                              <%=Html.TextBox("OrgValue_1",Model.GetOrganizationFromFieldName(Model.MetaValue_1) , new { style = "width:220px" })%>
                              <%=Html.Hidden("id_1", Model.Meta_1.Id)%>
                              <%=Html.Hidden("metaValueOrg1", Model.MetaValue_1)%>
                            <%=!Model.Meta_1.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_1.Description.SingleString, 0, false, "helpFieldHelp1", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <%else
                             { %>
                                <%=Html.TextBox("metaValue_1", null, new { style = "width:220px" })%>
                                <%=Html.Hidden("id_1", Model.Meta_1.Id)%>
                                <%=!Model.Meta_1.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_1.Description.SingleString, 0, false, "helpFieldHelp1", "") : MvcHtmlString.Empty%>
                         <%} %>
                       
                    </td>
                </tr>
                <%} %>

                <%if (Model.Meta_2 != null)
                    { %>
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Model.Meta_2.Name.SingleString%>:</td>
                    <td class="tcolumna2">
                        <%if (Model.Meta_2.Type.ToLower() == "contactdatabaselink")
                             { %>
                                <%=Model.DrawSearchHtml(Html,Model.Meta_2, Model , "metaValue_2")%>
                                <%=Html.Hidden("id_2", Model.Meta_2.Id)%>
                                <%=!Model.Meta_2.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_2.Description.SingleString, 0, false, "helpFieldHelp2", "") : MvcHtmlString.Empty%>
                        <%} %>
                         <% else if (Model.Meta_2.Type.ToLower() == "boolean")
                             { %>
                                <%= Html.RadioButton("metaValue_2", "true", Model.Meta_2.Id) %> <%= Html.Resource("True") %>
                                <%= Html.RadioButton("metaValue_2", "false", Model.Meta_2.Id) %> <%= Html.Resource("False") %>
								<%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Search", "CaseFolderMetadataSearch", new { }, new { id = "Clean2" })%>																																			   
                                <%=Html.Hidden("id_2", Model.Meta_2.Id)%>
                                <%=!Model.Meta_2.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_2.Description.SingleString, 0, false, "helpFieldHelp2", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <% else if (Model.Meta_2.Type.ToLower() == "customorganizationdatabaselink")
                             { %>
                              <%=Html.TextBox("OrgValue_2", Model.GetOrganizationFromFieldName(Model.MetaValue_2) , new { style = "width:220px" })%>
                              <%=Html.Hidden("id_2", Model.Meta_2.Id)%>
                              <%=Html.Hidden("metaValueOrg2", Model.MetaValue_2)%>
                            <%=!Model.Meta_2.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_2.Description.SingleString, 0, false, "helpFieldHelp2", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <%else
                             { %>
                                <%=Html.TextBox("metaValue_2", null, new { style = "width:220px" })%>
                                <%=Html.Hidden("id_2", Model.Meta_2.Id)%>
                                <%=!Model.Meta_2.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_2.Description.SingleString, 0, false, "helpFieldHelp2", "") : MvcHtmlString.Empty%>
                         <%} %>
                       
                    </td>
                </tr>
                <%} %>

                <%if (Model.Meta_3 != null)
                    { %>
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Model.Meta_3.Name.SingleString%>:</td>
                    <td class="tcolumna2">
                          <%if (Model.Meta_3.Type.ToLower() == "contactdatabaselink")
                             { %>
                                <%=Model.DrawSearchHtml(Html,Model.Meta_3, Model, "metaValue_3")%>
                                <%=Html.Hidden("id_3", Model.Meta_3.Id)%>
                                <%=!Model.Meta_3.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_3.Description.SingleString, 0, false, "helpFieldHelp3", "") : MvcHtmlString.Empty%>
                                
                        <%} %>
                         <% else if (Model.Meta_3.Type.ToLower() == "boolean")
                             { %>
                            <%= Html.RadioButton("metaValue_3", "true", Model.Meta_3.Id) %> <%= Html.Resource("True") %>
                            <%= Html.RadioButton("metaValue_3", "false", Model.Meta_3.Id) %> <%= Html.Resource("False") %>
							<%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Search", "CaseFolderMetadataSearch", new { }, new { id = "Clean3" })%>																																			
                            <%=Html.Hidden("id_3", Model.Meta_3.Id)%>
                            <%=!Model.Meta_3.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_3.Description.SingleString, 0, false, "helpFieldHelp3", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <% else if (Model.Meta_3.Type.ToLower() == "customorganizationdatabaselink")
                             { %>
                              <%=Html.TextBox("OrgValue_3", Model.GetOrganizationFromFieldName(Model.MetaValue_3) , new { style = "width:220px" })%>
                              <%=Html.Hidden("id_3", Model.Meta_3.Id)%>
                              <%=Html.Hidden("metaValueOrg3", Model.MetaValue_3)%>
                            <%=!Model.Meta_3.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_3.Description.SingleString, 0, false, "helpFieldHelp3", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <%else
                             { %>
                              <%=Html.TextBox("metaValue_3", null, new { style = "width:220px" })%>
                              <%=Html.Hidden("id_3", Model.Meta_3.Id)%>
                              <%=!Model.Meta_3.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_3.Description.SingleString, 0, false, "helpFieldHelp3", "") : MvcHtmlString.Empty%>
                         <%} %>
                    </td>
                </tr>
                <%} %>	

              

            </table>
        </div>
        <div style="margin-top: 10px; display: inline-block;">
            <button id="Btnbuscar" name="Search" type="submit"><%=Html.Resource("Core, Search")%></button>
            <%= Html.CheckBox("CaseFolderClosed", false) %> <%= Html.Resource("Expedientes cerrados") %>
        </div>
         </fieldset>
             


    <%}%>
 
     <a id="ReportFuid" style="text-decoration: none;display:none;"> <img id="reportImg" src="/Content/Images/exportcsv.png" alt="Reporte" />Reporte FUID</a>

     

             <%=Html.Hidden("ValueProductionOffice", Model.ProductionOffice)%>
             <%if (Model.listCaseFolderCount != null && Model.listCaseFolderCount > 0)
               { %>
                    <div id="ObjetoText" style="text-align:center">
                          <tr>
                            <td class="tcolumna1" style="vertical-align: middle">Objeto:</td>
                            <td class="tcolumna2">
                                <%=Html.TextBox("Objeto", null, new { style = "width:220px" })%>
                                <%=Html.Hidden("ValueObjeto")%>
                            </td>
                        </tr>
                    </div>
  
              <%} %>
   
        <div id="ListContent">
             <%= Html.Hidden("Items") %>  

             <%if (Model.listCaseFolderCount != null && Model.listCaseFolderCount > 0)
                   { %>
                     <div class="Caccioneslistado">
                        <%--<%-- <% var Options=CaseFolderMetadataSearchController.GetDropDownActions(); %>
                          <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Options, Model.PagedItems.TotalItems, "Caccionesmultiples")%>--%>
                         <select id="acciones" style="height:20px">
                             <option value="#">Mas acciones</option>
                             <option value="ReportFuidPDF"><%= Html.Resource("CustomTransmilenio, ReportFuidPdf") %></option>
                             <option value="ReportFuid"><%= Html.Resource("CustomTransmilenio, ReportFuidExcel") %></option>
                         </select>
                    </div>
             <%} %>

            <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Expedientes"), true, true)%>
            <%
                Html.Grid(Model.PagedItems).Columns(column =>
                {
                //REPORTES
                  
                column.For(p => Html.CheckThis(p.Id)).Named(Html.CheckAll("ListContent") + Html.Label("countCheckCaseFolder", "(0)", new { id = "countCheckCaseFolder", style = "display:none" })).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnapeq"));

                column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
                column.For(p => p.IsClosed
                ? string.Format("{0} {1}", Html.ActionLink(p.Title.SingleString, "Show", "CaseFolders", new { Id = p.Code, Area = "Document" }, null), p.IsClosed ? string.Format("({0})", Html.Resource("Document, Locked")) : string.Empty)
                : Html.EditViewLink(p.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Edit", "CaseFolders", new { Id = p.Code, Area = "Document" }, true)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink(Html.Resource("Document, Title"), "Title", "document"));
                column.For(p => !p.Author.IsNullOrEmpty()
                    ? string.Format("{0}", Html.ActionLink(p.Author, "Show", "Users", new { Id = p.Author, Area = "Network" }, null) ) : "").Encode(false).Named(Html.Resource("Core, Author"));
                column.For(p => Model.GetCodeSerie(p.EntityType.Id.ToString())  + "/" + Model.GetCodeSubserie(p.EntityType.Id.ToString())).Encode(false).Named(Html.Resource("Codigo serie/subserie"));
				
                column.For(p => p.Folder is CaseFolder ?
                Html.ActionLink(p.Folder.Name, "Contents", "CaseFolders", new { Id = p.Folder.Code, Area = "Document"}, null) :
                Html.ActionLink(p.Folder.Name, "Explore", "Browser", new { Id = p.Folder.Id, Area = "Document"}, null)).Encode(false).Named(Html.Resource("Document, Location"));
                column.For(p => p.EntityType.Name.SingleString).Encode(false).Named(Html.Resource("Serie documental"));
                column.For(p => p.IsClosed  ? "Si" : "No").Encode(false).Named(Html.Resource("Cerrado"));
                if (DocumentSettings.Current.HasDocumentWorkflow)
                {
                    column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.OrderbyLink<Document>(Html.Resource("Core, State"), x => x.WorkflowState, "document")).CellCondition(p => !string.IsNullOrEmpty(p.WorkflowState));
                }
                 column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified", "document"));
                
                })
                .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Expedientes").ToLower())))
                .RowAttributes(x => new Dictionary<string, object> { { "dzone", "dropzoneJsDocuments" }, { "documentId", x.Item.Id }, { "draggable", "contentBrowser" } })
                .Render();
            %>
             <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Expedientes"), false, false, false, "KeywordsPopup", string.Empty)%>
       
        </div>
</asp:Content>



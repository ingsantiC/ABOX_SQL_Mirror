<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="MvcContrib.Pagination" %>



<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.CustomAmerica.Models.CaseFolderMetadataSearchModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>

    <script type="text/javascript">  
        var param = window.location.search;
        $(document).ready(function () {
            //Asignacion de fechas al momento de cargar pagina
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
                if ($("#metaValue_1").val() == "" && $("#metaValue_2").val() == "" && $("#metaValue_3").val() == "" && $("#maximumCreationDate").val() == "") {
                    $(".field-validation-error").remove();
                    $("button").parent().append("<span class= 'field-validation-error'> Al menos uno de los campos no debe estar vacio </span>")
                    return false;

                }
                else if ($("#maximumCreationDate").val() == "" || $("#minimumCreationDate").val() == "" || $("#MetaCodeCaseFolder").val() == "") {
                    $(".field-validation-error").remove();
                    $("button").parent().append("<span class= 'field-validation-error'> Existen campos obligatorios vacios </span>")
                    return false;
                }

            });


            $("#Btnbuscar").submit(function () {
                $("#Btnbuscar").prop("disabled", true);

            });

            $("#Objeto").change(function (e) {
                var Text = $("#Objeto").val();
                $("#ReportFuid").attr("href", base + "CustomAmerica/CaseFolderMetadataSearch/ReportFuid" + param + "&Objeto=" + Text);
            });

            let field = param.includes("metaValue_0");
            if (field && CountCaseFolder != null & CountCaseFolder > 0) {
                $("#ReportFuid").attr("href", base + "CustomAmerica/CaseFolderMetadataSearch/ReportFuid" + param);
            }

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

            $("#OrgValue_4").live("input", function () {
                if ($("#OrgValue_4").val() == "") {
                    $("#metaValueOrg4").val("");
                } else {

                    AutoComplete($("#OrgValue_4"), $("#metaValueOrg4"), url);

                }
            });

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

		    var selectTrdVersion =  "<%=Model.TrdVersionValue%>";
            $("#TrdVersion option[value='" + selectTrdVersion + "']").attr("selected", true);
        });
        $("span").click(function () {
            $("#reportImg").attr("src", base + "Content/Images/exportcsv.png");
        });
    </script>   	
	 
    <%using (Html.BeginForm("Search", "CaseFolderMetadataSearch", new { controller = "CaseFolderMetadataSearch" }, FormMethod.Get, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>

    <fieldset>
        <legend><%=Html.Resource("Core, SearchItem", Html.Resource("Core, Metadatas")) %></legend>
        <div>
            <table class="grid">
                <br />
                <tr><span><%=Html.Resource("CustomAmerica, HeaderCustomAmerica")%>* </span>
                </tr>
				<tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Core, Name")%>:</td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("metaValue_0", null, new { style = "width:220px" })%>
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
                
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%= Html.Resource("Core, Code")%> <%= Html.Resource("Document, CaseFolderType")%>*:</td>
                    <td class="tcolumna2">
                        <%=Html.TextBox("MetaCodeCaseFolder", null, new { style = "width:220px" })%>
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
				
				<%if (Model.TrdVersion != null)
                    { %>
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Document, TrdVersionId")%>:</td>
                    <td class="tcolumna2">
                         <%=Html.DropDownList("TrdVersion", Model.SelectTrdVersion(), new { @class = "form-control" })%>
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
             <%if (Model.listCaseFolderCount != null && Model.listCaseFolderCount > 0)
               { %>
                    <div id="ObjetoText" style="text-align:center">
                          <tr>
                            <td class="tcolumna1" style="vertical-align: middle">Objeto:</td>
                            <td class="tcolumna2">
                                <%=Html.TextBox("Objeto", null, new { style = "width:220px" })%>
                            </td>
                        </tr>
                    </div>
  
              <%} %>


    <%}%>
 
     <a id="ReportFuid" style="text-decoration: none;"> <img id="reportImg" src="/Content/Images/exportcsv.png" alt="Reporte" />Reporte FUID</a>
   
    <div id="ListContent">

        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Expedientes"), true, true)%>
        <%
            Html.Grid(Model.PagedItems).Columns(column =>
            {
            column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
            column.For(p => p.IsClosed
            ? string.Format("{0} {1}", Html.ActionLink(p.Title.SingleString, "Show", "CaseFolders", new { Id = p.Code, Area = "Document" }, null), p.IsClosed ? string.Format("({0})", Html.Resource("Document, Locked")) : string.Empty)
            : Html.EditViewLink(p.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Edit", "CaseFolders", new { Id = p.Code, Area = "Document" }, true)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink(Html.Resource("Core, Name"), "Title", "document"));
            column.For(p => !p.Author.IsNullOrEmpty()
                ? string.Format("{0}", Html.ActionLink(p.Author, "Show", "Users", new { Id = p.Author, Area = "Network" }, null) ) : "").Encode(false).Named(Html.Resource("Core, Author"));
            column.For(p => p.EntityType.Parent.Code  + "/" + p.EntityType.Code).Encode(false).Named(Html.Resource("Codigo serie/subserie"));
				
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




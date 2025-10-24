<%@ Import Namespace="MvcContrib.UI.Grid" %>
<%@ Import Namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="MvcContrib.Pagination" %>



<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.CustomTransmilenio.Models.DocumentMetadataSearchModel>" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
   <script type="text/javascript" src="<%= Url.Content("~/Content/javascript/adapting.organization.filter.js") %>"></script>
    <%= Html.AddScript(Url.Content("~/Content/Javascript/ListFunctions.js"))%>


    <script>
        (function ($) {

            $(document).ready(function () {

                var data = $("#ListContent .grid").find("tr")

                    .map(function () {

                        return $(this).find("th,td").map(function () {
                         
                            return $(this).text();
                        })
                            .get() 
                            .join(";")
                    })

                    .get() 
                    .join("\n")

                var csv = new Blob([new Uint8Array([0xEF, 0xBB, 0xBF]),data], {
                    type: "text/csv;charset=utf8"
                });

                $("#exportcsv").attr({
                    download: "CustomAmerica.csv",
                    href: URL.createObjectURL(csv)
                });

            });
        })(jQuery);		 	   
    </script>

    <script type="text/javascript">
        $(document).ready(function () {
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

            booleano == "true" ? document.getElementById('versiones').checked = !!booleano : document.getElementById('versiones').checked = !booleano;

            function checked() {

                let check = document.getElementById('versiones').checked;
                sessionStorage.setItem('Version', check);

                console.log(check);

            }

            // mensaje de error, campos vacios
            $("#Btnbuscar").click(function (e) {
                checked()
                if ($("#metaValue_1").val() == "" && $("#metaValue_2").val() == "" && $("#metaValue_3").val() == "" && $("#maximumCreationDate").val() == "") {
                    $(".field-validation-error").remove();
                    $("button").parent().append("<span class= 'field-validation-error'> Al menos uno de los campos no debe estar vacio </span>")
                    return false;

                }
                else if ($("#maximumCreationDate").val() == "" || $("#minimumCreationDate").val() == "") {
                    $(".field-validation-error").remove();
                    $("button").parent().append("<span class= 'field-validation-error'> Los campos de fechas no pueden estar vacios </span>")
                    return false;
                }
            });

            $("#Btnbuscar").submit(function () {
                $("#Btnbuscar").prop("disabled", true);

            });
            // href a imagenes  
            $("#reportImg").attr("src", base + "Content/Images/exportcsv.png");

            // limpiar bool
            var param = window.location.href;
            $("#Clean1").click(function (e) {
                $("#metaValue_1").attr("checked", false);
                param = param.replace("&metaValue_1=true", "")
                param = param.replace("&metaValue_1=false", "")
                history.pushState(null, "", param);
                return false;
            });
            $("#Clean2").click(function (e) {
                $("#metaValue_2").attr("checked", false);
                param = param.replace("&metaValue_2=true", "")
                param = param.replace("&metaValue_2=false", "")
                history.pushState(null, "", param);
                return false;
            });
            $("#Clean3").click(function (e) {
                $("#metaValue_3").attr("checked", false);
                param = param.replace("&metaValue_3=true", "")
                param = param.replace("&metaValue_3=false", "")
                history.pushState(null, "", param);
                return false;
            });
            $("#Clean4").click(function (e) {
                $("#metaValue_4").attr("checked", false);
                param = param.replace("&metaValue_4=true", "")
                param = param.replace("&metaValue_4=false", "")
                history.pushState(null, "", param);
                return false;
            });
			
			var url = AppConfig.baseUrl + "DocumentMetadataSearch/GetOrganizationsFilter";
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

            var selectTrdVersion = "<%=Model.TrdVersionValue%>";
            $("#TrdVersion option[value='" + selectTrdVersion + "']").attr("selected", true);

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

        $("span").click(function () {
            $("#reportImg").attr("src", base + "Content/Images/exportcsv.png");
        });


    </script>   	
	 
    <%using (Html.BeginForm("Search", "DocumentMetadataSearch", new { controller = "DocumentMetadataSearch" }, FormMethod.Get, new { id = "form", name = "form", enctype = "multipart/form-data" }))
        {
    %>

    <fieldset>
        <legend><%=Html.Resource("Core, SearchItem", Html.Resource("Core, Metadatas")) %></legend>
        <div>
            <table class="grid">
                <br />
                <tr><span><%=Html.Resource("CustomTransmilenio, HeaderCustomTransmilenio")%></span>
                </tr>
				<tr>
                       <%=Html.Hidden("hDocumentsType", Model.DocumentTypeValue)%>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Html.Resource("Core, Name") %></td>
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
						   
                <%if (Model.Meta_1 != null)
                    { %>
				
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Model.Meta_1.Name.SingleString%>:</td>
                    <td class="tcolumna2">
                        <%if (Model.Meta_1.Type.ToLower() == "contactdatabaselink")
                             { %>
                               
                         <%=Model.DrawSearchHtml(Html,Model.Meta_1, Model, "metaValue_1")%>
                        <%-- <%=Html.Hidden("field"+ Model.Meta_1.Id +"_"+ Model.Meta_1.Schema.Id, Model.MetaValue_1)%>--%>
                                <%=Html.Hidden("id_1", Model.Meta_1.Id)%>
                                <%=!Model.Meta_1.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_1.Description.SingleString, 0, false, "helpFieldHelp1", "") : MvcHtmlString.Empty%>
                               
                        <%} %>
                         <% else if (Model.Meta_1.Type.ToLower() == "boolean")
                             { %>
                                <%= Html.RadioButton("metaValue_1", "true", Model.Meta_1.Id) %> <%= Html.Resource("True") %>
                                <%= Html.RadioButton("metaValue_1", "false", Model.Meta_1.Id) %> <%= Html.Resource("False") %>
								       <%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Search", "DocumentMetadataSearch", new { }, new { id = "Clean1" })%>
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
								<%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Search", "DocumentMetadataSearch", new { }, new { id = "Clean2" })%>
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
							<%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Search", "DocumentMetadataSearch", new { }, new { id = "Clean3" })%>	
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
                
                <%if (Model.Meta_4 != null)
                    { %>
                <tr>
                    <td class="tcolumna1" style="vertical-align: middle"><%=Model.Meta_4.Name.SingleString%>:</td>
                    <td class="tcolumna2">
                         <%if (Model.Meta_4.Type.ToLower() == "contactdatabaselink")
                             { %>
                                  <%=Model.DrawSearchHtml(Html,Model.Meta_4, Model, "metaValue_4")%>
                                <%=Html.Hidden("id_4", Model.Meta_4.Id)%>
                                <%=!Model.Meta_4.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_4.Description.SingleString, 0, false, "helpFieldHelp4", "") : MvcHtmlString.Empty%>
                                
                        <%} %>
                         <% else if (Model.Meta_4.Type.ToLower() == "boolean")
                             { %>
                                <%= Html.RadioButton("metaValue_4", "true", Model.Meta_4.Id) %> <%= Html.Resource("True") %>
                                <%= Html.RadioButton("metaValue_4", "false", Model.Meta_4.Id) %> <%= Html.Resource("False") %>
								<%=Html.ActionLink(string.Format("({0})",Html.Resource("Core, Clear")), "Search", "DocumentMetadataSearch", new { }, new { id = "Clean4" })%>
                                <%=Html.Hidden("id_4", Model.Meta_4.Id)%>
                                <%=!Model.Meta_4.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_4.Description.SingleString, 0, false, "helpFieldHelp4", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <% else if (Model.Meta_4.Type.ToLower() == "customorganizationdatabaselink")
                             { %>
                              <%=Html.TextBox("OrgValue_4", Model.GetOrganizationFromFieldName(Model.MetaValue_4) , new { style = "width:220px" })%>
                              <%=Html.Hidden("id_4", Model.Meta_4.Id)%>
                              <%=Html.Hidden("metaValueOrg4", Model.MetaValue_4)%>
                            <%=!Model.Meta_4.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_4.Description.SingleString, 0, false, "helpFieldHelp4", "") : MvcHtmlString.Empty%>
                        <%} %>
                        <%else
                             { %>
                                <%=Html.TextBox("metaValue_4", null, new { style = "width:220px" })%>
                                <%=Html.Hidden("id_4", Model.Meta_4.Id)%>
                                <%=!Model.Meta_4.Description.SingleString.IsNullOrEmpty() ? Html.HelpTooltip(Model.Meta_4.Description.SingleString, 0, false, "helpFieldHelp4", "") : MvcHtmlString.Empty%>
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
            <%= Html.CheckBox("versiones", false) %> <%= Html.Resource("Versiones") %>
        </div>
    </fieldset>

    <%}%>
     <a id="exportcsv" style="text-decoration: none;"> <img id="reportImg"  alt="Reporte"/>Reporte</a>
   <div id="ListContent">
            

        <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Document"), true, true)%>
        <%
            Html.Grid(Model.PagedItems).Columns(column =>
            {

                column.For(p => p.Code).Encode(false).Named(Html.Resource("Core, Code"));
                column.For(p => p.IsLocked || p.Folder.IsClosed
                ? string.Format("{0} {1}", Html.ActionLink(p.Title.SingleString, "Show", "Documents", new { Id = p.Code, Area = "Document", version = p.VersionLabel }, null), p.IsLocked ? string.Format("({0})", Html.Resource("Document, Locked")) : string.Empty)
                : Html.EditViewLink(p.Title.ToString(Thread.CurrentThread.CurrentCulture.Name), "Show", "Edit", "Documents", new { Id = p.Code, Area = "Document", version = p.VersionLabel }, true)).Encode(false).HeaderAttributes(new Hash(Class => "tcolumnagran", scope => "col")).Named(Html.OrderbyLink(Html.Resource("Document, Title"), "Title", "document"));
                column.For(p => !p.Author.IsNullOrEmpty()
                ? string.Format("{0}", Html.ActionLink(p.Author, "Show", "Users", new { Id = p.Author, Area = "Network" }, null) ) : "aaaa").Encode(false).Named(Html.Resource("Core, Author"));
                

				//column.For(p =>
                //Model.Meta_1 != null ? Model.GetValueMetadata(p, Model.Meta_1.Code) : "").Encode(false).Named(Model.Meta_1 != null ? Html.Resource(Model.Meta_1.Name.SingleString) : "");
                //column.For(p =>
                //Model.Meta_2 != null ?  Model.GetValueMetadata(p, Model.Meta_2.Code) : "").Encode(false).Named(Model.Meta_2 != null ? Html.Resource(Model.Meta_2.Name.SingleString) : "");
                //column.For(p =>
                //Model.Meta_3 != null ?  Model.GetValueMetadata(p, Model.Meta_3.Code) : "").Encode(false).Named(Model.Meta_3 != null ? Html.Resource(Model.Meta_3.Name.SingleString) : "");
                //column.For(p =>
                //Model.Meta_4 != null ?  Model.GetValueMetadata(p, Model.Meta_4.Code) : "").Encode(false).Named(Model.Meta_4 != null ? Html.Resource(Model.Meta_4.Name.SingleString) : "");

                column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Encode(false).Named(Html.OrderbyLink(Html.Resource("Core, DateCreated"), "DateCreated", "document"));
                column.For(p => p.Folder is CaseFolder ?
                Html.ActionLink(p.Folder.Name, "Contents", "CaseFolders", new { Id = p.Folder.Code, Area = "Document", version = p.VersionLabel }, null) :
                Html.ActionLink(p.Folder.Name, "Explore", "Browser", new { Id = p.Folder.Id, Area = "Document", version = p.VersionLabel }, null)).Encode(false).Named(Html.Resource("Document, Location"));
                column.For(p => p.EntityType.Name.SingleString).Encode(false).Named(Html.Resource("Document, DocumentType"));
                if (DocumentSettings.Current.HasVersions)
                {
                    column.For(p => p.IsDocumentTypeVersionable ? p.VersionLabel : string.Empty).Encode(false).Named(Html.OrderbyLink<Document>(Html.Resource("Document, Version"), x => x.VersionLabel, "document"));
                }
                if (DocumentSettings.Current.HasDocumentWorkflow)
                {
                    column.For(p => Html.Resource("Workflow, " + p.WorkflowState).SanitizeWorkflow()).Named(Html.OrderbyLink<Document>(Html.Resource("Core, State"), x => x.WorkflowState, "document")).CellCondition(p => !string.IsNullOrEmpty(p.WorkflowState));
                }
                column.For(p => Html.ParseDate(p.DateModified.ToLocalTime())).Named(Html.OrderbyLink(Html.Resource("Core, DateModified"), "DateModified", "document"));

            })
.Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Core, NoEntityFound", Html.Resource("Document, documents").ToLower())))
.RowAttributes(x => new Dictionary<string, object> { { "dzone", "dropzoneJsDocuments" }, { "documentId", x.Item.Id }, { "draggable", "contentBrowser" } })
.Render();


        %>

         <%=Html.ExtendedPager(Model.PagedItems, Html.Resource("Core, Document"), false, false, false, "KeywordsPopup", string.Empty)%>

        </div>
</asp:Content>



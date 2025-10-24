<%@ Import Namespace="System.Web.Helpers" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master"
    AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Network.Models.AdvancedImportModel>" %>

<asp:Content ID="ContentHeader" ContentPlaceHolderID="Head" runat="server">
 <script type="text/javascript" src="<%=Url.Content("~/Content/Javascript/PopupRebuildDocumentLib.js")%>"></script>
      <%=Html.Include().Scripts(new[] { "TabFunctions.js", "workflow-tooltip.js", "PopupLib.js", "PopupLinkLib.js", "PopupSelectFolderLib.js", "CommentsFunctions.js", "PopupRebuildDocumentLib.js" }).Join().Compress().Render()%>
    

<script type="text/javascript">

    $(document).ready(function () {
        if (window.history.replaceState) { // verificamos disponibilidad
            window.history.replaceState(null, null, window.location.href);
        }
        var numReload = 1;
        $("#AdvancedImport").click(function (event) {
            $("#Validate > span").remove();
            if ($('#idImport').val() == "") {
                
                $("#Validate").append("<span class=\"field-validation-error\">No puede estar vacio el campo ImportId </span>");
                event.preventDefault();
                return false;
            }
            if ($('#TempFileTemplateLabel').text() == "") {
                $('#AdvancedImportTemplateBtn').prop('disabled', false);
                $('#AdvancedImportTemplate').html("");
                $('#Validate').append("<span class=\"field-validation-error\">Debe cargar una plantilla </span>");
                // 
                event.preventDefault();
                return false;
            }else {
                $('#AdvancedImportTemplate').html("");
                $('#AdvancedImport').val('Importando...');
                $('#AdvancedImport').prop('disabled', true);
                $('#resultMessages').html("");
                $("form#form").submit();
            }
        });

        function AdvancedImport(data, complete, init, batchSize, IsValid, error) {
            debugger;
            if (!complete || error) {
                $('#init').val(init);
                $('#batchSize').val(batchSize);
                $('#importvalid').val(IsValid);
                var formData = new FormData(data[0]);
                $.ajax({
                    url: AppConfig.baseUrl + 'Document/AdvancedImporter/AdvancedImport',
                    dataType: 'json',
                    type: 'POST',
                    data: formData,
                    timeout: 600000,
                    //async: false,
                    success: function (value) {
                        numReload = 1;
                        MessageAndValidate(value.message);
                        AdvancedImport(data, value.final, value.initial, value.batchSizeValue, value.IsValid, false);

                    },
                    error: function (x) {
                        console.log(x.responseText);
                        if (numReload < 5) {
                            $("#resultMessages").append("<p>(" + (new Date()).toLocaleString() + ") Error: " + x.status + " - " + x.statusText + " -  Se ha presentado un bloqueo en base de datos, se reiniciara la importacion dentro de 30 segundos</p>");
                            numReload++;
                            setTimeout(function () {
                                AdvancedImport(data, false, $('#init').val(), $('#batchSize').val(), $('#importvalid').val(), false);
                            }, 30000);

                        }else
                        {
                            if (numReload == 5) {
                                numReload++;
                                $("#resultMessages").append("<p>(" + (new Date()).toLocaleString() + ") Se finalizo la importación debido a un bloqueo en BD.</p>");
                            }

                            //AdvancedImport(data, true, $('#init').val(), $('#batchSize').val(), $('#importvalid').val(),true);

                        }


                    },
                    cache: false,
                    contentType: false,
                    processData: false
                });
            } else {
                $("#resultMessages").append("<p>(" + (new Date()).toLocaleString() + ") Fin Importacion.</p>");
            }
        }
        function MessageAndValidate(message) {
            //Guardar mensajes en input para el fichero de log de las importaciones que se almacena en abox
            $("#resultMessages").append(message);
            if ($("#totalResultMessages").val()) {
                $("#totalResultMessages").val($("#totalResultMessages").val() + "|" + message);
            } else {
                $("#totalResultMessages").val(message);
            }
        };
        $("form#form").submit(function (event) {
            $("#tests").val(CKEDITOR.instances["es-ES-xd"].getData());
            AdvancedImport($(this), false, $('#init').val(), $('#batchSize'), $('#importvalid').val(),false);
            

            event.preventDefault();

        });
        //configuracion del observer.        const observerOptions = { childList: true, subtree: true };        //target al cual observar.        let target = document.querySelector("#TempFileTemplateLabel");        //instanciamos.        let nodeObserver = new MutationObserver(PopupHoverAnnex);        //ponemos a observar con sus configuraciones.        nodeObserver.observe(target, observerOptions);
    });
    function IframeTemplate(urlTemplate, idTemplate, title, ckBody) {
       //var urlMethod = urlTemplate + "?idFileTemplate=" + idTemplate + "&nameTemplate=" + title + "&body=" + ckBody
        $.ajax({
            url: urlTemplate,
            type: "post",
            data:  "idFileTemplate=" + idTemplate + "&nameTemplate=" + title + "&body=" + ckBody,         
            success: function (data) {
                $("#templateTest").css("overflow", "hidden");
                $("#templateTest").html(" <iframe src=\"data:application/pdf;base64," + data +"\" width=\"100%\" height=\"100%\"></iframe>")

            }
        });

        

               
    }
    function PopupHoverAnnex() {        $(".ImageTemplate").click(function (e) {
            var ckBody = CKEDITOR.instances["es-ES-xd"].getData();      
            ckBody = ckBody.replaceAll("\"", "'");
            ckBody = ckBody.replaceAll("&quot;", "'");
            var idTemplate = $("#FileTempTemplateView").val();
            var title = $("#TempFileTemplateLabel").text();
            var urlTemplate = AppConfig.baseUrl + "Core/File/GetPdfTemplateDowloaded/";
            //data: "id=" + idTemplate + "&nameTemplate=" + title + "&body=" + ckBody,
            var d = $('#dialogviewer').append('<div id="templateTest" title="Plantilla"></div>');
            $("#templateTest").dialog({
                open: function () { IframeTemplate(urlTemplate, idTemplate, title, ckBody); },
                title: title,
                height: 700,
                width: 540,
                show: { effect: 'fade', duration: 250 },
                close: function () {
                    $(this).dialog('destroy').remove();
                }
            });
        });    };

</script>
</asp:Content>
<asp:Content ID="ContentViewUser" ContentPlaceHolderID="MainContent" runat="server">
    <%
        using (Html.BeginForm("AdvancedImport", "AdvancedImporter", FormMethod.Post, new { Id = "form", name = "form", enctype = "multipart/form-data" }))
        {

%>
    <%= Html.Hidden("selected") %>
    <%= Html.Hidden("bodyTemplate") %>
    <%= Html.Hidden("FileTempTemplateView") %>
    <%= Html.Hidden("isTest", "false") %>
    <%= Html.Hidden("importvalid",Model.IsImportValid ) %>
    <div>
     <div id="Filtros">
        <fieldset id="Filtroscampos1">
            <table id="filterTable" class="grid">
                <tbody>  
                    <%--<tr>
                        <td class="tcolumna1">
                            <label for="filterString">
                                <%= Html.Resource("Core, Entity") %></label>
                        </td>
                        <td class="tcolumna2">
                            <% if (Model.Entity == null)
                               { %>
                            <%= Html.DropDownList("entity",
                                    new SelectList(Model.Entities, "Key", "Value",
                                        Model.Entity != null ? Model.Entity.Name : string.Empty),
                                    Html.Resource("Core, SelectEntityF", Html.Resource("Core, Entity"))) %>
                            <% } else{%>
                                 <%= Model.Entities[Model.Entity.Name.ToLower()] %>
                                <%=Html.Hidden("entity", Model.Entity.Name) %>
                            <% }%>
                            <%= Html.ValidationMessage("entity") %>
                        </td>
                    </tr>--%>
                    <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, Overwrite") %>:
                        </td>
                        <td class="tcolumna2">
                            <%= Html.CheckBox("overwrite", Model.Overwrite) %>
                            <%= Html.HelpTooltip("AdvancedImportEntitiesOverwrite", 0) %>
                        </td>
                    </tr>
                    <tr class="" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, StartsWith") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="init" type="number" size="5" name="init" value="1" />
                        </td>
                    </tr>
                    <tr class="" hidden="true">
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, ElementsByBatch") %>:
                        </td>
                        <td class="tcolumna2">
                            <%=Html.TextBox("batchSize", Model.batchSizeAdvancedImport, new{type="number", size="5"}) %>
                        </td>
                    </tr>
                     </tr>
                    <tr>
                       <td class="tcolumna1">
                            <%= Html.Resource("Core, FileName") %> 
                        </td>
                        <td class="tcolumna2" >
                            <div id="AdvancedImportTemplate"></div>
                            <input type="button" id="AdvancedImportTemplateBtn" value=" <%= Html.Resource("Core, AdvancedImportTemplate") %> " onclick="openPopupRebuildDocumentImport()" />
                            <div id="PopupRebuildDocument" title="Generar anexo"></div>
                            <%--<input type="text" name="name" id="Code" value="21.10.4073" hidden="true" />
                            <input type="text" name="name" id="hDocumentTypeId" value="aa78dfd7-d166-4596-ba71-fe2748dae5ac" hidden="true" />--%>
                             <input type="text" name="TempFileTemplate" id="TempFileTemplate" value="" hidden="true" />
                            <label id="TempFileTemplateLabel"></label>
                            <label id="Image"></label>
                            <input type="text" name="LastId" id="LastId" value="" hidden="true" />
                            <input type="text" name="LastImportId" id="LastImportId" value="" hidden="true" />
                            <input type="text" name="totalResultMessages" id="totalResultMessages" value="" hidden="true" />

                        </td>
                    </tr>
                    <tr>
                    <td colspan="1" class="tcolumna1" >
                        <strong><%= Html.Label(Model.Entities, "Body", Html.Resource("Core, Body"))%>:</strong><br />
                        <%= Html.HelpTooltip(Html.Resource("Core,BodyHelp"), 50, false,"helpFieldHelp",Html.Resource("Core,BodyHelp"))%>
                    </td>
                    <td  colspan="2" class="tcolumna2">                  
                           <input id="tests" type="type" name="body" value="" hidden="true" />
                        <%= Html.LocalizedContent("xd",Model.Body , Model.Cultures)%>
                      
                    </td>
               
				   <tr >
                        <td class="tcolumna1">
								<%= Html.Resource("Core, Tags") %> 
                        </td>
                        <td  id="Tags"class="tcolumna2">
								<em class="texto-nuevo">
								
								<a title="{InfoField1}" href="#">InfoField1</a>, <a title="{InfoField2}" href="#">InfoField2</a>, <a title="{InfoField3}" href="#">InfoField3</a>, <a title="{InfoField4}" href="#">InfoField4</a>, <a title="{InfoField5}" href="#">InfoField5</a>, <a title="{InfoField6}" href="#">InfoField6</a>, <a title="{InfoField7}" href="#">InfoField7</a>, <a title="{InfoField8}" href="#">InfoField8</a>, <a title="{InfoField9}" href="#">InfoField9</a>, <a title="{InfoField10}" href="#">InfoField10</a>, <a title="{InfoField11}" href="#">InfoField11</a>, <a title="{InfoField12}" href="#">InfoField12</a>, <a title="{InfoField13}" href="#">InfoField13</a>, <a title="{InfoField14}" href="#">InfoField14</a>, <a title="{InfoField15}" href="#">InfoField15</a>,
								
								<a title="{InfoField16}" href="#">InfoField16</a>, <a title="{InfoField17}" href="#">InfoField17</a>, <a title="{InfoField18}" href="#">InfoField18</a>, <a title="{InfoField19}" href="#">InfoField19</a>, <a title="{InfoField20}" href="#">InfoField20</a>, <a title="{InfoField21}" href="#">InfoField21</a>,<a title="{InfoField22}" href="#">InfoField22</a>, <a title="{InfoField23}" href="#">InfoField23</a>, <a title="{InfoField24}" href="#">InfoField24</a>, <a title="{InfoField25}" href="#">InfoField25</a>, <a title="{InfoField26}" href="#">InfoField26</a>, <a title="{InfoField27}" href="#">InfoField27</a>, <a title="{InfoField28}" href="#">InfoField28</a>, <a title="{InfoField29}" href="#">InfoField29</a>, <a title="{InfoField30}" href="#">InfoField30</a>, <a title="{InfoField31}" href="#">InfoField31</a>, <a title="{InfoField32}" href="#">InfoField32</a>, <a title="{InfoField33}" href="#">InfoField33</a>, <a title="{InfoField34}" href="#">InfoField34</a>, <a title="{InfoField35}" href="#">InfoField35</a>, <a title="{InfoField36}" href="#">InfoField36</a>, <a title="{InfoField38}" href="#">InfoField37</a>,
								
								<a title="{InfoField38}" href="#">InfoField38</a>
								
								</em>
                        </td>
                    </tr>
                    <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, XmlFile") %>:
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlFile" type="file" size="70" name="xmlFile" />
                            <%= Html.ValidationMessage("xmlFile") %>
                        </td>
                    </tr>
                     <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("Core, FileName") %> (Data/Import/):
                        </td>
                        <td class="tcolumna2">
                            <input id="xmlPath" type="text" size="70" name="xmlPath" />
                        </td>
                    </tr>
                        <tr>
                        <td class="tcolumna1">
                            <%= Html.Resource("ImportId") %> :
                        </td>
                        <td class="tcolumna2">
                            <input id="idImport" type="text" size="70" name="idImport" />
                        </td>
                    </tr>
                </tbody>
               
            </table>
		   <script>
               $(document).ready(function () {
                   $("#Tags").css({ "border": "#0000007a 0.5px solid", "border-radius": "5px", "background-color": "lightyellow" });
                   
                   $(".texto-nuevo a").click(function () {
                       var texto = $(this).attr("title");
                       CKEDITOR.instances["es-ES-xd"].insertText(texto);
                      
                   });

               });
           </script>
			
            <div id="Validate">
                <br />
                <%-- <%=Html.SubmitButton("validateAdvancedImport", Html.Resource("Core, AdvancedImport"),new { hidden="true"})%>--%> &nbsp;
            <%= Html.SubmitButton("AdvancedImport", Html.Resource("Core, AdvancedImport"),new {}) %>  
            </div>
                     
            
          </fieldset>
        </div>        
    </div>
    <div id="dialogviewer"> </div>
    <% } %>

        <br /><br />
        <ul id="resultMessages">
        <% if (Model.ResultMessages != null && Model.ResultMessages.Count > 0)
           {
               foreach (var message in Model.ResultMessages)
               { %>
                    <li><%= message %></li>
             <% }
           } %>
        </ul>
</asp:Content>
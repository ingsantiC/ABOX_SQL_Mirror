<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="System.Threading" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Control Language="C#" Inherits="System.Web.Mvc.ViewUserControl<CompressDocumentViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>
<%@ Import Namespace="Adapting.Document.Helpers" %>

<style type="text/css">
    #imagendocumento>a>img, #imagendocumento>img {
        width: 2.8rem;
    }
    .valuesTrd {
        display: flex;
        margin-top: .5em;
    }
    .valuesTrdItem {
        margin-right: .5em;
    }
    .valuesTrdItem > label {
        font-weight: bold;
    }
    .btn {
        background-color:cornflowerblue;
        margin-left:10px;
        padding :8px;
        color:white;
        font-weight:bold;
        cursor:pointer;
        border-radius:5px;
        border: none;
    }
    .btn:hover{
        text-decoration:underline;
    }
</style>
<div id="Datosdocumento" >
   
    <!-- Draw Document Main File Image Link -->
    <%=Html.Hidden("idCompress", Model.Item.Id) %>
    <div id="imagendocumento">
        <% if (!Model.Item.DocumentFilePath.IsNullOrEmpty() && !Model.Item.MimeType.IsNullOrEmpty())
            { 
                if (Model.ExistMainFile)
                {%>
                    <%= Html.ImageActionLink(MimeHelper.MimeTypeImageSource(Model.Item.MimeType, false),"","GetFileCompressed", "Compress", new { filePath = Model.Item.DocumentFilePath, mimeType = Model.Item.MimeType, repository = Model.RootDataPath })%>
                <%}
                else
                {%>
                       <%= Html.Image(MimeHelper.MimeTypeImageSource(Model.Item.MimeType, false))%>
                <%}%>
         <%}%>
    </div>
    <div id="datodocumento1">
        <%= Html.Encode(Model.Item.Name != null ? Model.Item.Name : "")%>
    </div>
    <div id="datodocumento2">
        <%= Model.Item.Code %>  <% if (Model.ShowReactive){ %>  <button id="reactivar" class="btn">Reactivar</button><%} %>
    </div>
    <div id="datodocumento3" style="display: flex; flex-direction: column; margin-bottom: 0.8em;">
        <ul>  
           <% if (!Model.Item.DocumentFilePath.IsNullOrEmpty())
           { %>         
            <li>
                <% if (Model.ExistMainFile)
                   { %> 
                        <%= Html.ImageActionLink(Url.Content("~/Content/Images/download.png"), Html.Resource("Core, Download"), "GetFileCompressed", "Compress", new { filePath = Model.Item.DocumentFilePath, mimeType = Model.Item.MimeType, repository = Model.RootDataPath })%>
                        <%= Html.ActionLink(string.IsNullOrEmpty(Model.MainFileName) ? "File" : Model.MainFileName.Shorten(30), "GetFileCompressed", "Compress", new { filePath = Model.Item.DocumentFilePath, mimeType = Model.Item.MimeType, repository = Model.RootDataPath }, null)%>
                 <%}%>
            </li>
            <%}else
           { %>
                <li>Anexo principal pendiente de asignación</li>
         <%}%>
        </ul>
        <%= Model.GetValueTrd(Model.Item, Html) %>
        <div id="container_popup"></div>
    </div>
</div>

<script type="text/javascript">
    $(document).ready(function () {                
        $("#reactivar").click(function () {
           var res = confirm("Desea reactivar este Documento?");
            if(res){
                var Id = $("#idCompress").val();
                ReactiveDocument(Id);
            }
        });
        function ReactiveDocument(Id) {
            console.log(Id);
            let dataJson = '{"Id": "' + Id + '"}';
            console.log(dataJson);
            let sendData = JSON.parse(dataJson);
            $.ajax({
                url: '<%=Url.Content("~/Document/Compress/ReactiveDocumentCompress") %>',
                dataType: 'json',
                type: 'POST',
                data: sendData,
                success: function (value) {
                    var reactive = JSON.parse(value);
                    if (reactive.Error != null) {
                        alert(reactive.Error);
                    }
                    else {
                        var doc = reactive.Document;
                        var message = reactive.Messages;
                        var arr = message.split(';')
                        var msg = "";
                        for (i = 0; i <= arr.length - 1; i++) {
                            if (arr[i] != "") {
                                msg = msg + arr[i] + "\n ";
                            }                            
                        }
                        if (msg != "") {
                            alert(msg);
                        }
                        res = confirm("El documento " + doc.Code + " ha sido activado. Desea abrirlo?");
                        var origin = window.location.origin;
                        if (!res) {
                            window.close();
                            return;
                        }
                        origin = origin + "/Document/Documents/Show/" + doc.Id;
                        window.location.href = origin;
                    }
                },             
                error: function (xhr, status, error) {
                    
                    console.log(xhr);
                    alert(error);
                }
            });
        }
        $("#editValueTrd").click(function (e) {
            e.preventDefault();

            $("#container_popup").append('<div id="popup_valuetrd" title="<%=Html.Resource("Core, Edit") %>"></div>');

            $("#popup_valuetrd").dialog({
                bgiframe: true,
                modal: true,
                open: function () { openPopupDialog_trd(); },
                autoOpen: false,
                height: 400,
                width: 400,
                close: function () { deletePopup_trd(this); },
                buttons: {
                    "<%=Html.Resource("Core, Cancel")%>": function () {
                        $(this).dialog('close');
                    },
                    "<%=Html.Resource("Core, Save")%>": function () {

                        let dataJson = "{ ";
                        $.each($(".input_trd"), function (index, item) {
                            let val = item.value == "NULL" || item.value === "" ? null : item.value;

                            if (index == 0)
                                dataJson += `"${item.id}": ${val}`;
                            else
                                dataJson += `, "${item.id}": ${val}`;
                        });

                        dataJson += ', "ag": null, "ac":null, "ct":null, "e":null, "s":null, "md":null, "isFolder": false, "id": "' + $("#idCompress").val()+'"';
                        dataJson += " }";
                        console.log(dataJson);
                        let sendData = JSON.parse(dataJson);
                        console.log(sendData, dataJson);

                        $.ajax({
                            url: '<%=Url.Content("~/Document/Compress/SaveValuesTrd") %>',
                            dataType: 'json',
                            type: 'POST',
                            data: sendData,
                            timeout: 300000,
                            async: false,
                            success: function (value) {
                                if (value) {
                                    alert(value.message);

                                    if (value.state)
                                        location.reload();
                                }
                            },
                            error: function (error) {
                                console.log(error);
                                alert("Ha ocurrido un error ");
                            }
                        });

                        $(this).dialog('close');
                    }
                }
            });

            $("#popup_valuetrd").dialog("open");
        });

        $('.input_trd').live('change', function () {
            if (this.name != "ag" && this.name != "ac") {
                $(".input_trd").val("NULL");
                this.value = this.checked;
                console.log("Gg, ",this)
            }
        });

    });

    function deletePopup_trd(popup) {
        $(popup).dialog("destroy");
        $(popup).remove();
    }

    function openPopupDialog_trd() {

        let htmlResult = "<table class=\"grid\" id=\"grid1\" style=\"display: block; margin-top: 2em;\">";

        $.each($(".valuesTrdItem > label"), function (index, item) {

            let title = item.title;
            let code = $(item).attr("code");
            let val = $(item).attr("val");

            htmlResult += "<tr>";
            htmlResult += "<td class='tcolumna1'>" + title + ":</span>";

            htmlResult += "<td class='tcolumna2'>";

            if (code === "AG" || code === "AC") {
                htmlResult += "<input type='number' name='" + code.toLowerCase() + "' class='input_trd' value='" + val + "'>";
            }
            else {
                htmlResult += `<input type='radio' name='tipoArchivo' class='input_trd' id='${code.toLowerCase()}' value='${val}' ${val == "True" ? "checked" : "" }>`;
            }

            htmlResult += "</td>";

            htmlResult += "</tr>";
        });

        htmlResult += "</table>";

        $("#popup_valuetrd").html("<div style='display:flex;'>" + htmlResult + "</div>");
    }
</script>

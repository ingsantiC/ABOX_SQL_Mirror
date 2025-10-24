<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@Import namespace="Adapting.Network.Helpers" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumnCompress.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<CompressDocumentViewModel>
    " %>
    <%@ Import Namespace="Adapting.Core.Web.Settings" %>

    <asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
        <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/font-awesome/css/font-awesome.min.css") %>" type="text/css" />
        <style type ="text/css">
            .container-visor-basicData
            {
                width: 35%;
                margin: -13px 0 1.2em;
                position: absolute;
                right: 11%;
                top: 21%; 
            }
            .container-visor-metadata
            {
                width: 35%;
                margin: -13px 0 1.2em;
                position: absolute;
                right: 11%;
                top: 21%;
            }
            .highlight {
                background-color: yellow;
            }
        </style>
    </asp:Content>
    <asp:Content ID="ContentViewDocument" ContentPlaceHolderID="LocationWrapper" runat="server">
        <% if (Model.Item  != null){
               Html .RenderPartial("Document", "DocumentCompressHeader", Model);
        }%>
    </asp:Content>
    <asp:Content ID="ViewDocumentMainContent" ContentPlaceHolderID="MainContent" runat="server">
        <% if (Model .Item != null){%>
        <%= Html.Hidden("visorficha", Model.GetVisor(Url, Model.Item), new { Id = "visorFicha" }) %>
        <% using (Html.BeginForm("View", "Documents", FormMethod.Get, new { id = "form", name = "form" }))
            { %> 
                <%= Model.TabsIncative(Html, Url, Model.Item.Id, "BasicData", "Metadata", Model.SelectedTab)%>
                <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>                
                <div style="display: flex;">
                    <div class="tab-content" id="tabBasicData" style="overflow:hidden; flex: 1; min-height: 650px;">
                        <% Html.RenderPartial("ContentViewCompress", Model); %>
                    </div> <!-- Fin #tabContent0 -->
                    <%= Model.CustomFields(Html, Model, "tabMetadata") %>
                    <div class="container-visor-basicData">
                        <div>
                            <br/>
                            <div id="fileviewHistory">
                            </div>
                        </div>
                    </div>
                </div>
            <% }
           }else{%>
                <div style ="color:red; text-align:center;font-weight:bold;font-size:20px;">
                    
                    El documento fue eliminado o no existe                
                </div>
        <%} %>    
        <script type="text/javascript">
            $(function () {
                var valor = $("#visorFicha").val();
                $('#fileviewHistory').load(valor);

                $('a[id^=showannexview]').click(function () {                
                    $('#fileviewHistory').load(this.href);
                    var currentRow = $(this).parents('span');
                    $("#filAnnexes span").removeClass("highlight");
                    $(currentRow).addClass("highlight");
                    $("#filAnnexes .pointer-left").hide();
                    $(currentRow).find($('.pointer-left')).show();
                    return false;
                });
                //$("#Ctextocontenido").attr("style", "display: inline-flex;");
            });
            $(document).ready(function () {
                if ("<%=Model.SelectedTab %>" === "Metadata") {
                    $("#tabBasicData").hide();
                    $("#tabMetadata").show();
                }
                $("td>span[class=\"tooltipstered\"]").tooltipster({
                    contentAsHTML: true,
                    interactive: true,
                    theme: "my-custom-theme",
                    content: 'Loading...',
                    functionBefore: function (instance, helper) {
                        var result = null;
                        var fieldCode = null;
                        var docCode = null;
                        var url = null;

                        helper();

                        fieldCode = $(this.context).attr("fieldcode");
                        docCode = $(this.context).attr("doccode");
                        url = $(this.context).attr("url");

                        $.ajax({
                            url: '/'+url,
                            type: 'POST',
                            data: { "fieldCode": fieldCode, "docCode": docCode },
                            async: false,
                            success: function (data) {
                                result = data;
                            },
                            error: function (error) {
                                console.log("Error", error)
                            }
                        });
                        
                        instance.tooltipster('content', result.reason).data('ajax', 'cached');
                    }
                });

                $("td>span[class=\"tooltipstered inactive-xml\"]").tooltipster({
                    contentAsHTML: true,
                    interactive: true,
                    theme: "my-custom-theme",
                    content: 'Loading...',
                    functionBefore: function (instance, helper) {
                        var result = null;
                        var fieldCode = null;
                        var type = null;
                        var val = null;
                        var stringValue = null;

                        var url = null;

                        helper();

                        fieldCode = $(this.context).attr("fieldcode");
                        type = $(this.context).attr("typeField");
                        val = $(this.context).attr("val");
                        stringValue = $(this.context).attr("stringValue");
                        url = $(this.context).attr("url");

                        $.ajax({
                            url: '/' + url,
                            type: 'POST',
                            data: { "fieldCode": fieldCode, "typeField": type, "val": val, "stringValue": stringValue, "description": "" },
                            async: false,
                            success: function (data) {
                                result = data;
                            },
                            error: function (error) {
                                console.log("Error", error)
                            }
                        });

                        instance.tooltipster('content', result.reason).data('ajax', 'cached');
                    }
                });
            });
            function DisplaySchema(id)
            {
                if ($("tbody[class='tb-" + id + "']").is(":visible")) {
                    $("a[id='cap-" + id + "']").attr("class", "despliega");
                    $("tbody[class='tb-" + id + "']").hide();
                }
                else
                {
                    $("a[id='cap-" + id + "']").attr("class", "desplegado");
                    $("tbody[class='tb-" + id + "']").show();
                }
            }

            function ShowTab(id)
            {
                if (id === 'tabMetadata') {
                    $(".container-visor-basicData").attr("class", "container-visor-metadata");
                    $("a[class='selected']").attr("class", "");
                    $("a[id='a" + id + "']").attr("class", "selected");
                    $("div[id='" + id + "']").attr("class", "tab-content visible_tabcontent");
                    $("#tabBasicData").hide();
                }
                else
                {
                    $(".container-visor-metadata").attr("class", "container-visor-basicData");
                    $("a[class='selected']").attr("class", "");
                    $("a[id='a" + id + "']").attr("class", "selected");
                    $("div[id='" + id + "']").show();
                    $("div[class='tab-content visible_tabcontent']").attr("class", "tab-content hidden_tabcontent");
                }
            }

            function DisplaySchemaAjax(id)
            {
                $("a[id='cap-" + id + "']").focus();
                if ($("tbody[class='tb-" + id + "']").is(":visible")) {
                    $("tbody[class='tb-" + id + "']").hide();
                }
                else {
                    $("tbody[class='tb-" + id + "']").show();
                }
            }

        </script>

    </asp:Content>



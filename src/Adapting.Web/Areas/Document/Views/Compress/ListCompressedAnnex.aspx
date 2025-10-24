<%@ Import Namespace="Adapting.Document.Domain" %>
<%@ Import Namespace="Adapting.Common.Util" %>
<%@ Import Namespace="Adapting.Document.Helpers"%>
<%@ Import Namespace="Adapting.Document.Models"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>
<%@ Import namespace="Adapting.Network.Helpers" %>
<%@ Import Namespace="MvcContrib.UI.Grid" %>

<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumnCompress.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<CompressDocumentViewModel>
    " %>
    <%@ Import Namespace="Adapting.Core.Web.Settings" %>

    <asp:Content ID="ContentHead" ContentPlaceHolderID="Head" runat="server">
        <link rel="stylesheet" href="<%= Url.Content("~/Content/Javascript/font-awesome/css/font-awesome.min.css") %>" type="text/css" />
        <style>
            .container-visor-basicData
            {
                width: 60em;
            }

            .highlight {
                background-color: yellow;
            }
            #resultAnnex {
                display: flex;
                padding: 0 1em;
            }
            .grid-annex {
                width: 100%;
            }
            .highlight {
                background-color: #E7D069 !important;
            }
        </style>
    </asp:Content>

    <asp:Content ID="ContentViewDocument" ContentPlaceHolderID="LocationWrapper" runat="server">
        <% Html.RenderPartial("Document", "DocumentCompressHeader", Model); %>
    </asp:Content>

    <asp:Content ID="ViewDocumentMainContent" ContentPlaceHolderID="MainContent" runat="server">

            
        <%= Html.Hidden("visorficha",Model.GetVisor(Url,Model.Item), new { Id = "visorFicha" }) %>
            <% using (Html.BeginForm("View", "Documents", FormMethod.Get, new {id = "form", name = "form"}))
                { %>
                <%= Model.TabsIncative(Html, Url, Model.Item.Id, "BasicData", "Metadata", "", true) %>
                    <div style="display: flex;">
                        <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>    

                        <div class="tab-content" id="tabBasicData" style="overflow:hidden; flex: 1; min-height: 650px;">
                            <div id="resultAnnex">
                                <div class="container-visor-basicData">
                                    <div>
                                        <div id="fileviewHistory">
                                            <br />
                                        </div>
                                    </div>
                                </div>
                                <div class="grid-annex">
                                     <%
                                        Html.Grid(Model.Annexeds)
                                        .Columns(column =>
                                        {
                                            column.For(p => Html.Image("~/Content/Images/rightarrow.png", new { @class = "pointer-left", style = "display: none; margin-bottom: -2px" })).Encode(false).Named("");
                                            column.For(p => Model.FileImageActionLink(Html, Url, p)).HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false).Named("");
                                            column.For(p => p.Name).Encode(false).Named(Html.Resource("Core, Name"));
                                            column.For(p => Html.ParseDate(p.DateCreated.ToLocalTime())).Named(Html.Resource("Core, DateCreated"));
                                            column.For(p => p.Author).Named(Html.Resource("Core, Author"));
                                            column.For(p => p.Size.ParseFileSize()).Named(Html.Resource("Core, Size"));
                                            column.For(p => p.Description).Named(Html.Resource("Core, Description"));
                                        })
                                        .Empty(string.Format("<span class=\"tdempty\" >{0}</span>", Html.Resource("Document, NoEntityFoundInDocument", Html.Resource("Document, Annexes").ToLower())))
                                        .Render();
                                    %>
                                </div>
                            </div>
                        </div> <!-- Fin #tabContent0 -->

                        <%= Model.CustomFields(Html,Model,"tabMetadata") %>
                        
                    </div>
            <% } %>

        <script type="text/javascript">
            function loadFirstDoc() {
                var href = $(".grid>tbody>tr:nth-child(1)>td>#showannexview").attr('href');
                console.log(href);
                $('#fileviewHistory').load(href);

                $(".grid>tbody>tr:nth-child(1)").addClass("highlight");
                $(".grid>tbody>tr:nth-child(1)").find($('.pointer-left')).show();
            }

            $(function () {
                loadFirstDoc();

                $('a[id^=showannexview]').click(function () {
                    var href = this.href;
                    console.log(href);
                    $('#fileviewHistory').load(href);
       
                    let currentR = $(this).parents('td');
                    currentR = $(currentR).parents('tr');

                    $("tr").removeClass("highlight");
                    $(currentR).addClass("highlight");
                    $("tr>td>.pointer-left").hide();
                    $(currentR).find($('.pointer-left')).show();
                    
                    return false;
                });
            });

        </script>

    </asp:Content>



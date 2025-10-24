<%@ Import Namespace="System.Threading"%>
<%@ Import Namespace="Adapting.Common.Culture"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers" %>
<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/CheckListPopup.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.Document.Models.KeywordFormViewModel>" %>


<asp:Content ID="ContentHead" ContentPlaceHolderID="ScriptSetup" runat="server">
    <%=Html.Include().Scripts(new[] { "EditFunctions.js", "PopupLib.js", "Tabfunctions.js" }).Join().Compress().Render()%>
    
    <script type="text/javascript">
        $(document).ready(function () {
            $(window).keydown(function (event) {
                if (event.keyCode == 13) {
                    event.preventDefault();
                    return false;
                }
            });

            $("#tabs-definition-en-US").css("display", "none");
            $("#localizationtabs-definition>ul").css("display", "none");
           

            $('#PopCreareKey').submit(function () {
                SaveKeyword($(this));
                return false
            });

            $("#Caccionesficha > a").click(function () {

                $('#KeywordView').dialog("close");
                return false;
            });

        });

        function SaveKeyword(form) {
        
            var dataForm = new FormData(form[0]);

            $.ajax({
                type: 'POST',
                url: AppConfig.baseUrl + "Document/Keywords/SaveKeyword",
                data: dataForm,
                dataType: 'json',
                success: function (data) {
                    if (data != null && data != '') {
                        $.ajax({
                            type: "POST",
                            url: AppConfig.baseUrl + "Core/KeywordsNetwork/ShowKeywordsPopup",
                            success: function () {
                                var hasclass = $("#KeywordsPopupListContent > table > tbody > tr").last().hasClass("gridrow_alternate");
                                if (hasclass) {
                                    $("#KeywordsPopupListContent > table > tbody").append(`<tr class=\"gridrow\"> <td> <input class=\"item_check\" checked=\"true\" value=\"false\" id=\"keywords_${data.Id}\" name=\"keywords_${data.Id}\" type=\"checkbox\" value=\"${data.Word[0].Value}\"> <input name=\"keywords_${data.Id}\" type=\"hidden\" value=\"false\"> </td> <td> <span id=\"line-keywords_${data.Id}\">${data.Word[0].Value}</span></td><td>${data.Word[0].Value}</td></tr>`);
                                }
                                else {
                                    $("#KeywordsPopupListContent > table > tbody").append(`<tr class=\"gridrow_alternate\"> <td> <input class=\"item_check\" checked=\"true\" value=\"false\" id=\"keywords_${data.Id}\" name=\"keywords_${data.Id}\" type=\"checkbox\" value=\"${data.Word[0].Value}\"> <input name=\"keywords_${data.Id}\" type=\"hidden\" value=\"false\"> </td> <td> <span id=\"line-keywords_${data.Id}\">${data.Word[0].Value}</span></td><td>${data.Word[0].Value}</td></tr>`);
                                }
                                $("#keywords-picker-target-list").append(`<span class=\"row\" id=\"target-keywords_${data.Id}\">${data.Word[0].Value}</span>`);
                                $('#KeywordView').dialog("close");
 
                                $('#DwlPager').trigger('change');
                                setTimeout(function () {
                                    let array = Array.from($("#keywords-picker-target-list > span"));
                                    let newArrayId = array.map(x => {
                                        let ids = x.id
                                        return ids.substring(7, x.length);

                                    })

                                    newArrayId.map(e => {
                                        $(`input[id=${e}]`).attr("checked", true);
                                    })
                                }, 500)

                            }
                        })
                    }
                },
                error: function () {
                    alert('Surgio un error');
                },
                cache: false,
                contentType: false,
                processData: false
            });

  
        }</script>
</asp:Content>

<asp:Content ID="ContentViewUser" ContentPlaceHolderID="ItemList"  runat="server">
        <%
        using (Html.BeginForm("SaveKeyword", "Keywords", new { }, FormMethod.Post, new { name = "form", id="PopCreareKey" }))
        {%>

    
    <% = Html.Tabs(Model.LeftTabsActions,"tabs") %>
    <% = Html.Tabs(Model.RigthTabsActions,"tabs1") %>
    <%= Html.HiddenFor(x => x.Id) %>

    <div id="tabBasicData" class="tab-content">
        <table class="grid">
            <% /*if (!Model.IsNew()) {*/%>
            <tr>
                <td class="tcolumna1" style="width:100px;"><%=Html.Resource("Core, Code")%>:</td>
                <td class="tcolumna2">
                    <%= Html.UniqueCodeTextbox("code", Model.Item.Code, Url.Action("IsCodeAvailable", "Keywords", new { oldCode = Model.Item.Code ?? "" }), new { maxlength = 50 })%>
                    <%=Html.ValidationMessage("code")%>
                </td>       
            </tr>
            <%/*}*/%>
            <tr>
                    <td class="tcolumna1">
                        <%= Html.Label(Model.Item, "Name", Html.Resource("Document, Keyword")) %></td>
                    <td class="tcolumna2">
                    <% Html.RenderAction("CreateLocalizationPopup", "Dialogs", new { area = "Network", labelName = "name", value = Model.Item.Word ?? new CultureString(Thread.CurrentThread.CurrentCulture.Name, ""), cultures = Model.Cultures, hideOtherCultures = false }); %>
                    <br />
                    <%=Html.ValidationMessage("name")%>                 
                    </td>
            </tr>
            
            <tr>
                    <td class="tcolumna1"><%= Html.Resource("Document, Definition")%></td>
                    <td class="tcolumna2">
                          <%--<%=Html.TextBox("definition", Model.Item.Definition,  Model.Cultures)%>--%>
                        <%= Html.LocalizedContent("definition", Model.Item.Definition, Model.Cultures)%>  
                    </td>
            </tr> 
            
            <tr>
                    <td class="tcolumna1" style="width:100px;"> <%= Html.Resource("Document, EntityTypeFilter") %>: </td>
                    <td class="tcolumna2"> <%= Html.TextBox("entityTypeFilter", Model.Item.EntityTypeFilter) %>   <%--<%=Html.HelpTooltip("KeywordEntityTypeFilterHelp") %>--%>
                     <%=Html.HelpTooltip("KeywordFilterEntityType", 0)%> 
                    </td>

            </tr>
            
        </table>
    </div>
    <!-- Fin #tabBasicData -->
    <div id="Caccionesficha">
        <%= Html.AntiForgeryToken() %>
        <%= Html.Hidden("actionToRedirect", "") %>
        <%= Html.Hidden("params", "") %>
        <%=Html.Button("saveCloseButton", Html.Resource("Core, Save"),HtmlButtonType.Submit, "")%>
        <%= Html.ActionLink(Html.Resource("Core, Cancel"), "List", "Keywords", new { }, null)%>
       
    </div> <%} %>

</asp:Content>


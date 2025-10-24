<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" Inherits="System.Web.Mvc.ViewPage<Adapting.News.Models.ArticleRelationListViewModel>" %>

<%@ Import Namespace="MvcContrib.Pagination"%>
<%@ Import Namespace="Adapting.Network.Web.Helpers"%>

<asp:Content ID="Content1" ContentPlaceHolderID="Head" runat="server">	
    <%= Html.Include().Scripts(new[] { "ListFunctions.js", "jquery-ui-treeview.js", "jquery.treeview.async.js", "ListFunctions.js", "PopupLib.js", "PopupLinkLib.js", "PopupSelectFolderLib.js", "workflow-tooltip.js" }).Join().Compress().Render()%>    
</asp:Content>


<asp:Content ID="ContentEditDocumentHeader" ContentPlaceHolderID="LocationWrapper" runat="server">   
        <% Html.RenderPartial("News", "ArticleHeader", Model.Item); %>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">   
    
    <script type="text/javascript">

        $(document).ready(function () {

            $("#PopupArticleMultipleSelection").dialog({
                bgiframe: true,
                modal: true,
                open: LoadArticleMultipleSelector,
                autoOpen: false,
                height: 600,
                width: 900,
                buttons: {
                    Ok: function () {
                        var obj = $("#PopupArticleMultipleSelection .row");
                        var id;
                        var ids = "";
                        jQuery.each(obj, function (i, val) {
                            id = val.id.substr(val.id.indexOf('_') + 1, val.id.length - val.id.indexOf('_') - 1);
                            ids += id + ",";
                        });

                        $("#bidirectional").val($("#hBidirectional").val());
                        $("#targetArticles").val(ids);

                        $('#form').submit();
                    },
                    Cancel: function () {
                        $(this).dialog('close');
                    }
                }
            });
        });


        function SelectArticle(action) {
            $("#form").attr("action", action);
            $('.ui-dialog-buttonpane button:contains(Ok)').html($("#accept").val());
            $('.ui-dialog-buttonpane button:contains(Cancel)').html($("#cancel").val());  
            $('#PopupArticleMultipleSelection').dialog("open");
        }

        function LoadArticleMultipleSelector() {
            $("#PopupArticleMultipleSelection").load(AppConfig.baseUrl + "News/Articles/ShowPopupArticles", { selectedArticle: $("#Id").val() });
        }    
    </script>
    
    <%= Html.Tabs(Model.LeftTabsActions, "tabs")%>
    <%= Html.Tabs(Model.RigthTabsActions, "tabs1")%>
    
    
    <div id="tabBasicData" class="tab-content">
    
    <%using (Html.BeginForm("MultipleDelete", "ArticleRelations", FormMethod.Post, new { id = "form", name = "form" }))
     {%>  
          <%= Html.Hidden("itemId", Model.Item.Code) %>
          <%= Html.Hidden("Id", Model.Item.Id) %>
          <%= Html.Hidden("Code", Model.Item.Code)%>
          <%=Html.Hidden("ids_check", Model.Item.Id)%>
          <%= Html.Hidden("targetArticles")%>
          <%= Html.Hidden("bidirectional")%>
          <%= Html.AntiForgeryToken() %>
          <%= Html.ValidationMessage("targetArticle")%>
          <%= Html.Hidden("accept", Html.Resource("Core, Accept")) %>
          <%= Html.Hidden("cancel", Html.Resource("Core, Cancel")) %>
          <div id="ListContent">
          <div class="listadoentabs">     
                <div class="Caccioneslistado">
                    
                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>
                    
                    <div class="Caccionesindependientes">
                      <%=Html.Button("newRelation",
                                           Html.Resource("Core, NewF") + " " + Html.Resource("News, relation").ToLower(),
                                                                     HtmlButtonType.Button, string.Format("SelectArticle('{0}')",Url.Action("Save","ArticleRelations")))%>
                    </div>
                </div> 
                
                <%Html.RenderPartial("ArticleRelationsGrid", Model); %>
                
                <div class="Caccioneslistado">

                        <%=Html.DrawMultipleActions(Url, Model.ButtonActions, Model.DropDownActions, Model.Items.Count(), "Caccionesmultiples")%>

                    <div class="Caccionesindependientes">
                      <%=Html.Button("newRelation",
                                                    Html.Resource("Core, NewF") + " " + Html.Resource("News, relation").ToLower(),
                                                                                       HtmlButtonType.Button, string.Format("SelectArticle('{0}')", Url.Action("Save", "ArticleRelations")))%>
                    </div>
                </div> 
                <% if (Model.Items.Count() > 0)
                   { %>                
                    <%=Html.ExtendedPager(Model.Items.AsPagination(Model.ListInfo.Page, Model.ListInfo.PageSize), Html.Resource("News, Relations"), false, false)%>  
                <% } %>
            </div>
        </div>
    <%}%>
    </div> <!-- tab-content -->
    
    <%= Html.ActionLink(Html.Resource("Core,Cancel"), "List", "Articles")%>
    
    <div id="PopupArticleMultipleSelection" title="Seleccione las noticias a relacionar"></div>
</asp:Content>

<asp:Content ID="MenuContent1" ContentPlaceHolderID="OtherActionsContent" runat="server">
   <%= Html.DrawRelatedActionBox(Model.RelatedActions)%>   
</asp:Content>

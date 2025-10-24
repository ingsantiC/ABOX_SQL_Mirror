<%@ Control Language="C#" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewUserControl<Adapting.Network.Models.UserMenuViewModel>" %>
<%@ Import Namespace="Adapting.Core.Membership" %>
<%@ Import Namespace="Adapting.Document" %>
<%@ Import Namespace="Adapting.Core.Tasks" %>
<%@ Import Namespace="Adapting.Core.Web.Settings" %>

<script type="text/javascript">
   
    var maxFavs = 50;
    var currentFavs = <%=Model.Bookmarks.Count()%> + 0;
    var rootFavMenuEntry = "#rootmenuEntry-D8B3B2E5-692A-4EEE-BF64-B0C9EC5B03F6";

    /*Popup creación bookmark*/
    $(document).ready(function () {
        $("#ElFinder").click(function (event) {
            event.preventDefault();
            $.ajax({
                type: "POST",
                url: AppConfig.baseUrl + "Document/AnnexesInServer/ViewFinder",
                data: "",
                success: function (data) {
                    window.open(data, '_blank');
                },
                error: function () {
                    alert("Error");
                }
            });

        });
        $("#bookmarkpopup").dialog({
            //width: 550,
            //minWidth: 310,
            //minHeight: 215,
            modal: true,
            showOnInit: false,
            autoOpen: false,
            position: { X: $(window).scrollLeft() + 553, Y: $(window).scrollTop() + 282 },
            enableModal: true,
            buttons: {
                Ok: function () {
                    var name = $("#txtBookmarkName").val();
                    var category = $("#categoryId").val();

                    $.ajax({
                        type: "POST",
                        url: AppConfig.baseUrl + "Core/SavedSearches/AddOrEditBookmark",
                        data: "bookmarkid=" + bid + "&name=" + name + "&categoryid=" + category,
                        success: function (data) {
                            if (!data.error) {
                                if (data.id !== "") {
                                    var nameShorted = (data.name.length > 20 ? data.name.substr(0, 20) + "..." : data.name);
                                    var favTag = $(rootFavMenuEntry + " #" + data.id);
                                    if (favTag.length > 0) {
                                        favTag.remove();
                                    } else {
                                        currentFavs = currentFavs + 1;
                                    }
                                    var toappendid = "ulcat-" + data.category;
                                    if ($(rootFavMenuEntry + " #" + toappendid).length === 0) {
                                        toappendid = "ulcat-none";
                                    }
                                    $(rootFavMenuEntry + " #" + toappendid).append('<li id="' + data.id + '" title="' + data.name + '" categoryid="' + data.category + '"><a href="' + AppConfig.baseUrl + 'Core/SavedSearches/Apply/' + data.id + '">' + nameShorted + '</a></li>');
                                    sortList(toappendid);
                                }
                            } else {
                                alert(data.message);
                            }
                        }
                    });
                    $("#bookmarkpopup").dialog("close");

                }
            },
            open: function () {
                $("#txtBookmarkName").focus();
            }
        });

        $("#bookmarkpopup").show();

        $("#bookmarkpopup").keydown(function (event) {
            if (event.keyCode === 13) {
                $(this).parent()
                    .find("button:eq(0)").trigger("click");
                return false;
            }
        });

        function positioned() {

            var windowpostop = $(window).scrollTop();

            var windowposleft = $(window).scrollLeft();

            $("#bookmarkpopup").dialog({ position: { X: windowposleft + 553, Y: windowpostop + 282 } });

        }

        $(window).scroll(function () {
            positioned();
        });
        
        $("#addbookmark").click(function (event) {
            event.preventDefault();
            bid = "";
            $("#txtBookmarkName").val("");
            $("#categoryId").val("");
            if (currentFavs < maxFavs) {
                $("#bookmarkpopup").dialog("open");
            } else {
                alert("No puede crear mas favoritos, elimine alguno antes de continuar");
            }
        });
    });
    /* Fin popup creación bookmark*/


    /*Menú click derecho*/
    var contextMenuObj, childMenu, selectedNode, bookmarkTag, templateDialog, bid;
    
    function BookmarkonClose(args) {
        args.events.preventDefault();
    }

    function BookmarkbeforeOpen(args) {
        bookmarkTag = $(args.target).parent();
        //bookmarkIdSelected = $(args.target).parent().attr("id");
        //bookmarkTitleSelected = $(args.target).parent().attr("title");
    }
    function Bookmarkmenuclick(args) {
        if (args.text === "<%=Html.Resource("Core, Delete") %>") {
            $("#deleteBookmarkConfirm").text(templateDialog.replace("_title_", bookmarkTag.attr("title")));
            $("#deleteBookmarkConfirm").dialog("open");
        }
        else if (args.text === "<%=Html.Resource("Core, Edit") %>") {
            bid = bookmarkTag.attr("id");
            $("#txtBookmarkName").val(bookmarkTag.attr("title"));
            $("#categoryId").val(bookmarkTag.attr("categoryid"));
            $("#bookmarkpopup").dialog("open");
        }
    }
    
    function sortList(ulid) {
        var list = document.getElementById(ulid);

        var items = list.childNodes;
        var itemsArr = [];
        for (var i in items) {
            if (items[i].nodeType == 1) { // get rid of the whitespace text nodes
                itemsArr.push(items[i]);
            }
        }

        itemsArr.sort(function (a, b) {
            return a.getAttribute("title") === b.getAttribute("title")
                    ? 0
                    : (a.getAttribute("title") > b.getAttribute("title") ? 1 : -1);
        });

        for (i = 0; i < itemsArr.length; ++i) {
            list.appendChild(itemsArr[i]);
        }
    }

    $(document).ready(function () {

        bid = "";
        $("#rcbookmark").ejMenu({
            menuType: ej.MenuType.ContextMenu,
            openOnClick: false,
            contextMenuTarget: ".rightclickBM",
            showArrow: true,
            click: "Bookmarkmenuclick",
            beforeOpen: "BookmarkbeforeOpen",
            close: "BookmarkonClose"
        });

        contextMenuObj = $("#rcbookmark").data("ejMenu");
        templateDialog = $("#deleteBookmarkConfirm").text();

        $("#deleteBookmarkConfirm").dialog({
            autoOpen: false,
            resizable: false,
            height: "auto",
            width: 400,
            modal: true,
            buttons: {
                "<%= Html.Resource("Core, No") %>": function () {
                    $(this).dialog("close");
                },
                "<%= Html.Resource("Core, Yes") %>": function () {
                    $.ajax({
                        type: "POST",
                        url: AppConfig.baseUrl + "Core/SavedSearches/RemoveBookmark",
                        data: "bookmarkid=" + bookmarkTag.attr("id"),
                        success: function (data) {
                            if (!data.error) {
                                bookmarkTag.remove();
                                currentFavs = currentFavs - 1;
                            } else {
                                alert(data.message);
                            }
                        }
                    });
                    $(this).dialog("close");
                }
            }
        });

    });
    /*Fin menú click derecho*/
</script>

<style>
    .remove-ico {
                    background-image: URL(<%=Html.Theming().Image("reject.png") %>);
                    height: 16px;
                    left: 2px;
                    top: 4px;
                    width: 16px;
                }
</style>

<ul>
    
     <% if (!HttpContext.Current.User.IsInRole(Role.Passive))
        { %>
            <li id="rootmenuEntry-01E5F061-88F2-44D7-A7FB-BB258A454FB7" class="liactivo" >
                <a href="<%=Url.Action("Index","HomeDocument", new { area = "Document"}) %>" title="<%= Html.Resource("Core,GoToHomeUser") %>">
                    <span><%= Html.Resource("Core, MySpace") %></span>
                    <%= Html.Image("~/Content/Images/user.png",new {style = "border: 0; float: right; margin-right: 15px"}) %>
                </a>
                <!--a href="javascript:DisplayMenu('01E5F061-88F2-44D7-A7FB-BB258A454FB7')" class="despliega"></a-->
                <ul id="menu01E5F061-88F2-44D7-A7FB-BB258A454FB7" style="display:block;">
                   <%--<li>
                        <%= Html.ActionLink(Html.Resource("Core, MyNovelties"), "List", "Documents", new { area = "Document", author = this.ViewContext.HttpContext.User.Identity.Name, isNovelty = true }, new { })%>
                   </li>--%>
                   <li class="document">
                       <ul>
                            <%= Html.ActionLink(Html.Resource("Core, MyDocuments"), "List", "Documents", new { area = "Document", author = this.ViewContext.HttpContext.User.Identity.Name,minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString() }, new { })%>
                            <li><%= Html.ActionLink(Html.Resource("Core, MyDocumentsIn"), "List", "Documents", new { area = "Document", author = this.ViewContext.HttpContext.User.Identity.Name, mode="In",minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString() }, new { })%></li>
                            <li><%= Html.ActionLink(Html.Resource("Core, MyDocumentsOut"), "List", "Documents", new { area = "Document", author = this.ViewContext.HttpContext.User.Identity.Name, mode="Out",minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString() }, new { })%></li>
                            <li><%= Html.ActionLink(Html.Resource("Core, MyDocumentsNormal"), "List", "Documents", new { area = "Document", author = this.ViewContext.HttpContext.User.Identity.Name, mode="Normal",minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(), maximumCreationDate=DateTime.Now.ToString() }, new { })%></li>
                        </ul>
                    </li>
                    <% if (DocumentSettings.Current.HasCaseFolders)
                      {%>
                   <li  class="casefolder">
                        <%= Html.ActionLink(Html.Resource("Core, MyCaseFolders"), "List", "CaseFolders", new { area = "Document", author = this.ViewContext.HttpContext.User.Identity.Name, minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString()}, new { })%>
                   </li>
                   <%} %>
                   <li class="search">
                        <%= Html.ActionLink(Html.Resource("Core, MySearches"), "List", "SavedSearches", new { area = "Network", author = this.ViewContext.HttpContext.User.Identity.Name }, new { })%>
                   </li>
                   <% if (DocumentSettings.Current.HasTasks) {%>
                        <li class="schedule">                                   
                            <%= Html.ActionLink(Html.Resource("Core, MySchedule"), "Schedule", "Tasks", new {area = "Network"}, new { })%>
                        </li>
                       <%if (Model.CompletedTasks > 0){%>
                           <li class="complete_task">                                   
                                <%= Html.ActionLink(string.Format("{0} ({1})", Html.Resource("Core, MyCompletedTasks"), Model.CompletedTasks), "List", "Tasks", new {area = "Network", state = TaskState.CompletedNotArchived,minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString()}, new { })%>
                           </li>
                        <%}}%>
                        <li class="created_task">                                   
                            <%= Html.ActionLink(string.Format("{0} ({1})", Html.Resource("Core, MyCreatedTasks"), Model.CreatedTasks), "List", "Tasks", new { area = "Network",  showAll=true, author = this.ViewContext.HttpContext.User.Identity.Name, minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString() }, new { })%>
                       </li>
                        <li class="task">                                   
                            <%= Html.ActionLink(string.Format("{0} ({1})", Html.Resource("Core, MyTasks"), Model.PendingTasks), "List", "Tasks", new {area = "Network",  state = TaskState.PendingNotArchived, minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString()}, new { })%>
                       </li>  
                        <%if (DocumentSettings.Current.HasTasks && Model.IsTaskManager)
                            { %> 
                            <li class="all_task">                                   
                                <%= Html.ActionLink(string.Format("{0}" /*({1})*/, Html.Resource("Core, SuperviseTasks"), Model.AllPendingTasks), "List", "Tasks", new { area = "Network", supervise = "true",minimumCreationDate=DateTime.Now.AddMonths(-1).ToString(),maximumCreationDate=DateTime.Now.ToString() }, new { })%>
                            </li>              
                        <%}%>
                     <%if (Model.ContentMetadata())
                             { %> 
                       <li class="ElFinder"> 
                             <%= Html.ActionLink(string.Format("{0}" /*({1})*/, Html.Resource("Core, ElFinder")), "", "", null, new { id="ElFinder" })%>
                        </li>
                     <%}%>

                </ul>
            </li>
      <%}%>
        <% if (GlobalSettings.Current.UseRecycleBin && !HttpContext.Current.User.IsInRole(Role.Passive))
        {%>
            <li id="rootmenuEntry-A064B06E-CCEC-452B-82AA-2F700102CDD0" class="liactivo">
                <a href="#" >
                    <span><%= Html.Resource("Core, RecycleBin") %></span>
                    <%= Html.Image("~/Content/Images/delete.png",new {style = "border: 0; float: right; margin-right: 15px"}) %>
                </a>
                <!--a href="javascript:DisplayMenu('A064B06E-CCEC-452B-82AA-2F700102CDD0')" class="despliega"></a-->
                <ul id="menuA064B06E-CCEC-452B-82AA-2F700102CDD0" style="display:block;">
                   <li class="recycleBinDocument">
                        <%= Html.ActionLink(Html.Resource("Document, Documents"), "List", "Documents", new { area = "Document", includeRemoved = "true" }, new { })%>
                   </li>
                   <li class="recycleBinAnnex">
                        <%= Html.ActionLink(Html.Resource("Document, AnnexesSecondary"), "ListAnnexs", "DocumentAnnexes", new { area = "Document"}, new { })%>
                   </li>
                    <% if (DocumentSettings.Current.HasCaseFolders)
                      {%>
                   <li  class="recycleBinCasefolder">
                        <%= Html.ActionLink(Html.Resource("Document, CaseFolders"), "List", "CaseFolders", new { area = "Document", includeRemoved = "true" }, new { })%>
                   </li>
                   <%} %>
                </ul>
            </li>
        <% }%>
        <li id="rootmenuEntry-D8B3B2E5-692A-4EEE-BF64-B0C9EC5B03F6" class="liactivo">
            <a id="addbookmark" href="#" >
                <span><%= Html.Resource("Core, Bookmark") %></span>
                <%= Html.Image("~/Content/Images/bookmark_add.png",new {style = "border: 0; float: right; margin-right: 15px"}) %>
            </a>
            <ul id="menuD8B3B2E5-692A-4EEE-BF64-B0C9EC5B03F6" style="display:block;">
                <%
                    foreach (var cat in Model.BookmarkCategories.OrderBy(x => x.Name))
                    {

                        %>
                <li><a href="#"><%=cat.Name.SingleString %></a><ul id="ulcat-<%=cat.Id%>" class="rightclickBM">
                <%

                        foreach (var bookmark in Model.Bookmarks.Where( x => x.SavedSearchCategory == cat).OrderBy( x => x.Name))
                        {
                %>   
                        <li id="<%=bookmark.Id %>" title="<%= bookmark.Name %>" categoryid="<%= ((bookmark.SavedSearchCategory != null) ? bookmark.SavedSearchCategory.Id.ToString() : "") %>">
                            <% var name = bookmark.Name.Length > 20 ? bookmark.Name.Substring(0, 20) + "..." : bookmark.Name;
                            %>
                            <%= Html.ActionLink(name, "Apply", "SavedSearches", new {bookmark.Id, area = "Network"}, new {}) %>
                        </li>
                <%
                        }
                        %>
                    </ul></li>
                <%
                    }%>
                    <li><a href="#"><%=Html.Resource("Core, WithoutCategory")%></a><ul id="ulcat-none" class="rightclickBM">
                    <%foreach (var bookmark in Model.Bookmarks.Where( x => x.SavedSearchCategory == null))
                    {
                        %>
                
                        <li id="<%=bookmark.Id %>" title="<%= bookmark.Name %>" categoryid="<%= ((bookmark.SavedSearchCategory != null) ? bookmark.SavedSearchCategory.Id.ToString() : "") %>">
                            <% var name = bookmark.Name.Length > 20 ? bookmark.Name.Substring(0, 20) + "..." : bookmark.Name;
                            %>
                            <%= Html.ActionLink(name, "Apply", "SavedSearches", new {bookmark.Id, area = "Network"}, new {}) %>
                        </li>
                <%
                    } %>
                        </ul></li>
            </ul>
        </li>
    </ul>
    <div id="bookmarkpopup" title="<%=Html.Resource("Core, AddBookmarkTitle") %>" style="display: none">
		    <form id="form1">
                <table>
                <tr>
                    <td>
                        <%=Html.Resource("Core, Categories") %>
                    </td>
                    <td>
                        <%=Html.DropDownList("categoryId", new SelectList(Model.BookmarkCategories, "Id", "Name.SingleString"), Html.Resource("Core, WithoutCategory"))%>
                    </td>
                </tr>
                <tr>
                    <td>
                        <%=Html.Resource("Core, Name") %>
                    </td>
                    <td>
                        <input type="text" id="txtBookmarkName" name="txtBookmarkName" class="ejinputtext" required />
                    </td>
                </tr>
            </table>
		</form>
    </div>
    <div id="divrcbookmark" >
        <ul id="rcbookmark">
            <li><a href="#"><%=Html.Resource("Core, Edit") %></a></li>
            <li><a href="#"><span style="margin-left: 5px; margin-top: 1px;" class="remove-ico"></span><%=Html.Resource("Core, Delete") %></a></li>
		</ul>
    </div>
    <div id="deleteBookmarkConfirm" title="<%=Html.Resource("Messages, ConfirmationRequired") %>">
        <%=Html.Resource("Messages, AreYouSureRemoveDialog",Html.Resource("Core, Bookmark"),"_title_")%>
        <%--<%=Html.Resource("Messages, AreYouSureRemoveDialog").Replace("{0}","prueba").Replace("{1}", "_title_")%>--%>
    </div>
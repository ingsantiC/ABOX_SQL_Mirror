<%@ Page Title="" Language="C#" MasterPageFile="~/Views/Shared/ThreeColumn.Master" AutoEventWireup="true" Inherits="System.Web.Mvc.ViewPage<Adapting.Core.Web.Models.Tasks.TasksListViewModel>" %>
<%@ Import Namespace="Adapting.Core.Web.Models.Tasks" %>

<asp:Content ID="ListHeader" ContentPlaceHolderID="Head" runat="server">  
<style type="text/css">
    .e-togglebutton
    {
        font-size: 75% !important;
        font-weight: bold !important;    
        text-align: left !important;
        padding: 6px 0px 6px 12px !important;
        width: 145px;
    }
    .filter-category-cont
    {
        width: 145px;
        margin: 0px 0 17px 7px;
    }
    .Cacciones{
        margin-bottom: 0;
    }

 </style>

<%= Html.AddScript(Url.Content("~/Content/Javascript/ui.datepicker-es.js"), Url.Content("~/Content/Javascript/ListFunctions.js"))%>
    <script type="text/javascript">
        $(document).ready(function () {

            $("#sall-cbcategory").change(function () {
                if (this.checked) {
                    targetCategory.checkAll();
                }else{
                    targetCategory.unCheckAll();
                }
            });

            var timer;
            $("#calendar").fullCalendar({
                events: function (start, end, timezone, callback) {

                    clearTimeout(timer);
                    //alert(start + "  /  " + end);
                    timer = setTimeout(function () {
                        $.ajax({
                            url: '<%= Url.Action("ScheduleJson","Tasks") %>',
                            type: "post",
                            data: "startDate=" + start.format() + "&endDate=" + end.format() + "&state=pending,completed,archived",
                            dataType: "json",
                            height: 1000,
                            success: function (doc) {
                                var events = [];
                                var obj = $.parseJSON(doc);
                                $(obj).each(function () {
                                    events.push({
                                        title: $(this).attr('title'),
                                        icons: $(this).attr('icons'),
                                        start: $(this).attr('start'),
                                        //end: $(this).attr('end'),
                                        id: $(this).attr('id'),
                                        url: $(this).attr('url'),
                                        moreinfo: $(this).attr('moreinfo'),
                                        color: $(this).attr('color'),
                                        textColor: "rgb(0,0,0)",
                                        borderColor: "rgb(122,115,115)",
                                        filter_priority: $(this).attr('filter-priority'),
                                        filter_category: $(this).attr('filter-category'),
                                        filter_state: $(this).attr('filter-state')
                                    });
                                });
                                callback(events);
                                //callback && callback(events);
                            },
                            error: function (xhr, status, error) {
                                alert(xhr.responseText);
                            }
                        });
                    }, 1000);
                },
                timeFormat: 'H:mm',
                contentHeight: 'auto',
                eventRender: function (event, element, view) {
                    /*Filters*/

                    if (event.filter_state != "pending") {
                        var x = $("#filter-state-cont").find("input[id='#cbstate-" + event.filter_state).length;
                        var b = event.filter_state;
                    }
                    
                    //State
                    var stateFilter = $("#filter-state-cont").find("input[id='#cbstate-" + event.filter_state);
                    if (!stateFilter.length || stateFilter.length == 0) {
                        return false;
                    }
                    //Priority
                    var priorityFilter = $("#filter-priority-cont").find("input[id='#cbpriority-" + event.filter_priority);
                    if (!priorityFilter.length || priorityFilter.length == 0) {
                        return false;
                    }
                    //Category
                    var categoryCode = event.filter_category;
                    if (categoryCode == "") {
                        categoryCode = "_empty_";
                    }

                    var categoryFilter = $("#filter-category-cont").find($("input[id='#cbcategory-"+ categoryCode + "']"));
                    if (!categoryFilter.length || categoryFilter.length == 0) {
                        return false;
                    }

                    element.tooltipster({
                        animation: "fade",
                        delay: 500,
                        theme: "my-custom-theme",
                        position: "top-left",
                        interactive: true,
                        //autoClose: false,
                        content: $(event.moreinfo)
                    });
                    var hour = "";
                    var title = "";
                    var titleResult = "";
                    if (view.name == "month") {
                        hour = $(element.html()).children('span:nth-child(1)').html();
                        title = $(element.html()).children('span:nth-child(2)').html().split('~');
                        titleResult = "";
                        for (var i = 0; i < title.length; i++) {
                            titleResult += "<div>" + title[i] + "</div>";
                        }
                        if (event.icons) {
                            $(element).html('<div class="fc-content"><span class="fc-time">' + hour + '</span> <span class="fc-title">' + event.icons + titleResult + '</span></div>');
                        } else {
                            $(element).html('<div class="fc-content"><span class="fc-time">' + hour + '</span> <span class="fc-title">' + titleResult + '</span></div>');
                        }
                    } else if (view.name == "agendaDay" || view.name == "agendaWeek") {
                        hour = $(element.html()).children(".fc-time").find("span").html();
                        title = $(element.html()).children(".fc-title").first().html().split('~');
                        titleResult = "";
                        for (var i = 0; i < title.length; i++) {
                            titleResult += "<div class=\"fc-title\">" + title[i] + "</div>";
                        }
                        if (event.icons) {
                            element.html('<div class="fc-content"><div class="fc-time" data-start="' + hour + '" data-full="' + hour + '"><span>' + hour + event.icons + '</span></div>' + titleResult + '</div><div class="fc-bg"></div>');
                        } else {
                            element.html('<div class="fc-content"><div class="fc-time" data-start="' + hour + '" data-full="' + hour + '"><span>' + hour + '</span></div>' + titleResult + '</div><div class="fc-bg"></div>');
                        }
                    }
                },
                eventClick: function (calEvent, jsEvent, view) {
                    if (calEvent.url) {
                        window.open(calEvent.url);
                        return false;
                    }
                    //alert('Coordinates: ' + jsEvent.pageX + ',' + jsEvent.pageY);
                    //alert('View: ' + view.name);

                    // change the border color just for fun
                    //$(this).css('border-color', 'red');

                },
                /*eventLimitClick: function (cellInfo, jsEvent) {
                    $('#calendar').fullCalendar('removeEvents');
                    return "day";
                },*/
                header: {
                    left: 'prev,next today newTask',
                    center: 'title',
                    right: 'reRender,toList month,agendaWeek,agendaDay'
                },
                eventLimit: 3,
                eventLimitClick: function (e) {
                    // Evento que se ejecuta en el + mas (ver mas)

                    console.log(e.dayEl[0].dataset.date);

                    $("#popupTaskDay").dialog({
                        height: 350,
                        width: 350,
                        modal: true,
                        open: function () {

                            $("#popupTaskDay").load(
                                AppConfig.baseUrl + "Core/Tasks/VewTaskByDay?date=" + e.dayEl[0].dataset.date + "&state=pending,completed,archived",
                                {
                                    prefix: "CaseFolderMultipleSelection",
                                    popupCaseFolderMultiResult: true,
                                    relationsPopup: true,
                                    popupSelectedCaseFolders: "",
                                    selectedFolder: "",
                                    id: ""
                                }
                            );
                        },
                        buttons: {
                            Cerrar: function () {
                                $(this).dialog('close');
                            }
                        }
                    });

                },
                customButtons: {
                    toList: {
                        text: '<%=Html.Resource("Core, List")%>',
                        click: function () {

                            window.open("<%= Url.Action("List","Tasks", new { state = "PendingNotArchived"}) %>", "_self");
                        }
                    },
                    newTask: {
                        text: '<%=string.Format("{0} {1}", Html.Resource("Core, NewF"), Html.Resource("Core, Task"))%>',
                        click: function () {
                            window.open("<%= Url.Action("New","Tasks", new { showAll = Model.ShowAll ? "true" : "false" , supervise = Model.Supervise ? "true" : "false" }) %>", "_self");
                        }
                    }
                }
                    /* Esto es para que la vista funcione sin scroll y se expanda hacia abajo,
            viewRender: function (view, element) {
                var h;
                if (view.name == "month") {
                    h = NaN;
                }
                else {
                    h = "auto";  // high enough to avoid scrollbars
                }

                $('#calendar').fullCalendar('option', 'contentHeight', h);
            }*/
                    // put your options and callbacks here
            });
            
            var catCookie = getCookie("selected-cats-filter");
            if (catCookie || catCookie == "") {
                //Seleccionar categorias almacenadas en la cookie.
                $("#filter-category").val(catCookie);
            }
            else
            {
                //Si no existe la cookie, se seleccionan todas por defecto.
                var result = "";
                var json = JSON.parse('<%= Model.CategoriesForFilter %>').categories;
                var keys = Object.keys(json);
                keys.forEach(function(key){
                    result += json[key].code + ",";
                });
                result = result.substring(0, result.length - 1);
                $("#filter-category").val(result);
            }

        });

        var targetState;
        var targetPriority;
        var targetCategory;

        //Filtros checkbox estado
        $(function () {
            var stateProviders = [{ code: "cbstate-pending", name: "<%=Html.Resource("Core, Pending") %>", selected: true  },
                { code: "cbstate-completed", name: "<%=Html.Resource("Core, Resolved") %>" },
                { code: "cbstate-archived", name: "<%=Html.Resource("Workflow, Archived") %>" }];

           
            $("#filter-state").ejDropDownList({
                dataSource: stateProviders,
                fields: { text: "name", value: "code" },
                showCheckbox: true,
                width: "100%",
                change: "Check",
                watermarkText: "Seleccione...",
                multiSelectMode: "delimiter",
            });

            targetState = $('#filter-state').data("ejDropDownList");
        });
        
        //Filtros checkbox prioridad
        $(function () {
           var priorityProviders = [{ code: "cbpriority-low", name: "<%=Html.Resource("Core, LowPriority") %>", selected: true  },
                                     { code: "cbpriority-normal", name: "<%=Html.Resource("Core, NormalPriority") %>", selected: true },
                                     { code: "cbpriority-high", name: "<%=Html.Resource("Core, HighPriority") %>", selected: true }];

           
            $("#filter-priority").ejDropDownList({
                dataSource: priorityProviders,
                fields: { text: "name", value: "code" },
                showCheckbox: true,
                width: "100%",
                change: "Check",
                watermarkText: "Seleccione...",
                multiSelectMode: "delimiter",
            });

            targetPriority = $('#filter-priority').data("ejDropDownList");
        });

        //Filtros checkbox categoria
        $(function () {
            var categories = '<%= Model.CategoriesForFilter %>';
            if (categories) {
                var arrayProviders = JSON.parse(categories).categories;

                $("#filter-category").ejDropDownList({
                    dataSource: arrayProviders,
                    fields: { text: "name", value: "code" },
                    showCheckbox: true,
                    width: "100%",
                    change: "Check",
                    watermarkText: "Seleccione...",
                    multiSelectMode: "delimiter",
                    cssClass: ""
                });

                targetCategory = $('#filter-category').data("ejDropDownList");
            }
        });

        function Check(args) {
            $('#calendar').fullCalendar('rerenderEvents');
            setCookie("selected-cats-filter", $("#filter-category").val());
        }
        
    </script>
</asp:Content>

<asp:Content ID="TaskContent" ContentPlaceHolderID="MainContent" runat="server">
    <div id='calendar'></div>
</asp:Content>

<asp:Content ContentPlaceHolderID="OtherActionsContent" ID="TaskActionsContent" runat="server">
    <div class="Cacciones">
        <span id="Cacciones-filter-state">
            <a id="Caccionesname-filter-state"><%=Html.Resource("Core, State").ToUpperInvariant() %></a>
        </span>
    </div>

    <div id="filter-state-cont" class="filter-category-cont">
        <input type="text" id="filter-state" />
    </div>
    
    <div class="Cacciones">
        <span id="Cacciones-filter-priority">
            <a id="Caccionesname-filter-priority"><%=Html.Resource("Core, Priority").ToUpperInvariant() %></a>
        </span>
    </div>

    <div id="filter-priority-cont" class="filter-category-cont">
        <input type="text" id="filter-priority" />
    </div>

    <% if (((TaskFilter)Model.Filter).Categories != null)
       { %>
        <div class="Cacciones">
            <span id="Cacciones-filter-category">
                <a id="Caccionesname-filter-category"><%= Html.CheckBox("sall-cbcategory", true) %> <%=Html.Resource("Core, Categories").ToUpperInvariant() %></a>
            </span>
        </div>  
        <div id="filter-category-cont" class="filter-category-cont">
              <input type="text" id="filter-category" />
        </div>
    <% } %>


     <div id="popupTaskDay" title="Tareas del dia">

         <div style="display: none; width: 100%; text-align: center;" id="Loader"></div>

     </div>

</asp:Content>
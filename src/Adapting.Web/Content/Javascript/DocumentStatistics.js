var stateCombo = false;

$(function () {
    $(".subTitle").hide();
    var dropdown = document.getElementsByClassName("dropdown-btn");
    var i;

    for (i = 0; i < dropdown.length; i++) {
        
        dropdown[i].addEventListener("click", function () {
            this.classList.toggle('active');
            let children = this.children;

            let dropdownContent = children[1];
            
            if (dropdownContent.style.display === "block") {
                if (stateCombo) {
                    stateCombo = false;

                    return;
                }
                dropdownContent.style.display = "none";
            } else {
                dropdownContent.style.display = "block";
            }
        });
    }

    loadDataDefaultActiveElement();

    window.addEventListener('load', function () {
        let item_stats = document.getElementsByClassName("item_stats");
        for (let i = 0; i < item_stats.length; i++) {
            item_stats[i].addEventListener('click', handleActivateElement, false);
        }
    });
});

function handleActivateElement(e) {
    e.preventDefault();
    $("#contentStats").ejWaitingPopup();
    $("#contentStats").ejWaitingPopup("show");
    stateCombo = true;
    cleanAllActiveElements();
    this.classList.toggle('active');

    loadContent(this);
}

function cleanAllActiveElements() {
    let activeElements = document.querySelectorAll('.active');
    activeElements.forEach(function (item, i) {
        item.classList.remove('active');
    });
}

function loadContent(element) {
    // Add header
    let children = element.children[0];
    let textHeader = $(children).attr("title");

    addHeader(textHeader);

    // Add content
    addContent(element);
}

function addHeader(title) {
    let headerElement = document.querySelector('.main_content>.header');

    headerElement.innerText = '';
    headerElement.innerText = title;

    if (title.toLowerCase() !== "dashboard" && title.toLowerCase().search("inactivo") < 0 && title.toLowerCase() !== "configuración") {
        $(".subTitle").show();
    }
    else {
        $(".subTitle").hide();
    }
}
function addContent(element) {
    let children = element.children[0];

    var url = $(children).attr("href");

    $("#contentStats").load(url, function () {
        $("#contentStats").ejWaitingPopup("hide");
    });
    return false;
}

function loadDataDefaultActiveElement() {
    $("#contentStats").ejWaitingPopup();
    $("#contentStats").ejWaitingPopup("show");
    let defaultActiveElement = document.querySelector('.wrapper>.sidebar>ul>.active');

    loadContent(defaultActiveElement);
}

(function ($) {
    'use strict';

    $.fn.tableToJSON = function (opts) {

        // Set options
        var defaults = {
            ignoreColumns: [],
            onlyColumns: null,
            ignoreHiddenRows: true,
            headings: null,
            allowHTML: false
        };
        opts = $.extend(defaults, opts);

        var notNull = function (value) {
            return value !== undefined && value !== null;
        };

        var ignoredColumn = function (index) {
            if (notNull(opts.onlyColumns)) {
                return $.inArray(index, opts.onlyColumns) === -1;
            }
            return $.inArray(index, opts.ignoreColumns) !== -1;
        };

        var arraysToHash = function (keys, values) {
            var result = {}, index = 0;
            $.each(values, function (i, value) {
                // when ignoring columns, the header option still starts
                // with the first defined column
                if (index < keys.length && notNull(value)) {
                    result[keys[index]] = value;
                    index++;
                }
            });
            return result;
        };

        var cellValues = function (cellIndex, cell) {
            var value, result;
            if (!ignoredColumn(cellIndex)) {
                var override = $(cell).data('override');
                if (opts.allowHTML) {
                    value = $.trim($(cell).html());
                } else {
                    value = $.trim($(cell).text());
                }
                result = notNull(override) ? override : value;
            }
            return result;
        };

        var rowValues = function (row) {
            var result = [];
            $(row).children('td,th').each(function (cellIndex, cell) {
                if (!ignoredColumn(cellIndex)) {
                    result.push(cellValues(cellIndex, cell));
                }
            });
            return result;
        };

        var getHeadings = function (table) {
            var firstRow = table.find('tr:first').first();
            return notNull(opts.headings) ? opts.headings : rowValues(firstRow);
        };

        var construct = function (table, headings) {
            var i, j, len, len2, txt, $row, $cell,
                tmpArray = [],
                cellIndex = 0,
                result = [];
            table.children('tbody,*').children('tr').each(function (rowIndex, row) {
                if (rowIndex > 0 || notNull(opts.headings)) {
                    $row = $(row);
                    if ($row.is(':visible') || !opts.ignoreHiddenRows) {
                        if (!tmpArray[rowIndex]) {
                            tmpArray[rowIndex] = [];
                        }
                        cellIndex = 0;
                        $row.children().each(function () {
                            if (!ignoredColumn(cellIndex)) {
                                $cell = $(this);

                                // process rowspans
                                if ($cell.filter('[rowspan]').length) {
                                    len = parseInt($cell.attr('rowspan'), 10) - 1;
                                    txt = cellValues(cellIndex, $cell, []);
                                    for (i = 1; i <= len; i++) {
                                        if (!tmpArray[rowIndex + i]) {
                                            tmpArray[rowIndex + i] = [];
                                        }
                                        tmpArray[rowIndex + i][cellIndex] = txt;
                                    }
                                }
                                // process colspans
                                if ($cell.filter('[colspan]').length) {
                                    len = parseInt($cell.attr('colspan'), 10) - 1;
                                    txt = cellValues(cellIndex, $cell, []);
                                    for (i = 1; i <= len; i++) {
                                        // cell has both col and row spans
                                        if ($cell.filter('[rowspan]').length) {
                                            len2 = parseInt($cell.attr('rowspan'), 10);
                                            for (j = 0; j < len2; j++) {
                                                tmpArray[rowIndex + j][cellIndex + i] = txt;
                                            }
                                        } else {
                                            tmpArray[rowIndex][cellIndex + i] = txt;
                                        }
                                    }
                                }
                                // skip column if already defined
                                while (tmpArray[rowIndex][cellIndex]) {
                                    cellIndex++;
                                }
                                if (!ignoredColumn(cellIndex)) {
                                    txt = tmpArray[rowIndex][cellIndex] || cellValues(cellIndex, $cell, []);
                                    if (notNull(txt)) {
                                        tmpArray[rowIndex][cellIndex] = txt;
                                    }
                                }
                            }
                            cellIndex++;
                        });
                    }
                }
            });
            $.each(tmpArray, function (i, row) {
                if (notNull(row)) {
                    txt = arraysToHash(headings, row);
                    result[result.length] = txt;
                }
            });
            return result;
        };

        // Run
        var headings = getHeadings(this);
        return construct(this, headings);
    };
})(jQuery);
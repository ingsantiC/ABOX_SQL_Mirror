/*
 * Async Treeview 0.1 - Lazy-loading extension for Treeview
 * 
 * http://bassistance.de/jquery-plugins/jquery-plugin-treeview/
 *
 * Copyright (c) 2007 Jörn Zaefferer
 *
 * Dual licensed under the MIT and GPL licenses:
 *   http://www.opensource.org/licenses/mit-license.php
 *   http://www.gnu.org/licenses/gpl.html
 *
 * Revision: $Id$
 *
 * ATENCIÓN -- Está modificado con respecto al original
 *
 */



function load(settings, root, child, container) {

    $.getJSON(settings.url, { root: root, folderId: settings.currentfolder }, function (response) {
        function createNode(parent) {
            //alert($(parent).html());
            var current = $("<li/>").attr("id", this.id || "").html("<span></span>");
            if (this.click || this.href) {
                if (this.linked) {
                    current.children("span").html("<a />");
                    current.find("a").attr("href", this.href || "#");
                    if (this.click) {
                        var fn = this.click;
                        current.find("a").click(function () {
                            eval(fn);
                        });
                    }
                    current.find("a").html(this.text);
                } else
                    if (this.actual) {
                        current.find("span").html("<b>" + this.text + "</b>");
                    }
                    else {
                        current.find("span").html(this.text);
                    }


            } else {
                current.children("span").html(this.text);
            }
            current.appendTo(parent);

            if (this.classes) {
                current.children("span").addClass(this.classes);
            }
            if (this.expanded) {
                current.addClass("open");
            }
            if (this.hasChildren || this.children && this.children.length) {
                var branch = $("<ul/>").appendTo(current);
                if (this.hasChildren) {
                    if (this.children == null) {
                        current.addClass("hasChildren");
                        createNode.call({
                            text: "placeholder",
                            id: "placeholder",
                            children: []
                        }, branch);
                    }
                }
                if (this.children && this.children.length) {
                    $.each(this.children, createNode, [branch]);
                }
            }
        }

        $.each(response, createNode, [child]);
        $(container).treeview({ add: child });
    });
  }

var proxied = $.fn.treeview;
$.fn.treeview = $.fn.treeview || function (settings) {
    //var proxied = proxied || $.fn.treeview;
    if (!settings.url) {
        return proxied.apply(this, arguments);
    }
    var container = this;
    load(settings, "source", this, container);
    var userToggle = settings.toggle;
    return proxied.call(this, $.extend({}, settings, {
        collapsed: true,
        toggle: function () {
            var $this = $(this);
            if ($this.hasClass("hasChildren")) {
                var childList = $this.removeClass("hasChildren").find("ul");
                childList.empty();
                load(settings, this.id, childList, container);
            }
            if (userToggle) {
                userToggle.apply(this, arguments);
            }
        }
    }));
};


function loadInCurrentFolder(settings, elemento)
{
    //alert("pruebasss");
    var root = $(elemento).attr("id");

    $.getJSON(settings.url, { root: root, folderId: settings.currentfolder }, function (response) {
        function createNode(parent) {

            var current = $("<li/>").attr("id", this.id || "").html("<span></span>");
            if (this.click || this.href) {
                if (this.linked) {
                    current.children("span").html("<a />");
                    current.find("a").attr("href", this.href || "#");
                    if (this.click) {
                        var fn = this.click;
                        current.find("a").click(function () {
                            eval(fn);
                        });
                    }
                    current.find("a").html(this.text);
                } else
                    if (this.actual) {
                        current.find("span").html("<b>" + this.text + "</b>");
                    }
                    else {
                        current.find("span").html(this.text);
                    }


            } else {
                current.children("span").html(this.text);
            }
            current.appendTo(parent);

            if (this.classes) {
                current.children("span").addClass(this.classes);
            }
            if (this.expanded) {
                current.addClass("open");
            }
            if (this.hasChildren || this.children && this.children.length) {
                var branch = $("<ul/>").appendTo(current);
                if (this.hasChildren) {
                    if (this.children == null) {
                        current.addClass("hasChildren");
                        createNode.call({
                            text: "placeholder",
                            id: "placeholder",
                            children: []
                        }, branch);
                    }
                }
                if (this.children && this.children.length) {
                    $.each(this.children, createNode, [branch]);
                }
            }
        }


        $.each(response, createNode, [elemento]);
        $(elemento).treeview({ add: elemento });
    });
    
}
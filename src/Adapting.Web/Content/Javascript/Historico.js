$(document).ready(function () {

    var highlight = function (newElem, oldElem) {
        console.log("hola")
        var oldText = oldElem,
            text = '';
        newElem.split('').forEach(function (val, i) {
            if (val != oldText.charAt(i))
                text += "<span class='highlight'>" + val + "</span>";
            else
                text += val;
        });
        return text;
    };

    var diffText = function (text1, text2, diff_delete = false, diff_insert = false, diff_convert_insert_to_delete = false) {
        var dmp = new diff_match_patch();

        var diff = dmp.diff_main(text1, text2);

        dmp.diff_cleanupSemantic(diff);
        dmp.diff_text2(diff);

        return dmp.diff_prettyHtml(diff, diff_delete, diff_insert, diff_convert_insert_to_delete);
    };

    var formatTagHtml = function (value) {
        var text = "";

        if (value.startsWith("<p"))
            text = $(value).text();

        if (text1.length >= 1) {

        }
    };

    function IsContactDatabaseLink(value) {

        try {

            value = value.toLowerCase();

            if (value.includes("usercontact/usercontact")) {
                return true;
            }

            if (value.includes("espcontact/espcontact")) {
                return true;
            }

            if (value.includes("estatecontact/estatecontact")) {
                return true;
            }

            if (value.includes("businesscontact/businesscontact")) {
                return true;
            }


        } catch (e) {
            console.log(e);
        }
        
        return false;

    }

    $(".fieldparam").click(function () {

        event.preventDefault();

        let name = this.firstChild.innerText;

        var fieldId, valnew, valold, staticContentId, title, typeField;

        fieldId = $(this).attr("fieldid");
        valnew = $(this).attr("valnew");
        valold = $(this).attr("valold");
        staticContentId = $(this).attr("staticcontentid");

        title = $(this).attr("title");
        typeField = $(this).attr("typefield");

        var tag = $("<div></div>");

        var fieldExist = fieldId.length >= 1;
        var uri = AppConfig.baseUrl + 'Core/EventLog/GetParseValueFieldJson';

        $.ajax({
            url: uri,
            type: "post",
            dataType: "json",
            data: {
                fieldId: fieldId,
                staticContentId: staticContentId,
                valOld: valold,
                valNew: valnew,
                name: name
            },
            success: function (data) {
                 
                if (data !== null && data.length >= 1) {
                    
                    var oldValue, newValue;
                    oldValue = data[0].OldValor;
                    newValue = data[0].NewValor;

                    if (typeField == "System.String" || typeField == "Adapting.Common.Culture.CultureString") {

                        var newV = "";
                        var oldV = "";

                        var text1 = "";
                        var text2 = "";

                        if (oldValue.startsWith("<p") && newValue.startsWith("<p")) {

                            text1 = $(oldValue).text();
                            text2 = $(newValue).text();
                        }

                        if (text1.length >= 1 && text2.length >= 1) {

                            var el1 = $(oldValue).text(diffText(text1, text2, false, true, false));
                            var el2 = $(newValue).text(diffText(text2, text1, false, false, true));
                            
                            if (el1.length == 1 && el2.length == 1) {
                                newV = el1[0].innerText;
                                oldV = el2[0].innerText;
                            }                                
                        }
                        else {


                            if (!oldValue.startsWith("<") && !newValue.startsWith("<")) {


                                if (IsContactDatabaseLink(oldValue)) {
                                    oldV = oldValue;
                                }
                                else {
                                    newV = diffText(oldValue, newValue, false, true, false);
                                }


                                if (IsContactDatabaseLink(newValue)) {
                                    newV = newValue;
                                }
                                else {
                                    oldV = diffText(newValue, oldValue, false, false, true);
                                }


                                //newV = diffText(oldValue, newValue, false, true, false);
                                //oldV = diffText(newValue, oldValue, false, false, true);
                            }
                            else {

                                newV = newValue;
                                oldV = oldValue;
                            }
                        }

                        var parser = new DOMParser();

                        newValue = parser.parseFromString(newV, 'text/html').activeElement.innerHTML.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/¶/g,'\n');
                        oldValue = parser.parseFromString(oldV, 'text/html').activeElement.innerHTML.replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/¶/g, '\n');
                        
                    }

                    var result = '<div class="popup-result-h">';

                    // PopUp Left
                    result += '<div class="popup-result-left">';

                    result += '<div class="popup-before">';
                    result += '<span><strong>Antes</strong></span>';
                    result += '</div>';
                    result += '<div class="popup-h-content">';
                    result += oldValue;
                    result += '</div>';
                    result += '</div>';

                    // Center Arrow
                    result += '<div class="popup-centerArrow">';
                    result += '<span>→</span>';
                    result += '</div>';

                    // PopUp Right
                    result += '<div class="popup-result-right">';

                    result += '<div class="popup-after">';
                    result += '<span><strong>Despues</strong></span>';
                    result += '</div>';
                    result += '<div class="popup-h-content">';
                    result += newValue;
                    result += '</div>';

                    result += '</div>';

                    
                    tag.html(result).dialog({ modal: true, width: 620, title: title }).dialog("open");
                    
                }
            },
            error: function (error) {
                console.log(error);
            }
        });

    });

    function formatHtml(oldValue, newValue) {
        
    }
});
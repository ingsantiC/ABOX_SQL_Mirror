using System;
using System.Web.Mvc;
using Adapting.Core.Web.Extensions;

namespace Adapting.Network.Helpers
{
    public static class CustomTagHelper
    {
        public static MvcHtmlString DrawPopupLabelOptions(this HtmlHelper helper, string popupId, string okFunction, string cancelFunction, bool hasElementsAmount, bool showPrinters)
        {
            var result = string.Empty;

            try
            {
                // Printers
                string printersSelect = string.Empty;
                if (showPrinters)
                {
                    printersSelect = "<select name=\"" + popupId + "printers\" id=\"" + popupId + "printers\">";

                    printersSelect += "<option value=\"pdf\">Pdf</option>";
                    printersSelect += "<option value=\"zebra\">Zebra</option>";

                    printersSelect += "</select>";
                }

                // Combobox de posiciones
                var firstPositionsSelect = "<select name=\"" + popupId + "firstPosition\" id=\"" + popupId + "firstPosition\">";
                for (int i = 1; i <= 20; i++)
                {
                    firstPositionsSelect += "<option value=\"" + i + "\">" + i + "</option>";
                }
                firstPositionsSelect += "</select>";

                var height = 120;
                if (showPrinters)
                {
                    height += 50 ;
                }
                
                if(hasElementsAmount)
                {
                    height += 50;
                }

                // Scripts
                result += "<script type=\"text/javascript\">"+

                            "$(document).ready(function () {"+

                                "var printerCookie = getCookie('zebraPrinterC');" +
                                "var firstPositionCookie = getCookie('firstPositionC');" +
                                "var elementsAmountCookie = getCookie('elementsAmountC');" +

                                "$('#" + popupId + "printers').val(printerCookie);" +
                                "$('#" + popupId + "firstPosition').val(firstPositionCookie);" +
                                "$('#" + popupId + "elementsAmount').val(elementsAmountCookie);" +

                                "if(elementsAmountCookie == null || elementsAmountCookie == ''){" +
                                    "$('#" + popupId + "elementsAmount').val('1');" +
                                "}" +

                                "if(printerCookie == 'zebra'){" +
                                    "$('#" + popupId + "firstPosition').attr('disabled', 'disabled');" +
                                "}else{" +
                                    "$('#" + popupId + "firstPosition').removeAttr('disabled');" +
                                "}" +

                                "$( \"#"+popupId+"\" ).dialog({"+
                                    "height: "+height+","+
			                        "modal: true,"+
                                    "autoOpen: false,"+
                                    "buttons: { \"" + helper.Resource("Core, Accept") + "\": function(){" + okFunction + "($('#" + popupId + "').find('#" + popupId + "firstPosition').val(),$('#" + popupId + "').find('#" + popupId + "elementsAmount').val(),$('#" + popupId + "').find('#" + popupId + "printers').val())},\"" + helper.Resource("Core, Cancel") + "\":" + cancelFunction + "}" +
                                "});" +

                                ((showPrinters)?

                                "$('#" + popupId + "').bind('dialogclose'," +
                                    "function (){" +

                                        "removeToCookieList('zebraPrinterC', '');" +
                                        "removeToCookieList('firstPositionC', '');" +
                                        "removeToCookieList('elementsAmountC', '');" +

                                        "addToCookieList('zebraPrinterC', $('#" + popupId + "').find('#" + popupId + "printers').val());" +
                                        "addToCookieList('firstPositionC', $('#" + popupId + "').find('#" + popupId + "firstPosition').val());" +
                                        "addToCookieList('elementsAmountC', $('#" + popupId + "').find('#" + popupId + "elementsAmount').val());" +

                                        //"var f = new Date();" +
                                        //"setCookie('zebraPrinter', $('#" + popupId + "').find('#printers').val(), '10');" +

                                    "}" +
                                 ");" +

                                "$('#" + popupId + "printers').change(" +
                                    "function (){"+
                                        "if($(this).val() == 'zebra'){"+
                                            "$('#" + popupId + "firstPosition').attr('disabled', 'disabled');" +
                                        "}else{"+
                                            "$('#" + popupId + "firstPosition').removeAttr('disabled');" +
                                        "}"+
                                    "}"+
                                 ")":"")+

                            "});"+

                        "</script>"+

                        // Popup
                        "<div id=\"" + popupId + "\" style=\"display: none;\">"+
                            "<table width=\"100%\">" +
                                "<input type=\"hidden\" value=\""+popupId+"\" name=\"FieldName\" id=\"FieldName\">"+
                                "<tbody>"+
                                    ((showPrinters)?
                                    "<tr>" +
                                        "<td class=\"tcolumna1\">Impresoras:</td>" +
                                        "<td class=\"tcolumna2\">" +
                                            printersSelect +
                                        "</td>" +
                                    "</tr>"
                                    :"")+
                                    "<tr>"+
                                        "<td class=\"tcolumna1\">Posición inicial:</td>"+
                                        "<td class=\"tcolumna2\">"+
                                            firstPositionsSelect +
                                        "</td>"+
                                    "</tr>"+
                                    ((hasElementsAmount)?
                                    "<tr>"+
                                        "<td class=\"tcolumna1\">Cantidad de etiquetas:</td>"+
                                        "<td class=\"tcolumna2\"><input type=\"text\" value=\"1\" name=\"\" id=\"" + popupId + "elementsAmount\"></td>" +
                                    "</tr>"
                                    :"")+
                                "</tbody>"+
                            "</table>"+
                        "</div>";
               
            }
            catch (Exception)
            {
                //Código para capturar excepción
            }

            return MvcHtmlString.Create(result);
        }
    }
}

 $(function () {
            $("#form").submit(function () {

                //Esta función se usar para serializar los ids de los contendidos dentro de un areas
                $(".area").each(function (index) {

                    var areaId = $(this).attr("id");

                    var areaIdArray = areaId.split('_');

                    var areaName = areaIdArray[1];


                    var contentsIds = "";

                    $('li', $(this)).each(function (i) {

                        contentsIds += $(this).attr("id") + ",";

                    });

                    $("#areasContents_" + areaName).val(contentsIds);

                });
            });



        });
        $(function () {
            $(".contentArea").sortable({
                placeholder: "ui-state-highlight"
            });
            $(".contentArea").disableSelection();
        });

        $(function () {

            $(".deleteContentbtn").live("click", function () {

                //var deleteAlert = '<%=Html.Resource("Core,AlertDelete") %>';
                if (!confirm(deleteAlert)) { return false; }

                $(this).parent(".ui-widget-content").remove();

                return false;
            });

        });

        $(document).ready(function () {

            $(".area").droppable({

                drop: function (event, ui) {

                    var $item = ui.draggable;

                    var $target = $(this);

                    var $source = $($item).parents(".area");

                    //Solo se ejecuta si va a cambiar de zona.
                    if ($source.attr("id") != $target.attr("id")) {

                        $sourceList = $('ul', $source);

                        $targetList = $('ul', $target);

                        $sourceList.sortable("destroy");

                        $targetList.sortable("destroy");

                        var $clone = $item.clone();

                        $clone.removeAttr("style");

                        $item.remove();

                        //$targetList.append($clone);

                        $clone.appendTo($targetList).fadeIn(function () {
                            $clone.animate({ width: '90%' });
                        });

                        $sourceList.sortable({
                            placeholder: "ui-state-highlight"
                        });

                        $targetList.sortable({
                            placeholder: "ui-state-highlight"
                        });
                    }


                }
            });

        });

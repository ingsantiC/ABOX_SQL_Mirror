$(document).ready(function () {
    /*
    *   Examples - images
    */

    $("a#fancyBox").fancybox();

    $("a#fancyBoxElastic,a.fancyBoxElastic").fancybox({
        'transitionIn': 'elastic',
        'transitionOut': 'elastic',
        'overlayShow': false,
    });

    $("a#fancyBoxNoTransition").fancybox({
        'transitionIn': 'none',
        'transitionOut': 'none'
    });

    $("a#fancyBoxAltDown").fancybox({
        'autoDimensions': true,
        'opacity': true,
        'overlayShow': false,
        'transitionIn': 'elastic',
        'transitionOut': 'none'
    });

    $("a#fancyBoxAltOutSide").fancybox({    
        'autoScale' : true,
        'titlePosition': 'outside'
    });

    $("a#fancyBoxAltInSide").fancybox({
        'titlePosition': 'inside'
    });

    $("a#fancyBoxAltOver").fancybox({
        'titlePosition': 'over'
    });

    $("a[rel=example_group]").fancybox({
        'transitionIn': 'none',
        'transitionOut': 'none',
        'titlePosition': 'over',
        'titleFormat': function (title, currentArray, currentIndex, currentOpts) {
            return '<span id="fancybox-title-over">Image ' + (currentIndex + 1) + ' / ' + currentArray.length + (title.length ? ' &nbsp; ' + title : '') + '</span>';
        }
    });

    /*
    *   Examples - various
    */

    $("#various1").fancybox({
        'titlePosition': 'inside',
        'transitionIn': 'none',
        'transitionOut': 'none'
    });

    $("#various2").fancybox();

    $("#various3").fancybox({
        'width': '75%',
        'height': '75%',
        'autoScale': false,
        'transitionIn': 'none',
        'transitionOut': 'none',
        'type': 'iframe'
    });

    $("#various4").fancybox({
        'padding': 0,
        'autoScale': false,
        'transitionIn': 'none',
        'transitionOut': 'none'
    });
});
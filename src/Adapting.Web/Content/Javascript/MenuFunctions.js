//Función para desplegar el menu izquierdo de admistración

function DisplayMenu(id) {

    var displayStyle = $("#rootmenuEntry-" + id + "> ul:first").css('display');

    if (displayStyle == 'none') {
        $("#rootmenuEntry-" + id + "> ul:first").show(300);
        $("#rootmenuEntry-" + id).toggleClass("liactivo");
        addToCookieList("MenuConfig", id);
    }
    else {
        $("#rootmenuEntry-" + id + "> ul:first").hide(300);
        $("#rootmenuEntry-" + id).removeClass();
        removeToCookieList("MenuConfig", id);
    }
}

function onBeforeRedirect(id) { 
    var displayStyle = $("#rootmenuEntry-" + id + "> ul:first").css('display');

    if (displayStyle == 'none') {
        addToCookieList("MenuConfig", id);
    }
}
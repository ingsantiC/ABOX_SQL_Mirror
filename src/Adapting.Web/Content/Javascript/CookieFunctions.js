function getCookie(name) {
    var cookie_pair, cookie_name, cookie_value
    var cookie_array = document.cookie.split("; ")
    for (i = 0; i < cookie_array.length; i++) {
        cookie_pair = cookie_array[i].split("=")
        cookie_name = cookie_pair[0]
        cookie_value = cookie_pair[1]
        if (cookie_name == name) {
            return unescape(cookie_value)
        }
    }
    return null
}
function setCookie(c_name, value, expiredays) {
    var exdate = new Date();
    exdate.setDate(exdate.getDate() + expiredays);
    document.cookie = c_name + "=" + escape(value) +";path=/"+
((expiredays == null) ? "" : ";expires=" + expiredays.toGMTString());
}

function addToCookieList(c_name, value) {

    var contcookie = "";
    var cookie = getCookie(c_name);
    if (cookie != null) 
    {
        vcookie = cookie.split("/");
        for (i = 0; i < vcookie.length; i++) 
        {
            if (contcookie == "") 
            {
                contcookie = vcookie[i];
            }
            else 
            {
                contcookie = contcookie + "/" + vcookie[i];
            }
        }
        contcookie = contcookie + "/" + value;       
    }
    else {

        contcookie = value;
    }
    setCookie(c_name,contcookie);
}

function removeToCookieList(c_name, value) {

    var contcookie = "";
    var cookie = getCookie(c_name);

    if (cookie != null) 
    {
        vcookie = cookie.split("/");
        if (vcookie.length > 1) {
            for (i = 0; i < vcookie.length; i++) {
                if (value != vcookie[i]) {
                    if (contcookie == "") {
                        contcookie = vcookie[i];
                    }
                    else {
                        contcookie = contcookie + "/" + vcookie[i];
                    }
                }
            }
            setCookie(c_name, contcookie);
        }
        else {
            ClearCookie(c_name);
        }
    }
}

//Borra una cookie.
function ClearCookie(c_name) {
    var fecha = new Date()
    fecha.setTime(fecha.getTime() - 1)
    setCookie(c_name, "", fecha);
}

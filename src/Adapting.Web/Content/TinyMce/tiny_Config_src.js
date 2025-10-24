tinyMCE.init({
    // General options
    mode: "exact",
    theme: "advanced",
    skin: "o2k7",
    language: "[replace-language]",
    plugins: "table,fullscreen,paste,preview,template,inlinepopups",
    document_base_url: '/Content/TinyMce/',
    cleanup_callback: 'myCustomCleanup',
    convert_urls: false,
    theme_advanced_statusbar_location: 'bottom',
    entity_encoding: 'raw',
    elements: '[replace-element-name]',
    theme_advanced_toolbar_align: 'left',
    theme_advanced_toolbar_location: 'top',
    theme_advanced_resizing: true,
    theme_advanced_buttons1: "bold,italic,underline,strikethrough,|,justifyleft,justifycenter,justifyright,justifyfull,|,formatselect,fontselect,fontsizeselect,|,tablecontrols",
    theme_advanced_buttons2: "cut,copy,paste,pastetext,pasteword,|,bullist,numlist,|,outdent,indent,|,undo,redo,|,link,unlink,anchor,image,cleanup,code,|,forecolor,backcolor,|,hr,removeformat,visualaid,|,sub,sup,|,charmap,|,template,|,openhelp",
    setup: function (ed) { // Add a custom button        
        ed.addButton('openhelp', {
            title: 'Ayuda',
            image: AppConfig.baseUrl + 'Content/images/help.png',
            onclick: function () {
                window.open(AppConfig.baseUrl + "Content/TinyMce/plugins/openhelp/help.htm");
            }
        });
    },
    //template_external_list_url: "/Content/TinyMce/plugins/template/js/template_list.js"
    template_templates: [
            {
                title: "Texto normal",
                src: "/Content/TinyMce/plugins/template/templates/template1.htm",
                description: "Define una página de texto descriptivo sin imágenes"
            },
            {
                title: "Doble columna texto + foto",
                src: "/Content/TinyMce/plugins/template/templates/template2.htm",
                description: "Define una página de contenido de texto un 50% e imagen un 50%"
            },
            {
                title: "Doble fila texto + foto",
                src: "/Content/TinyMce/plugins/template/templates/template3.htm",
                description: "Define una página de contenido de texto un 50% e imagen un 50%"
            },
            {
                title: "Pregunta - respuesta",
                src: "/Content/TinyMce/plugins/template/templates/template4.htm",
                description: "Define una página de preguntas y respuestas"
            }
        ]
});
function myCustomCleanup(type, value) { switch (type) { case 'get_from_editor': value = value.replace(/&/gi, "&amp;").replace(/\""/gi, "&quot;").replace(/</gi, "&lt;").replace(/\>/gi, "&gt;"); break; } return value; }
tinyMCE.init({
    mode: "exact",
    theme: "advanced",
    skin: "o2k7",
    language: "[replace-language]",
    plugins: "table,fullscreen,paste,preview,template,inlinepopups",
    document_base_url: AppConfig.baseUrl,
    //cleanup_callback: 'myCustomCleanup',
    relative_urls: true,
    convert_urls: false,
    theme_advanced_statusbar_location: 'bottom',
    entity_encoding: 'raw',
    elements: '[replace-element-name]',
	onchange_callback : "[replace-function-onchange]",
    theme_advanced_toolbar_align: 'left',
    theme_advanced_toolbar_location: 'top',
    theme_advanced_resizing: true,
    theme_advanced_buttons1: "bold,italic,underline,strikethrough,|,justifyleft,justifycenter,justifyright,justifyfull,|,formatselect,fontselect,fontsizeselect,|,tablecontrols",
    theme_advanced_buttons2: "cut,copy,paste,pastetext,pasteword,|,bullist,numlist,|,outdent,indent,|,undo,redo,|,link,unlink,anchor,image,cleanup,code,|,forecolor,backcolor,|,hr,removeformat,visualaid,|,sub,sup,|,charmap,|,template,|,openhelp",
    setup: function (a) { a.addButton('openhelp', { title: 'Ayuda', image: AppConfig.baseUrl + 'Content/images/help.png', onclick: function () { window.open(AppConfig.baseUrl + "Content/TinyMce/plugins/openhelp/help.htm"); } }); },
    template_templates: [
        { title: "Texto normal",
            src: "/Content/TinyMce/plugins/template/templates/template1.htm",
            description: "Define una página de texto descriptivo sin imágenes"
        },
        { title: "Pregunta y respuesta",
            src: "/Content/TinyMce/plugins/template/templates/template4.htm",
            description: "Define una página de preguntas y respuestas"
        },
        { title: "Doble fila texto y foto",
            src: "/Content/TinyMce/plugins/template/templates/template3.htm",
            description: "Define una página de contenido de texto un 50% e imagen un 50% intercalado"
        },
        { title: "Doble columna texto y foto",
            src: "/Content/TinyMce/plugins/template/templates/template2.htm",
            description: "Define una página de contenido de texto un 50% e imagen un 50%"
        }]
}); function myCustomCleanup(a, b) { switch (a) { case 'get_from_editor': b = b.replace(/&/gi, "&amp;").replace(/\""/gi, "&quot;").replace(/</gi, "&lt;").replace(/\>/gi, "&gt;"); break; } return b; }
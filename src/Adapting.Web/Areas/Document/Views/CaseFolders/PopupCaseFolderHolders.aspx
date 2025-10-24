<%@ Page Title="" Language="C#"  Inherits="Adapting.Web.Areas.Document.Views.CaseFolders.PopupCaseFolderHolders" %>

<%@ Import Namespace="MvcContrib.UI.Grid" %>


<script type ="text/javascript">

    var table = document.getElementById('CaseFolderTypePopupListContent').childNodes[0].nextSibling.children[1].children;
    var array = Array.from(table);
    array.map((element, i) => {

        element.firstChild.innerHTML = (i = i + 1);

    });

</script>

<div id="CaseFolderTypePopupListContent">     
    <% Html.Grid(Model.Items)    
      
    .Columns(column =>  
            {
                column.For(p => "").Named("#").HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                column.For(p => Html.ActionLink(string.Format("{0} [{1}]", p.CaseFolder.Name, p.CaseFolder.Code), "CaseFolderExplore", "Browser", new { Id = p.CaseFolder.Code }, new { })).Named("Nombre [Codigo]").HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                column.For(p => p.CaseFolder.DateCreated.ToString()).Named("Fecha Alta").HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
                column.For(p => p.CaseFolder.Author.ToString()).Named("Autor").HeaderAttributes(new Hash(Class => "tcolumnapeq", scope => "col")).Encode(false);
            }).Empty(Html.Resource("Core, NoEntityFound", Html.Resource("News, CaseFolderTypesa").ToLower()))
         
        .Render(); %>
</div>

namespace Adapting.Network.Web.Models.Contents
{
    using System;
    using System.Collections.Generic;
    using Core.Membership;
    using Core.Metadata;
    using System.Web.Mvc;
    using Core.Web.Models;

    public class FieldViewModel : ViewModel<Field>
    {
        public bool IsSearchable { get; set; }

        public Schema CurrentSchema { get; set; }

        public SelectList FieldTypes { get; set; }

        public string ContactTypes { get; set; }

        public string OldCode { get; set; }

        public List<ListElement> FindAllListElements { get; set; }

        public IEnumerable<Schema> Schemas { get; set; }

        public IList<Role> Roles { get; set; }

        public string ListValues { get; set; }

        public IList<Role> EditableRoles { get; set; }

        public IList<Role> VisibleRoles { get; set; }

        public string LevelCondifenciality { get; set; }

        public SelectList MasterList { get; set; }

        public string ListOrder { get; set; }

        public IDictionary<Guid, SelectList> MasterLists { get; set; }

        public MvcHtmlString MasterListDefinitionHtml { get; set; }

        public string EntityName { get; set; }

        public string EntityType { get; set; }

        public string Sortable { get; set; }

        public ListElement ListDefaultValue { get; set; }

        // Rol Todos, para asignarlo por defecto a ViewEditRoles en el alta de un nuevo campo
        public Role AllRole { get; set; }

        //Indica a la vista, si el generador de códigos permite o no modificar el código
        public bool IsCodeEditable { get; set; }

        public string SearchValue { get; set; }
        
    }

}

namespace Adapting.Core.Web.Models
{
    using System.Collections.Generic;
    using Membership;
    using Core.Metadata;

    public class OrganizationDataBaseLinkFormViewModel
    {
        public OrganizationDataBaseLinkFormViewModel()
        {
            Item = new Organization();
            FieldValues = new List<FieldValue>();
        }

        public string OrganizationName { get; set; }

        public Organization Item { get; set; }

        public List<FieldValue> FieldValues { get; set; }

        public string FieldName { get; set; }

        public string organizationType { get; set; }

        public string organizationParent { get; set; }

        /// <summary>
        /// Código generado por el generador de código, se utiliza para comprobar si el usuario lo ha editado
        /// </summary>
        public string GeneratedCode { get; set; }

        public bool IsCodeEditable { get; set; }

    }
}
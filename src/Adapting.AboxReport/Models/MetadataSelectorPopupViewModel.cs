namespace Adapting.AboxReport.Models
{
    using System.Collections.Generic;
    using System.Web.Mvc;
    using Core.Metadata;
    using Network.Models.Dialogs;

    public class MetadataSelectorPopupViewModel : DialogViewModel<Field>
    {
        public string EntityCode { get; set; }
        public SelectList Schemas { get; set; }

        public IList<Field> SelectedFields { get; set; }
        public string SelectedIds { get; set; }
    }
}
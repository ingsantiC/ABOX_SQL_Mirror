namespace Adapting.Network.Models.Contents
{
    using Core.Metadata;
    using Dialogs;

    public class MasterListElementPopupViewModel : DialogViewModel<MasterListElement>
    {
        public string PopupName { get; set; }
        
        public string SelectedIds { get; set; }
        public bool SingleResult { get; set; }

        public MasterList MasterList { get; set; }

        public string FilterExpresion { get; set; }

        public bool IsPartnerOrSuper { get; set; }
    }
}

namespace Adapting.Network.Models.Template
{
    using Dialogs;
    using Core.Template;

    public class TemplatePopupViewModel: DialogViewModel<Template>
    {
        public string SelectedIds { get; set; }
        public TemplateEntity TemplateEntity { get; set; }
    }
}

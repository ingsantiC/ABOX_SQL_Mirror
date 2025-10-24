using Adapting.Archivo.Domain;
using Adapting.Network.Models.Contents;

namespace Adapting.Archivo.Models
{
    public class ContainerHistoryFormViewModel : HistoryFormViewModelBase<Container>
    {
        public string ContainerCode { get; set; }
    }
}

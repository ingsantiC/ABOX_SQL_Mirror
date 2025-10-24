using Adapting.Archivo.Domain;
using Adapting.Document.Models;

namespace Adapting.Archivo.Models
{
    public class ServiceHistoryFormViewModel : HistoryFormViewModelBase<Service>
    {
        public string ServiceCode { get; set; }
    }
}
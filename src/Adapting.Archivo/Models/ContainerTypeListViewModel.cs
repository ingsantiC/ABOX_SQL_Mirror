using System.Collections.Generic;
using Adapting.Archivo.Domain;
using Adapting.Core.Web.Models;

namespace Adapting.Archivo.Models
{
    public class ContainerTypeListViewModel:ListViewModel<ContainerType>
    {
        public IList<ContainerType> RootParents { get; internal set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Adapting.Archivo.Domain;
using Adapting.Core.Web.Models;

namespace Adapting.Archivo.Models
{
    public class BorrowingTypeListViewModel : ListViewModel<BorrowingType>
    {
        public IList<BorrowingType> RootParents { get; internal set; }
    }
}

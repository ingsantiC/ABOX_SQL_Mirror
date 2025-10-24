using System;
using Adapting.Archivo.Domain;

namespace Adapting.Archivo.Models
{
    public class ContainerTreePageInfo
    {
        public Guid Id { get; set; }
        public Container Container { get; set; }
        public int Page { get; set; }
    }
}

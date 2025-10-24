using System.Collections.Generic;

namespace Adapting.Archivo.Domain
{
    public class EstructuraInforme
    {
        public Container Container{ get; set; }
        public int NDocs { get; set; }
        public int NCajas { get; set; }
        public int NFolders { get; set; }
        public double NFolios { get; set; }
        public Container Padre { get; set; }
        public IList<EstructuraInforme> Hijos { get; set; }
        public int Nivel { get; set; }
    }
}

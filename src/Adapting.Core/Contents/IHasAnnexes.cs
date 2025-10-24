namespace Adapting.Core.Contents
{
    using System.Collections.Generic;

    /// <summary>
    /// Indica si una entidad tiene Anexos
    /// </summary>
    public interface IHasAnnexes
    {
        //Listado de anexos de una entidad
        IList<Annex> Annexes { get; }
    }
}

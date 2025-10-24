namespace Adapting.AboxReport.Models
{
    using System.Collections.Generic;
    using System.Linq;
    using Common.Interfaces;
    using Common.Util;
    using Domain;

    public class AboxReportFilter : IViewFilter<AboxReport>
    {
        public IList<AboxReportCategory> Categories { get; set; }
        public AboxReportCategory CurrentCategory { get; set; }

        public string NameString { get; set; }
        public string TypeString { get; set; }
        public string CategoryString { get; set; }

        public int PageSize { get; set; }

        /// <summary>
        /// Valida los datos del filtro.
        /// </summary>
        public void Validate()
        {
            
        }

        /// <summary>
        /// Aplica el filtro a la colección especificada.
        /// </summary>
        /// <param name="collection">The collection.</param>
        /// <returns>La colección filtrada.</returns>
        public IEnumerable<AboxReport> Apply(IEnumerable<AboxReport> collection)
        {
            if (!string.IsNullOrEmpty(NameString))
            {
                collection =
                    collection.Where(
                        x => x.Name.RemoveAccentsAndLowercase().Contains(this.NameString.RemoveAccentsAndLowercase()));
            }

            if (!string.IsNullOrEmpty(TypeString))
            {
                collection =
                    collection.Where(
                        x => x.AboxReportType != null &&
                             x.AboxReportType.Name.ToString().RemoveAccentsAndLowercase()
                                  .Contains(TypeString.RemoveAccentsAndLowercase()));
            }

            if (CurrentCategory != null)
            {
                collection = collection.Where(x => x.AboxReportCategory != null &&
                                                   x.AboxReportCategory.Code == CurrentCategory.Code);
            }

            return collection;
        }

        /// <summary>
        /// Devuelve un valor indicando si el filtro está activo.
        /// </summary>
        /// <value><c>true</c> si está activo; de lo contrario, <c>false</c>.</value>
        public bool IsActive
        {
            get { return (!string.IsNullOrEmpty(this.NameString) || !string.IsNullOrEmpty(TypeString)) || CurrentCategory != null; }
        }
    }
}

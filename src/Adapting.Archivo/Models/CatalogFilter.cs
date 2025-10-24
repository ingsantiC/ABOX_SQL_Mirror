using System;
using System.Linq;
using System.Web.Mvc;
using Adapting.Archivo.Domain;
using Adapting.Archivo.Services;
using Adapting.Document.Models;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.Archivo.Models
{
    public class CatalogFilter
    {
        public bool IsActive
        {
            get
            {
                return (!string.IsNullOrEmpty(FilterString) ||
                        this.DocumentFilter.ShowFullFilter ||
                        this.ContainerFilter.ShowFullFilter
                       );
            }
        }

        public SelectList Entities { get; set; }
        public string SearchIn { get; set; }
        public string FilterString { get; set; }
        public ContainerFilter ContainerFilter { get; set; }
        public DocumentFilter DocumentFilter { get; set; }
        public bool? IsLocked { get; set; }
        public bool? IsArchived { get; set; }
        public bool? IsRecord { get; set; }
        public SelectList States { get; set; }
        public string DocumentState { get; set; }
        public string Author { get; set; }
        public DateTime? MinimumCreationDate { get; set; }
        public DateTime? MaximumCreationDate { get; set; }
        public void Validate()
        {
            
        }
        public Container Apply(Container container)
        {
            var archivoService = ServiceLocator.Current.GetInstance<IArchivoService>();
            var containers = archivoService.GetChildren(container, typeof (Container));
            var documents = container.Documents;
            container.Contents.Clear();
            switch (SearchIn)
            {
                case "containers":
                    this.ContainerFilter.FilterString = FilterString;
                    foreach (var container1 in ContainerFilter.Apply(containers))
                    {
                        container.AddChildren(container1);
                    }
                    if (documents != null)
                    {
                        foreach (var document in documents.Where(x => x.IsActive))
                        {
                            container.AddChildren(document);
                        }
                    }
                    break;

                default: // documents

                    this.DocumentFilter.FilterString = FilterString;
                    this.DocumentFilter.IsArchived = IsArchived;
                    this.DocumentFilter.DocumentState = DocumentState;
                    this.DocumentFilter.IsLocked = IsLocked;
                    this.DocumentFilter.IsRecord = IsRecord;
                    this.DocumentFilter.MinimumCreationDate = MinimumCreationDate;
                    this.DocumentFilter.MaximumCreationDate = MaximumCreationDate;
                    this.DocumentFilter.Author = Author;

                    foreach (var document in DocumentFilter.Apply(documents))
                    {
                        container.AddChildren(document);
                    }
                    if (containers != null)
                    {
                        foreach (var container1 in containers)
                        {
                            container.AddChildren(container1);
                        }
                    }
                    break;
            }
            return container;
        }

    }
}
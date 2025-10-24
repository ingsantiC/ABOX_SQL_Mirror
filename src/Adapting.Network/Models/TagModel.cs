namespace Adapting.Network.Models
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Web.Mvc;
    using Common;
    using Common.Data;
    using Common.Interfaces;
    using Core.Metadata;
    using Core.Tags;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Core.Web.Tags;
    using Microsoft.Practices.ServiceLocation;
    using NHibernate.Validator.Engine;
    using Web.Models;

    public class TagModel : BaseViewModel, IViewModel
    {
        public DateTime? InitDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? InitLabeledDate { get; set; }
        public DateTime? EndLabeledDate { get; set; }
        public IDictionary<string, string> Entities { get; set; }
        public string SelectedIdsStrings { get; set; }
        public bool Selected { get; set; }
        public bool IsLabeled { get; set; }
        public IFilterTag FilterTag { get; set; }
        public string FileId { get; set; }

        public EntityTypeBase EntityType { get; set; }

        public Type Entity { get; set; }
        public string Id { get; set; }
        public string OrganizationId { get; set; }

        public ListInfo ListInfo { get; set; }

        public string FormAction { get; set; }

        public string[] Cultures { get; set; }

        public ITagsService TagsService { get; set; } 

        // valores para etiquetado masivo desde carpetas y expedietnes inicio
        public string FirstPosition { get; set; }
        public string ElementsAmount { get; set; }
        //Fin

        /// <summary>
        /// Validates the held entity.
        /// </summary>
        /// <returns>The results of the validation.</returns>
        public InvalidValue[] Validate()
        {
            throw new NotImplementedException();
        }

        public void Validate(Controller controller)
        {
            if (Entity == null)
            {
                controller.ModelState.AddModelError("entity", controller.Resource("Core, SelectEntityToExport"));
            }
        }

        public virtual void Filter()
        {
        }

        public virtual void CreateLabels(string tempFile)
        {
        }

        public virtual void CreateLabel(string tempFile)
        {
        }

        public virtual void UndoLabels()
        {
        }

        public virtual void UndoLabel()
        {
        }
    }

    public class TagModel<T> : TagModel where T : PersistentObject, IEntityBase, ILabeled
    {
        public T Item { get; set; }
        public IEnumerable<T> Items { get; set; }

        public IList<int> SelectedIds
        {
            get
            {
                var result = new List<int>();

                if (string.IsNullOrEmpty(this.SelectedIdsStrings))
                {
                    return result;
                }

                foreach (var s in SelectedIdsStrings.Split(','))
                {
                    int val;
                    if (int.TryParse(s, out val))
                    {
                        result.Add(val);
                    }
                }

                return result;
            }

        }

        public IRepository<T> Repository
        {
            get { return ServiceLocator.Current.GetInstance<IRepository<T>>(); }
        }

        public override void Filter()
        {
            this.Items = this.Repository.FindAll();

            var filteredItems = FilterTag.Apply(this.Items);

            this.Items = filteredItems as IEnumerable<T>;

            // Quitamos las entidades ocultas
            if (typeof (IHidden).IsAssignableFrom(typeof (T)))
            {
                this.Items = this.Items.Where(x => !((IHidden) x).Hidden);
            }

            //Filtramos por las entidades etiquetadas/no etiquetadas
            if (typeof(ILabeled).IsAssignableFrom(typeof(T)))
            {
                this.Items = this.Items.Where(x => ((ILabeled)x).IsLabeled==this.IsLabeled);
            }
            
            // Filtramos por fecha de inicio
            if (this.InitDate != null)
            {
                if (typeof (IEntityBase).IsAssignableFrom(typeof (T)))
                {
                    this.Items = this.Items.Where(x => x.DateCreated.Date >= this.InitDate.Value);
                }
            }

            // Filtramos por fecha de fin
            if (this.EndDate != null)
            {
                if (typeof (IEntityBase).IsAssignableFrom(typeof (T)))
                {
                    this.Items = this.Items.Where(x => x.DateCreated.Date <= this.EndDate.Value);
                }
            }

            // Filtramos por fecha  de etiquetado de inicio
            if (this.InitLabeledDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    this.Items = this.Items.Where(x => x.LabeledDate >= this.InitLabeledDate.Value);
                }
            }

            // Filtramos por fecha de etiquetado de fin
            if (this.EndLabeledDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    this.Items = this.Items.Where(x => x.LabeledDate <= this.EndLabeledDate.Value);
                }
            }


            // Si hay entidades seleccionadas, obtenemos lo esas
            if (SelectedIds.Count > 0)
            {
                this.Items = from item in this.Items
                             let allow = this.SelectedIds.Contains(item.Id)
                             where allow
                             select item;
            }
        }

        public override void CreateLabels(string tempFile)
        {
            FilterTag.CreateLabels(tempFile, Items);
        }

        public override void CreateLabel(string tempFile)
        {
            FilterTag.CreateLabel(tempFile, this.Id);
        }

        public override void UndoLabels()
        {
            FilterTag.UndoLabels(Items);
        }

        public override void UndoLabel()
        {
            FilterTag.UndoLabel(this.Id);
        }
    }

    public class TagModel<T, TId> : TagModel where T : PersistentObjectWithTypedId<TId>, IEntityBase, ILabeled
    {
        public T Item { get; set; }
        public IEnumerable<T> Items { get; set; }

        public IList<TId> SelectedIds
        {
            get
            {
                var result = new List<TId>();

                if (string.IsNullOrEmpty(this.SelectedIdsStrings))
                {
                    return result;
                }

                foreach (var s in this.SelectedIdsStrings.Split(','))
                {
                    Type tidType = typeof (TId);

                    var parseMethod = tidType.GetMethod("Parse");

                    if (parseMethod != null)
                    {
                        var result1 = parseMethod.Invoke(tidType, new[] {s});

                        result.Add((TId) result1);
                    }
                }

                return result;
            }

        }

        public IRepository<T> Repository
        {
            get { return ServiceLocator.Current.GetInstance<IRepository<T>>(); }
        }

        public override void Filter()
        {
            this.Items = this.Repository.FindAll();

            var filteredItems = FilterTag.Apply(this.Items);

            this.Items = filteredItems as IEnumerable<T>;

            // Quitamos las entidades ocultas
            if (typeof (IHidden).IsAssignableFrom(typeof (T)))
            {
                this.Items = this.Items.Where(x => !((IHidden) x).Hidden);
            }

            //Filtramos por las entidades etiquetadas/no etiquetadas
            if (typeof(ILabeled).IsAssignableFrom(typeof(T)))
            {
                this.Items = this.Items.Where(x => ((ILabeled)x).IsLabeled==this.IsLabeled);
            }
            
            // Filtramos por fecha de inicio
            if (this.InitDate != null)
            {
                if (typeof (IEntityBase).IsAssignableFrom(typeof (T)))
                {
                    this.Items = this.Items.Where(x => x.DateCreated.Date >= this.InitDate.Value);
                }
            }

            // Filtramos por fecha de fin
            if (this.EndDate != null)
            {
                if (typeof (IEntityBase).IsAssignableFrom(typeof (T)))
                {
                    this.Items = this.Items.Where(x => x.DateCreated.Date <= this.EndDate.Value);
                }
            }

            // Filtramos por fecha  de etiquetado de inicio
            if (this.InitLabeledDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    this.Items = this.Items.Where(x => x.LabeledDate >= this.InitLabeledDate.Value);
                }
            }

            // Filtramos por fecha de etiquetado de fin
            if (this.EndLabeledDate != null)
            {
                if (typeof(IEntityBase).IsAssignableFrom(typeof(T)))
                {
                    this.Items = this.Items.Where(x => x.LabeledDate <= this.EndLabeledDate.Value);
                }
            }


            // Si hay entidades seleccionadas, obtenemos lo esas
            if (SelectedIds.Count > 0)
            {
                this.Items = from item in this.Items
                             let allow = this.SelectedIds.Contains(item.Id)
                             where allow
                             select item;
            }

        }

        public override void CreateLabels(string tempFile)
        {
            FilterTag.CreateLabels(tempFile, Items);
        }

        public override void CreateLabel(string tempFile)
        {
            FilterTag.CreateLabel(tempFile, this.Id);
        }

        public override void UndoLabels()
        {
            FilterTag.UndoLabels(Items);
        }

        public override void UndoLabel()
        {
            FilterTag.UndoLabel(this.Id);
        }
    }
}

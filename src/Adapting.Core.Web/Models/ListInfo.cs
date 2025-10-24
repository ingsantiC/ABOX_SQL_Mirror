namespace Adapting.Core.Web.Models
{
    public class ListInfo
    {
        public int Page { get; set; }

        public int PageSize { get; set; }

        public string SortColumn { get; set; }

        public bool SortAscending { get; set; }

        public string Format { get; set; }

        public int CurrentRecord()
        {
            return this.PageSize * (this.Page - 1);
        }

        public void SetDefaults(string sortColumn, bool sortAscending)
        {
            if (string.IsNullOrEmpty(this.SortColumn))
            {
                this.SortColumn = sortColumn;
                this.SortAscending = sortAscending;
            }
        }
    }
}
using System;

namespace Adapting.Document.Models
{
    public class Structure
    {
        public int Id { get; set; }
        public int? Parent { get; set; }
        public bool? HasChild { get; set; }
        public bool? Expanded { get; set; }
        public bool? IsChecked { get; set; }
        public bool? Selected { get; set; }
        public string SpriteCss { get; set; }
        public Guid GuidId { get; set; }
        public Guid? GuidParentId { get; set; } = Guid.Empty;
        public string Text { get; set; }
    }
}

namespace InitialValuesRegistrar
{
    using System.Collections.Generic;

    public class TrdMetadata
    {
        public string Code { get; set; }
        public string Type { get; set; }

        public string FirstDefaultValue { get; set; }
        public string LastDefaultValue { get; set; }

        public Dictionary<string, string> Types { get; set; }
        public Dictionary<string, string> Folders { get; set; }

        public TrdMetadata()
        {
            Types = new Dictionary<string, string>();
            Folders = new Dictionary<string, string>();
        }
    }
}

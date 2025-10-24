namespace Adapting.Document.Utils
{
    public class SignatureStatusStringBuilder
    {
        public SignatureStatusStringBuilder(string valueString)
        {
            if (!string.IsNullOrEmpty(valueString))
            {
                var props = valueString.Split(';');

                foreach (var item in props)
                {
                    if (item.Split('=')?.Length == 2)
                    {
                        var propertyInfo = this.GetType().GetProperty(item.Split('=')[0].Trim());

                        if (propertyInfo != null)
                        {
                            propertyInfo.SetValue(this, item.Split('=')[1].Trim(), null);
                        }
                    }
                }
            }
        }

        public string Author { get; set; }
        public string StampTime { get; set; }
        public string State { get; set; }
        public string SignatureType { get; set; }
    }
}

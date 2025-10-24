namespace Adapting.Document.Utils
{
    public class SignPdfStringBuilder
    {
        public SignPdfStringBuilder(string valueString)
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
                            var val = item.Split('=')[1].Trim();

                            propertyInfo.SetValue(this, val, null);                            
                        }
                    }
                }
            }
        }
        public string SignatureGraph { get; set; }
        public string SignatureRoles { get; set; }
        public string SignatureType { get; set; }
        public string ConfirmAndValidateSignature { get; set; }
        public string AcivelyRejectSignature { get; set; }
        public string MaxNumberOfSignature { get; set; }
        public string CodeFieldSignatureType { get; set; }
        public string EnabledStates { get; set; }
    }
}

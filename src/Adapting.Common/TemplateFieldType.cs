namespace Adapting.Common.Util
{
    using System.Collections.Generic;

    /// <summary>
    /// Static class with the supported field types.
    /// </summary>
    public static class TemplateFieldType
    {
        /// <summary>
        /// Check formField
        /// </summary>
        public const string Check = "Check";

        /// <summary>
        /// Radio formField
        /// </summary>
        public const string Radio = "Radio";

        /// <summary>
        /// DropDownList formField
        /// </summary>
        public const string DropDownList = "DropDownList";

        /// <summary>
        /// Text formField
        /// </summary>
        public const string Text = "Text";

        /// <summary>
        /// Coin formField
        /// </summary>
        public const string Coin = "Coin";

        /// <summary>
        /// Date formField
        /// </summary>
        public const string Date = "Date";

        /// <summary>
        /// Decimal formField
        /// </summary>
        public const string Decimal = "Decimal";

        /// <summary>
        /// Int formField
        /// </summary>
        public const string Int = "Int";

        /// <summary>
        /// Int formField
        /// </summary>
        public const string Memo = "Memo";

        public static IList<string> GetNames()
        {
            return new List<string>()
                       {
                          TemplateFieldType.Check,
                          TemplateFieldType.DropDownList,
                          TemplateFieldType.Radio,
                          TemplateFieldType.Text,
                          TemplateFieldType.Int,
                          TemplateFieldType.Coin,
                          TemplateFieldType.Decimal,
                          TemplateFieldType.Date,
                          TemplateFieldType.Memo
                       };
        }
    }
}

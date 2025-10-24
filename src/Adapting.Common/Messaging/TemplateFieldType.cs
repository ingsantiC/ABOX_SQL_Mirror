namespace Adapting.Common.Messaging
{
    using System.Collections.Generic;
    using System.Diagnostics.CodeAnalysis;

    /// <summary>
    /// Static class with the supported field types.
    /// </summary>
    public static class TemplateFieldType
    {
        /// <summary>
        /// Check formField
        /// </summary>
        public static string Check = "Check";

        /// <summary>
        /// Radio formField
        /// </summary>
        public static string Radio = "Radio";

        /// <summary>
        /// DropDownList formField
        /// </summary>
        public static string DropDownList = "DropDownList";

        /// <summary>
        /// Text formField
        /// </summary>
        public static string Text = "Text";

        /// <summary>
        /// Coin formField
        /// </summary>
        public static string Coin = "Coin";

        /// <summary>
        /// Date formField
        /// </summary>
        public static string Date = "Date";

        /// <summary>
        /// Decimal formField
        /// </summary>
        public static string Decimal = "Decimal";

        /// <summary>
        /// Int formField
        /// </summary>
        public static string Int = "Int";

        /// <summary>
        /// Memo formField
        /// </summary>
        public static string Memo = "Memo";

        /// <summary>
        /// Image formField
        /// </summary>
        public static string Image = "Image";

        /// <summary>
        /// Boolean formField
        /// </summary>
        public static string Boolean = "Boolean";

        /// <summary>
        /// Currency formField
        /// </summary>
        public static string Currency = "Currency";

        /// <summary>
        /// RoleLink formField
        /// </summary>
        public static string RoleLink = "RoleLink";

        /// <summary>
        /// Obtiene los nombres de los tipos de campo.
        /// </summary>
        /// <returns>Lista con los nombres de campo.</returns>
        [SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
        public static IList<string> GetNames()
        {
            return new List<string>
                       {
                          Check,
                          DropDownList,
                          Radio,
                          Text,
                          Int,
                          Coin,
                          Decimal,
                          Date,
                          Memo,
                          Image
                       };
        }
    }
}

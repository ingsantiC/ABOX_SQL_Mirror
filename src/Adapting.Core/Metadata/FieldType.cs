// <copyright file="FieldType.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Carlos Millán</author>
// <email>c.millan@adapting.com</email>
// <date>2008-10-08</date>
// <summary>Field Type enumeration.</summary>

namespace Adapting.Core.Metadata
{
    using System;
    using System.Collections.Generic;

    /// <summary>
    /// Static class with the supported field types.
    /// </summary>
    public static class FieldType
    {
        /// <summary>
        /// Text field.
        /// </summary>
        public static string String = "String";

        /// <summary>
        /// Memo field. Like text field but with different representation.
        /// </summary>
        public static string Memo = "Memo";

        /// <summary>
        /// Integer field.
        /// </summary>
        public static string Int = "Int";

        /// <summary>
        /// Decimal field.
        /// </summary>
        public static string Decimal = "Decimal";

        /// <summary>
        /// Boolean field. The value would be "true" or "false".
        /// </summary>
        public static string Boolean = "Boolean";

        /// <summary>
        /// LibMAth.
        /// </summary>
        public static string LibMath = "LibMath";

        /// <summary>
        /// List field. The values are restricted to some values an is represented as a combobox.
        /// </summary>
        public static string List = "List";

        /// <summary>
        /// Date field. Can contain date and time.
        /// </summary>
        public static string Date = "Date";

        /// <summary>
        /// Date field. Can contain date and time.
        /// </summary>
        public static string AdvancedDate = "AdvancedDate";

        /// <summary>
        /// Like text field, but will validate that the content is a valid email.
        /// </summary>
        public static string Email = "Email";

        /// <summary>
        /// Image field. Contains the path of the image.
        /// </summary>
        public static string Image = "Image";

        /// <summary>
        /// Like text field, but will validate that the content is a valid URL.
        /// </summary>
        public static string Url = "Url";

        /// <summary>
        /// File field. Will contain a reference to the physical file.
        /// </summary>
        public static string File = "File";

        /// <summary>
        /// List field with specific values. Master list can be hierarchical.
        /// </summary>
        public static string MasterList = "MasterList";

        /// <summary>
        /// List field with specific values.
        /// </summary>
        public static string OrganizationDataBaseLink = "OrganizationDataBaseLink";

        /// <summary>
        /// List field with specific values.
        /// </summary>
        public static string CustomOrganizationDataBaseLink = "CustomOrganizationDataBaseLink";

        /// <summary>
        /// Video Field. Contains a reference and will be rendered accordingly to streaming media file.
        /// </summary>
        public static string Video = "Video";

        /// <summary>
        /// Flash field. Contains a reference and will be rendered accordingly to flash content.
        /// </summary>
        public static string Flash = "Flash";

               
        /// <summary>
        /// Currency field.
        /// </summary>
        public static string Currency = "Currency";

        /// <summary>
        /// Role field.
        /// </summary>
        public static string RoleLink = "RoleLink";

        /// <summary>
        /// Respresenta el valor vacío en Lucene para los metadatos Boleanos.
        /// </summary>
        public static string BooleanEmptyIndex = "empty";

        /// <summary>
        /// User field.
        /// </summary>
        public static string User = "User";

        /// <summary>
        /// User field.
        /// </summary>
        public static string Organization = "Organization";
        
        /// <summary>
        /// Casefolder field.
        /// </summary>
        public static string CaseFolder = "CaseFolder";

        /// <summary>
        /// Document field.
        /// </summary>
        public static string Document = "Document";
        
        /// <summary>
        /// MultipleMasterList field.
        /// </summary>
        public static string MultipleMasterList = "MultipleMasterList";
        
        /// <summary>
        /// Folder field.
        /// </summary>
        public static string Folder = "Folder";

        /// <summary>
        /// SigninContent field.
        /// </summary>
        public static string SigninContent = "SigninContent";

        /// <summary>
        /// SignToken field.
        /// </summary>
        public static string SignToken = "AboxSignToken";

        /// <summary>
        /// SignPdf field.
        /// </summary>
        public static string SignPdf = "SignPdf";

        /// <summary>
        /// InfoRiskAssessment field.
        /// </summary>
        public static string InfoRiskAssessment = "InfoRiskAssessment";

        /// <summary>
        /// ContactDataBaseLink field.
        /// </summary>
        public static string ContactDataBaseLink = "ContactDataBaseLink";



        [Obsolete("Usar FieldProvider.FindAllFields()")]
        public static IList<string> GetNames()
        {
            return new List<string>
                       {
                           FieldType.Boolean,
                           FieldType.Date,
                           FieldType.Decimal,
                           FieldType.Email,
                           FieldType.File,
                           FieldType.Flash,
                           FieldType.Image,
                           FieldType.Int,
                           FieldType.List,
                           FieldType.MasterList,
                           FieldType.Memo,
                           FieldType.String,
                           FieldType.Url,
                           FieldType.Video,
                           FieldType.Currency
                       };
        }
    }
}
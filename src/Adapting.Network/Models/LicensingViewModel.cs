#region Copyright Adapting, S.L.
// <copyright file="LicensingViewModel.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2011-01-31</date>
// <summary>Modelo usado en la gestión de licencias.</summary>
#endregion

namespace Adapting.Network.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Common.Licensing;

    public class LicensingViewModel : ToolsViewModel
    {
        [Required]
        [Display(Name = "Código de registro")]
        public string LicenseCode { get; set; }

        public License License { get; set; }


        ///// <summary>
        ///// License UserData
        ///// </summary>
        

        ///// <summary>
        ///// Features de la licencia
        ///// </summary>

        public bool IsNewSitesEnabled { get; set; }
        public bool IsMultiLanguageEnabled { get; set; }
    }
}

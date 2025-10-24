// <copyright file="NetworkModule.cs" company="Adapting, S.L.">
// Copyright (c) Adapting, S.L. All Rights Reserved.
// </copyright>
// <author>Marc Climent</author>
// <email>m.climent@adapting.com</email>
// <date>2008-09-29</date>
// <summary>System Module</summary>

namespace Adapting.Network
{
    using Common.Attributes;
    using Core.Application;

    /// <summary>
    /// Adapting Network System Module.
    /// </summary>
    [Module("Core")]
    public sealed class NetworkModule : Module
    {
        public static string ModuleName = "Core";

        public static string NetworkRepository = "Network";
        public static string WorkflowRepository = "Workflow";
        public static string FormActionRepository = "FormAction";
        public static string UserPhotoRepository = "UserPhotos";
        public static string TemplateRepository = "Templates";
        public static string SiteViewLogoRepository = "SiteViewLogos";
        public static string DownloadsRepository = "Downloads";
        public static string FormPhotosRepository = "FormPhotos";
        public static string WorkflowImagesRepository = "WorkflowImages";

        public override void Init()
        {
        }
    }
}
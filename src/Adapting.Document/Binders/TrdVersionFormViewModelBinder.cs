using System;
using System.Web;
using System.Web.Mvc;

namespace Adapting.Document.Binders
{
    using Adapting.Core.Web.Binding;
    using Adapting.Document.Domain;
    using Adapting.Document.Models;
    using System.Collections.Generic;

    public class TrdVersionFormViewModelBinder : IFilteredModelBinder
    {
        public object BindModel(ControllerContext controllerContext, ModelBindingContext bindingContext)
        {
            var helper = new ModelBindingHelper(bindingContext);

            var model = bindingContext.Model as TrdVersionsFormViewModel ?? new TrdVersionsFormViewModel();
            model.Item = new TrdVersion();

            model.Id = helper.BindGuid("Id");
            model.SelectedTab = helper.BindText("SelectedTab");

            model.Item.Author = HttpContext.Current.User.Identity.Name;

            model.ShowStats = helper.BindBool("showStats");
            model.Item.Name = helper.BindText("Name");
            model.Item.Description = helper.BindText("Description");
            model.Item.CreatedBy = helper.BindText("CreatedBy");
            model.Item.ValidatedBy = helper.BindText("ValidatedBy");
            model.Item.ApprovedBy = helper.BindText("ApprovedBy");
            model.Item.IsTVD = helper.BindBool("IsTVD");
            model.Item.IsValid = helper.BindBool("Valid");
            model.Item.IsHidden = helper.BindBool("IsHidden");
            model.Item.StartDateOfPeriod = helper.BindNullableDateTime("StartDateOfPeriod")?.ToUniversalTime();
            model.Item.EndDateOfPeriod = helper.BindNullableDateTime("EndDateOfPeriod")?.ToUniversalTime();
            model.Item.CountPermission = helper.BindText("CountPermission");
            model.VersionLabel = helper.BindText("VersionLabel");
            model.VersionType = helper.BindText("versionType");
            model.BatchSizeImport = helper.BindInt("batchSize");
            model.InitImport = helper.BindInt("init");
            model.Overwrite = helper.BindBool("overwrite");

            HttpPostedFileBase file = controllerContext.HttpContext.Request.Files["xmlFile"];

            if (file != null && file.ContentLength > 0)
            {
                model.Xml = file.InputStream;
                model.XmlFileName = file.FileName;
            }

            switch (model.VersionType)
            {
                case "major":
                    model.MajorVersion = true;
                    break;

                case "minor":
                    model.MajorVersion = false;
                    break;

                case "manual":
                    model.MajorVersion = false;
                    break;
            }

            try
            {
                HttpPostedFileBase fileValueInitial = controllerContext.HttpContext.Request.Files["xmlfileInitialValue"];

                if (fileValueInitial != null && fileValueInitial.ContentLength > 0)
                {
                    model.XmlFile = fileValueInitial.InputStream;
                    model.XmlFileNameValueInitial = fileValueInitial.FileName;
                }
                else
                {
                    var itemEdit = controllerContext.HttpContext.Request.Form["xmlContent"];
                    string decodedXmlContent = HttpUtility.HtmlDecode(itemEdit);
                    if (!string.IsNullOrEmpty(itemEdit))
                    {
                        model.XmlValueInitialEdit = itemEdit;
                    }

                }
            }
            catch (KeyNotFoundException)
            {

            }


            //Modulo de importacion permisos TRD

            try
            {

                model.ModeImport = helper.BindText("ModeImportAutomatic");
                if (string.IsNullOrEmpty(model.ModeImport)) model.ModeImport = helper.BindText("ModeImportManual"); 
                model.Entity = helper.BindText("EntityAutomaticSelected");
                HttpPostedFileBase fileImport = controllerContext.HttpContext.Request.Files["xmlFileImport"];

                if (fileImport != null && fileImport.ContentLength > 0)
                {
                    model.XmlImport = fileImport.InputStream;
                    model.XmlFileNameImport = fileImport.FileName;
                }

            }
            catch (KeyNotFoundException)
            {

            }


            //Modulo TrdPermision Manual

            var itemSelected = helper.BindText("RecalculateValueInitial");
            if (!string.IsNullOrEmpty(itemSelected))
            {
                bool.TryParse(itemSelected, out bool recalculateValueinitial);
                model.RecalculateValueInitial = recalculateValueinitial;
            }
           
            model.Source = helper.BindText("Source");
            model.Destiny = helper.BindText("Destiny");
            model.EntityType = helper.BindText("EntityType");
            model.Item.XmlTrdInitialDescription = helper.BindText("XmlTrdInitialDescription");
            model.InitialEntitySelected = helper.BindText("InitialEntitySelected");
            model.SelectInitialEntitySelected = helper.BindText("SelectInitialEntitySelected");


            //Reporte
            model.InitialDateReport = helper.BindNullableDateTime("reportFromDate");
            model.EndDateReport = helper.BindNullableDateTime("reportToDate");
            model.EntitySelected = helper.BindText("EntitySelected");
            model.TrdVersionSelected = helper.BindText("TrdVersionSelected");
            model.Format = helper.BindText("FormatSelected");



            //Modulo de importacion TrdData

            try
            {
                HttpPostedFileBase fileImport = controllerContext.HttpContext.Request.Files["xmlTrdDataFileImport"];

                if (fileImport != null && fileImport.ContentLength > 0)
                {
                    model.TrdDataXmlImport = fileImport.InputStream;
                    model.TrdDataXmlFileNameImport = fileImport.FileName;
                }

            }
            catch (KeyNotFoundException)
            {

            }

            model.Item.LoadingInputTrd = helper.BindBool("LoadingInputTrd");

            return model;
        }

        public bool IsMatch(Type modelType)
        {
            return modelType.IsAssignableFrom(typeof(TrdVersionsFormViewModel));
        }
    }
}

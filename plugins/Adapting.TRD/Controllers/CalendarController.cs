using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mime;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.Mvc;
using System.Xml;
using Adapting.Common.Attributes;
using Adapting.Common.NH;
using Adapting.Common.Util;
using Adapting.Core.Application;
using Adapting.Core.Web.ActionFilters;
using Adapting.Core.Web.Controllers;
using Adapting.Core.Web.Models;
using Adapting.TRD.Models;
using InitialValuesRegistrar;
using Microsoft.Practices.ServiceLocation;

namespace Adapting.TRD.Controllers
{
    [ManagesEntity("TRD")]
    [Area("Calendar")]
    public class CalendarController : BaseController<TRDModel>
    {
        private const string CalendarPath = "Config\\Calendars\\Holidays.xml";

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult Upload(TRDModel model)
        {            
            var holidaysroute = ConfigurationManager.AppSettings["holidaysFile"];
            holidaysroute = string.IsNullOrEmpty(holidaysroute) ? CalendarPath : holidaysroute;
            var isurlexternal = Regex.IsMatch(holidaysroute, @"\\\\[^\\]+");
            var route = isurlexternal ? holidaysroute : System.IO.File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, holidaysroute)) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, holidaysroute) : "";
            try
            {
                if (model.XmlFile != null)
                {
                    HttpPostedFileBase file = model.XmlFile;

                    if (file.ContentLength > 0)
                    {
                        var fileName = isurlexternal ? holidaysroute : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, holidaysroute);
                        route = fileName;
                        var document = new XmlDocument();
                        document.Load(file.InputStream);
                        document.Save(fileName);
                        //var auditService = ServiceLocator.Current.GetInstance<IAuditService>();
                        // Guardamos log del cambio de la TRD
                        //auditService.RegisterAction(HttpContext.User, EventAction.UploadFile, typeof(TrdMetadata), "TRD", "Actualización del archivo de la TRD");
                        TempData[MessageType.Success] = "Alta realizada con éxito.";

                        if (System.IO.File.Exists(fileName))
                        {
                            var xml = System.IO.File.ReadAllText(fileName);
                            model.ContentXMLToEdit = xml;
                        }
                    }
                }
                else if (model.ContentXMLToEdit != null)
                {
                    var xmlConfig = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(model.ContentXMLToEdit));
                    var buffer = new byte[xmlConfig.Length];
                    xmlConfig.Read(buffer, 0, buffer.Length);
                    if (!string.IsNullOrEmpty(route))
                    {
                        System.IO.File.Delete(route);
                    }
                    System.IO.File.WriteAllBytes(route, buffer);
                    TempData[MessageType.Success] = "XML editado con éxito.";

                }
                else
                {
                    if (!string.IsNullOrEmpty(route))
                    {
                        var xml = System.IO.File.ReadAllText(route);
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml(xml);
                        XmlNodeList error = doc.GetElementsByTagName("error");
                        if (error.Count != 0)
                        {
                            // aqui tomas el error para informarlo y sales del proceso
                            TempData[MessageType.Error] = "El \"holidays.xml\" archivo pose un error.";
                        }
                        else
                        {
                            model.ContentXMLToEdit = xml;
                        }
                    }
                    else
                    {
                        TempData[MessageType.Error] = "El \"holidays.xml\" archivo no se encontró.";
                    }
                }

                FileInfo fileInfo = new FileInfo(route);
                if (fileInfo.Exists)
                {
                    model.FileDateModified = fileInfo.LastWriteTime.ToString();
                }

                model.PageInfo = new PageInfo()
                {
                    Header = "TRD",
                    HeaderActive = true,
                    SubHeader = "Calendar",
                    SubHeaderActive = true
                };
            }catch(Exception e) { TempData[MessageType.Error] = "El \"holidays.xml\" archivo no se encontró."; }
            return View("Upload", model);
        }

        [IsVisible]
        [RequiresPermission("")]
        public ActionResult Download(TRDModel model)
        {
            try
            {
                var holidaysroute = ConfigurationManager.AppSettings["holidaysFile"];
                holidaysroute = string.IsNullOrEmpty(holidaysroute) ? CalendarPath : holidaysroute;
                var isurlexternal = Regex.IsMatch(holidaysroute, @"\\\\[^\\]+");
                var route = isurlexternal ? holidaysroute : System.IO.File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, holidaysroute)) ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, holidaysroute) : "";

                if (!string.IsNullOrEmpty(route))
                {
                    var cd = new ContentDisposition
                    {
                        FileName = "holidays.xml",
                        Inline = false,
                    };
                    Response.AppendHeader("Content-Disposition", cd.ToString());
                    return File(route, "xml");
                }
            }catch(Exception e) { }
            TempData[MessageType.Error] = "El \"holidays.xml\" archivo no se encontró.";
            return View("Upload", model);
        }
    }
}

namespace Adapting.Core.Tests.Web.ActionResults
{
    using System.Collections.Generic;
    using System.IO;
    using Core.Web.ActionResults;
    using Core.Web.Extensions;
    using NUnit.Framework;
    using Rhino.Mocks;

    [TestFixture]
    public class PrintPreviewResultFixture : BaseResultFixture
    {
        private Dictionary<string, string> properties;

        [Test]
        public void CanInitializeHtmlResutlObject()
        {
            this.properties = new Dictionary<string, string>() {{"Email", "Email"}, {"Password", "Password"}};

            var html = new PrintPreviewResult(users, "Title", this.properties);

            Assert.IsNotNull(html);
        }

        [Test]
        [Ignore("Es complicado emular el ThemeFactory")]
        public void CanExecuteResultWithAControllerContext()
        {
            this.properties = new Dictionary<string, string>() { { "Email", "Email" }, { "Password", "Password" } };            

            var xmlObject = new PrintPreviewResult(users, "Title", this.properties);

            xmlObject.ExecuteResult(controller.ControllerContext);
        }

        [Test]
        [Ignore("Es complicado emular el ThemeFactory")]
        public void CanExportUserListToHtmlPrintPreview()
        {
            this.properties = new Dictionary<string, string>()
                                  {
                                      {"Email", "Email"},
                                      {"Password", "Password"},
                                      {"UserName", "Nombre"},
                                      {"DateCreated", "DateCreated"},
                                      {"Roles", "Roles"}
                                  };    

            var htmlObject = new PrintPreviewResult(users, "Users list", this.properties);

            var htmlStream = htmlObject.BuildHtml(controller.HttpContext);

            Assert.IsNotNull(htmlStream);                        

            StreamWriter stream = File.CreateText("printPreview.html");
            stream.Write(htmlStream);    
            
            stream.Flush();
            stream.Close();
        }
    }
}
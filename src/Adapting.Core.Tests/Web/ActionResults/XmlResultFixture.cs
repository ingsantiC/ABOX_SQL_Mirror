namespace Adapting.Core.Tests.Web.ActionResults
{
    using System.Collections.Generic;
    using System.IO;
    using System.Xml;
    using Core.Membership;
    using Core.Web.ActionResults;
    using Core.Web.Util;
    using NUnit.Framework;

    [TestFixture]
    public class XmlResultFixture : BaseResultFixture
    {
       
        [Test]
        public void CanInitializeXmlResutlObject()
        {
            var xml = new XmlResult<User>(users);

            Assert.IsNotNull(xml);
        }

        [Test]
        public void CanExecuteResultWithAControllerContext()
        {
            var xmlObject = new XmlResult<User>(users);

            xmlObject.ExecuteResult(controller.ControllerContext);
        }

        [Test]
        public void CanExportUserListToXml()
        {
            var excludedProperties = new List<string> {"Id", "Content", "Name", "Reason", "Schemas", "Password"};

            var serializeXmlUtil = new SerializeXmlUtil<User>();

            var xmlStream = serializeXmlUtil.BuildXml(users, excludedProperties);
            
            Assert.IsNotNull(xmlStream);

            var reader = XmlReader.Create(new StringReader(xmlStream));            

            var document = new XmlDocument();

            document.Load(reader);

            Assert.AreEqual(1, document.GetElementsByTagName("xml").Count);
            
            Assert.AreEqual(1, document.GetElementsByTagName("entities").Count);
            
            Assert.AreEqual(3, document.GetElementsByTagName("user").Count);

            // Select a list of nodes
            var nodes = document.SelectNodes("xml/entities/user");
            
            Assert.Greater(nodes.Count, 0);
            
            // Select a single node
            var nodeEmail = document.SelectSingleNode("xml/entities/user/Email");

            Assert.IsNotNull(nodeEmail);

            Assert.That(nodeEmail.InnerText.Contains("@"));

            XmlNode nodePassword = document.SelectSingleNode("xml/entities/user/Password");

            Assert.IsNull(nodePassword);
            
        }
    }
}
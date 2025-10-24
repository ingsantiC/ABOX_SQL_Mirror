namespace Adapting.Core.Tests.Web.ActionResults
{
    using System.Collections.Generic;
    using Core.Web.ActionResults;
    using NUnit.Framework;

    [TestFixture]
    public class CsvResultFixture : BaseResultFixture
    {        
        [Test]
        public void CanInitializeCsvResutlObject()
        {
            var csv = new CsvResult(users);

            Assert.IsNotNull(csv);
        }

        [Test]
        public void CanExecuteResultWithAControllerContext()
        {
            var csvObject = new CsvResult(users);

            csvObject.ExecuteResult(controller.ControllerContext);
        }


        [Test]
        public void CanExportUserListToCsv()
        {
            var csvObject = new CsvResult(users, new List<string>() {"Id", "Content", "Name", "Reason", "Schemas", "Password", "Salt"});

            var csv = csvObject.BuildCsv();

            var expectedCsv = "UserName;Email;FirstName;LastName;DateCreated;DateModified;LastLogOnDate;LogOnExpirationDate;Hidden;Enabled;Photo;DefaultLanguage;AllowMailing;IsProtected;Organizations;Roles;UserGroups;UserType;FullName;añoNacimiento;profesión;hobbies;\nCarlos;c.millan@adapting.com;;;01/01/2010 0:00:00;01/01/0001 0:00:00;;;False;False;;;False;False;organization1,;role1,role2,;;;;10/01/1983;Albañil;\nOscar;o.millan@adapting.com;;;01/01/2010 0:00:00;01/01/0001 0:00:00;;;False;False;;;False;False;organization2,;role3,role4,;;;;12/08/1990;\nAlex;a.millan@adapting.com;;;01/01/2010 0:00:00;01/01/0001 0:00:00;;;False;False;;;False;False;organization2,;role3,role4,;;;;;Pintor;Deportes;\n";
            
            Assert.IsNotNullOrEmpty(csv);

            Assert.That(csv.Contains("Email"));

            Assert.That(csv.Contains("a.millan@adapting.com"));

            Assert.That(!csv.Contains("Password"));

            Assert.That(!csv.Contains("Reason"));

            Assert.AreEqual(expectedCsv.Split(';').Length, csv.Split(';').Length);
        }
    }
}
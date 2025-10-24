namespace Adapting.Network.Tests.Controllers
{    
    using Network.Controllers;
    using NUnit.Framework;   

    [TestFixture]
    public class ErrorsControllerFixture
    {
        [Test]
        public void AuthorizationDeniedView()
        {
            var controller = new ErrorsController();

            var result = controller.Authorization();

            Assert.IsNotNull(result);
        }
    }
}

namespace Adapting.Network.Tests.Services.CodeGenerators.UserTypeGenerators
{
    using System.Linq;
    using Adapting.Core.Membership;
    using Common.Data;
    using Network.Services;
    using Network.Services.CodeGenerators.UserTypeGenerators;
    using NUnit.Framework;
    using Rhino.Mocks;
    using System.Collections.Generic;
    using System;
    using Network.Services.CodeGenerators.Context;

    [TestFixture]
    public class UserTypeBasicCodeGeneratorFixture
    {
        private MockRepository mock;
        private IRepository<UserType> userTypeRepository;
        private IUserService userService;
        private UserTypeBasicCodeGenerator generator;


        [SetUp]
        public void Setup()
        {
            mock = new MockRepository();

            generator = new UserTypeBasicCodeGenerator();

            userTypeRepository = mock.DynamicMock<IRepository<UserType>>();

            userService = new UserService(null, null, null, null, null, null, null, userTypeRepository, null, null, null, null, null, null);           
        }

        [Test]
        public void Generate_FirstCode_ReturnCode()
        {
            using (mock.Record())
            {
                Expect.Call(userTypeRepository.FindAll()).IgnoreArguments().Return((new List<UserType>()).AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new UserTypeCodeGenerationContext(userService);

                var code = generator.Generate(context);

                Assert.AreEqual("01", code);
            }
        }

        [Test]
        public void Generate_LastCodeIsNotInteger_ReturnCode()
        {
            var userType = new UserType {Code = "interno", DateCreated = DateTime.Now};
            var userTypes = new List<UserType> {userType};

            using (mock.Record())
            {
                Expect.Call(userTypeRepository.FindAll()).IgnoreArguments().Return(userTypes.AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new UserTypeCodeGenerationContext(userService);

                var code = generator.Generate(context);

                Assert.AreEqual("01", code);
            }
        }

        [Test]
        public void Generate_LastCodeIsInteger_ReturnCode()
        {
            var userType1 = new UserType { Code = "interno", DateCreated = DateTime.Now };
            var userType2 = new UserType { Code = "01", DateCreated = DateTime.Now.AddDays(1) };
            var userType3 = new UserType { Code = "02", DateCreated = DateTime.Now.AddDays(2) };
            var userType4 = new UserType { Code = "03", DateCreated = DateTime.Now.AddDays(3) };
            var userTypes = new List<UserType> { userType1, userType2, userType3, userType4 };

            using (mock.Record())
            {
                Expect.Call(userTypeRepository.FindAll()).IgnoreArguments().Return(userTypes.AsQueryable());
            }

            using (mock.Playback())
            {
                var context = new UserTypeCodeGenerationContext(userService);

                var code = generator.Generate(context);

                Assert.AreEqual("04", code);
            }
        }

        [Test]
        public void Generate_LastCodeIsIntegerAndIsNotMajorCode_ReturnCode()
        {
            // Cambiamos el mock a Strict para controlar todas las llamadas al repositorio
            userTypeRepository = mock.StrictMock<IRepository<UserType>>();

            userService = new UserService(null, null, null, null, null, null, null, userTypeRepository, null, null, null, null, null, null);

            var userType1 = new UserType { Code = "interno", DateCreated = DateTime.Now };
            var userType2 = new UserType { Code = "01", DateCreated = DateTime.Now.AddDays(1) };
            var userType3 = new UserType { Code = "03", DateCreated = DateTime.Now.AddDays(2) };
            var userType4 = new UserType { Code = "02", DateCreated = DateTime.Now.AddDays(3) };
            var userTypes = new List<UserType> { userType1, userType2, userType3, userType4 };

            using (mock.Record())
            {
                Expect.Call(userTypeRepository.FindAll()).IgnoreArguments().Return(userTypes.AsQueryable());
                Expect.Call(userTypeRepository.FindOne(x => x.Code == "03")).IgnoreArguments().Return(userType3);
                Expect.Call(userTypeRepository.FindOne(x => x.Code == "04")).IgnoreArguments().Return(null);
            }

            using (mock.Playback())
            {
                var context = new UserTypeCodeGenerationContext(userService);

                var code = generator.Generate(context);

                Assert.AreEqual("04", code);
            }
        }
    }
}

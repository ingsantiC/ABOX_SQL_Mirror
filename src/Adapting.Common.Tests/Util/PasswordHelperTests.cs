namespace Adapting.Common.Tests.Util
{
    using System;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class PasswordHelperTests
    {
        private const int Size = 8; // No cambiar, el multiplicador de 1.5 no funciona con otros valores

        [Test]
        public void CreateSaltWithSpecifiedLength()
        {
            var salt = PasswordHelper.CreateSalt(Size);

            Assert.That(salt.Length, Is.EqualTo(Size*1.5));
        }

        [Test]
        public void SaltIsReallyRandom()
        {
            var salt1 = PasswordHelper.CreateSalt(Size);
            var salt2 = PasswordHelper.CreateSalt(Size);

            Assert.That(salt1, Is.Not.EqualTo(salt2));
        }

        [Test]
        public void CreateHashedPasswordFromVeryLongPassword()
        {
            var salt = PasswordHelper.CreateSalt(Size);
            var pass = PasswordHelper.CreatePasswordHash("veryveeeeeerybuuuuuyveryveryveeeeeeeeryloooongpassword_andevenmore_veryveeeeeerybuuuuuyveryveryveeeeeeeeryloooongpassword123456", salt);

            Assert.That(pass.Length, Is.EqualTo(28));
        }

        [Test]
        public void CreatePasswordFromEmptyPasswordOrEmptySalt()
        {
            var salt = PasswordHelper.CreateSalt(Size);

            Assert.Throws<ArgumentNullException>(() => PasswordHelper.CreatePasswordHash("", salt));
            Assert.Throws<ArgumentNullException>(() => PasswordHelper.CreatePasswordHash("password", ""));
        }

        [Test]
        public void CreateHashedPasswordVerification()
        {
            var salt = PasswordHelper.CreateSalt(Size);
            var pass = PasswordHelper.CreatePasswordHash("password", salt);

            Assert.That(pass, Is.EqualTo(PasswordHelper.CreatePasswordHash("password", salt)));
        }
    }
}

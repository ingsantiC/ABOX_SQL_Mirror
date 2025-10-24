namespace Adapting.Common.Tests.Util
{
    using System;
    using Common.Util;
    using NUnit.Framework;

    [TestFixture]
    public class StringExtensionsFixture
    {
        [Test]
        public void TestStringSanitization()
        {
            var s1 = "Texto sencillo";
            var s2 = "Téxtò cón äcêntÖs";
            var s3 = "Con &amp; entidades &acute; XML";
            var s4 = "Con&¬ ¡`varios=++ sÍmbolos";

            Assert.That(s1.Sanitize(), Is.EqualTo("texto-sencillo"));
            Assert.That(s2.Sanitize(), Is.EqualTo("texto-con-acentos"));
            Assert.That(s3.Sanitize(), Is.EqualTo("con-entidades-xml"));
            Assert.That(s4.Sanitize(), Is.EqualTo("con-varios-simbolos"));
        }

       [Test]
        public void SeparateWords_SomeWords_DoesNothing()
        {
            Assert.That("Word".SeparateWords(), Is.EqualTo("Word"));
            Assert.That("TwoWords".SeparateWords(), Is.EqualTo("Two Words"));
            Assert.That("AWord".SeparateWords(), Is.EqualTo("A Word"));
            Assert.That("ABC".SeparateWords(), Is.EqualTo("ABC"));
            Assert.That("TheQuickBownFoxJumpedOverTheLazyDog".SeparateWords(), Is.EqualTo("The Quick Bown Fox Jumped Over The Lazy Dog"));
        }

        [Test]
        public void IsGuid_WithGuid_IsTrue()
        {
            Assert.That(Guid.NewGuid().ToString().IsGuid(), Is.True);
            Assert.That(Guid.NewGuid().ToString().Replace("-", "").IsGuid(), Is.True);
            Assert.That(Guid.Empty.ToString().IsGuid(), Is.True);

        }

        [Test]
        public void IsGuid_FalseGuid_IsFalse()
        {
            Assert.That(Guid.NewGuid().ToString().Remove(30).IsGuid(), Is.False);
        }

        [Test]
        public void IsGuid_WithNullOrEmpty_IsFalse()
        {
            string s = null;

            Assert.That(string.Empty.IsGuid(), Is.False);
            Assert.That(s.IsGuid(), Is.False);
        }

        [Test]
        public void TestStripHtml()
        {
            var s1 = "<p>Texto con html</p>";
            var s2 = "Texto con html";

            var s3 = s1.StripHtml();

            Assert.That(s3, Is.EqualTo(s2));
        }

        [Test]
        public void TestConvertToAlias()
        {
            var s1 = "Esto es una prueba de convert to alias";
            var s2 = "esto-es-una-prueba-de-convert-to-alias";

            var s3 = s1.ConvertToAlias();

            Assert.That(s3,Is.EqualTo(s2));
        }
    }
}
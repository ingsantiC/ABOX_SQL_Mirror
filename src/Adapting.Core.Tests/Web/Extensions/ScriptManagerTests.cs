namespace Adapting.Core.Tests.Web.Extensions
{
    using System.IO;
    using Core.Web.Extensions;
    using NUnit.Framework;

    [TestFixture]
    public class ScriptManagerTests
    {
        [Test]
        public void RegisterScripts()
        {
            var manager = new ScriptManager(new[] {"~/script1.js"},
                                            "/",
                                            System.AppDomain.CurrentDomain.BaseDirectory);

            var result = manager.Render();

            Assert.That(result.ToHtmlString(), Is.EqualTo("<script type=\"text/javascript\" src=\"/script1.js\"></script>\n"));
        }

        [Test]
        public void RegisterMultipleScripts()
        {
            var manager = new ScriptManager(new[] { "~/script1.js", "~/script2.js" },
                                            "/",
                                            System.AppDomain.CurrentDomain.BaseDirectory);

            var result = manager.Render();

            Assert.That(result.ToHtmlString(), Is.EqualTo("<script type=\"text/javascript\" src=\"/script1.js\"></script>\n<script type=\"text/javascript\" src=\"/script2.js\"></script>\n"));
        }

        [Test]
        public void RegisterJoinedScript()
        {
            File.WriteAllText("script1.js", "1234567890");
            File.WriteAllText("script2.js", "1234567890");

            var manager = new ScriptManager(new[] {"~/script1.js", "~/script2.js"},
                                            "/",
                                            System.AppDomain.CurrentDomain.BaseDirectory + "\\");

            var result = manager.Join().Render();

            Assert.That(result.ToHtmlString(), Is.EqualTo("<script type=\"text/javascript\" src=\"/assets.axd?id=YXBwbGljYXRpb24veC1qYXZhc2NyaXB0fHNjcmlwdDEuanN8c2NyaXB0Mi5qc3w=\"></script>\n"));

            try
            {
                File.Delete("script1.js");
                File.Delete("script2.js");
            }
            catch(IOException)
            {
            }
        }
    }
}

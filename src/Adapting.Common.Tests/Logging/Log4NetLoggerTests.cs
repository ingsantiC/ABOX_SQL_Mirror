namespace Adapting.Common.Tests.Logging
{
    using Common.Logging;
    using NUnit.Framework;

    [TestFixture]
    public class Log4NetLoggerTests
    {
        [Test]
        public void Flags_WorkAsExpected()
        {
            var logger = new Log4NetLogger(this.GetType());

            Assert.That(logger.IsDebugEnabled, Is.False);
            Assert.That(logger.IsErrorEnabled, Is.True);
            Assert.That(logger.IsFatalEnabled, Is.True);
            Assert.That(logger.IsInfoEnabled, Is.False);
            Assert.That(logger.IsWarnEnabled, Is.True);
        }

        [Test]
        public void Messaging_WorkAsExpected()
        {
            var logger = new Log4NetLogger(this.GetType());

            logger.Debug("Debug message");
            logger.Error("Error message");
            logger.Fatal("Fatal message");
            logger.Info("Info message");
            logger.Warn("Warning message");
        }
    }
}

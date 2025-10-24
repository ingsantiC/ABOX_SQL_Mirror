namespace Adapting.Network.Tests.Core.Logging
{
    using Adapting.Common.Logging;
    using NUnit.Framework;

    [TestFixture]
    public class LogServiceFixture
    {
        private ILogger logger;

        [TearDown]
        public void Dispose()
        {
            LogService.Release();
        }

        [Test]
        public void LoggerWithoutInitializationGetsConfig()
        {
            logger = LogService.GetLogger(this.GetType());

            // Assert.AreEqual(logger.GetType(), typeof(NullLogger));
            Assert.AreEqual(logger.GetType(), typeof(Log4NetLogger));
        }

        [Test]
        public void NullLoggerIsDefaultAndCanLog()
        {
            LogService.Initialize(LogType.Null);

            logger = LogService.GetLogger(this.GetType());

            Assert.AreEqual(logger.GetType(), typeof(NullLogger));

            logger = LogService.GetLogger(this.GetType());

            Assert.AreEqual(logger.GetType(), typeof(NullLogger));

            Assert.IsFalse(logger.IsDebugEnabled);

            logger.Debug("Debug message. Not shown.");
        }

        [Test]
        public void CanGetLog4NetLoggerAndCanLog()
        {
            LogService.Initialize(LogType.Log4Net);

            logger = LogService.GetLogger(this.GetType());

            Assert.AreEqual(logger.GetType(), typeof(Log4NetLogger));
            Assert.IsTrue(logger.IsDebugEnabled);

            logger.Debug("Debug message. Shown by Log4Net. LogService created.");

            logger = LogService.GetLogger(this.GetType());

            Assert.AreEqual(logger.GetType(), typeof(Log4NetLogger));
            Assert.IsTrue(logger.IsDebugEnabled);

            logger.Debug("Debug message. Shown by Log4Net. Test created.");
        }

        [Test]
        public void CacheForTypesIsWorking()
        {
            LogService.Initialize(LogType.Log4Net);

            ILogger log1 = LogService.GetLogger(this.GetType());
            ILogger log2 = LogService.GetLogger(this.GetType());

            Assert.AreSame(log1, log2);
        }
    }
}

using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class BranchTypeTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Constants

        /// <summary>
        ///     ID が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Id()
        {
            Assert.AreEqual("Choice", BranchType.Choice.Id);
            Assert.AreEqual("ConditionNumber", BranchType.ConditionNumber.Id);
            Assert.AreEqual("ConditionString", BranchType.ConditionString.Id);
        }

        #endregion
    }
}

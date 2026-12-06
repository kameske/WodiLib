using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class EventCommandSoundExecTypeTest : TestFixtureBase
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
            Assert.AreEqual("PlayBack", EventCommandSoundExecType.PlayBack.Id);
            Assert.AreEqual("Preload", EventCommandSoundExecType.Preload.Id);
            Assert.AreEqual("ReleaseManual", EventCommandSoundExecType.ReleaseManual.Id);
            Assert.AreEqual("ReleaseAll", EventCommandSoundExecType.ReleaseAll.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0, EventCommandSoundExecType.PlayBack.Code);
            Assert.AreEqual(1, EventCommandSoundExecType.Preload.Code);
            Assert.AreEqual(2, EventCommandSoundExecType.ReleaseManual.Code);
            Assert.AreEqual(3, EventCommandSoundExecType.ReleaseAll.Code);
        }

        #endregion

        #region Methods

        #region FromCode

        private static readonly object[][] FromCodeTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { 0, EventCommandSoundExecType.PlayBack },
            new object[] { 1, EventCommandSoundExecType.Preload },
            new object[] { 2, EventCommandSoundExecType.ReleaseManual },
            new object[] { 3, EventCommandSoundExecType.ReleaseAll },
        };

        /// <summary>
        ///     Code 文字列から EventCommandSoundExecType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromCodeTest_Success_TestCaseSource))]
        public static void FromCodeTest_Success(int code, EventCommandSoundExecType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandSoundExecType.FromCode(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 code が定義されていない値の場合、ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [Test]
        public static void FromCodeTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => EventCommandSoundExecType.FromCode(-1),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

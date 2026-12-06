using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class ScrollScreenTypeTest : TestFixtureBase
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
            Assert.AreEqual("MoveScreen", ScrollScreenType.MoveScreen.Id);
            Assert.AreEqual("BackToHero", ScrollScreenType.BackToHero.Id);
            Assert.AreEqual("LockScroll", ScrollScreenType.LockScroll.Id);
            Assert.AreEqual("UnlockScroll", ScrollScreenType.UnlockScroll.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, ScrollScreenType.MoveScreen.Code);
            Assert.AreEqual((byte)0x01, ScrollScreenType.BackToHero.Code);
            Assert.AreEqual((byte)0x02, ScrollScreenType.LockScroll.Code);
            Assert.AreEqual((byte)0x03, ScrollScreenType.UnlockScroll.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, ScrollScreenType.MoveScreen },
            new object[] { (byte)0x01, ScrollScreenType.BackToHero },
            new object[] { (byte)0x02, ScrollScreenType.LockScroll },
            new object[] { (byte)0x03, ScrollScreenType.UnlockScroll },
        };

        /// <summary>
        ///     byte 値から ScrollScreenType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, ScrollScreenType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ScrollScreenType.FromByte(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }


        /// <summary>
        ///     引数 code が定義されていない値の場合、ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [Test]
        public static void FromByteTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => ScrollScreenType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

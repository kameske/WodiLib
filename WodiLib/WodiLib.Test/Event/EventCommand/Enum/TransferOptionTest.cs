using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class TransferOptionTest : TestFixtureBase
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
            Assert.AreEqual("NoTransition", TransferOption.NoTransition.Id);
            Assert.AreEqual("TransitionNoFade", TransferOption.TransitionNoFade.Id);
            Assert.AreEqual("NoTransitionFade", TransferOption.NoTransitionFade.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, TransferOption.NoTransition.Code);
            Assert.AreEqual((byte)0x10, TransferOption.TransitionNoFade.Code);
            Assert.AreEqual((byte)0x20, TransferOption.NoTransitionFade.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, TransferOption.NoTransition },
            new object[] { (byte)0x10, TransferOption.TransitionNoFade },
            new object[] { (byte)0x20, TransferOption.NoTransitionFade },
        };

        /// <summary>
        ///     byte 値から TransferOption インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, TransferOption expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => TransferOption.FromByte(code),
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
                execFunc: () => TransferOption.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

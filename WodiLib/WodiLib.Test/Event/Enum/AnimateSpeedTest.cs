using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class AnimateSpeedTest : TestFixtureBase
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
            Assert.AreEqual("Frame", AnimateSpeed.Frame.Id);
            Assert.AreEqual("Shortest", AnimateSpeed.Shortest.Id);
            Assert.AreEqual("Short", AnimateSpeed.Short.Id);
            Assert.AreEqual("Middle", AnimateSpeed.Middle.Id);
            Assert.AreEqual("Long", AnimateSpeed.Long.Id);
            Assert.AreEqual("Longer", AnimateSpeed.Longer.Id);
            Assert.AreEqual("Longest", AnimateSpeed.Longest.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, AnimateSpeed.Frame.Code);
            Assert.AreEqual((byte)0x01, AnimateSpeed.Shortest.Code);
            Assert.AreEqual((byte)0x02, AnimateSpeed.Short.Code);
            Assert.AreEqual((byte)0x03, AnimateSpeed.Middle.Code);
            Assert.AreEqual((byte)0x04, AnimateSpeed.Long.Code);
            Assert.AreEqual((byte)0x05, AnimateSpeed.Longer.Code);
            Assert.AreEqual((byte)0x06, AnimateSpeed.Longest.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, AnimateSpeed.Frame },
            new object[] { (byte)0x01, AnimateSpeed.Shortest },
            new object[] { (byte)0x02, AnimateSpeed.Short },
            new object[] { (byte)0x03, AnimateSpeed.Middle },
            new object[] { (byte)0x04, AnimateSpeed.Long },
            new object[] { (byte)0x05, AnimateSpeed.Longer },
            new object[] { (byte)0x06, AnimateSpeed.Longest },
        };

        /// <summary>
        ///     byte 値から AnimateSpeed インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, AnimateSpeed expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => AnimateSpeed.FromByte(code),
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
                execFunc: () => AnimateSpeed.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class ZoomScaleTypeTest : TestFixtureBase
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
            Assert.AreEqual("Normal", ZoomScaleType.Normal.Id);
            Assert.AreEqual("OnlyY", ZoomScaleType.OnlyY.Id);
            Assert.AreEqual("OnlyX", ZoomScaleType.OnlyX.Id);
            Assert.AreEqual("Independent", ZoomScaleType.Independent.Id);
            Assert.AreEqual("Same", ZoomScaleType.Same.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, ZoomScaleType.Normal.Code);
            Assert.AreEqual((byte)0x10, ZoomScaleType.OnlyY.Code);
            Assert.AreEqual((byte)0x20, ZoomScaleType.OnlyX.Code);
            Assert.AreEqual((byte)0x30, ZoomScaleType.Independent.Code);
            Assert.AreEqual((byte)0x40, ZoomScaleType.Same.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, ZoomScaleType.Normal },
            new object[] { (byte)0x10, ZoomScaleType.OnlyY },
            new object[] { (byte)0x20, ZoomScaleType.OnlyX },
            new object[] { (byte)0x30, ZoomScaleType.Independent },
            new object[] { (byte)0x40, ZoomScaleType.Same },
        };

        /// <summary>
        ///     byte 値から ZoomScaleType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, ZoomScaleType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ZoomScaleType.FromByte(code),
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
                execFunc: () => ZoomScaleType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

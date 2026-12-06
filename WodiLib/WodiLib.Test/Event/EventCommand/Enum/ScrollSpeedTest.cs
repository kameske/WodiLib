using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class ScrollSpeedTest : TestFixtureBase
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
            Assert.AreEqual("Speed1of8", ScrollSpeed.Speed1of8.Id);
            Assert.AreEqual("Speed1of4x", ScrollSpeed.Speed1of4x.Id);
            Assert.AreEqual("Speed1of2x", ScrollSpeed.Speed1of2x.Id);
            Assert.AreEqual("Speed1x", ScrollSpeed.Speed1x.Id);
            Assert.AreEqual("Speed2x", ScrollSpeed.Speed2x.Id);
            Assert.AreEqual("Speed4x", ScrollSpeed.Speed4x.Id);
            Assert.AreEqual("Speed8x", ScrollSpeed.Speed8x.Id);
            Assert.AreEqual("Speed16", ScrollSpeed.Speed16.Id);
            Assert.AreEqual("Speed32", ScrollSpeed.Speed32.Id);
            Assert.AreEqual("Speed64", ScrollSpeed.Speed64.Id);
            Assert.AreEqual("Instant", ScrollSpeed.Instant.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, ScrollSpeed.Speed1of8.Code);
            Assert.AreEqual((byte)0x10, ScrollSpeed.Speed1of4x.Code);
            Assert.AreEqual((byte)0x20, ScrollSpeed.Speed1of2x.Code);
            Assert.AreEqual((byte)0x30, ScrollSpeed.Speed1x.Code);
            Assert.AreEqual((byte)0x40, ScrollSpeed.Speed2x.Code);
            Assert.AreEqual((byte)0x50, ScrollSpeed.Speed4x.Code);
            Assert.AreEqual((byte)0x60, ScrollSpeed.Speed8x.Code);
            Assert.AreEqual((byte)0x70, ScrollSpeed.Speed16.Code);
            Assert.AreEqual((byte)0x90, ScrollSpeed.Speed32.Code);
            Assert.AreEqual((byte)0xA0, ScrollSpeed.Speed64.Code);
            Assert.AreEqual((byte)0x80, ScrollSpeed.Instant.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, ScrollSpeed.Speed1of8 },
            new object[] { (byte)0x10, ScrollSpeed.Speed1of4x },
            new object[] { (byte)0x20, ScrollSpeed.Speed1of2x },
            new object[] { (byte)0x30, ScrollSpeed.Speed1x },
            new object[] { (byte)0x40, ScrollSpeed.Speed2x },
            new object[] { (byte)0x50, ScrollSpeed.Speed4x },
            new object[] { (byte)0x60, ScrollSpeed.Speed8x },
            new object[] { (byte)0x70, ScrollSpeed.Speed16 },
            new object[] { (byte)0x90, ScrollSpeed.Speed32 },
            new object[] { (byte)0xA0, ScrollSpeed.Speed64 },
            new object[] { (byte)0x80, ScrollSpeed.Instant },
        };

        /// <summary>
        ///     byte 値から ScrollSpeed インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, ScrollSpeed expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ScrollSpeed.FromByte(code),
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
                execFunc: () => ScrollSpeed.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

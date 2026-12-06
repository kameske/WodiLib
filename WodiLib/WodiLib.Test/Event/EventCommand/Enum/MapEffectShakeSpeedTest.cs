using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class MapEffectShakeSpeedTest : TestFixtureBase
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
            Assert.AreEqual("Speed1", MapEffectShakeSpeed.Speed1.Id);
            Assert.AreEqual("Speed2", MapEffectShakeSpeed.Speed2.Id);
            Assert.AreEqual("Speed3", MapEffectShakeSpeed.Speed3.Id);
            Assert.AreEqual("Speed4", MapEffectShakeSpeed.Speed4.Id);
            Assert.AreEqual("Speed5", MapEffectShakeSpeed.Speed5.Id);
            Assert.AreEqual("Speed6", MapEffectShakeSpeed.Speed6.Id);
            Assert.AreEqual("Speed7", MapEffectShakeSpeed.Speed7.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, MapEffectShakeSpeed.Speed1.Code);
            Assert.AreEqual((byte)0x10, MapEffectShakeSpeed.Speed2.Code);
            Assert.AreEqual((byte)0x20, MapEffectShakeSpeed.Speed3.Code);
            Assert.AreEqual((byte)0x30, MapEffectShakeSpeed.Speed4.Code);
            Assert.AreEqual((byte)0x40, MapEffectShakeSpeed.Speed5.Code);
            Assert.AreEqual((byte)0x50, MapEffectShakeSpeed.Speed6.Code);
            Assert.AreEqual((byte)0x60, MapEffectShakeSpeed.Speed7.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, MapEffectShakeSpeed.Speed1 },
            new object[] { (byte)0x10, MapEffectShakeSpeed.Speed2 },
            new object[] { (byte)0x20, MapEffectShakeSpeed.Speed3 },
            new object[] { (byte)0x30, MapEffectShakeSpeed.Speed4 },
            new object[] { (byte)0x40, MapEffectShakeSpeed.Speed5 },
            new object[] { (byte)0x50, MapEffectShakeSpeed.Speed6 },
            new object[] { (byte)0x60, MapEffectShakeSpeed.Speed7 },
        };

        /// <summary>
        ///     byte 値から MapEffectShakeSpeed インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, MapEffectShakeSpeed expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => MapEffectShakeSpeed.FromByte(code),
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
                execFunc: () => MapEffectShakeSpeed.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

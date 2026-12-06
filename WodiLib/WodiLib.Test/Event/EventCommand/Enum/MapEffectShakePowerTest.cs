using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class MapEffectShakePowerTest : TestFixtureBase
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
            Assert.AreEqual("Power1", MapEffectShakePower.Power1.Id);
            Assert.AreEqual("Power2", MapEffectShakePower.Power2.Id);
            Assert.AreEqual("Power3", MapEffectShakePower.Power3.Id);
            Assert.AreEqual("Power4", MapEffectShakePower.Power4.Id);
            Assert.AreEqual("Power5", MapEffectShakePower.Power5.Id);
            Assert.AreEqual("Power6", MapEffectShakePower.Power6.Id);
            Assert.AreEqual("Power7", MapEffectShakePower.Power7.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, MapEffectShakePower.Power1.Code);
            Assert.AreEqual((byte)0x01, MapEffectShakePower.Power2.Code);
            Assert.AreEqual((byte)0x02, MapEffectShakePower.Power3.Code);
            Assert.AreEqual((byte)0x03, MapEffectShakePower.Power4.Code);
            Assert.AreEqual((byte)0x04, MapEffectShakePower.Power5.Code);
            Assert.AreEqual((byte)0x05, MapEffectShakePower.Power6.Code);
            Assert.AreEqual((byte)0x06, MapEffectShakePower.Power7.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, MapEffectShakePower.Power1 },
            new object[] { (byte)0x01, MapEffectShakePower.Power2 },
            new object[] { (byte)0x02, MapEffectShakePower.Power3 },
            new object[] { (byte)0x03, MapEffectShakePower.Power4 },
            new object[] { (byte)0x04, MapEffectShakePower.Power5 },
            new object[] { (byte)0x05, MapEffectShakePower.Power6 },
            new object[] { (byte)0x06, MapEffectShakePower.Power7 },
        };

        /// <summary>
        ///     byte 値から MapEffectShakePower インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, MapEffectShakePower expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => MapEffectShakePower.FromByte(code),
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
                execFunc: () => MapEffectShakePower.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class PictureEffectTypeTest : TestFixtureBase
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
            Assert.AreEqual("Flush", PictureEffectType.Flush.Id);
            Assert.AreEqual("ColorCorrect", PictureEffectType.ColorCorrect.Id);
            Assert.AreEqual("DrawPositionShift", PictureEffectType.DrawPositionShift.Id);
            Assert.AreEqual("Shake", PictureEffectType.Shake.Id);
            Assert.AreEqual("Zoom", PictureEffectType.Zoom.Id);
            Assert.AreEqual("SwitchFlicker", PictureEffectType.SwitchFlicker.Id);
            Assert.AreEqual("SwitchAutoFlush", PictureEffectType.SwitchAutoFlush.Id);
            Assert.AreEqual("AutoEnlarge", PictureEffectType.AutoEnlarge.Id);
            Assert.AreEqual("AutoPatternSwitchOnce", PictureEffectType.AutoPatternSwitchOnce.Id);
            Assert.AreEqual("AutoPatternSwitchLoop", PictureEffectType.AutoPatternSwitchLoop.Id);
            Assert.AreEqual("AutoPatternSwitchRoundTrip", PictureEffectType.AutoPatternSwitchRoundTrip.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, PictureEffectType.Flush.Code);
            Assert.AreEqual((byte)0x10, PictureEffectType.ColorCorrect.Code);
            Assert.AreEqual((byte)0x20, PictureEffectType.DrawPositionShift.Code);
            Assert.AreEqual((byte)0x30, PictureEffectType.Shake.Code);
            Assert.AreEqual((byte)0x40, PictureEffectType.Zoom.Code);
            Assert.AreEqual((byte)0x50, PictureEffectType.SwitchFlicker.Code);
            Assert.AreEqual((byte)0x60, PictureEffectType.SwitchAutoFlush.Code);
            Assert.AreEqual((byte)0x70, PictureEffectType.AutoEnlarge.Code);
            Assert.AreEqual((byte)0x80, PictureEffectType.AutoPatternSwitchOnce.Code);
            Assert.AreEqual((byte)0x90, PictureEffectType.AutoPatternSwitchLoop.Code);
            Assert.AreEqual((byte)0xA0, PictureEffectType.AutoPatternSwitchRoundTrip.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, PictureEffectType.Flush },
            new object[] { (byte)0x10, PictureEffectType.ColorCorrect },
            new object[] { (byte)0x20, PictureEffectType.DrawPositionShift },
            new object[] { (byte)0x30, PictureEffectType.Shake },
            new object[] { (byte)0x40, PictureEffectType.Zoom },
            new object[] { (byte)0x50, PictureEffectType.SwitchFlicker },
            new object[] { (byte)0x60, PictureEffectType.SwitchAutoFlush },
            new object[] { (byte)0x70, PictureEffectType.AutoEnlarge },
            new object[] { (byte)0x80, PictureEffectType.AutoPatternSwitchOnce },
            new object[] { (byte)0x90, PictureEffectType.AutoPatternSwitchLoop },
            new object[] { (byte)0xA0, PictureEffectType.AutoPatternSwitchRoundTrip },
        };

        /// <summary>
        ///     byte 値から PictureEffectType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, PictureEffectType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => PictureEffectType.FromByte(code),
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
                execFunc: () => PictureEffectType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class CharaEffectTypeTest : TestFixtureBase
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
            Assert.AreEqual("Flush", CharaEffectType.Flush.Id);
            Assert.AreEqual("Shake", CharaEffectType.Shake.Id);
            Assert.AreEqual("Flicker", CharaEffectType.Flicker.Id);
            Assert.AreEqual("AutoFlush", CharaEffectType.AutoFlush.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, CharaEffectType.Flush.Code);
            Assert.AreEqual((byte)0x10, CharaEffectType.Shake.Code);
            Assert.AreEqual((byte)0x20, CharaEffectType.Flicker.Code);
            Assert.AreEqual((byte)0x30, CharaEffectType.AutoFlush.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, CharaEffectType.Flush },
            new object[] { (byte)0x10, CharaEffectType.Shake },
            new object[] { (byte)0x20, CharaEffectType.Flicker },
            new object[] { (byte)0x30, CharaEffectType.AutoFlush },
        };

        /// <summary>
        ///     byte 値から CharaEffectType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, CharaEffectType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CharaEffectType.FromByte(code),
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
                execFunc: () => CharaEffectType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

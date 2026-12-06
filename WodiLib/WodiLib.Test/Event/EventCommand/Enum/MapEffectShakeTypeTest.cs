using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class MapEffectShakeTypeTest : TestFixtureBase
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
            Assert.AreEqual("Vertical", MapEffectShakeType.Vertical.Id);
            Assert.AreEqual("Horizontal", MapEffectShakeType.Horizontal.Id);
            Assert.AreEqual("Stop", MapEffectShakeType.Stop.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, MapEffectShakeType.Vertical.Code);
            Assert.AreEqual((byte)0x01, MapEffectShakeType.Horizontal.Code);
            Assert.AreEqual((byte)0x02, MapEffectShakeType.Stop.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, MapEffectShakeType.Vertical },
            new object[] { (byte)0x01, MapEffectShakeType.Horizontal },
            new object[] { (byte)0x02, MapEffectShakeType.Stop },
        };

        /// <summary>
        ///     byte 値から MapEffectShakeType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, MapEffectShakeType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => MapEffectShakeType.FromByte(code),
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
                execFunc: () => MapEffectShakeType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

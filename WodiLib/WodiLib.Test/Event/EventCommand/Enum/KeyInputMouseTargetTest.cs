using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class KeyInputMouseTargetTest : TestFixtureBase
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
            Assert.AreEqual("ClickState", KeyInputMouseTarget.ClickState.Id);
            Assert.AreEqual("MouseXPosition", KeyInputMouseTarget.MouseXPosition.Id);
            Assert.AreEqual("MouseYPosition", KeyInputMouseTarget.MouseYPosition.Id);
            Assert.AreEqual("WheelDelta", KeyInputMouseTarget.WheelDelta.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, KeyInputMouseTarget.ClickState.Code);
            Assert.AreEqual((byte)0x01, KeyInputMouseTarget.MouseXPosition.Code);
            Assert.AreEqual((byte)0x02, KeyInputMouseTarget.MouseYPosition.Code);
            Assert.AreEqual((byte)0x03, KeyInputMouseTarget.WheelDelta.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, KeyInputMouseTarget.ClickState },
            new object[] { (byte)0x01, KeyInputMouseTarget.MouseXPosition },
            new object[] { (byte)0x02, KeyInputMouseTarget.MouseYPosition },
            new object[] { (byte)0x03, KeyInputMouseTarget.WheelDelta },
        };

        /// <summary>
        ///     byte 値から KeyInputMouseTarget インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, KeyInputMouseTarget expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => KeyInputMouseTarget.FromByte(code),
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
                execFunc: () => KeyInputMouseTarget.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

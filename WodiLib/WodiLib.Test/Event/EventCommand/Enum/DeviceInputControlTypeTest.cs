using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class DeviceInputControlTypeTest : TestFixtureBase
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
            Assert.AreEqual("KeyboardKey", DeviceInputControlType.KeyboardKey.Id);
            Assert.AreEqual("AllMouseInput", DeviceInputControlType.AllMouseInput.Id);
            Assert.AreEqual("AllPadInput", DeviceInputControlType.AllPadInput.Id);
            Assert.AreEqual("AllDevices", DeviceInputControlType.AllDevices.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, DeviceInputControlType.KeyboardKey.Code);
            Assert.AreEqual((byte)0x01, DeviceInputControlType.AllMouseInput.Code);
            Assert.AreEqual((byte)0x02, DeviceInputControlType.AllPadInput.Code);
            Assert.AreEqual((byte)0x03, DeviceInputControlType.AllDevices.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, DeviceInputControlType.KeyboardKey },
            new object[] { (byte)0x01, DeviceInputControlType.AllMouseInput },
            new object[] { (byte)0x02, DeviceInputControlType.AllPadInput },
            new object[] { (byte)0x03, DeviceInputControlType.AllDevices },
        };

        /// <summary>
        ///     byte 値から DeviceInputControlType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, DeviceInputControlType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DeviceInputControlType.FromByte(code),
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
                execFunc: () => DeviceInputControlType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

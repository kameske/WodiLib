using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class MoveSpeedTest : TestFixtureBase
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
            Assert.AreEqual("Slowest", MoveSpeed.Slowest.Id);
            Assert.AreEqual("Slower", MoveSpeed.Slower.Id);
            Assert.AreEqual("Slow", MoveSpeed.Slow.Id);
            Assert.AreEqual("Normal", MoveSpeed.Normal.Id);
            Assert.AreEqual("Fast", MoveSpeed.Fast.Id);
            Assert.AreEqual("Faster", MoveSpeed.Faster.Id);
            Assert.AreEqual("Fastest", MoveSpeed.Fastest.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, MoveSpeed.Slowest.Code);
            Assert.AreEqual((byte)0x01, MoveSpeed.Slower.Code);
            Assert.AreEqual((byte)0x02, MoveSpeed.Slow.Code);
            Assert.AreEqual((byte)0x03, MoveSpeed.Normal.Code);
            Assert.AreEqual((byte)0x04, MoveSpeed.Fast.Code);
            Assert.AreEqual((byte)0x05, MoveSpeed.Faster.Code);
            Assert.AreEqual((byte)0x06, MoveSpeed.Fastest.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, MoveSpeed.Slowest },
            new object[] { (byte)0x01, MoveSpeed.Slower },
            new object[] { (byte)0x02, MoveSpeed.Slow },
            new object[] { (byte)0x03, MoveSpeed.Normal },
            new object[] { (byte)0x04, MoveSpeed.Fast },
            new object[] { (byte)0x05, MoveSpeed.Faster },
            new object[] { (byte)0x06, MoveSpeed.Fastest },
        };

        /// <summary>
        ///     コード値から MoveSpeed インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, MoveSpeed expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => MoveSpeed.FromByte(code),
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
                execFunc: () => MoveSpeed.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

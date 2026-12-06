using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class MoveFrequencyTest : TestFixtureBase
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
            Assert.AreEqual("Frame", MoveFrequency.Frame.Id);
            Assert.AreEqual("Shortest", MoveFrequency.Shortest.Id);
            Assert.AreEqual("Short", MoveFrequency.Short.Id);
            Assert.AreEqual("Middle", MoveFrequency.Middle.Id);
            Assert.AreEqual("Long", MoveFrequency.Long.Id);
            Assert.AreEqual("Longer", MoveFrequency.Longer.Id);
            Assert.AreEqual("Longest", MoveFrequency.Longest.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, MoveFrequency.Frame.Code);
            Assert.AreEqual((byte)0x01, MoveFrequency.Shortest.Code);
            Assert.AreEqual((byte)0x02, MoveFrequency.Short.Code);
            Assert.AreEqual((byte)0x03, MoveFrequency.Middle.Code);
            Assert.AreEqual((byte)0x04, MoveFrequency.Long.Code);
            Assert.AreEqual((byte)0x05, MoveFrequency.Longer.Code);
            Assert.AreEqual((byte)0x06, MoveFrequency.Longest.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, MoveFrequency.Frame },
            new object[] { (byte)0x01, MoveFrequency.Shortest },
            new object[] { (byte)0x02, MoveFrequency.Short },
            new object[] { (byte)0x03, MoveFrequency.Middle },
            new object[] { (byte)0x04, MoveFrequency.Long },
            new object[] { (byte)0x05, MoveFrequency.Longer },
            new object[] { (byte)0x06, MoveFrequency.Longest },
        };

        /// <summary>
        ///     コード値から MoveFrequency インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, MoveFrequency expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => MoveFrequency.FromByte(code),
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
                execFunc: () => MoveFrequency.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

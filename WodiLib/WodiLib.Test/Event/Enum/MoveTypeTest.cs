using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class MoveTypeTest : TestFixtureBase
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
            Assert.AreEqual("Not", MoveType.Not.Id);
            Assert.AreEqual("Custom", MoveType.Custom.Id);
            Assert.AreEqual("Random", MoveType.Random.Id);
            Assert.AreEqual("Nearer", MoveType.Nearer.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, MoveType.Not.Code);
            Assert.AreEqual((byte)0x01, MoveType.Custom.Code);
            Assert.AreEqual((byte)0x02, MoveType.Random.Code);
            Assert.AreEqual((byte)0x03, MoveType.Nearer.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, MoveType.Not },
            new object[] { (byte)0x01, MoveType.Custom },
            new object[] { (byte)0x02, MoveType.Random },
            new object[] { (byte)0x03, MoveType.Nearer },
        };

        /// <summary>
        ///     コード値から MoveType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, MoveType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => MoveType.FromByte(code),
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
                execFunc: () => MoveType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

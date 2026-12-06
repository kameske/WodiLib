using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class ChoiceCancelForkTypeTest : TestFixtureBase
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
            Assert.AreEqual("Case1", ChoiceCancelForkType.Case1.Id);
            Assert.AreEqual("Case2", ChoiceCancelForkType.Case2.Id);
            Assert.AreEqual("Case3", ChoiceCancelForkType.Case3.Id);
            Assert.AreEqual("Case4", ChoiceCancelForkType.Case4.Id);
            Assert.AreEqual("Case5", ChoiceCancelForkType.Case5.Id);
            Assert.AreEqual("Case6", ChoiceCancelForkType.Case6.Id);
            Assert.AreEqual("Case7", ChoiceCancelForkType.Case7.Id);
            Assert.AreEqual("Case8", ChoiceCancelForkType.Case8.Id);
            Assert.AreEqual("Case9", ChoiceCancelForkType.Case9.Id);
            Assert.AreEqual("Case10", ChoiceCancelForkType.Case10.Id);
            Assert.AreEqual("Else", ChoiceCancelForkType.Else.Id);
            Assert.AreEqual("Cannot", ChoiceCancelForkType.Cannot.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x20, ChoiceCancelForkType.Case1.Code);
            Assert.AreEqual((byte)0x30, ChoiceCancelForkType.Case2.Code);
            Assert.AreEqual((byte)0x40, ChoiceCancelForkType.Case3.Code);
            Assert.AreEqual((byte)0x50, ChoiceCancelForkType.Case4.Code);
            Assert.AreEqual((byte)0x60, ChoiceCancelForkType.Case5.Code);
            Assert.AreEqual((byte)0x70, ChoiceCancelForkType.Case6.Code);
            Assert.AreEqual((byte)0x80, ChoiceCancelForkType.Case7.Code);
            Assert.AreEqual((byte)0x90, ChoiceCancelForkType.Case8.Code);
            Assert.AreEqual((byte)0xA0, ChoiceCancelForkType.Case9.Code);
            Assert.AreEqual((byte)0xB0, ChoiceCancelForkType.Case10.Code);
            Assert.AreEqual((byte)0x00, ChoiceCancelForkType.Else.Code);
            Assert.AreEqual((byte)0x10, ChoiceCancelForkType.Cannot.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [Byte, expected]
            new object[] { (byte)0x20, ChoiceCancelForkType.Case1 },
            new object[] { (byte)0x30, ChoiceCancelForkType.Case2 },
            new object[] { (byte)0x40, ChoiceCancelForkType.Case3 },
            new object[] { (byte)0x50, ChoiceCancelForkType.Case4 },
            new object[] { (byte)0x60, ChoiceCancelForkType.Case5 },
            new object[] { (byte)0x70, ChoiceCancelForkType.Case6 },
            new object[] { (byte)0x80, ChoiceCancelForkType.Case7 },
            new object[] { (byte)0x90, ChoiceCancelForkType.Case8 },
            new object[] { (byte)0xA0, ChoiceCancelForkType.Case9 },
            new object[] { (byte)0xB0, ChoiceCancelForkType.Case10 },
            new object[] { (byte)0x00, ChoiceCancelForkType.Else },
            new object[] { (byte)0x10, ChoiceCancelForkType.Cannot },
        };

        /// <summary>
        ///     byte 値から ChoiceCancelForkType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte Byte, ChoiceCancelForkType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ChoiceCancelForkType.FromByte(Byte),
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
                execFunc: () => ChoiceCancelForkType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

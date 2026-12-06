using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class NumberConditionalOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Above", NumberConditionalOperator.Above.Id);
            Assert.AreEqual("Greater", NumberConditionalOperator.Greater.Id);
            Assert.AreEqual("Equal", NumberConditionalOperator.Equal.Id);
            Assert.AreEqual("Less", NumberConditionalOperator.Less.Id);
            Assert.AreEqual("Below", NumberConditionalOperator.Below.Id);
            Assert.AreEqual("Not", NumberConditionalOperator.Not.Id);
            Assert.AreEqual("BitAnd", NumberConditionalOperator.BitAnd.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, NumberConditionalOperator.Above.Code);
            Assert.AreEqual((byte)0x01, NumberConditionalOperator.Greater.Code);
            Assert.AreEqual((byte)0x02, NumberConditionalOperator.Equal.Code);
            Assert.AreEqual((byte)0x03, NumberConditionalOperator.Less.Code);
            Assert.AreEqual((byte)0x04, NumberConditionalOperator.Below.Code);
            Assert.AreEqual((byte)0x05, NumberConditionalOperator.Not.Code);
            Assert.AreEqual((byte)0x06, NumberConditionalOperator.BitAnd.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, NumberConditionalOperator.Above },
            new object[] { (byte)0x01, NumberConditionalOperator.Greater },
            new object[] { (byte)0x02, NumberConditionalOperator.Equal },
            new object[] { (byte)0x03, NumberConditionalOperator.Less },
            new object[] { (byte)0x04, NumberConditionalOperator.Below },
            new object[] { (byte)0x05, NumberConditionalOperator.Not },
            new object[] { (byte)0x06, NumberConditionalOperator.BitAnd },
        };

        /// <summary>
        ///     byte 値から NumberConditionalOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, NumberConditionalOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NumberConditionalOperator.FromByte(code),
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
                execFunc: () => NumberConditionalOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

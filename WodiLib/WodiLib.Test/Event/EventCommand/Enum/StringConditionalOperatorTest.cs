using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class StringConditionalOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Equal", StringConditionalOperator.Equal.Id);
            Assert.AreEqual("Not", StringConditionalOperator.Not.Id);
            Assert.AreEqual("Exists", StringConditionalOperator.Exists.Id);
            Assert.AreEqual("StartWith", StringConditionalOperator.StartWith.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, StringConditionalOperator.Equal.Code);
            Assert.AreEqual((byte)0x10, StringConditionalOperator.Not.Code);
            Assert.AreEqual((byte)0x20, StringConditionalOperator.Exists.Code);
            Assert.AreEqual((byte)0x30, StringConditionalOperator.StartWith.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, StringConditionalOperator.Equal },
            new object[] { (byte)0x10, StringConditionalOperator.Not },
            new object[] { (byte)0x20, StringConditionalOperator.Exists },
            new object[] { (byte)0x30, StringConditionalOperator.StartWith },
        };

        /// <summary>
        ///     Code 値から StringConditionalOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, StringConditionalOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => StringConditionalOperator.FromByte(code),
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
                execFunc: () => StringConditionalOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

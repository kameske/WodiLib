using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class CriteriaOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Above", CriteriaOperator.Above.Id);
            Assert.AreEqual("Greater", CriteriaOperator.Greater.Id);
            Assert.AreEqual("Equal", CriteriaOperator.Equal.Id);
            Assert.AreEqual("Less", CriteriaOperator.Less.Id);
            Assert.AreEqual("Below", CriteriaOperator.Below.Id);
            Assert.AreEqual("Not", CriteriaOperator.Not.Id);
            Assert.AreEqual("BitAnd", CriteriaOperator.BitAnd.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, CriteriaOperator.Above.Code);
            Assert.AreEqual((byte)0x10, CriteriaOperator.Greater.Code);
            Assert.AreEqual((byte)0x20, CriteriaOperator.Equal.Code);
            Assert.AreEqual((byte)0x30, CriteriaOperator.Less.Code);
            Assert.AreEqual((byte)0x40, CriteriaOperator.Below.Code);
            Assert.AreEqual((byte)0x50, CriteriaOperator.Not.Code);
            Assert.AreEqual((byte)0x60, CriteriaOperator.BitAnd.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, CriteriaOperator.Above },
            new object[] { (byte)0x10, CriteriaOperator.Greater },
            new object[] { (byte)0x20, CriteriaOperator.Equal },
            new object[] { (byte)0x30, CriteriaOperator.Less },
            new object[] { (byte)0x40, CriteriaOperator.Below },
            new object[] { (byte)0x50, CriteriaOperator.Not },
            new object[] { (byte)0x60, CriteriaOperator.BitAnd },
        };

        /// <summary>
        ///     コード値から CriteriaOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, CriteriaOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CriteriaOperator.FromByte(code),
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
                execFunc: () => CriteriaOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

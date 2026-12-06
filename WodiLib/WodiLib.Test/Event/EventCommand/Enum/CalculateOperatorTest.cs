using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class CalculateOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Addition", CalculateOperator.Addition.Id);
            Assert.AreEqual("Subtraction", CalculateOperator.Subtraction.Id);
            Assert.AreEqual("Multiplication", CalculateOperator.Multiplication.Id);
            Assert.AreEqual("Division", CalculateOperator.Division.Id);
            Assert.AreEqual("Modulo", CalculateOperator.Modulo.Id);
            Assert.AreEqual("BitAnd", CalculateOperator.BitAnd.Id);
            Assert.AreEqual("Between", CalculateOperator.Between.Id);
            Assert.AreEqual("Angle", CalculateOperator.Angle.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, CalculateOperator.Addition.Code);
            Assert.AreEqual((byte)0x10, CalculateOperator.Subtraction.Code);
            Assert.AreEqual((byte)0x20, CalculateOperator.Multiplication.Code);
            Assert.AreEqual((byte)0x30, CalculateOperator.Division.Code);
            Assert.AreEqual((byte)0x40, CalculateOperator.Modulo.Code);
            Assert.AreEqual((byte)0x50, CalculateOperator.BitAnd.Code);
            Assert.AreEqual((byte)0x60, CalculateOperator.Between.Code);
            Assert.AreEqual((byte)0xF0, CalculateOperator.Angle.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, CalculateOperator.Addition },
            new object[] { (byte)0x10, CalculateOperator.Subtraction },
            new object[] { (byte)0x20, CalculateOperator.Multiplication },
            new object[] { (byte)0x30, CalculateOperator.Division },
            new object[] { (byte)0x40, CalculateOperator.Modulo },
            new object[] { (byte)0x50, CalculateOperator.BitAnd },
            new object[] { (byte)0x60, CalculateOperator.Between },
            new object[] { (byte)0xF0, CalculateOperator.Angle },
        };

        /// <summary>
        ///     byte 値から CalculateOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, CalculateOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CalculateOperator.FromByte(code),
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
                execFunc: () => CalculateOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

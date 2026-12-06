using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class NumberAssignmentOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Assign", NumberAssignmentOperator.Assign.Id);
            Assert.AreEqual("Addition", NumberAssignmentOperator.Addition.Id);
            Assert.AreEqual("Subtraction", NumberAssignmentOperator.Subtraction.Id);
            Assert.AreEqual("Multiplication", NumberAssignmentOperator.Multiplication.Id);
            Assert.AreEqual("Division", NumberAssignmentOperator.Division.Id);
            Assert.AreEqual("Modulo", NumberAssignmentOperator.Modulo.Id);
            Assert.AreEqual("LowerBound", NumberAssignmentOperator.LowerBound.Id);
            Assert.AreEqual("UpperBound", NumberAssignmentOperator.UpperBound.Id);
            Assert.AreEqual("Absolute", NumberAssignmentOperator.Absolute.Id);
            Assert.AreEqual("Angle", NumberAssignmentOperator.Angle.Id);
            Assert.AreEqual("Sin", NumberAssignmentOperator.Sin.Id);
            Assert.AreEqual("Cos", NumberAssignmentOperator.Cos.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, NumberAssignmentOperator.Assign.Code);
            Assert.AreEqual((byte)0x01, NumberAssignmentOperator.Addition.Code);
            Assert.AreEqual((byte)0x02, NumberAssignmentOperator.Subtraction.Code);
            Assert.AreEqual((byte)0x03, NumberAssignmentOperator.Multiplication.Code);
            Assert.AreEqual((byte)0x04, NumberAssignmentOperator.Division.Code);
            Assert.AreEqual((byte)0x05, NumberAssignmentOperator.Modulo.Code);
            Assert.AreEqual((byte)0x06, NumberAssignmentOperator.LowerBound.Code);
            Assert.AreEqual((byte)0x07, NumberAssignmentOperator.UpperBound.Code);
            Assert.AreEqual((byte)0x08, NumberAssignmentOperator.Absolute.Code);
            Assert.AreEqual((byte)0x09, NumberAssignmentOperator.Angle.Code);
            Assert.AreEqual((byte)0x0A, NumberAssignmentOperator.Sin.Code);
            Assert.AreEqual((byte)0x0B, NumberAssignmentOperator.Cos.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, NumberAssignmentOperator.Assign },
            new object[] { (byte)0x01, NumberAssignmentOperator.Addition },
            new object[] { (byte)0x02, NumberAssignmentOperator.Subtraction },
            new object[] { (byte)0x03, NumberAssignmentOperator.Multiplication },
            new object[] { (byte)0x04, NumberAssignmentOperator.Division },
            new object[] { (byte)0x05, NumberAssignmentOperator.Modulo },
            new object[] { (byte)0x06, NumberAssignmentOperator.LowerBound },
            new object[] { (byte)0x07, NumberAssignmentOperator.UpperBound },
            new object[] { (byte)0x08, NumberAssignmentOperator.Absolute },
            new object[] { (byte)0x09, NumberAssignmentOperator.Angle },
            new object[] { (byte)0x0A, NumberAssignmentOperator.Sin },
            new object[] { (byte)0x0B, NumberAssignmentOperator.Cos },
        };

        /// <summary>
        ///     byte 値から NumberAssignmentOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, NumberAssignmentOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NumberAssignmentOperator.FromByte(code),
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
                execFunc: () => NumberAssignmentOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class NumberPlusAssignmentOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Assign", NumberPlusAssignmentOperator.Assign.Id);
            Assert.AreEqual("Addition", NumberPlusAssignmentOperator.Addition.Id);
            Assert.AreEqual("Subtraction", NumberPlusAssignmentOperator.Subtraction.Id);
            Assert.AreEqual("Multiplication", NumberPlusAssignmentOperator.Multiplication.Id);
            Assert.AreEqual("Division", NumberPlusAssignmentOperator.Division.Id);
            Assert.AreEqual("Modulo", NumberPlusAssignmentOperator.Modulo.Id);
            Assert.AreEqual("LowerBound", NumberPlusAssignmentOperator.LowerBound.Id);
            Assert.AreEqual("UpperBound", NumberPlusAssignmentOperator.UpperBound.Id);
            Assert.AreEqual("Absolute", NumberPlusAssignmentOperator.Absolute.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, NumberPlusAssignmentOperator.Assign.Code);
            Assert.AreEqual((byte)0x01, NumberPlusAssignmentOperator.Addition.Code);
            Assert.AreEqual((byte)0x02, NumberPlusAssignmentOperator.Subtraction.Code);
            Assert.AreEqual((byte)0x03, NumberPlusAssignmentOperator.Multiplication.Code);
            Assert.AreEqual((byte)0x04, NumberPlusAssignmentOperator.Division.Code);
            Assert.AreEqual((byte)0x05, NumberPlusAssignmentOperator.Modulo.Code);
            Assert.AreEqual((byte)0x06, NumberPlusAssignmentOperator.LowerBound.Code);
            Assert.AreEqual((byte)0x07, NumberPlusAssignmentOperator.UpperBound.Code);
            Assert.AreEqual((byte)0x08, NumberPlusAssignmentOperator.Absolute.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, NumberPlusAssignmentOperator.Assign },
            new object[] { (byte)0x01, NumberPlusAssignmentOperator.Addition },
            new object[] { (byte)0x02, NumberPlusAssignmentOperator.Subtraction },
            new object[] { (byte)0x03, NumberPlusAssignmentOperator.Multiplication },
            new object[] { (byte)0x04, NumberPlusAssignmentOperator.Division },
            new object[] { (byte)0x05, NumberPlusAssignmentOperator.Modulo },
            new object[] { (byte)0x06, NumberPlusAssignmentOperator.LowerBound },
            new object[] { (byte)0x07, NumberPlusAssignmentOperator.UpperBound },
            new object[] { (byte)0x08, NumberPlusAssignmentOperator.Absolute },
        };

        /// <summary>
        ///     byte 値から NumberPlusAssignmentOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, NumberPlusAssignmentOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NumberPlusAssignmentOperator.FromByte(code),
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
                execFunc: () => NumberPlusAssignmentOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

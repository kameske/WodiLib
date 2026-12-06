using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class DBNumberAssignmentOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Assign", DBNumberAssignmentOperator.Assign.Id);
            Assert.AreEqual("Addition", DBNumberAssignmentOperator.Addition.Id);
            Assert.AreEqual("Subtraction", DBNumberAssignmentOperator.Subtraction.Id);
            Assert.AreEqual("Multiplication", DBNumberAssignmentOperator.Multiplication.Id);
            Assert.AreEqual("Division", DBNumberAssignmentOperator.Division.Id);
            Assert.AreEqual("Modulo", DBNumberAssignmentOperator.Modulo.Id);
            Assert.AreEqual("LowerBound", DBNumberAssignmentOperator.LowerBound.Id);
            Assert.AreEqual("UpperBound", DBNumberAssignmentOperator.UpperBound.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, DBNumberAssignmentOperator.Assign.Code);
            Assert.AreEqual((byte)0x10, DBNumberAssignmentOperator.Addition.Code);
            Assert.AreEqual((byte)0x20, DBNumberAssignmentOperator.Subtraction.Code);
            Assert.AreEqual((byte)0x30, DBNumberAssignmentOperator.Multiplication.Code);
            Assert.AreEqual((byte)0x40, DBNumberAssignmentOperator.Division.Code);
            Assert.AreEqual((byte)0x50, DBNumberAssignmentOperator.Modulo.Code);
            Assert.AreEqual((byte)0x60, DBNumberAssignmentOperator.LowerBound.Code);
            Assert.AreEqual((byte)0x70, DBNumberAssignmentOperator.UpperBound.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, DBNumberAssignmentOperator.Assign },
            new object[] { (byte)0x10, DBNumberAssignmentOperator.Addition },
            new object[] { (byte)0x20, DBNumberAssignmentOperator.Subtraction },
            new object[] { (byte)0x30, DBNumberAssignmentOperator.Multiplication },
            new object[] { (byte)0x40, DBNumberAssignmentOperator.Division },
            new object[] { (byte)0x50, DBNumberAssignmentOperator.Modulo },
            new object[] { (byte)0x60, DBNumberAssignmentOperator.LowerBound },
            new object[] { (byte)0x70, DBNumberAssignmentOperator.UpperBound },
        };

        /// <summary>
        ///     byte 値から DBNumberAssignmentOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, DBNumberAssignmentOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DBNumberAssignmentOperator.FromByte(code),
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
                execFunc: () => DBNumberAssignmentOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

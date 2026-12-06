using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class StringAssignmentOperatorTest : TestFixtureBase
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
            Assert.AreEqual("Assign", StringAssignmentOperator.Assign.Id);
            Assert.AreEqual("Addition", StringAssignmentOperator.Addition.Id);
            Assert.AreEqual("CopyFirstLine", StringAssignmentOperator.CopyFirstLine.Id);
            Assert.AreEqual("CutFirstLine", StringAssignmentOperator.CutFirstLine.Id);
            Assert.AreEqual("CutFirstCharacter", StringAssignmentOperator.CutFirstCharacter.Id);
            Assert.AreEqual("LoadFileContent", StringAssignmentOperator.LoadFileContent.Id);
            Assert.AreEqual("ExportToFile", StringAssignmentOperator.ExportToFile.Id);
            Assert.AreEqual("GetFileList", StringAssignmentOperator.GetFileList.Id);
            Assert.AreEqual("Remove", StringAssignmentOperator.Remove.Id);
            Assert.AreEqual("Replace", StringAssignmentOperator.Replace.Id);
            Assert.AreEqual("CutUp", StringAssignmentOperator.CutUp.Id);
            Assert.AreEqual("CutAfter", StringAssignmentOperator.CutAfter.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, StringAssignmentOperator.Assign.Code);
            Assert.AreEqual((byte)0x01, StringAssignmentOperator.Addition.Code);
            Assert.AreEqual((byte)0x02, StringAssignmentOperator.CopyFirstLine.Code);
            Assert.AreEqual((byte)0x03, StringAssignmentOperator.CutFirstLine.Code);
            Assert.AreEqual((byte)0x04, StringAssignmentOperator.CutFirstCharacter.Code);
            Assert.AreEqual((byte)0x05, StringAssignmentOperator.LoadFileContent.Code);
            Assert.AreEqual((byte)0x06, StringAssignmentOperator.ExportToFile.Code);
            Assert.AreEqual((byte)0x07, StringAssignmentOperator.GetFileList.Code);
            Assert.AreEqual((byte)0x08, StringAssignmentOperator.Remove.Code);
            Assert.AreEqual((byte)0x09, StringAssignmentOperator.Replace.Code);
            Assert.AreEqual((byte)0x0A, StringAssignmentOperator.CutUp.Code);
            Assert.AreEqual((byte)0x0B, StringAssignmentOperator.CutAfter.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, StringAssignmentOperator.Assign },
            new object[] { (byte)0x01, StringAssignmentOperator.Addition },
            new object[] { (byte)0x02, StringAssignmentOperator.CopyFirstLine },
            new object[] { (byte)0x03, StringAssignmentOperator.CutFirstLine },
            new object[] { (byte)0x04, StringAssignmentOperator.CutFirstCharacter },
            new object[] { (byte)0x05, StringAssignmentOperator.LoadFileContent },
            new object[] { (byte)0x06, StringAssignmentOperator.ExportToFile },
            new object[] { (byte)0x07, StringAssignmentOperator.GetFileList },
            new object[] { (byte)0x08, StringAssignmentOperator.Remove },
            new object[] { (byte)0x09, StringAssignmentOperator.Replace },
            new object[] { (byte)0x0A, StringAssignmentOperator.CutUp },
            new object[] { (byte)0x0B, StringAssignmentOperator.CutAfter },
        };

        /// <summary>
        ///     byte 値から StringAssignmentOperator インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, StringAssignmentOperator expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => StringAssignmentOperator.FromByte(code),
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
                execFunc: () => StringAssignmentOperator.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

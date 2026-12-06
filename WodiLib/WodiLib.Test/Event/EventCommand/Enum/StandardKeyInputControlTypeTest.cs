using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class StandardKeyInputControlTypeTest : TestFixtureBase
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
            Assert.AreEqual("OkMoveOkInput", StandardKeyInputControlType.OkMoveOkInput.Id);
            Assert.AreEqual("NgMoveOkInput", StandardKeyInputControlType.NgMoveOkInput.Id);
            Assert.AreEqual("NgMoveNgInput", StandardKeyInputControlType.NgMoveNgInput.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, StandardKeyInputControlType.OkMoveOkInput.Code);
            Assert.AreEqual((byte)0x01, StandardKeyInputControlType.NgMoveOkInput.Code);
            Assert.AreEqual((byte)0x02, StandardKeyInputControlType.NgMoveNgInput.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, StandardKeyInputControlType.OkMoveOkInput },
            new object[] { (byte)0x01, StandardKeyInputControlType.NgMoveOkInput },
            new object[] { (byte)0x02, StandardKeyInputControlType.NgMoveNgInput },
        };

        /// <summary>
        ///     Code 文字列から StandardKeyInputControlType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, StandardKeyInputControlType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => StandardKeyInputControlType.FromByte(code),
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
                execFunc: () => StandardKeyInputControlType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

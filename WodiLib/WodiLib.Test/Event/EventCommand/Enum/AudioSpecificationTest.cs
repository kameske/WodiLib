using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class AudioSpecificationTest : TestFixtureBase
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
            Assert.AreEqual("FileName", AudioSpecification.FileName.Id);
            Assert.AreEqual("SdbDirect", AudioSpecification.SdbDirect.Id);
            Assert.AreEqual("SdbRefer", AudioSpecification.SdbRefer.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x02, AudioSpecification.FileName.Code);
            Assert.AreEqual((byte)0x00, AudioSpecification.SdbDirect.Code);
            Assert.AreEqual((byte)0x01, AudioSpecification.SdbRefer.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x02, AudioSpecification.FileName },
            new object[] { (byte)0x00, AudioSpecification.SdbDirect },
            new object[] { (byte)0x01, AudioSpecification.SdbRefer },
        };

        /// <summary>
        ///     byte 値から AudioSpecification インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, AudioSpecification expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => AudioSpecification.FromByte(code),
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
                execFunc: () => AudioSpecification.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

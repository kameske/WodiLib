using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class PictureDrawTypeTest : TestFixtureBase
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
            Assert.AreEqual("Normal", PictureDrawType.Normal.Id);
            Assert.AreEqual("Add", PictureDrawType.Add.Id);
            Assert.AreEqual("Sub", PictureDrawType.Sub.Id);
            Assert.AreEqual("Multi", PictureDrawType.Multi.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, PictureDrawType.Normal.Code);
            Assert.AreEqual((byte)0x01, PictureDrawType.Add.Code);
            Assert.AreEqual((byte)0x02, PictureDrawType.Sub.Code);
            Assert.AreEqual((byte)0x03, PictureDrawType.Multi.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, PictureDrawType.Normal },
            new object[] { (byte)0x01, PictureDrawType.Add },
            new object[] { (byte)0x02, PictureDrawType.Sub },
            new object[] { (byte)0x03, PictureDrawType.Multi },
        };

        /// <summary>
        ///     コード値から PictureDrawType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, PictureDrawType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => PictureDrawType.FromByte(code),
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
                execFunc: () => PictureDrawType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

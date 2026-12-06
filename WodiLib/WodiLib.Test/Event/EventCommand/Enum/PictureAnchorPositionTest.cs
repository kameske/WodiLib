using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class PictureAnchorPositionTest : TestFixtureBase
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
            Assert.AreEqual("LeftUp", PictureAnchorPosition.LeftUp.Id);
            Assert.AreEqual("Center", PictureAnchorPosition.Center.Id);
            Assert.AreEqual("LeftDown", PictureAnchorPosition.LeftDown.Id);
            Assert.AreEqual("RightUp", PictureAnchorPosition.RightUp.Id);
            Assert.AreEqual("RightDown", PictureAnchorPosition.RightDown.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, PictureAnchorPosition.LeftUp.Code);
            Assert.AreEqual((byte)0x10, PictureAnchorPosition.Center.Code);
            Assert.AreEqual((byte)0x20, PictureAnchorPosition.LeftDown.Code);
            Assert.AreEqual((byte)0x30, PictureAnchorPosition.RightUp.Code);
            Assert.AreEqual((byte)0x40, PictureAnchorPosition.RightDown.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, PictureAnchorPosition.LeftUp },
            new object[] { (byte)0x10, PictureAnchorPosition.Center },
            new object[] { (byte)0x20, PictureAnchorPosition.LeftDown },
            new object[] { (byte)0x30, PictureAnchorPosition.RightUp },
            new object[] { (byte)0x40, PictureAnchorPosition.RightDown },
        };

        /// <summary>
        ///     byte 値から PictureAnchorPosition インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, PictureAnchorPosition expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => PictureAnchorPosition.FromByte(code),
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
                execFunc: () => PictureAnchorPosition.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

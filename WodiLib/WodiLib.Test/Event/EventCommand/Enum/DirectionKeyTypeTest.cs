using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class DirectionKeyTypeTest : TestFixtureBase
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
            Assert.AreEqual("NotAccept", DirectionKeyType.NotAccept.Id);
            Assert.AreEqual("FourDirections", DirectionKeyType.FourDirections.Id);
            Assert.AreEqual("EightDirections", DirectionKeyType.EightDirections.Id);
            Assert.AreEqual("Up", DirectionKeyType.Up.Id);
            Assert.AreEqual("Down", DirectionKeyType.Down.Id);
            Assert.AreEqual("Left", DirectionKeyType.Left.Id);
            Assert.AreEqual("Right", DirectionKeyType.Right.Id);
            Assert.AreEqual("UpDown", DirectionKeyType.UpDown.Id);
            Assert.AreEqual("LeftRight", DirectionKeyType.LeftRight.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x00, DirectionKeyType.NotAccept.Code);
            Assert.AreEqual((byte)0x01, DirectionKeyType.FourDirections.Code);
            Assert.AreEqual((byte)0x02, DirectionKeyType.EightDirections.Code);
            Assert.AreEqual((byte)0x03, DirectionKeyType.Up.Code);
            Assert.AreEqual((byte)0x04, DirectionKeyType.Down.Code);
            Assert.AreEqual((byte)0x05, DirectionKeyType.Left.Code);
            Assert.AreEqual((byte)0x06, DirectionKeyType.Right.Code);
            Assert.AreEqual((byte)0x07, DirectionKeyType.UpDown.Code);
            Assert.AreEqual((byte)0x08, DirectionKeyType.LeftRight.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, DirectionKeyType.NotAccept },
            new object[] { (byte)0x01, DirectionKeyType.FourDirections },
            new object[] { (byte)0x02, DirectionKeyType.EightDirections },
            new object[] { (byte)0x03, DirectionKeyType.Up },
            new object[] { (byte)0x04, DirectionKeyType.Down },
            new object[] { (byte)0x05, DirectionKeyType.Left },
            new object[] { (byte)0x06, DirectionKeyType.Right },
            new object[] { (byte)0x07, DirectionKeyType.UpDown },
            new object[] { (byte)0x08, DirectionKeyType.LeftRight },
        };

        /// <summary>
        ///     byte 値から DirectionKeyType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, DirectionKeyType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => DirectionKeyType.FromByte(code),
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
                execFunc: () => DirectionKeyType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

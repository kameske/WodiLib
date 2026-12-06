using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class NumberPlusPositionInfoTypeTest : TestFixtureBase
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
            Assert.AreEqual("EventId", NumberPlusPositionInfoType.EventId.Id);
            Assert.AreEqual("PassableTile", NumberPlusPositionInfoType.PassableTile.Id);
            Assert.AreEqual("PassableTileAndEvent", NumberPlusPositionInfoType.PassableTileAndEvent.Id);
            Assert.AreEqual("UppermostChipNumber", NumberPlusPositionInfoType.UppermostChipNumber.Id);
            Assert.AreEqual("Layer1ChipNumber", NumberPlusPositionInfoType.Layer1ChipNumber.Id);
            Assert.AreEqual("Layer2ChipNumber", NumberPlusPositionInfoType.Layer2ChipNumber.Id);
            Assert.AreEqual("Layer3ChipNumber", NumberPlusPositionInfoType.Layer3ChipNumber.Id);
            Assert.AreEqual("UppermostTileTag", NumberPlusPositionInfoType.UppermostTileTag.Id);
            Assert.AreEqual("Layer1TileTag", NumberPlusPositionInfoType.Layer1TileTag.Id);
            Assert.AreEqual("Layer2TileTag", NumberPlusPositionInfoType.Layer2TileTag.Id);
            Assert.AreEqual("Layer3TileTag", NumberPlusPositionInfoType.Layer3TileTag.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual((byte)0x01, NumberPlusPositionInfoType.EventId.Code);
            Assert.AreEqual((byte)0x02, NumberPlusPositionInfoType.PassableTile.Code);
            Assert.AreEqual((byte)0x03, NumberPlusPositionInfoType.PassableTileAndEvent.Code);
            Assert.AreEqual((byte)0x04, NumberPlusPositionInfoType.UppermostChipNumber.Code);
            Assert.AreEqual((byte)0x05, NumberPlusPositionInfoType.Layer1ChipNumber.Code);
            Assert.AreEqual((byte)0x06, NumberPlusPositionInfoType.Layer2ChipNumber.Code);
            Assert.AreEqual((byte)0x07, NumberPlusPositionInfoType.Layer3ChipNumber.Code);
            Assert.AreEqual((byte)0x00, NumberPlusPositionInfoType.UppermostTileTag.Code);
            Assert.AreEqual((byte)0x08, NumberPlusPositionInfoType.Layer1TileTag.Code);
            Assert.AreEqual((byte)0x09, NumberPlusPositionInfoType.Layer2TileTag.Code);
            Assert.AreEqual((byte)0x0A, NumberPlusPositionInfoType.Layer3TileTag.Code);
        }

        #endregion

        #region Methods

        #region FromByte

        private static readonly object[][] FromByteTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x01, NumberPlusPositionInfoType.EventId },
            new object[] { (byte)0x02, NumberPlusPositionInfoType.PassableTile },
            new object[] { (byte)0x03, NumberPlusPositionInfoType.PassableTileAndEvent },
            new object[] { (byte)0x04, NumberPlusPositionInfoType.UppermostChipNumber },
            new object[] { (byte)0x05, NumberPlusPositionInfoType.Layer1ChipNumber },
            new object[] { (byte)0x06, NumberPlusPositionInfoType.Layer2ChipNumber },
            new object[] { (byte)0x07, NumberPlusPositionInfoType.Layer3ChipNumber },
            new object[] { (byte)0x00, NumberPlusPositionInfoType.UppermostTileTag },
            new object[] { (byte)0x08, NumberPlusPositionInfoType.Layer1TileTag },
            new object[] { (byte)0x09, NumberPlusPositionInfoType.Layer2TileTag },
            new object[] { (byte)0x0A, NumberPlusPositionInfoType.Layer3TileTag },
        };

        /// <summary>
        ///     byte 値から NumberPlusPositionInfoType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromByteTest_Success_TestCaseSource))]
        public static void FromByteTest_Success(byte code, NumberPlusPositionInfoType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NumberPlusPositionInfoType.FromByte(code),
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
                execFunc: () => NumberPlusPositionInfoType.FromByte(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

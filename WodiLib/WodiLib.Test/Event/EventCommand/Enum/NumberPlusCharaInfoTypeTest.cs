using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class NumberPlusCharaInfoTypeTest : TestFixtureBase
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
            Assert.AreEqual("XPositionStandard", NumberPlusCharaInfoType.XPositionStandard.Id);
            Assert.AreEqual("YPositionStandard", NumberPlusCharaInfoType.YPositionStandard.Id);
            Assert.AreEqual("XPositionPrecise", NumberPlusCharaInfoType.XPositionPrecise.Id);
            Assert.AreEqual("YPositionPrecise", NumberPlusCharaInfoType.YPositionPrecise.Id);
            Assert.AreEqual("Elevation", NumberPlusCharaInfoType.Elevation.Id);
            Assert.AreEqual("Direction", NumberPlusCharaInfoType.Direction.Id);
            Assert.AreEqual("ScreenX", NumberPlusCharaInfoType.ScreenX.Id);
            Assert.AreEqual("ScreenY", NumberPlusCharaInfoType.ScreenY.Id);
            Assert.AreEqual("ShadowGraphic", NumberPlusCharaInfoType.ShadowGraphic.Id);
            Assert.AreEqual("CurrentLocationTileTag", NumberPlusCharaInfoType.CurrentLocationTileTag.Id);
            Assert.AreEqual("EventId", NumberPlusCharaInfoType.EventId.Id);
            Assert.AreEqual("IsOnScreen", NumberPlusCharaInfoType.IsOnScreen.Id);
            Assert.AreEqual("ActivePage", NumberPlusCharaInfoType.ActivePage.Id);
            Assert.AreEqual("RunCondition", NumberPlusCharaInfoType.RunCondition.Id);
            Assert.AreEqual("RangeExtendX", NumberPlusCharaInfoType.RangeExtendX.Id);
            Assert.AreEqual("RangeExtendY", NumberPlusCharaInfoType.RangeExtendY.Id);
            Assert.AreEqual("AnimationPattern", NumberPlusCharaInfoType.AnimationPattern.Id);
            Assert.AreEqual("IsMoving", NumberPlusCharaInfoType.IsMoving.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0, NumberPlusCharaInfoType.XPositionStandard.Code);
            Assert.AreEqual(1, NumberPlusCharaInfoType.YPositionStandard.Code);
            Assert.AreEqual(2, NumberPlusCharaInfoType.XPositionPrecise.Code);
            Assert.AreEqual(3, NumberPlusCharaInfoType.YPositionPrecise.Code);
            Assert.AreEqual(4, NumberPlusCharaInfoType.Elevation.Code);
            Assert.AreEqual(5, NumberPlusCharaInfoType.Direction.Code);
            Assert.AreEqual(6, NumberPlusCharaInfoType.ScreenX.Code);
            Assert.AreEqual(7, NumberPlusCharaInfoType.ScreenY.Code);
            Assert.AreEqual(8, NumberPlusCharaInfoType.ShadowGraphic.Code);
            Assert.AreEqual(9, NumberPlusCharaInfoType.CurrentLocationTileTag.Code);
            Assert.AreEqual(10, NumberPlusCharaInfoType.EventId.Code);
            Assert.AreEqual(11, NumberPlusCharaInfoType.IsOnScreen.Code);
            Assert.AreEqual(12, NumberPlusCharaInfoType.ActivePage.Code);
            Assert.AreEqual(13, NumberPlusCharaInfoType.RunCondition.Code);
            Assert.AreEqual(14, NumberPlusCharaInfoType.RangeExtendX.Code);
            Assert.AreEqual(15, NumberPlusCharaInfoType.RangeExtendY.Code);
            Assert.AreEqual(16, NumberPlusCharaInfoType.AnimationPattern.Code);
            Assert.AreEqual(17, NumberPlusCharaInfoType.IsMoving.Code);
        }

        #endregion

        #region Methods

        #region FromCode

        private static readonly object[][] FromCodeTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { 0, NumberPlusCharaInfoType.XPositionStandard },
            new object[] { 1, NumberPlusCharaInfoType.YPositionStandard },
            new object[] { 2, NumberPlusCharaInfoType.XPositionPrecise },
            new object[] { 3, NumberPlusCharaInfoType.YPositionPrecise },
            new object[] { 4, NumberPlusCharaInfoType.Elevation },
            new object[] { 5, NumberPlusCharaInfoType.Direction },
            new object[] { 6, NumberPlusCharaInfoType.ScreenX },
            new object[] { 7, NumberPlusCharaInfoType.ScreenY },
            new object[] { 8, NumberPlusCharaInfoType.ShadowGraphic },
            new object[] { 9, NumberPlusCharaInfoType.CurrentLocationTileTag },
            new object[] { 10, NumberPlusCharaInfoType.EventId },
            new object[] { 11, NumberPlusCharaInfoType.IsOnScreen },
            new object[] { 12, NumberPlusCharaInfoType.ActivePage },
            new object[] { 13, NumberPlusCharaInfoType.RunCondition },
            new object[] { 14, NumberPlusCharaInfoType.RangeExtendX },
            new object[] { 15, NumberPlusCharaInfoType.RangeExtendY },
            new object[] { 16, NumberPlusCharaInfoType.AnimationPattern },
            new object[] { 17, NumberPlusCharaInfoType.IsMoving },
        };

        /// <summary>
        ///     Code 値から NumberPlusCharaInfoType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromCodeTest_Success_TestCaseSource))]
        public static void FromCodeTest_Success(int code, NumberPlusCharaInfoType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NumberPlusCharaInfoType.FromCode(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 code が定義されていない値の場合、ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [Test]
        public static void FromCodeTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => NumberPlusCharaInfoType.FromCode(-1),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

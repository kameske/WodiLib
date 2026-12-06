using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class NumberPlusPictureInfoTypeTest : TestFixtureBase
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
            Assert.AreEqual("PositionX", NumberPlusPictureInfoType.PositionX.Id);
            Assert.AreEqual("PositionY", NumberPlusPictureInfoType.PositionY.Id);
            Assert.AreEqual("ImageSizeWidth", NumberPlusPictureInfoType.ImageSizeWidth.Id);
            Assert.AreEqual("ImageSizeHeight", NumberPlusPictureInfoType.ImageSizeHeight.Id);
            Assert.AreEqual("PatternNumber", NumberPlusPictureInfoType.PatternNumber.Id);
            Assert.AreEqual("Opacity", NumberPlusPictureInfoType.Opacity.Id);
            Assert.AreEqual("Angle", NumberPlusPictureInfoType.Angle.Id);
            Assert.AreEqual("Zoom", NumberPlusPictureInfoType.Zoom.Id);
            Assert.AreEqual("ZoomWidth", NumberPlusPictureInfoType.ZoomWidth.Id);
            Assert.AreEqual("ZoomHeight", NumberPlusPictureInfoType.ZoomHeight.Id);
            Assert.AreEqual("IsMouseCursorHover", NumberPlusPictureInfoType.IsMouseCursorHover.Id);
            Assert.AreEqual("IsUsePicture", NumberPlusPictureInfoType.IsUsePicture.Id);
            Assert.AreEqual("IsDoneStringDisplaying", NumberPlusPictureInfoType.IsDoneStringDisplaying.Id);
            Assert.AreEqual("FreeModeLeftUpX", NumberPlusPictureInfoType.FreeModeLeftUpX.Id);
            Assert.AreEqual("FreeModeLeftUpY", NumberPlusPictureInfoType.FreeModeLeftUpY.Id);
            Assert.AreEqual("FreeModeRightUpX", NumberPlusPictureInfoType.FreeModeRightUpX.Id);
            Assert.AreEqual("FreeModeRightUpY", NumberPlusPictureInfoType.FreeModeRightUpY.Id);
            Assert.AreEqual("FreeModeLeftDownX", NumberPlusPictureInfoType.FreeModeLeftDownX.Id);
            Assert.AreEqual("FreeModeLeftDownY", NumberPlusPictureInfoType.FreeModeLeftDownY.Id);
            Assert.AreEqual("FreeModeRightDownX", NumberPlusPictureInfoType.FreeModeRightDownX.Id);
            Assert.AreEqual("FreeModeRightDownY", NumberPlusPictureInfoType.FreeModeRightDownY.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0, NumberPlusPictureInfoType.PositionX.Code);
            Assert.AreEqual(1, NumberPlusPictureInfoType.PositionY.Code);
            Assert.AreEqual(2, NumberPlusPictureInfoType.ImageSizeWidth.Code);
            Assert.AreEqual(3, NumberPlusPictureInfoType.ImageSizeHeight.Code);
            Assert.AreEqual(4, NumberPlusPictureInfoType.PatternNumber.Code);
            Assert.AreEqual(5, NumberPlusPictureInfoType.Opacity.Code);
            Assert.AreEqual(6, NumberPlusPictureInfoType.Angle.Code);
            Assert.AreEqual(7, NumberPlusPictureInfoType.Zoom.Code);
            Assert.AreEqual(11, NumberPlusPictureInfoType.ZoomWidth.Code);
            Assert.AreEqual(12, NumberPlusPictureInfoType.ZoomHeight.Code);
            Assert.AreEqual(8, NumberPlusPictureInfoType.IsMouseCursorHover.Code);
            Assert.AreEqual(9, NumberPlusPictureInfoType.IsUsePicture.Code);
            Assert.AreEqual(10, NumberPlusPictureInfoType.IsDoneStringDisplaying.Code);
            Assert.AreEqual(13, NumberPlusPictureInfoType.FreeModeLeftUpX.Code);
            Assert.AreEqual(14, NumberPlusPictureInfoType.FreeModeLeftUpY.Code);
            Assert.AreEqual(15, NumberPlusPictureInfoType.FreeModeRightUpX.Code);
            Assert.AreEqual(16, NumberPlusPictureInfoType.FreeModeRightUpY.Code);
            Assert.AreEqual(17, NumberPlusPictureInfoType.FreeModeLeftDownX.Code);
            Assert.AreEqual(18, NumberPlusPictureInfoType.FreeModeLeftDownY.Code);
            Assert.AreEqual(19, NumberPlusPictureInfoType.FreeModeRightDownX.Code);
            Assert.AreEqual(20, NumberPlusPictureInfoType.FreeModeRightDownY.Code);
        }

        #endregion

        #region Methods

        #region FromValue

        private static readonly object[][] FromValueTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { 0, NumberPlusPictureInfoType.PositionX },
            new object[] { 1, NumberPlusPictureInfoType.PositionY },
            new object[] { 2, NumberPlusPictureInfoType.ImageSizeWidth },
            new object[] { 3, NumberPlusPictureInfoType.ImageSizeHeight },
            new object[] { 4, NumberPlusPictureInfoType.PatternNumber },
            new object[] { 5, NumberPlusPictureInfoType.Opacity },
            new object[] { 6, NumberPlusPictureInfoType.Angle },
            new object[] { 7, NumberPlusPictureInfoType.Zoom },
            new object[] { 11, NumberPlusPictureInfoType.ZoomWidth },
            new object[] { 12, NumberPlusPictureInfoType.ZoomHeight },
            new object[] { 8, NumberPlusPictureInfoType.IsMouseCursorHover },
            new object[] { 9, NumberPlusPictureInfoType.IsUsePicture },
            new object[] { 10, NumberPlusPictureInfoType.IsDoneStringDisplaying },
            new object[] { 13, NumberPlusPictureInfoType.FreeModeLeftUpX },
            new object[] { 14, NumberPlusPictureInfoType.FreeModeLeftUpY },
            new object[] { 15, NumberPlusPictureInfoType.FreeModeRightUpX },
            new object[] { 16, NumberPlusPictureInfoType.FreeModeRightUpY },
            new object[] { 17, NumberPlusPictureInfoType.FreeModeLeftDownX },
            new object[] { 18, NumberPlusPictureInfoType.FreeModeLeftDownY },
            new object[] { 19, NumberPlusPictureInfoType.FreeModeRightDownX },
            new object[] { 20, NumberPlusPictureInfoType.FreeModeRightDownY },
        };

        /// <summary>
        ///     Code 値から NumberPlusPictureInfoType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromValueTest_Success_TestCaseSource))]
        public static void FromValueTest_Success(int code, NumberPlusPictureInfoType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NumberPlusPictureInfoType.FromValue(code),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        /// <summary>
        ///     引数 code が定義されていない値の場合、ArgumentOutOfRangeException が発生すること。
        /// </summary>
        [Test]
        public static void FromValueTest_Failure_ArgumentInappropriate()
        {
            staticFunctionTestHelper.StaticFuncFailure(
                execFunc: () => NumberPlusPictureInfoType.FromValue(-1),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

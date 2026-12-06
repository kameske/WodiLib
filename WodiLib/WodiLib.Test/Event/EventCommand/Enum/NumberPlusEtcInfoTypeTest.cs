using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class NumberPlusEtcInfoTypeTest : TestFixtureBase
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
            Assert.AreEqual("CurrentMapId", NumberPlusEtcInfoType.CurrentMapId.Id);
            Assert.AreEqual("PlayingBgmNumber", NumberPlusEtcInfoType.PlayingBgmNumber.Id);
            Assert.AreEqual("PlayingBgsNumber", NumberPlusEtcInfoType.PlayingBgsNumber.Id);
            Assert.AreEqual("BgmPosition", NumberPlusEtcInfoType.BgmPosition.Id);
            Assert.AreEqual("BgsPosition", NumberPlusEtcInfoType.BgsPosition.Id);
            Assert.AreEqual("CurrentBgmLength", NumberPlusEtcInfoType.CurrentBgmLength.Id);
            Assert.AreEqual("CurrentBgsLength", NumberPlusEtcInfoType.CurrentBgsLength.Id);
            Assert.AreEqual("MouseX", NumberPlusEtcInfoType.MouseX.Id);
            Assert.AreEqual("MouseY", NumberPlusEtcInfoType.MouseY.Id);
            Assert.AreEqual("MouseLeftClick", NumberPlusEtcInfoType.MouseLeftClick.Id);
            Assert.AreEqual("MouseRightClick", NumberPlusEtcInfoType.MouseRightClick.Id);
            Assert.AreEqual("MouseCenterClick", NumberPlusEtcInfoType.MouseCenterClick.Id);
            Assert.AreEqual("MouseWheelDelta", NumberPlusEtcInfoType.MouseWheelDelta.Id);
            Assert.AreEqual("MouseXDelta", NumberPlusEtcInfoType.MouseXDelta.Id);
            Assert.AreEqual("MouseYDelta", NumberPlusEtcInfoType.MouseYDelta.Id);
            Assert.AreEqual("EventIdAtMousePosition", NumberPlusEtcInfoType.EventIdAtMousePosition.Id);
            Assert.AreEqual("MapWidth", NumberPlusEtcInfoType.MapWidth.Id);
            Assert.AreEqual("MapHeight", NumberPlusEtcInfoType.MapHeight.Id);
            Assert.AreEqual("ThisMapEventId", NumberPlusEtcInfoType.ThisMapEventId.Id);
            Assert.AreEqual("ThisCommonEventId", NumberPlusEtcInfoType.ThisCommonEventId.Id);
            Assert.AreEqual("ActiveEventId", NumberPlusEtcInfoType.ActiveEventId.Id);
            Assert.AreEqual("ActiveEventLine", NumberPlusEtcInfoType.ActiveEventLine.Id);
            Assert.AreEqual("ConsumedMemory", NumberPlusEtcInfoType.ConsumedMemory.Id);
            Assert.AreEqual("RemainingPhysicalMemory", NumberPlusEtcInfoType.RemainingPhysicalMemory.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0, NumberPlusEtcInfoType.CurrentMapId.Code);
            Assert.AreEqual(1, NumberPlusEtcInfoType.PlayingBgmNumber.Code);
            Assert.AreEqual(2, NumberPlusEtcInfoType.PlayingBgsNumber.Code);
            Assert.AreEqual(3, NumberPlusEtcInfoType.BgmPosition.Code);
            Assert.AreEqual(4, NumberPlusEtcInfoType.BgsPosition.Code);
            Assert.AreEqual(5, NumberPlusEtcInfoType.CurrentBgmLength.Code);
            Assert.AreEqual(6, NumberPlusEtcInfoType.CurrentBgsLength.Code);
            Assert.AreEqual(20, NumberPlusEtcInfoType.MouseX.Code);
            Assert.AreEqual(21, NumberPlusEtcInfoType.MouseY.Code);
            Assert.AreEqual(7, NumberPlusEtcInfoType.MouseLeftClick.Code);
            Assert.AreEqual(8, NumberPlusEtcInfoType.MouseRightClick.Code);
            Assert.AreEqual(9, NumberPlusEtcInfoType.MouseCenterClick.Code);
            Assert.AreEqual(10, NumberPlusEtcInfoType.MouseWheelDelta.Code);
            Assert.AreEqual(11, NumberPlusEtcInfoType.MouseXDelta.Code);
            Assert.AreEqual(12, NumberPlusEtcInfoType.MouseYDelta.Code);
            Assert.AreEqual(13, NumberPlusEtcInfoType.EventIdAtMousePosition.Code);
            Assert.AreEqual(15, NumberPlusEtcInfoType.MapWidth.Code);
            Assert.AreEqual(16, NumberPlusEtcInfoType.MapHeight.Code);
            Assert.AreEqual(14, NumberPlusEtcInfoType.ThisMapEventId.Code);
            Assert.AreEqual(17, NumberPlusEtcInfoType.ThisCommonEventId.Code);
            Assert.AreEqual(18, NumberPlusEtcInfoType.ActiveEventId.Code);
            Assert.AreEqual(19, NumberPlusEtcInfoType.ActiveEventLine.Code);
            Assert.AreEqual(22, NumberPlusEtcInfoType.ConsumedMemory.Code);
            Assert.AreEqual(23, NumberPlusEtcInfoType.RemainingPhysicalMemory.Code);
        }

        #endregion

        #region Methods

        #region FromCode

        private static readonly object[][] FromCodeTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { 0, NumberPlusEtcInfoType.CurrentMapId },
            new object[] { 1, NumberPlusEtcInfoType.PlayingBgmNumber },
            new object[] { 2, NumberPlusEtcInfoType.PlayingBgsNumber },
            new object[] { 3, NumberPlusEtcInfoType.BgmPosition },
            new object[] { 4, NumberPlusEtcInfoType.BgsPosition },
            new object[] { 5, NumberPlusEtcInfoType.CurrentBgmLength },
            new object[] { 6, NumberPlusEtcInfoType.CurrentBgsLength },
            new object[] { 20, NumberPlusEtcInfoType.MouseX },
            new object[] { 21, NumberPlusEtcInfoType.MouseY },
            new object[] { 7, NumberPlusEtcInfoType.MouseLeftClick },
            new object[] { 8, NumberPlusEtcInfoType.MouseRightClick },
            new object[] { 9, NumberPlusEtcInfoType.MouseCenterClick },
            new object[] { 10, NumberPlusEtcInfoType.MouseWheelDelta },
            new object[] { 11, NumberPlusEtcInfoType.MouseXDelta },
            new object[] { 12, NumberPlusEtcInfoType.MouseYDelta },
            new object[] { 13, NumberPlusEtcInfoType.EventIdAtMousePosition },
            new object[] { 15, NumberPlusEtcInfoType.MapWidth },
            new object[] { 16, NumberPlusEtcInfoType.MapHeight },
            new object[] { 14, NumberPlusEtcInfoType.ThisMapEventId },
            new object[] { 17, NumberPlusEtcInfoType.ThisCommonEventId },
            new object[] { 18, NumberPlusEtcInfoType.ActiveEventId },
            new object[] { 19, NumberPlusEtcInfoType.ActiveEventLine },
            new object[] { 22, NumberPlusEtcInfoType.ConsumedMemory },
            new object[] { 23, NumberPlusEtcInfoType.RemainingPhysicalMemory },
        };

        /// <summary>
        ///     Code 値から NumberPlusEtcInfoType インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromCodeTest_Success_TestCaseSource))]
        public static void FromCodeTest_Success(int code, NumberPlusEtcInfoType expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NumberPlusEtcInfoType.FromCode(code),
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
                execFunc: () => NumberPlusEtcInfoType.FromCode(-1),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

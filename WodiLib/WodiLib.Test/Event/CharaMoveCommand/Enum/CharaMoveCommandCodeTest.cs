using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Enum
{
    [TestFixture]
    public class CharaMoveCommandCodeTest : TestFixtureBase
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
            Assert.AreEqual("MoveDown", CharaMoveCommandCode.MoveDown.Id);
            Assert.AreEqual("MoveLeft", CharaMoveCommandCode.MoveLeft.Id);
            Assert.AreEqual("MoveRight", CharaMoveCommandCode.MoveRight.Id);
            Assert.AreEqual("MoveUp", CharaMoveCommandCode.MoveUp.Id);
            Assert.AreEqual("MoveLeftDown", CharaMoveCommandCode.MoveLeftDown.Id);
            Assert.AreEqual("MoveRightDown", CharaMoveCommandCode.MoveRightDown.Id);
            Assert.AreEqual("MoveLeftUp", CharaMoveCommandCode.MoveLeftUp.Id);
            Assert.AreEqual("MoveRightUp", CharaMoveCommandCode.MoveRightUp.Id);
            Assert.AreEqual("MoveRandom", CharaMoveCommandCode.MoveRandom.Id);
            Assert.AreEqual("MoveTowardHero", CharaMoveCommandCode.MoveTowardHero.Id);
            Assert.AreEqual("MoveAwayFromHero", CharaMoveCommandCode.MoveAwayFromHero.Id);
            Assert.AreEqual("StepForward", CharaMoveCommandCode.StepForward.Id);
            Assert.AreEqual("StepBackward", CharaMoveCommandCode.StepBackward.Id);
            Assert.AreEqual("Jump", CharaMoveCommandCode.Jump.Id);
            Assert.AreEqual("ApproachEvent", CharaMoveCommandCode.ApproachEvent.Id);
            Assert.AreEqual("ApproachPosition", CharaMoveCommandCode.ApproachPosition.Id);
            Assert.AreEqual("LookDown", CharaMoveCommandCode.LookDown.Id);
            Assert.AreEqual("LookLeft", CharaMoveCommandCode.LookLeft.Id);
            Assert.AreEqual("LookRight", CharaMoveCommandCode.LookRight.Id);
            Assert.AreEqual("LookUp", CharaMoveCommandCode.LookUp.Id);
            Assert.AreEqual("LookLeftDown", CharaMoveCommandCode.LookLeftDown.Id);
            Assert.AreEqual("LookRightDown", CharaMoveCommandCode.LookRightDown.Id);
            Assert.AreEqual("LookLeftUp", CharaMoveCommandCode.LookLeftUp.Id);
            Assert.AreEqual("LookRightUp", CharaMoveCommandCode.LookRightUp.Id);
            Assert.AreEqual("TurnRight", CharaMoveCommandCode.TurnRight.Id);
            Assert.AreEqual("TurnLeft", CharaMoveCommandCode.TurnLeft.Id);
            Assert.AreEqual("TurnLorR", CharaMoveCommandCode.TurnLorR.Id);
            Assert.AreEqual("TurnRandom", CharaMoveCommandCode.TurnRandom.Id);
            Assert.AreEqual("TurnRound", CharaMoveCommandCode.TurnRound.Id);
            Assert.AreEqual("TurnTail", CharaMoveCommandCode.TurnTail.Id);
            Assert.AreEqual("SubstituteValue", CharaMoveCommandCode.SubstituteValue.Id);
            Assert.AreEqual("AddValue", CharaMoveCommandCode.AddValue.Id);
            Assert.AreEqual("SetMoveSpeed", CharaMoveCommandCode.SetMoveSpeed.Id);
            Assert.AreEqual("SetMoveFrequency", CharaMoveCommandCode.SetMoveFrequency.Id);
            Assert.AreEqual("SetAnimateSpeed", CharaMoveCommandCode.SetAnimateSpeed.Id);
            Assert.AreEqual("SetStepHalf", CharaMoveCommandCode.SetStepHalf.Id);
            Assert.AreEqual("SetStepFull", CharaMoveCommandCode.SetStepFull.Id);
            Assert.AreEqual("ChangePatternFirst", CharaMoveCommandCode.ChangePatternFirst.Id);
            Assert.AreEqual("ChangePatternSecond", CharaMoveCommandCode.ChangePatternSecond.Id);
            Assert.AreEqual("ChangePatternThird", CharaMoveCommandCode.ChangePatternThird.Id);
            Assert.AreEqual("ChangePatternFourth", CharaMoveCommandCode.ChangePatternFourth.Id);
            Assert.AreEqual("ChangePatternFifth", CharaMoveCommandCode.ChangePatternFifth.Id);
            Assert.AreEqual("ValidReadinessAnimation", CharaMoveCommandCode.ValidReadinessAnimation.Id);
            Assert.AreEqual("InvalidReadinessAnimation", CharaMoveCommandCode.InvalidReadinessAnimation.Id);
            Assert.AreEqual("ValidMoveAnimation", CharaMoveCommandCode.ValidMoveAnimation.Id);
            Assert.AreEqual("InvalidMoveAnimation", CharaMoveCommandCode.InvalidMoveAnimation.Id);
            Assert.AreEqual("ValidFixDirection", CharaMoveCommandCode.ValidFixDirection.Id);
            Assert.AreEqual("InvalidFixDirection", CharaMoveCommandCode.InvalidFixDirection.Id);
            Assert.AreEqual("ValidSnake", CharaMoveCommandCode.ValidSnake.Id);
            Assert.AreEqual("InvalidSnake", CharaMoveCommandCode.InvalidSnake.Id);
            Assert.AreEqual("ValidDrawForefront", CharaMoveCommandCode.ValidDrawForefront.Id);
            Assert.AreEqual("InvalidDrawForefront", CharaMoveCommandCode.InvalidDrawForefront.Id);
            Assert.AreEqual("ChangeGraphic", CharaMoveCommandCode.ChangeGraphic.Id);
            Assert.AreEqual("ChangePenetration", CharaMoveCommandCode.ChangePenetration.Id);
            Assert.AreEqual("ChangeHeight", CharaMoveCommandCode.ChangeHeight.Id);
            Assert.AreEqual("PlaySE", CharaMoveCommandCode.PlaySE.Id);
            Assert.AreEqual("Wait", CharaMoveCommandCode.Wait.Id);
        }

        /// <summary>
        ///     Code が正しく取得できること。
        /// </summary>
        [Test]
        public static void ConstValueTest_Code()
        {
            Assert.AreEqual(0x00, CharaMoveCommandCode.MoveDown.Code);
            Assert.AreEqual(0x01, CharaMoveCommandCode.MoveLeft.Code);
            Assert.AreEqual(0x02, CharaMoveCommandCode.MoveRight.Code);
            Assert.AreEqual(0x03, CharaMoveCommandCode.MoveUp.Code);
            Assert.AreEqual(0x04, CharaMoveCommandCode.MoveLeftDown.Code);
            Assert.AreEqual(0x05, CharaMoveCommandCode.MoveRightDown.Code);
            Assert.AreEqual(0x06, CharaMoveCommandCode.MoveLeftUp.Code);
            Assert.AreEqual(0x07, CharaMoveCommandCode.MoveRightUp.Code);
            Assert.AreEqual(0x10, CharaMoveCommandCode.MoveRandom.Code);
            Assert.AreEqual(0x11, CharaMoveCommandCode.MoveTowardHero.Code);
            Assert.AreEqual(0x12, CharaMoveCommandCode.MoveAwayFromHero.Code);
            Assert.AreEqual(0x13, CharaMoveCommandCode.StepForward.Code);
            Assert.AreEqual(0x14, CharaMoveCommandCode.StepBackward.Code);
            Assert.AreEqual(0x15, CharaMoveCommandCode.Jump.Code);
            Assert.AreEqual(0x35, CharaMoveCommandCode.ApproachEvent.Code);
            Assert.AreEqual(0x36, CharaMoveCommandCode.ApproachPosition.Code);
            Assert.AreEqual(0x08, CharaMoveCommandCode.LookDown.Code);
            Assert.AreEqual(0x09, CharaMoveCommandCode.LookLeft.Code);
            Assert.AreEqual(0x0A, CharaMoveCommandCode.LookRight.Code);
            Assert.AreEqual(0x0B, CharaMoveCommandCode.LookUp.Code);
            Assert.AreEqual(0x0C, CharaMoveCommandCode.LookLeftDown.Code);
            Assert.AreEqual(0x0D, CharaMoveCommandCode.LookRightDown.Code);
            Assert.AreEqual(0x0E, CharaMoveCommandCode.LookLeftUp.Code);
            Assert.AreEqual(0x0F, CharaMoveCommandCode.LookRightUp.Code);
            Assert.AreEqual(0x16, CharaMoveCommandCode.TurnRight.Code);
            Assert.AreEqual(0x17, CharaMoveCommandCode.TurnLeft.Code);
            Assert.AreEqual(0x18, CharaMoveCommandCode.TurnLorR.Code);
            Assert.AreEqual(0x19, CharaMoveCommandCode.TurnRandom.Code);
            Assert.AreEqual(0x1A, CharaMoveCommandCode.TurnRound.Code);
            Assert.AreEqual(0x1B, CharaMoveCommandCode.TurnTail.Code);
            Assert.AreEqual(0x1C, CharaMoveCommandCode.SubstituteValue.Code);
            Assert.AreEqual(0x37, CharaMoveCommandCode.AddValue.Code);
            Assert.AreEqual(0x1D, CharaMoveCommandCode.SetMoveSpeed.Code);
            Assert.AreEqual(0x1E, CharaMoveCommandCode.SetMoveFrequency.Code);
            Assert.AreEqual(0x1F, CharaMoveCommandCode.SetAnimateSpeed.Code);
            Assert.AreEqual(0x30, CharaMoveCommandCode.SetStepHalf.Code);
            Assert.AreEqual(0x31, CharaMoveCommandCode.SetStepFull.Code);
            Assert.AreEqual(0x32, CharaMoveCommandCode.ChangePatternFirst.Code);
            Assert.AreEqual(0x33, CharaMoveCommandCode.ChangePatternSecond.Code);
            Assert.AreEqual(0x34, CharaMoveCommandCode.ChangePatternThird.Code);
            Assert.AreEqual(0x38, CharaMoveCommandCode.ChangePatternFourth.Code);
            Assert.AreEqual(0x39, CharaMoveCommandCode.ChangePatternFifth.Code);
            Assert.AreEqual(0x20, CharaMoveCommandCode.ValidReadinessAnimation.Code);
            Assert.AreEqual(0x21, CharaMoveCommandCode.InvalidReadinessAnimation.Code);
            Assert.AreEqual(0x22, CharaMoveCommandCode.ValidMoveAnimation.Code);
            Assert.AreEqual(0x23, CharaMoveCommandCode.InvalidMoveAnimation.Code);
            Assert.AreEqual(0x24, CharaMoveCommandCode.ValidFixDirection.Code);
            Assert.AreEqual(0x25, CharaMoveCommandCode.InvalidFixDirection.Code);
            Assert.AreEqual(0x26, CharaMoveCommandCode.ValidSnake.Code);
            Assert.AreEqual(0x27, CharaMoveCommandCode.InvalidSnake.Code);
            Assert.AreEqual(0x28, CharaMoveCommandCode.ValidDrawForefront.Code);
            Assert.AreEqual(0x29, CharaMoveCommandCode.InvalidDrawForefront.Code);
            Assert.AreEqual(0x2C, CharaMoveCommandCode.ChangeGraphic.Code);
            Assert.AreEqual(0x2D, CharaMoveCommandCode.ChangePenetration.Code);
            Assert.AreEqual(0x3A, CharaMoveCommandCode.ChangeHeight.Code);
            Assert.AreEqual(0x2E, CharaMoveCommandCode.PlaySE.Code);
            Assert.AreEqual(0x2F, CharaMoveCommandCode.Wait.Code);
        }

        #endregion

        #region Methods

        #region FromCode

        private static readonly object[][] FromCodeTest_Success_TestCaseSource =
        {
            // [code, expected]
            new object[] { (byte)0x00, CharaMoveCommandCode.MoveDown },
            new object[] { (byte)0x01, CharaMoveCommandCode.MoveLeft },
            new object[] { (byte)0x02, CharaMoveCommandCode.MoveRight },
            new object[] { (byte)0x03, CharaMoveCommandCode.MoveUp },
            new object[] { (byte)0x04, CharaMoveCommandCode.MoveLeftDown },
            new object[] { (byte)0x05, CharaMoveCommandCode.MoveRightDown },
            new object[] { (byte)0x06, CharaMoveCommandCode.MoveLeftUp },
            new object[] { (byte)0x07, CharaMoveCommandCode.MoveRightUp },
            new object[] { (byte)0x10, CharaMoveCommandCode.MoveRandom },
            new object[] { (byte)0x11, CharaMoveCommandCode.MoveTowardHero },
            new object[] { (byte)0x12, CharaMoveCommandCode.MoveAwayFromHero },
            new object[] { (byte)0x13, CharaMoveCommandCode.StepForward },
            new object[] { (byte)0x14, CharaMoveCommandCode.StepBackward },
            new object[] { (byte)0x15, CharaMoveCommandCode.Jump },
            new object[] { (byte)0x35, CharaMoveCommandCode.ApproachEvent },
            new object[] { (byte)0x36, CharaMoveCommandCode.ApproachPosition },
            new object[] { (byte)0x08, CharaMoveCommandCode.LookDown },
            new object[] { (byte)0x09, CharaMoveCommandCode.LookLeft },
            new object[] { (byte)0x0A, CharaMoveCommandCode.LookRight },
            new object[] { (byte)0x0B, CharaMoveCommandCode.LookUp },
            new object[] { (byte)0x0C, CharaMoveCommandCode.LookLeftDown },
            new object[] { (byte)0x0D, CharaMoveCommandCode.LookRightDown },
            new object[] { (byte)0x0E, CharaMoveCommandCode.LookLeftUp },
            new object[] { (byte)0x0F, CharaMoveCommandCode.LookRightUp },
            new object[] { (byte)0x16, CharaMoveCommandCode.TurnRight },
            new object[] { (byte)0x17, CharaMoveCommandCode.TurnLeft },
            new object[] { (byte)0x18, CharaMoveCommandCode.TurnLorR },
            new object[] { (byte)0x19, CharaMoveCommandCode.TurnRandom },
            new object[] { (byte)0x1A, CharaMoveCommandCode.TurnRound },
            new object[] { (byte)0x1B, CharaMoveCommandCode.TurnTail },
            new object[] { (byte)0x1C, CharaMoveCommandCode.SubstituteValue },
            new object[] { (byte)0x37, CharaMoveCommandCode.AddValue },
            new object[] { (byte)0x1D, CharaMoveCommandCode.SetMoveSpeed },
            new object[] { (byte)0x1E, CharaMoveCommandCode.SetMoveFrequency },
            new object[] { (byte)0x1F, CharaMoveCommandCode.SetAnimateSpeed },
            new object[] { (byte)0x30, CharaMoveCommandCode.SetStepHalf },
            new object[] { (byte)0x31, CharaMoveCommandCode.SetStepFull },
            new object[] { (byte)0x32, CharaMoveCommandCode.ChangePatternFirst },
            new object[] { (byte)0x33, CharaMoveCommandCode.ChangePatternSecond },
            new object[] { (byte)0x34, CharaMoveCommandCode.ChangePatternThird },
            new object[] { (byte)0x38, CharaMoveCommandCode.ChangePatternFourth },
            new object[] { (byte)0x39, CharaMoveCommandCode.ChangePatternFifth },
            new object[] { (byte)0x20, CharaMoveCommandCode.ValidReadinessAnimation },
            new object[] { (byte)0x21, CharaMoveCommandCode.InvalidReadinessAnimation },
            new object[] { (byte)0x22, CharaMoveCommandCode.ValidMoveAnimation },
            new object[] { (byte)0x23, CharaMoveCommandCode.InvalidMoveAnimation },
            new object[] { (byte)0x24, CharaMoveCommandCode.ValidFixDirection },
            new object[] { (byte)0x25, CharaMoveCommandCode.InvalidFixDirection },
            new object[] { (byte)0x26, CharaMoveCommandCode.ValidSnake },
            new object[] { (byte)0x27, CharaMoveCommandCode.InvalidSnake },
            new object[] { (byte)0x28, CharaMoveCommandCode.ValidDrawForefront },
            new object[] { (byte)0x29, CharaMoveCommandCode.InvalidDrawForefront },
            new object[] { (byte)0x2C, CharaMoveCommandCode.ChangeGraphic },
            new object[] { (byte)0x2D, CharaMoveCommandCode.ChangePenetration },
            new object[] { (byte)0x3A, CharaMoveCommandCode.ChangeHeight },
            new object[] { (byte)0x2E, CharaMoveCommandCode.PlaySE },
            new object[] { (byte)0x2F, CharaMoveCommandCode.Wait },
        };

        /// <summary>
        ///     コード値から CharaMoveCommandCode インスタンスが正しく取得できること。
        /// </summary>
        [TestCaseSource(nameof(FromCodeTest_Success_TestCaseSource))]
        public static void FromCodeTest_Success(byte code, CharaMoveCommandCode expected)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CharaMoveCommandCode.FromCode(code),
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
                execFunc: () => CharaMoveCommandCode.FromCode(0xFF),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion
    }
}

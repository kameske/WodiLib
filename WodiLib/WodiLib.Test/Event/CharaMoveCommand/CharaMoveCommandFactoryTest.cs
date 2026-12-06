using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event
{
    [TestFixture]
    public class CharaMoveCommandFactoryTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        private static readonly object[] TestCaseSource =
        {
            new object[] { CharaMoveCommandCode.MoveDown },
            new object[] { CharaMoveCommandCode.MoveLeft },
            new object[] { CharaMoveCommandCode.MoveRight },
            new object[] { CharaMoveCommandCode.MoveUp },
            new object[] { CharaMoveCommandCode.MoveLeftDown },
            new object[] { CharaMoveCommandCode.MoveRightDown },
            new object[] { CharaMoveCommandCode.MoveLeftUp },
            new object[] { CharaMoveCommandCode.MoveRightUp },
            new object[] { CharaMoveCommandCode.MoveRandom },
            new object[] { CharaMoveCommandCode.MoveTowardHero },
            new object[] { CharaMoveCommandCode.MoveAwayFromHero },
            new object[] { CharaMoveCommandCode.StepForward },
            new object[] { CharaMoveCommandCode.StepBackward },
            new object[] { CharaMoveCommandCode.Jump },
            new object[] { CharaMoveCommandCode.ApproachEvent },
            new object[] { CharaMoveCommandCode.ApproachPosition },
            new object[] { CharaMoveCommandCode.LookDown },
            new object[] { CharaMoveCommandCode.LookLeft },
            new object[] { CharaMoveCommandCode.LookRight },
            new object[] { CharaMoveCommandCode.LookUp },
            new object[] { CharaMoveCommandCode.LookLeftDown },
            new object[] { CharaMoveCommandCode.LookRightDown },
            new object[] { CharaMoveCommandCode.LookLeftUp },
            new object[] { CharaMoveCommandCode.LookRightUp },
            new object[] { CharaMoveCommandCode.TurnRight },
            new object[] { CharaMoveCommandCode.TurnLeft },
            new object[] { CharaMoveCommandCode.TurnLorR },
            new object[] { CharaMoveCommandCode.TurnRandom },
            new object[] { CharaMoveCommandCode.TurnRound },
            new object[] { CharaMoveCommandCode.TurnTail },
            new object[] { CharaMoveCommandCode.SubstituteValue },
            new object[] { CharaMoveCommandCode.AddValue },
            new object[] { CharaMoveCommandCode.SetMoveSpeed },
            new object[] { CharaMoveCommandCode.SetMoveFrequency },
            new object[] { CharaMoveCommandCode.SetAnimateSpeed },
            new object[] { CharaMoveCommandCode.SetStepHalf },
            new object[] { CharaMoveCommandCode.SetStepFull },
            new object[] { CharaMoveCommandCode.ChangePatternFirst },
            new object[] { CharaMoveCommandCode.ChangePatternSecond },
            new object[] { CharaMoveCommandCode.ChangePatternThird },
            new object[] { CharaMoveCommandCode.ChangePatternFourth },
            new object[] { CharaMoveCommandCode.ChangePatternFifth },
            new object[] { CharaMoveCommandCode.ValidReadinessAnimation },
            new object[] { CharaMoveCommandCode.InvalidReadinessAnimation },
            new object[] { CharaMoveCommandCode.ValidMoveAnimation },
            new object[] { CharaMoveCommandCode.InvalidMoveAnimation },
            new object[] { CharaMoveCommandCode.ValidFixDirection },
            new object[] { CharaMoveCommandCode.InvalidFixDirection },
            new object[] { CharaMoveCommandCode.ValidSnake },
            new object[] { CharaMoveCommandCode.InvalidSnake },
            new object[] { CharaMoveCommandCode.ValidDrawForefront },
            new object[] { CharaMoveCommandCode.InvalidDrawForefront },
            new object[] { CharaMoveCommandCode.ChangeGraphic },
            new object[] { CharaMoveCommandCode.ChangePenetration },
            new object[] { CharaMoveCommandCode.ChangeHeight },
            new object[] { CharaMoveCommandCode.PlaySE },
            new object[] { CharaMoveCommandCode.Wait },
        };

        /// <summary>
        ///     処理に成功すること。
        /// </summary>
        [TestCaseSource(nameof(TestCaseSource))]
        public static void CreateTest_Code_Success(CharaMoveCommandCode code)
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CharaMoveCommandFactory.Create(code),
                resultValueVerifier: new ValueVerifier<CharaMoveCommand>(instance =>
                    {
                        Assert.AreEqual(instance.CommandCode, code);
                    }
                )
            );
        }

        private static readonly object[] SettingsTestCaseSource =
        {
            new object[] { new AddValueSettings(), CharaMoveCommandCode.AddValue },
            new object[] { new ApproachEventSettings(), CharaMoveCommandCode.ApproachEvent },
            new object[] { new ApproachPositionSettings(), CharaMoveCommandCode.ApproachPosition },
            new object[] { new AssignValueSettings(), CharaMoveCommandCode.SubstituteValue },
            new object[] { new ChangeGraphicSettings(), CharaMoveCommandCode.ChangeGraphic },
            new object[] { new ChangeHeightSettings(), CharaMoveCommandCode.ChangeHeight },
            new object[] { new ChangePatternFifthSettings(), CharaMoveCommandCode.ChangePatternFifth },
            new object[] { new ChangePatternFirstSettings(), CharaMoveCommandCode.ChangePatternFirst },
            new object[] { new ChangePatternFourthSettings(), CharaMoveCommandCode.ChangePatternFourth },
            new object[] { new ChangePatternSecondSettings(), CharaMoveCommandCode.ChangePatternSecond },
            new object[] { new ChangePatternThirdSettings(), CharaMoveCommandCode.ChangePatternThird },
            new object[] { new ChangePenetrationSettings(), CharaMoveCommandCode.ChangePenetration },
            new object[] { new InvalidDrawForefrontSettings(), CharaMoveCommandCode.InvalidDrawForefront },
            new object[] { new InvalidFixDirectionSettings(), CharaMoveCommandCode.InvalidFixDirection },
            new object[] { new InvalidMoveAnimationSettings(), CharaMoveCommandCode.InvalidMoveAnimation },
            new object[] { new InvalidReadinessAnimationSettings(), CharaMoveCommandCode.InvalidReadinessAnimation },
            new object[] { new InvalidSnakeSettings(), CharaMoveCommandCode.InvalidSnake },
            new object[] { new JumpSettings(), CharaMoveCommandCode.Jump },
            new object[] { new LookDownSettings(), CharaMoveCommandCode.LookDown },
            new object[] { new LookLeftSettings(), CharaMoveCommandCode.LookLeft },
            new object[] { new LookLeftDownSettings(), CharaMoveCommandCode.LookLeftDown },
            new object[] { new LookLeftUpSettings(), CharaMoveCommandCode.LookLeftUp },
            new object[] { new LookRightSettings(), CharaMoveCommandCode.LookRight },
            new object[] { new LookRightDownSettings(), CharaMoveCommandCode.LookRightDown },
            new object[] { new LookRightUpSettings(), CharaMoveCommandCode.LookRightUp },
            new object[] { new LookUpSettings(), CharaMoveCommandCode.LookUp },
            new object[] { new MoveAwayFromHeroSettings(), CharaMoveCommandCode.MoveAwayFromHero },
            new object[] { new MoveDownSettings(), CharaMoveCommandCode.MoveDown },
            new object[] { new MoveLeftSettings(), CharaMoveCommandCode.MoveLeft },
            new object[] { new MoveLeftDownSettings(), CharaMoveCommandCode.MoveLeftDown },
            new object[] { new MoveLeftUpSettings(), CharaMoveCommandCode.MoveLeftUp },
            new object[] { new MoveRandomSettings(), CharaMoveCommandCode.MoveRandom },
            new object[] { new MoveRightSettings(), CharaMoveCommandCode.MoveRight },
            new object[] { new MoveRightDownSettings(), CharaMoveCommandCode.MoveRightDown },
            new object[] { new MoveRightUpSettings(), CharaMoveCommandCode.MoveRightUp },
            new object[] { new MoveTowardHeroSettings(), CharaMoveCommandCode.MoveTowardHero },
            new object[] { new MoveUpSettings(), CharaMoveCommandCode.MoveUp },
            new object[] { new PlaySESettings(), CharaMoveCommandCode.PlaySE },
            new object[] { new SetAnimateSpeedSettings(), CharaMoveCommandCode.SetAnimateSpeed },
            new object[] { new SetMoveFrequencySettings(), CharaMoveCommandCode.SetMoveFrequency },
            new object[] { new SetMoveSpeedSettings(), CharaMoveCommandCode.SetMoveSpeed },
            new object[] { new SetStepFullSettings(), CharaMoveCommandCode.SetStepFull },
            new object[] { new SetStepHalfSettings(), CharaMoveCommandCode.SetStepHalf },
            new object[] { new StepBackwardSettings(), CharaMoveCommandCode.StepBackward },
            new object[] { new StepForwardSettings(), CharaMoveCommandCode.StepForward },
            new object[] { new TurnLeftSettings(), CharaMoveCommandCode.TurnLeft },
            new object[] { new TurnLorRSettings(), CharaMoveCommandCode.TurnLorR },
            new object[] { new TurnRandomSettings(), CharaMoveCommandCode.TurnRandom },
            new object[] { new TurnRightSettings(), CharaMoveCommandCode.TurnRight },
            new object[] { new TurnRoundSettings(), CharaMoveCommandCode.TurnRound },
            new object[] { new TurnTailSettings(), CharaMoveCommandCode.TurnTail },
            new object[] { new ValidDrawForefrontSettings(), CharaMoveCommandCode.ValidDrawForefront },
            new object[] { new ValidFixDirectionSettings(), CharaMoveCommandCode.ValidFixDirection },
            new object[] { new ValidMoveAnimationSettings(), CharaMoveCommandCode.ValidMoveAnimation },
            new object[] { new ValidReadinessAnimationSettings(), CharaMoveCommandCode.ValidReadinessAnimation },
            new object[] { new ValidSnakeSettings(), CharaMoveCommandCode.ValidSnake },
            new object[] { new WaitMoveCommandSettings(), CharaMoveCommandCode.Wait },
        };

        /// <summary>
        ///     処理に成功すること。
        /// </summary>
        [TestCaseSource(nameof(SettingsTestCaseSource))]
        public static void CreateTest_Settings_Success(
            ICharaMoveCommandSettings settings,
            CharaMoveCommandCode expectedCode
        )
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CharaMoveCommandFactory.Create(settings),
                resultValueVerifier: new ValueVerifier<CharaMoveCommand>(instance =>
                    {
                        Assert.AreEqual(instance.CommandCode, expectedCode);
                    }
                )
            );
        }
    }
}

// ========================================
// Project Name : WodiLib.Test
// File Name    : CharaMoveCommandTestData.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using WodiLib.Event;

namespace WodiLib.Test.Tools.TestData
{
    /// <summary>
    ///     <see cref="CharaMoveCommand"/> テストデータ
    /// </summary>
    internal static class CharaMoveCommandTestData
    {
        public static readonly AddValue AddValueType1 = new(
            new AddValueSettings
            {
                TargetAddress = new CalledEventVariableAddress(1100002),
                Value = 21,
            }
        );

        public static readonly AddValue AddValueType2 = new(
            new AddValueSettings
            {
                TargetAddress = new CalledEventVariableAddress(1600002),
                Value = 20,
            }
        );

        public static readonly ApproachEvent ApproachEventType1 = new(
            new ApproachEventSettings
            {
                EventId = 3,
            }
        );

        public static readonly ApproachEvent ApproachEventType2 = new(
            new ApproachEventSettings
            {
                EventId = 4,
            }
        );

        public static readonly ApproachPosition ApproachPositionType1 = new(
            new ApproachPositionSettings
            {
                PositionX = 2,
                PositionY = 3,
            }
        );

        public static readonly ApproachPosition ApproachPositionType2 = new(
            new ApproachPositionSettings
            {
                PositionX = 10,
                PositionY = 20,
            }
        );

        public static readonly AssignValue AssignValueType1 = new(
            new AssignValueSettings
            {
                TargetAddress = new CalledEventVariableAddress(1100002),
                Value = 21,
            }
        );

        public static readonly AssignValue AssignValueType2 = new(
            new AssignValueSettings
            {
                TargetAddress = new CalledEventVariableAddress(1600002),
                Value = 20,
            }
        );

        public static readonly ChangeGraphic ChangeGraphicType1 = new(
            new ChangeGraphicSettings
            {
                GraphicId = 1,
            }
        );

        public static readonly ChangeGraphic ChangeGraphicType2 = new(
            new ChangeGraphicSettings
            {
                GraphicId = 2,
            }
        );

        public static readonly ChangeHeight ChangeHeightType1 = new(
            new ChangeHeightSettings
            {
                Height = 10,
            }
        );

        public static readonly ChangeHeight ChangeHeightType2 = new(
            new ChangeHeightSettings
            {
                Height = 20,
            }
        );

        public static readonly ChangePatternFifth ChangePatternFifthType1 = new(new ChangePatternFifthSettings());
        public static readonly ChangePatternFirst ChangePatternFirstType1 = new(new ChangePatternFirstSettings());
        public static readonly ChangePatternFourth ChangePatternFourthType1 = new(new ChangePatternFourthSettings());
        public static readonly ChangePatternSecond ChangePatternSecondType1 = new(new ChangePatternSecondSettings());
        public static readonly ChangePatternThird ChangePatternThirdType1 = new(new ChangePatternThirdSettings());
        public static readonly ChangePenetration ChangePenetrationType1 = new(new ChangePenetrationSettings());
        public static readonly InvalidDrawForefront InvalidDrawForefrontType1 = new(new InvalidDrawForefrontSettings());
        public static readonly InvalidFixDirection InvalidFixDirectionType1 = new(new InvalidFixDirectionSettings());
        public static readonly InvalidMoveAnimation InvalidMoveAnimationType1 = new(new InvalidMoveAnimationSettings());

        public static readonly InvalidReadinessAnimation InvalidReadinessAnimationType1 =
            new(new InvalidReadinessAnimationSettings());

        public static readonly InvalidSnake InvalidSnakeType1 = new(new InvalidSnakeSettings());

        public static readonly Jump JumpType1 = new(
            new JumpSettings
            {
                DownPoint = 2,
                RightPoint = 3,
            }
        );

        public static readonly Jump JumpType2 = new(
            new JumpSettings
            {
                DownPoint = 10,
                RightPoint = 20,
            }
        );

        public static readonly LookDown LookDownType1 = new(new LookDownSettings());
        public static readonly LookLeftDown LookLeftDownType1 = new(new LookLeftDownSettings());
        public static readonly LookLeft LookLeftType1 = new(new LookLeftSettings());
        public static readonly LookLeftUp LookLeftUpType1 = new(new LookLeftUpSettings());
        public static readonly LookRightDown LookRightDownType1 = new(new LookRightDownSettings());
        public static readonly LookRight LookRightType1 = new(new LookRightSettings());
        public static readonly LookRightUp LookRightUpType1 = new(new LookRightUpSettings());
        public static readonly LookUp LookUpType1 = new(new LookUpSettings());
        public static readonly MoveAwayFromHero MoveAwayFromHeroType1 = new(new MoveAwayFromHeroSettings());
        public static readonly MoveDown MoveDownType1 = new(new MoveDownSettings());
        public static readonly MoveLeftDown MoveLeftDownType1 = new(new MoveLeftDownSettings());
        public static readonly MoveLeft MoveLeftType1 = new(new MoveLeftSettings());
        public static readonly MoveLeftUp MoveLeftUpType1 = new(new MoveLeftUpSettings());
        public static readonly MoveRandom MoveRandomType1 = new(new MoveRandomSettings());
        public static readonly MoveRightDown MoveRightDownType1 = new(new MoveRightDownSettings());
        public static readonly MoveRight MoveRightType1 = new(new MoveRightSettings());
        public static readonly MoveRightUp MoveRightUpType1 = new(new MoveRightUpSettings());
        public static readonly MoveTowardHero MoveTowardHeroType1 = new(new MoveTowardHeroSettings());
        public static readonly MoveUp MoveUpType1 = new(new MoveUpSettings());

        public static readonly PlaySE PlaySEType1 = new(
            new PlaySESettings
            {
                SoundId = 2,
            }
        );

        public static readonly PlaySE PlaySEType2 = new(
            new PlaySESettings
            {
                SoundId = 3,
            }
        );

        public static readonly SetAnimateSpeed SetAnimateSpeedType1 = new(
            new SetAnimateSpeedSettings
            {
                Value = AnimateSpeed.Long,
            }
        );

        public static readonly SetAnimateSpeed SetAnimateSpeedType2 = new(
            new SetAnimateSpeedSettings
            {
                Value = AnimateSpeed.Longest,
            }
        );

        public static readonly SetMoveFrequency SetMoveFrequencyType1 = new(
            new SetMoveFrequencySettings
            {
                Value = MoveFrequency.Frame,
            }
        );

        public static readonly SetMoveFrequency SetMoveFrequencyType2 = new(
            new SetMoveFrequencySettings
            {
                Value = MoveFrequency.Short,
            }
        );

        public static readonly SetMoveSpeed SetMoveSpeedType1 = new(
            new SetMoveSpeedSettings
            {
                Value = MoveSpeed.Fast,
            }
        );

        public static readonly SetMoveSpeed SetMoveSpeedType2 = new(
            new SetMoveSpeedSettings
            {
                Value = MoveSpeed.Normal,
            }
        );

        public static readonly SetStepFull SetStepFullType1 = new(new SetStepFullSettings());
        public static readonly SetStepHalf SetStepHalfType1 = new(new SetStepHalfSettings());
        public static readonly StepBackward StepBackwardType1 = new(new StepBackwardSettings());
        public static readonly StepForward StepForwardType1 = new(new StepForwardSettings());
        public static readonly TurnLeft TurnLeftType1 = new(new TurnLeftSettings());
        public static readonly TurnLorR TurnLorRType1 = new(new TurnLorRSettings());
        public static readonly TurnRandom TurnRandomType1 = new(new TurnRandomSettings());
        public static readonly TurnRight TurnRightType1 = new(new TurnRightSettings());
        public static readonly TurnRound TurnRoundType1 = new(new TurnRoundSettings());
        public static readonly TurnTail TurnTailType1 = new(new TurnTailSettings());
        public static readonly ValidDrawForefront ValidDrawForefrontType1 = new(new ValidDrawForefrontSettings());
        public static readonly ValidFixDirection ValidFixDirectionType1 = new(new ValidFixDirectionSettings());
        public static readonly ValidMoveAnimation ValidMoveAnimationType1 = new(new ValidMoveAnimationSettings());

        public static readonly ValidReadinessAnimation ValidReadinessAnimationType1 =
            new(new ValidReadinessAnimationSettings());

        public static readonly ValidSnake ValidSnakeType1 = new(new ValidSnakeSettings());

        public static readonly WaitMoveCommand WaitMoveCommandType1 = new(
            new WaitMoveCommandSettings
            {
                Frame = 2,
            }
        );

        public static readonly WaitMoveCommand WaitMoveCommandType2 = new(
            new WaitMoveCommandSettings
            {
                Frame = 10,
            }
        );

        private static readonly List<CharaMoveCommand> _allCharaMoveCommandList = new()
        {
            AddValueType1,
            ApproachEventType1,
            ApproachPositionType1,
            AssignValueType1,
            ChangeGraphicType1,
            ChangeHeightType1,
            ChangePatternFifthType1,
            ChangePatternFirstType1,
            ChangePatternFourthType1,
            ChangePatternSecondType1,
            ChangePatternThirdType1,
            ChangePenetrationType1,
            InvalidDrawForefrontType1,
            InvalidFixDirectionType1,
            InvalidMoveAnimationType1,
            InvalidReadinessAnimationType1,
            InvalidSnakeType1,
            JumpType1,
            LookDownType1,
            LookLeftDownType1,
            LookLeftType1,
            LookLeftUpType1,
            LookRightDownType1,
            LookRightType1,
            LookRightUpType1,
            LookUpType1,
            MoveAwayFromHeroType1,
            MoveDownType1,
            MoveLeftDownType1,
            MoveLeftType1,
            MoveLeftUpType1,
            MoveRandomType1,
            MoveRightDownType1,
            MoveRightType1,
            MoveRightUpType1,
            MoveTowardHeroType1,
            MoveUpType1,
            PlaySEType1,
            SetAnimateSpeedType1,
            SetMoveFrequencyType1,
            SetMoveSpeedType1,
            SetStepFullType1,
            SetStepHalfType1,
            StepBackwardType1,
            StepForwardType1,
            TurnLeftType1,
            TurnLorRType1,
            TurnRandomType1,
            TurnRightType1,
            TurnRoundType1,
            TurnTailType1,
            ValidDrawForefrontType1,
            ValidFixDirectionType1,
            ValidMoveAnimationType1,
            ValidReadinessAnimationType1,
            ValidSnakeType1,
            WaitMoveCommandType1,
        };

        /// <summary>
        ///     キャラ動作指定コマンドのインスタンスを1つずつ詰めたリストを返却する。
        /// </summary>
        /// <param name="removeTypeName">実装型名が一致するインスタンスを返却値から除去する。</param>
        /// <returns>キャラ動作指定コマンド列挙</returns>
        /// <remarks>
        ///     リストの各要素は暗黙変換で <see cref="CharaMoveCommand"/> にラップされており、
        ///     実行時型は実装型（<c>LookDown</c> など）ではなく常に <see cref="CharaMoveCommand"/> となる。
        ///     このため実装型の識別には <see cref="CharaMoveCommandCode"/> を用いる。
        /// </remarks>
        public static IReadOnlyList<CharaMoveCommand> CreateAllCharaMoveCommandList(string? removeTypeName)
        {
            return _allCharaMoveCommandList.FindAll(x => CommandTypeName(x.CommandCode) != removeTypeName);
        }

        /// <summary>
        ///     動作指定コマンド種別から対応する実装型名を得る。
        /// </summary>
        /// <remarks>
        ///     種別名と実装型名が異なるものはここで対応付ける。
        /// </remarks>
        private static string CommandTypeName(CharaMoveCommandCode code)
        {
            var name = code.ToString();
            return name switch
            {
                "SubstituteValue" => nameof(AssignValue),
                "Wait" => nameof(WaitMoveCommand),
                _ => name,
            };
        }
    }
}

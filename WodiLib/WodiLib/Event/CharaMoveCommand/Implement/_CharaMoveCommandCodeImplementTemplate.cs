using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    public partial class AddValue
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.AddValue;
    }
    public partial record AddValueSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.AddValue;
    }
    public partial class ApproachEvent
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ApproachEvent;
    }
    public partial record ApproachEventSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ApproachEvent;
    }
    public partial class ApproachPosition
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ApproachPosition;
    }
    public partial record ApproachPositionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ApproachPosition;
    }
    public partial class AssignValue
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SubstituteValue;
    }
    public partial record AssignValueSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SubstituteValue;
    }
    public partial class ChangeGraphic
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangeGraphic;
    }
    public partial record ChangeGraphicSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangeGraphic;
    }
    public partial class ChangeHeight
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangeHeight;
    }
    public partial record ChangeHeightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangeHeight;
    }
    public partial class ChangePatternFifth
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternFifth;
    }
    public partial record ChangePatternFifthSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternFifth;
    }
    public partial class ChangePatternFirst
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternFirst;
    }
    public partial record ChangePatternFirstSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternFirst;
    }
    public partial class ChangePatternFourth
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternFourth;
    }
    public partial record ChangePatternFourthSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternFourth;
    }
    public partial class ChangePatternSecond
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternSecond;
    }
    public partial record ChangePatternSecondSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternSecond;
    }
    public partial class ChangePatternThird
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternThird;
    }
    public partial record ChangePatternThirdSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePatternThird;
    }
    public partial class ChangePenetration
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePenetration;
    }
    public partial record ChangePenetrationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ChangePenetration;
    }
    public partial class InvalidDrawForefront
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidDrawForefront;
    }
    public partial record InvalidDrawForefrontSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidDrawForefront;
    }
    public partial class InvalidFixDirection
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidFixDirection;
    }
    public partial record InvalidFixDirectionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidFixDirection;
    }
    public partial class InvalidMoveAnimation
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidMoveAnimation;
    }
    public partial record InvalidMoveAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidMoveAnimation;
    }
    public partial class InvalidReadinessAnimation
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidReadinessAnimation;
    }
    public partial record InvalidReadinessAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidReadinessAnimation;
    }
    public partial class InvalidSnake
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidSnake;
    }
    public partial record InvalidSnakeSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.InvalidSnake;
    }
    public partial class Jump
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.Jump;
    }
    public partial record JumpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.Jump;
    }
    public partial class LookDown
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookDown;
    }
    public partial record LookDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookDown;
    }
    public partial class LookLeft
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookLeft;
    }
    public partial record LookLeftSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookLeft;
    }
    public partial class LookLeftDown
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookLeftDown;
    }
    public partial record LookLeftDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookLeftDown;
    }
    public partial class LookLeftUp
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookLeftUp;
    }
    public partial record LookLeftUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookLeftUp;
    }
    public partial class LookRight
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookRight;
    }
    public partial record LookRightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookRight;
    }
    public partial class LookRightDown
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookRightDown;
    }
    public partial record LookRightDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookRightDown;
    }
    public partial class LookRightUp
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookRightUp;
    }
    public partial record LookRightUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookRightUp;
    }
    public partial class LookUp
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookUp;
    }
    public partial record LookUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.LookUp;
    }
    public partial class MoveAwayFromHero
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveAwayFromHero;
    }
    public partial record MoveAwayFromHeroSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveAwayFromHero;
    }
    public partial class MoveDown
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveDown;
    }
    public partial record MoveDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveDown;
    }
    public partial class MoveLeft
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveLeft;
    }
    public partial record MoveLeftSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveLeft;
    }
    public partial class MoveLeftDown
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveLeftDown;
    }
    public partial record MoveLeftDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveLeftDown;
    }
    public partial class MoveLeftUp
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveLeftUp;
    }
    public partial record MoveLeftUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveLeftUp;
    }
    public partial class MoveRandom
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRandom;
    }
    public partial record MoveRandomSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRandom;
    }
    public partial class MoveRight
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRight;
    }
    public partial record MoveRightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRight;
    }
    public partial class MoveRightDown
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRightDown;
    }
    public partial record MoveRightDownSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRightDown;
    }
    public partial class MoveRightUp
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRightUp;
    }
    public partial record MoveRightUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveRightUp;
    }
    public partial class MoveTowardHero
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveTowardHero;
    }
    public partial record MoveTowardHeroSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveTowardHero;
    }
    public partial class MoveUp
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveUp;
    }
    public partial record MoveUpSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.MoveUp;
    }
    public partial class PlaySE
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.PlaySE;
    }
    public partial record PlaySESettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.PlaySE;
    }
    public partial class SetAnimateSpeed
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetAnimateSpeed;
    }
    public partial record SetAnimateSpeedSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetAnimateSpeed;
    }
    public partial class SetMoveFrequency
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetMoveFrequency;
    }
    public partial record SetMoveFrequencySettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetMoveFrequency;
    }
    public partial class SetMoveSpeed
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetMoveSpeed;
    }
    public partial record SetMoveSpeedSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetMoveSpeed;
    }
    public partial class SetStepFull
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetStepFull;
    }
    public partial record SetStepFullSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetStepFull;
    }
    public partial class SetStepHalf
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetStepHalf;
    }
    public partial record SetStepHalfSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.SetStepHalf;
    }
    public partial class StepBackward
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.StepBackward;
    }
    public partial record StepBackwardSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.StepBackward;
    }
    public partial class StepForward
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.StepForward;
    }
    public partial record StepForwardSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.StepForward;
    }
    public partial class TurnLeft
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnLeft;
    }
    public partial record TurnLeftSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnLeft;
    }
    public partial class TurnLorR
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnLorR;
    }
    public partial record TurnLorRSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnLorR;
    }
    public partial class TurnRandom
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnRandom;
    }
    public partial record TurnRandomSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnRandom;
    }
    public partial class TurnRight
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnRight;
    }
    public partial record TurnRightSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnRight;
    }
    public partial class TurnRound
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnRound;
    }
    public partial record TurnRoundSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnRound;
    }
    public partial class TurnTail
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnTail;
    }
    public partial record TurnTailSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.TurnTail;
    }
    public partial class ValidDrawForefront
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidDrawForefront;
    }
    public partial record ValidDrawForefrontSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidDrawForefront;
    }
    public partial class ValidFixDirection
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidFixDirection;
    }
    public partial record ValidFixDirectionSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidFixDirection;
    }
    public partial class ValidMoveAnimation
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidMoveAnimation;
    }
    public partial record ValidMoveAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidMoveAnimation;
    }
    public partial class ValidReadinessAnimation
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidReadinessAnimation;
    }
    public partial record ValidReadinessAnimationSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidReadinessAnimation;
    }
    public partial class ValidSnake
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidSnake;
    }
    public partial record ValidSnakeSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.ValidSnake;
    }
    public partial class WaitMoveCommand
    {
        /// <inheritdoc cref="CharaMoveCommand.CommandCode"/>
        [ImmutableProperty]
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.Wait;
    }
    public partial record WaitMoveCommandSettings
    {
        /// <inheritdoc/>
        [Pure]
        public CharaMoveCommandCode CommandCode => CharaMoveCommandCode.Wait;
    }
}
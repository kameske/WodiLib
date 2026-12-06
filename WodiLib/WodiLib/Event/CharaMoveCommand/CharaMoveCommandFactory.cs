// ========================================
// Project Name : WodiLib
// File Name    : CharaMoveCommandFactory.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     キャラ動作指定コマンドFactory
    /// </summary>
    public static class CharaMoveCommandFactory
    {
        /// <summary>
        ///     コード値から動作指定コマンドを返す。
        /// </summary>
        /// <param name="settings">動作指定コマンド設定</param>
        /// <returns>キャラ動作指定コマンドインスタンス</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合、
        ///     または <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> が不適切な状態の場合。
        /// </exception>
        public static CharaMoveCommand Create(ICharaMoveCommandSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            if (settings.TryCastAddValueSettings(out var addValueSettings))
            {
                return new AddValue(addValueSettings);
            }

            if (settings.TryCastApproachEventSettings(out var approachEventSettings))
            {
                return new ApproachEvent(approachEventSettings);
            }

            if (settings.TryCastApproachPositionSettings(out var approachPositionSettings))
            {
                return new ApproachPosition(approachPositionSettings);
            }

            if (settings.TryCastAssignValueSettings(out var assignValueSettings))
            {
                return new AssignValue(assignValueSettings);
            }

            if (settings.TryCastChangeGraphicSettings(out var changeGraphicSettings))
            {
                return new ChangeGraphic(changeGraphicSettings);
            }

            if (settings.TryCastChangeHeightSettings(out var changeHeightSettings))
            {
                return new ChangeHeight(changeHeightSettings);
            }

            if (settings.TryCastChangePatternFifthSettings(out var changePatternFifthSettings))
            {
                return new ChangePatternFifth(changePatternFifthSettings);
            }

            if (settings.TryCastChangePatternFirstSettings(out var changePatternFirstSettings))
            {
                return new ChangePatternFirst(changePatternFirstSettings);
            }

            if (settings.TryCastChangePatternFourthSettings(out var changePatternFourthSettings))
            {
                return new ChangePatternFourth(changePatternFourthSettings);
            }

            if (settings.TryCastChangePatternSecondSettings(out var changePatternSecondSettings))
            {
                return new ChangePatternSecond(changePatternSecondSettings);
            }

            if (settings.TryCastChangePatternThirdSettings(out var changePatternThirdSettings))
            {
                return new ChangePatternThird(changePatternThirdSettings);
            }

            if (settings.TryCastChangePenetrationSettings(out var changePenetrationSettings))
            {
                return new ChangePenetration(changePenetrationSettings);
            }

            if (settings.TryCastInvalidDrawForefrontSettings(out var invalidDrawForefrontSettings))
            {
                return new InvalidDrawForefront(invalidDrawForefrontSettings);
            }

            if (settings.TryCastInvalidFixDirectionSettings(out var invalidFixDirectionSettings))
            {
                return new InvalidFixDirection(invalidFixDirectionSettings);
            }

            if (settings.TryCastInvalidMoveAnimationSettings(out var invalidMoveAnimationSettings))
            {
                return new InvalidMoveAnimation(invalidMoveAnimationSettings);
            }

            if (settings.TryCastInvalidReadinessAnimationSettings(out var invalidReadinessAnimationSettings))
            {
                return new InvalidReadinessAnimation(invalidReadinessAnimationSettings);
            }

            if (settings.TryCastInvalidSnakeSettings(out var invalidSnakeSettings))
            {
                return new InvalidSnake(invalidSnakeSettings);
            }

            if (settings.TryCastJumpSettings(out var jumpSettings))
            {
                return new Jump(jumpSettings);
            }

            if (settings.TryCastLookDownSettings(out var lookDownSettings))
            {
                return new LookDown(lookDownSettings);
            }

            if (settings.TryCastLookLeftSettings(out var lookLeftSettings))
            {
                return new LookLeft(lookLeftSettings);
            }

            if (settings.TryCastLookLeftDownSettings(out var lookLeftDownSettings))
            {
                return new LookLeftDown(lookLeftDownSettings);
            }

            if (settings.TryCastLookLeftUpSettings(out var lookLeftUpSettings))
            {
                return new LookLeftUp(lookLeftUpSettings);
            }

            if (settings.TryCastLookRightSettings(out var lookRightSettings))
            {
                return new LookRight(lookRightSettings);
            }

            if (settings.TryCastLookRightDownSettings(out var lookRightDownSettings))
            {
                return new LookRightDown(lookRightDownSettings);
            }

            if (settings.TryCastLookRightUpSettings(out var lookRightUpSettings))
            {
                return new LookRightUp(lookRightUpSettings);
            }

            if (settings.TryCastLookUpSettings(out var lookUpSettings))
            {
                return new LookUp(lookUpSettings);
            }

            if (settings.TryCastMoveAwayFromHeroSettings(out var moveAwayFromHeroSettings))
            {
                return new MoveAwayFromHero(moveAwayFromHeroSettings);
            }

            if (settings.TryCastMoveDownSettings(out var moveDownSettings))
            {
                return new MoveDown(moveDownSettings);
            }

            if (settings.TryCastMoveLeftSettings(out var moveLeftSettings))
            {
                return new MoveLeft(moveLeftSettings);
            }

            if (settings.TryCastMoveLeftDownSettings(out var moveLeftDownSettings))
            {
                return new MoveLeftDown(moveLeftDownSettings);
            }

            if (settings.TryCastMoveLeftUpSettings(out var moveLeftUpSettings))
            {
                return new MoveLeftUp(moveLeftUpSettings);
            }

            if (settings.TryCastMoveRandomSettings(out var moveRandomSettings))
            {
                return new MoveRandom(moveRandomSettings);
            }

            if (settings.TryCastMoveRightSettings(out var moveRightSettings))
            {
                return new MoveRight(moveRightSettings);
            }

            if (settings.TryCastMoveRightDownSettings(out var moveRightDownSettings))
            {
                return new MoveRightDown(moveRightDownSettings);
            }

            if (settings.TryCastMoveRightUpSettings(out var moveRightUpSettings))
            {
                return new MoveRightUp(moveRightUpSettings);
            }

            if (settings.TryCastMoveTowardHeroSettings(out var moveTowardHeroSettings))
            {
                return new MoveTowardHero(moveTowardHeroSettings);
            }

            if (settings.TryCastMoveUpSettings(out var moveUpSettings))
            {
                return new MoveUp(moveUpSettings);
            }

            if (settings.TryCastPlaySESettings(out var playSESettings))
            {
                return new PlaySE(playSESettings);
            }

            if (settings.TryCastSetAnimateSpeedSettings(out var setAnimateSpeedSettings))
            {
                return new SetAnimateSpeed(setAnimateSpeedSettings);
            }

            if (settings.TryCastSetMoveFrequencySettings(out var setMoveFrequencySettings))
            {
                return new SetMoveFrequency(setMoveFrequencySettings);
            }

            if (settings.TryCastSetMoveSpeedSettings(out var setMoveSpeedSettings))
            {
                return new SetMoveSpeed(setMoveSpeedSettings);
            }

            if (settings.TryCastSetStepFullSettings(out var setStepFullSettings))
            {
                return new SetStepFull(setStepFullSettings);
            }

            if (settings.TryCastSetStepHalfSettings(out var setStepHalfSettings))
            {
                return new SetStepHalf(setStepHalfSettings);
            }

            if (settings.TryCastStepBackwardSettings(out var stepBackwardSettings))
            {
                return new StepBackward(stepBackwardSettings);
            }

            if (settings.TryCastStepForwardSettings(out var stepForwardSettings))
            {
                return new StepForward(stepForwardSettings);
            }

            if (settings.TryCastTurnLeftSettings(out var turnLeftSettings))
            {
                return new TurnLeft(turnLeftSettings);
            }

            if (settings.TryCastTurnLorRSettings(out var turnLorRSettings))
            {
                return new TurnLorR(turnLorRSettings);
            }

            if (settings.TryCastTurnRandomSettings(out var turnRandomSettings))
            {
                return new TurnRandom(turnRandomSettings);
            }

            if (settings.TryCastTurnRightSettings(out var turnRightSettings))
            {
                return new TurnRight(turnRightSettings);
            }

            if (settings.TryCastTurnRoundSettings(out var turnRoundSettings))
            {
                return new TurnRound(turnRoundSettings);
            }

            if (settings.TryCastTurnTailSettings(out var turnTailSettings))
            {
                return new TurnTail(turnTailSettings);
            }

            if (settings.TryCastValidDrawForefrontSettings(out var validDrawForefrontSettings))
            {
                return new ValidDrawForefront(validDrawForefrontSettings);
            }

            if (settings.TryCastValidFixDirectionSettings(out var validFixDirectionSettings))
            {
                return new ValidFixDirection(validFixDirectionSettings);
            }

            if (settings.TryCastValidMoveAnimationSettings(out var validMoveAnimationSettings))
            {
                return new ValidMoveAnimation(validMoveAnimationSettings);
            }

            if (settings.TryCastValidReadinessAnimationSettings(out var validReadinessAnimationSettings))
            {
                return new ValidReadinessAnimation(validReadinessAnimationSettings);
            }

            if (settings.TryCastValidSnakeSettings(out var validSnakeSettings))
            {
                return new ValidSnake(validSnakeSettings);
            }

            if (settings.TryCastWaitMoveCommandSettings(out var waitMoveCommandSettings))
            {
                return new WaitMoveCommand(waitMoveCommandSettings);
            }

            // 通常ここには来ない
            throw new ArgumentException(ErrorMessage.NotImplementedFactory(settings));
        }

        /// <summary>
        ///     <see cref="CharaMoveCommandCode"/> を指定して、
        ///     各設定値が初期状態の動作指定コマンドインスタンスを作成する。
        /// </summary>
        /// <param name="code">動作指定コマンドコード</param>
        /// <returns><paramref name="code"/>に対応した動作指定コマンド</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="code"/> が <see langword="null"/> の場合。
        /// </exception>
        public static CharaMoveCommand Create(CharaMoveCommandCode code)
        {
            if (code == CharaMoveCommandCode.AddValue)
            {
                return new AddValue();
            }

            if (code == CharaMoveCommandCode.ApproachEvent)
            {
                return new ApproachEvent();
            }

            if (code == CharaMoveCommandCode.ApproachPosition)
            {
                return new ApproachPosition();
            }

            if (code == CharaMoveCommandCode.ChangeGraphic)
            {
                return new ChangeGraphic();
            }

            if (code == CharaMoveCommandCode.ChangeHeight)
            {
                return new ChangeHeight();
            }

            if (code == CharaMoveCommandCode.ChangePatternFifth)
            {
                return new ChangePatternFifth();
            }

            if (code == CharaMoveCommandCode.ChangePatternFirst)
            {
                return new ChangePatternFirst();
            }

            if (code == CharaMoveCommandCode.ChangePatternFourth)
            {
                return new ChangePatternFourth();
            }

            if (code == CharaMoveCommandCode.ChangePatternSecond)
            {
                return new ChangePatternSecond();
            }

            if (code == CharaMoveCommandCode.ChangePatternThird)
            {
                return new ChangePatternThird();
            }

            if (code == CharaMoveCommandCode.ChangePenetration)
            {
                return new ChangePenetration();
            }

            if (code == CharaMoveCommandCode.InvalidDrawForefront)
            {
                return new InvalidDrawForefront();
            }

            if (code == CharaMoveCommandCode.InvalidFixDirection)
            {
                return new InvalidFixDirection();
            }

            if (code == CharaMoveCommandCode.InvalidMoveAnimation)
            {
                return new InvalidMoveAnimation();
            }

            if (code == CharaMoveCommandCode.InvalidReadinessAnimation)
            {
                return new InvalidReadinessAnimation();
            }

            if (code == CharaMoveCommandCode.InvalidSnake)
            {
                return new InvalidSnake();
            }

            if (code == CharaMoveCommandCode.Jump)
            {
                return new Jump();
            }

            if (code == CharaMoveCommandCode.LookDown)
            {
                return new LookDown();
            }

            if (code == CharaMoveCommandCode.LookLeft)
            {
                return new LookLeft();
            }

            if (code == CharaMoveCommandCode.LookLeftDown)
            {
                return new LookLeftDown();
            }

            if (code == CharaMoveCommandCode.LookLeftUp)
            {
                return new LookLeftUp();
            }

            if (code == CharaMoveCommandCode.LookRight)
            {
                return new LookRight();
            }

            if (code == CharaMoveCommandCode.LookRightDown)
            {
                return new LookRightDown();
            }

            if (code == CharaMoveCommandCode.LookRightUp)
            {
                return new LookRightUp();
            }

            if (code == CharaMoveCommandCode.LookUp)
            {
                return new LookUp();
            }

            if (code == CharaMoveCommandCode.MoveAwayFromHero)
            {
                return new MoveAwayFromHero();
            }

            if (code == CharaMoveCommandCode.MoveDown)
            {
                return new MoveDown();
            }

            if (code == CharaMoveCommandCode.MoveLeft)
            {
                return new MoveLeft();
            }

            if (code == CharaMoveCommandCode.MoveLeftDown)
            {
                return new MoveLeftDown();
            }

            if (code == CharaMoveCommandCode.MoveLeftUp)
            {
                return new MoveLeftUp();
            }

            if (code == CharaMoveCommandCode.MoveRandom)
            {
                return new MoveRandom();
            }

            if (code == CharaMoveCommandCode.MoveRight)
            {
                return new MoveRight();
            }

            if (code == CharaMoveCommandCode.MoveRightDown)
            {
                return new MoveRightDown();
            }

            if (code == CharaMoveCommandCode.MoveRightUp)
            {
                return new MoveRightUp();
            }

            if (code == CharaMoveCommandCode.MoveTowardHero)
            {
                return new MoveTowardHero();
            }

            if (code == CharaMoveCommandCode.MoveUp)
            {
                return new MoveUp();
            }

            if (code == CharaMoveCommandCode.PlaySE)
            {
                return new PlaySE();
            }

            if (code == CharaMoveCommandCode.SetAnimateSpeed)
            {
                return new SetAnimateSpeed();
            }

            if (code == CharaMoveCommandCode.SetMoveFrequency)
            {
                return new SetMoveFrequency();
            }

            if (code == CharaMoveCommandCode.SetMoveSpeed)
            {
                return new SetMoveSpeed();
            }

            if (code == CharaMoveCommandCode.SetStepFull)
            {
                return new SetStepFull();
            }

            if (code == CharaMoveCommandCode.SetStepHalf)
            {
                return new SetStepHalf();
            }

            if (code == CharaMoveCommandCode.StepBackward)
            {
                return new StepBackward();
            }

            if (code == CharaMoveCommandCode.StepForward)
            {
                return new StepForward();
            }

            if (code == CharaMoveCommandCode.SubstituteValue)
            {
                return new AssignValue();
            }

            if (code == CharaMoveCommandCode.TurnLeft)
            {
                return new TurnLeft();
            }

            if (code == CharaMoveCommandCode.TurnLorR)
            {
                return new TurnLorR();
            }

            if (code == CharaMoveCommandCode.TurnRandom)
            {
                return new TurnRandom();
            }

            if (code == CharaMoveCommandCode.TurnRight)
            {
                return new TurnRight();
            }

            if (code == CharaMoveCommandCode.TurnRound)
            {
                return new TurnRound();
            }

            if (code == CharaMoveCommandCode.TurnTail)
            {
                return new TurnTail();
            }

            if (code == CharaMoveCommandCode.ValidDrawForefront)
            {
                return new ValidDrawForefront();
            }

            if (code == CharaMoveCommandCode.ValidFixDirection)
            {
                return new ValidFixDirection();
            }

            if (code == CharaMoveCommandCode.ValidMoveAnimation)
            {
                return new ValidMoveAnimation();
            }

            if (code == CharaMoveCommandCode.ValidReadinessAnimation)
            {
                return new ValidReadinessAnimation();
            }

            if (code == CharaMoveCommandCode.ValidSnake)
            {
                return new ValidSnake();
            }

            if (code == CharaMoveCommandCode.Wait)
            {
                return new WaitMoveCommand();
            }


            // 通常ここには来ない
            throw new ArgumentException($"{code}に対応する動作指定コマンドがありません。");
        }
    }
}

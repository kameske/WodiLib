// ========================================
// Project Name : WodiLib
// File Name    : CharaMoveCommand.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial interface ICharaMoveCommandSettings
    {
        #region TryCast

        /// <summary>
        ///     <see cref="IAddValueSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastAddValueSettings(
            [NotNullWhen(true)] out IAddValueSettings? result
        );

        /// <summary>
        ///     <see cref="IApproachEventSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastApproachEventSettings(
            [NotNullWhen(true)] out IApproachEventSettings? result
        );

        /// <summary>
        ///     <see cref="IApproachPositionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastApproachPositionSettings(
            [NotNullWhen(true)] out IApproachPositionSettings? result
        );

        /// <summary>
        ///     <see cref="IAssignValueSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastAssignValueSettings(
            [NotNullWhen(true)] out IAssignValueSettings? result
        );

        /// <summary>
        ///     <see cref="IChangeGraphicSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangeGraphicSettings(
            [NotNullWhen(true)] out IChangeGraphicSettings? result
        );

        /// <summary>
        ///     <see cref="IChangeHeightSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangeHeightSettings(
            [NotNullWhen(true)] out IChangeHeightSettings? result
        );

        /// <summary>
        ///     <see cref="IChangePatternFifthSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangePatternFifthSettings(
            [NotNullWhen(true)] out IChangePatternFifthSettings? result
        );

        /// <summary>
        ///     <see cref="IChangePatternFirstSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangePatternFirstSettings(
            [NotNullWhen(true)] out IChangePatternFirstSettings? result
        );

        /// <summary>
        ///     <see cref="IChangePatternFourthSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangePatternFourthSettings(
            [NotNullWhen(true)] out IChangePatternFourthSettings? result
        );

        /// <summary>
        ///     <see cref="IChangePatternSecondSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangePatternSecondSettings(
            [NotNullWhen(true)] out IChangePatternSecondSettings? result
        );

        /// <summary>
        ///     <see cref="IChangePatternThirdSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangePatternThirdSettings(
            [NotNullWhen(true)] out IChangePatternThirdSettings? result
        );

        /// <summary>
        ///     <see cref="IChangePenetrationSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastChangePenetrationSettings(
            [NotNullWhen(true)] out IChangePenetrationSettings? result
        );

        /// <summary>
        ///     <see cref="IInvalidDrawForefrontSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastInvalidDrawForefrontSettings(
            [NotNullWhen(true)] out IInvalidDrawForefrontSettings? result
        );

        /// <summary>
        ///     <see cref="IInvalidFixDirectionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastInvalidFixDirectionSettings(
            [NotNullWhen(true)] out IInvalidFixDirectionSettings? result
        );

        /// <summary>
        ///     <see cref="IInvalidMoveAnimationSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastInvalidMoveAnimationSettings(
            [NotNullWhen(true)] out IInvalidMoveAnimationSettings? result
        );

        /// <summary>
        ///     <see cref="IInvalidReadinessAnimationSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastInvalidReadinessAnimationSettings(
            [NotNullWhen(true)] out IInvalidReadinessAnimationSettings? result
        );

        /// <summary>
        ///     <see cref="IInvalidSnakeSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastInvalidSnakeSettings(
            [NotNullWhen(true)] out IInvalidSnakeSettings? result
        );

        /// <summary>
        ///     <see cref="IJumpSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastJumpSettings(
            [NotNullWhen(true)] out IJumpSettings? result
        );

        /// <summary>
        ///     <see cref="ILookDownSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookDownSettings(
            [NotNullWhen(true)] out ILookDownSettings? result
        );

        /// <summary>
        ///     <see cref="ILookLeftSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookLeftSettings(
            [NotNullWhen(true)] out ILookLeftSettings? result
        );

        /// <summary>
        ///     <see cref="ILookLeftDownSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookLeftDownSettings(
            [NotNullWhen(true)] out ILookLeftDownSettings? result
        );

        /// <summary>
        ///     <see cref="ILookLeftUpSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookLeftUpSettings(
            [NotNullWhen(true)] out ILookLeftUpSettings? result
        );

        /// <summary>
        ///     <see cref="ILookRightSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookRightSettings(
            [NotNullWhen(true)] out ILookRightSettings? result
        );

        /// <summary>
        ///     <see cref="ILookRightDownSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookRightDownSettings(
            [NotNullWhen(true)] out ILookRightDownSettings? result
        );

        /// <summary>
        ///     <see cref="ILookRightUpSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookRightUpSettings(
            [NotNullWhen(true)] out ILookRightUpSettings? result
        );

        /// <summary>
        ///     <see cref="ILookUpSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastLookUpSettings(
            [NotNullWhen(true)] out ILookUpSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveAwayFromHeroSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveAwayFromHeroSettings(
            [NotNullWhen(true)] out IMoveAwayFromHeroSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveDownSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveDownSettings(
            [NotNullWhen(true)] out IMoveDownSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveLeftSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveLeftSettings(
            [NotNullWhen(true)] out IMoveLeftSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveLeftDownSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveLeftDownSettings(
            [NotNullWhen(true)] out IMoveLeftDownSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveLeftUpSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveLeftUpSettings(
            [NotNullWhen(true)] out IMoveLeftUpSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveRandomSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveRandomSettings(
            [NotNullWhen(true)] out IMoveRandomSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveRightSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveRightSettings(
            [NotNullWhen(true)] out IMoveRightSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveRightDownSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveRightDownSettings(
            [NotNullWhen(true)] out IMoveRightDownSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveRightUpSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveRightUpSettings(
            [NotNullWhen(true)] out IMoveRightUpSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveTowardHeroSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveTowardHeroSettings(
            [NotNullWhen(true)] out IMoveTowardHeroSettings? result
        );

        /// <summary>
        ///     <see cref="IMoveUpSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastMoveUpSettings(
            [NotNullWhen(true)] out IMoveUpSettings? result
        );

        /// <summary>
        ///     <see cref="IPlaySESettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastPlaySESettings(
            [NotNullWhen(true)] out IPlaySESettings? result
        );

        /// <summary>
        ///     <see cref="ISetAnimateSpeedSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastSetAnimateSpeedSettings(
            [NotNullWhen(true)] out ISetAnimateSpeedSettings? result
        );

        /// <summary>
        ///     <see cref="ISetMoveFrequencySettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastSetMoveFrequencySettings(
            [NotNullWhen(true)] out ISetMoveFrequencySettings? result
        );

        /// <summary>
        ///     <see cref="ISetMoveSpeedSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastSetMoveSpeedSettings(
            [NotNullWhen(true)] out ISetMoveSpeedSettings? result
        );

        /// <summary>
        ///     <see cref="ISetStepFullSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastSetStepFullSettings(
            [NotNullWhen(true)] out ISetStepFullSettings? result
        );

        /// <summary>
        ///     <see cref="ISetStepHalfSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastSetStepHalfSettings(
            [NotNullWhen(true)] out ISetStepHalfSettings? result
        );

        /// <summary>
        ///     <see cref="IStepBackwardSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastStepBackwardSettings(
            [NotNullWhen(true)] out IStepBackwardSettings? result
        );

        /// <summary>
        ///     <see cref="IStepForwardSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastStepForwardSettings(
            [NotNullWhen(true)] out IStepForwardSettings? result
        );

        /// <summary>
        ///     <see cref="ITurnLeftSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastTurnLeftSettings(
            [NotNullWhen(true)] out ITurnLeftSettings? result
        );

        /// <summary>
        ///     <see cref="ITurnLorRSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastTurnLorRSettings(
            [NotNullWhen(true)] out ITurnLorRSettings? result
        );

        /// <summary>
        ///     <see cref="ITurnRandomSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastTurnRandomSettings(
            [NotNullWhen(true)] out ITurnRandomSettings? result
        );

        /// <summary>
        ///     <see cref="ITurnRightSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastTurnRightSettings(
            [NotNullWhen(true)] out ITurnRightSettings? result
        );

        /// <summary>
        ///     <see cref="ITurnRoundSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastTurnRoundSettings(
            [NotNullWhen(true)] out ITurnRoundSettings? result
        );

        /// <summary>
        ///     <see cref="ITurnTailSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastTurnTailSettings(
            [NotNullWhen(true)] out ITurnTailSettings? result
        );

        /// <summary>
        ///     <see cref="IValidDrawForefrontSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastValidDrawForefrontSettings(
            [NotNullWhen(true)] out IValidDrawForefrontSettings? result
        );

        /// <summary>
        ///     <see cref="IValidFixDirectionSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastValidFixDirectionSettings(
            [NotNullWhen(true)] out IValidFixDirectionSettings? result
        );

        /// <summary>
        ///     <see cref="IValidMoveAnimationSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastValidMoveAnimationSettings(
            [NotNullWhen(true)] out IValidMoveAnimationSettings? result
        );

        /// <summary>
        ///     <see cref="IValidReadinessAnimationSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastValidReadinessAnimationSettings(
            [NotNullWhen(true)] out IValidReadinessAnimationSettings? result
        );

        /// <summary>
        ///     <see cref="IValidSnakeSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastValidSnakeSettings(
            [NotNullWhen(true)] out IValidSnakeSettings? result
        );

        /// <summary>
        ///     <see cref="IWaitMoveCommandSettings"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        public bool TryCastWaitMoveCommandSettings(
            [NotNullWhen(true)] out IWaitMoveCommandSettings? result
        );

        #endregion
    }

    public partial record CharaMoveCommandSettings
    {
        [Pure] internal ICharaMoveCommandSettings Impl { get; }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="impl">設定DTO実体</param>
        public CharaMoveCommandSettings(
            ICharaMoveCommandSettings impl
        )
        {
            Impl = impl;
        }

        #region TryCast

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAddValueSettings(
            [NotNullWhen(true)] out IAddValueSettings? result
        ) => Impl.TryCastAddValueSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachEventSettings(
            [NotNullWhen(true)] out IApproachEventSettings? result
        ) => Impl.TryCastApproachEventSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachPositionSettings(
            [NotNullWhen(true)] out IApproachPositionSettings? result
        ) => Impl.TryCastApproachPositionSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAssignValueSettings(
            [NotNullWhen(true)] out IAssignValueSettings? result
        ) => Impl.TryCastAssignValueSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeGraphicSettings(
            [NotNullWhen(true)] out IChangeGraphicSettings? result
        ) => Impl.TryCastChangeGraphicSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeHeightSettings(
            [NotNullWhen(true)] out IChangeHeightSettings? result
        ) => Impl.TryCastChangeHeightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFifthSettings(
            [NotNullWhen(true)] out IChangePatternFifthSettings? result
        ) => Impl.TryCastChangePatternFifthSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFirstSettings(
            [NotNullWhen(true)] out IChangePatternFirstSettings? result
        ) => Impl.TryCastChangePatternFirstSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFourthSettings(
            [NotNullWhen(true)] out IChangePatternFourthSettings? result
        ) => Impl.TryCastChangePatternFourthSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternSecondSettings(
            [NotNullWhen(true)] out IChangePatternSecondSettings? result
        ) => Impl.TryCastChangePatternSecondSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternThirdSettings(
            [NotNullWhen(true)] out IChangePatternThirdSettings? result
        ) => Impl.TryCastChangePatternThirdSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePenetrationSettings(
            [NotNullWhen(true)] out IChangePenetrationSettings? result
        ) => Impl.TryCastChangePenetrationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidDrawForefrontSettings(
            [NotNullWhen(true)] out IInvalidDrawForefrontSettings? result
        ) => Impl.TryCastInvalidDrawForefrontSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidFixDirectionSettings(
            [NotNullWhen(true)] out IInvalidFixDirectionSettings? result
        ) => Impl.TryCastInvalidFixDirectionSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidMoveAnimationSettings(
            [NotNullWhen(true)] out IInvalidMoveAnimationSettings? result
        ) => Impl.TryCastInvalidMoveAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidReadinessAnimationSettings(
            [NotNullWhen(true)] out IInvalidReadinessAnimationSettings? result
        ) => Impl.TryCastInvalidReadinessAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidSnakeSettings(
            [NotNullWhen(true)] out IInvalidSnakeSettings? result
        ) => Impl.TryCastInvalidSnakeSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastJumpSettings(
            [NotNullWhen(true)] out IJumpSettings? result
        ) => Impl.TryCastJumpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookDownSettings(
            [NotNullWhen(true)] out ILookDownSettings? result
        ) => Impl.TryCastLookDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftSettings(
            [NotNullWhen(true)] out ILookLeftSettings? result
        ) => Impl.TryCastLookLeftSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftDownSettings(
            [NotNullWhen(true)] out ILookLeftDownSettings? result
        ) => Impl.TryCastLookLeftDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftUpSettings(
            [NotNullWhen(true)] out ILookLeftUpSettings? result
        ) => Impl.TryCastLookLeftUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightSettings(
            [NotNullWhen(true)] out ILookRightSettings? result
        ) => Impl.TryCastLookRightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightDownSettings(
            [NotNullWhen(true)] out ILookRightDownSettings? result
        ) => Impl.TryCastLookRightDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightUpSettings(
            [NotNullWhen(true)] out ILookRightUpSettings? result
        ) => Impl.TryCastLookRightUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookUpSettings(
            [NotNullWhen(true)] out ILookUpSettings? result
        ) => Impl.TryCastLookUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveAwayFromHeroSettings(
            [NotNullWhen(true)] out IMoveAwayFromHeroSettings? result
        ) => Impl.TryCastMoveAwayFromHeroSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveDownSettings(
            [NotNullWhen(true)] out IMoveDownSettings? result
        ) => Impl.TryCastMoveDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftSettings(
            [NotNullWhen(true)] out IMoveLeftSettings? result
        ) => Impl.TryCastMoveLeftSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftDownSettings(
            [NotNullWhen(true)] out IMoveLeftDownSettings? result
        ) => Impl.TryCastMoveLeftDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftUpSettings(
            [NotNullWhen(true)] out IMoveLeftUpSettings? result
        ) => Impl.TryCastMoveLeftUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRandomSettings(
            [NotNullWhen(true)] out IMoveRandomSettings? result
        ) => Impl.TryCastMoveRandomSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightSettings(
            [NotNullWhen(true)] out IMoveRightSettings? result
        ) => Impl.TryCastMoveRightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightDownSettings(
            [NotNullWhen(true)] out IMoveRightDownSettings? result
        ) => Impl.TryCastMoveRightDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightUpSettings(
            [NotNullWhen(true)] out IMoveRightUpSettings? result
        ) => Impl.TryCastMoveRightUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveTowardHeroSettings(
            [NotNullWhen(true)] out IMoveTowardHeroSettings? result
        ) => Impl.TryCastMoveTowardHeroSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveUpSettings(
            [NotNullWhen(true)] out IMoveUpSettings? result
        ) => Impl.TryCastMoveUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastPlaySESettings(
            [NotNullWhen(true)] out IPlaySESettings? result
        ) => Impl.TryCastPlaySESettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetAnimateSpeedSettings(
            [NotNullWhen(true)] out ISetAnimateSpeedSettings? result
        ) => Impl.TryCastSetAnimateSpeedSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveFrequencySettings(
            [NotNullWhen(true)] out ISetMoveFrequencySettings? result
        ) => Impl.TryCastSetMoveFrequencySettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveSpeedSettings(
            [NotNullWhen(true)] out ISetMoveSpeedSettings? result
        ) => Impl.TryCastSetMoveSpeedSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepFullSettings(
            [NotNullWhen(true)] out ISetStepFullSettings? result
        ) => Impl.TryCastSetStepFullSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepHalfSettings(
            [NotNullWhen(true)] out ISetStepHalfSettings? result
        ) => Impl.TryCastSetStepHalfSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepBackwardSettings(
            [NotNullWhen(true)] out IStepBackwardSettings? result
        ) => Impl.TryCastStepBackwardSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepForwardSettings(
            [NotNullWhen(true)] out IStepForwardSettings? result
        ) => Impl.TryCastStepForwardSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLeftSettings(
            [NotNullWhen(true)] out ITurnLeftSettings? result
        ) => Impl.TryCastTurnLeftSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLorRSettings(
            [NotNullWhen(true)] out ITurnLorRSettings? result
        ) => Impl.TryCastTurnLorRSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRandomSettings(
            [NotNullWhen(true)] out ITurnRandomSettings? result
        ) => Impl.TryCastTurnRandomSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRightSettings(
            [NotNullWhen(true)] out ITurnRightSettings? result
        ) => Impl.TryCastTurnRightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRoundSettings(
            [NotNullWhen(true)] out ITurnRoundSettings? result
        ) => Impl.TryCastTurnRoundSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnTailSettings(
            [NotNullWhen(true)] out ITurnTailSettings? result
        ) => Impl.TryCastTurnTailSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidDrawForefrontSettings(
            [NotNullWhen(true)] out IValidDrawForefrontSettings? result
        ) => Impl.TryCastValidDrawForefrontSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidFixDirectionSettings(
            [NotNullWhen(true)] out IValidFixDirectionSettings? result
        ) => Impl.TryCastValidFixDirectionSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidMoveAnimationSettings(
            [NotNullWhen(true)] out IValidMoveAnimationSettings? result
        ) => Impl.TryCastValidMoveAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidReadinessAnimationSettings(
            [NotNullWhen(true)] out IValidReadinessAnimationSettings? result
        ) => Impl.TryCastValidReadinessAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidSnakeSettings(
            [NotNullWhen(true)] out IValidSnakeSettings? result
        ) => Impl.TryCastValidSnakeSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastWaitMoveCommandSettings(
            [NotNullWhen(true)] out IWaitMoveCommandSettings? result
        ) => Impl.TryCastWaitMoveCommandSettings(out result);

        #endregion

        #region Operators

        #region From

        /// <summary>
        ///     <see cref="AddValueSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            AddValueSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ApproachEventSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ApproachEventSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ApproachPositionSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ApproachPositionSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="AssignValueSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            AssignValueSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangeGraphicSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangeGraphicSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangeHeightSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangeHeightSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangePatternFifthSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangePatternFifthSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangePatternFirstSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangePatternFirstSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangePatternFourthSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangePatternFourthSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangePatternSecondSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangePatternSecondSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangePatternThirdSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangePatternThirdSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ChangePenetrationSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ChangePenetrationSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="InvalidDrawForefrontSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            InvalidDrawForefrontSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="InvalidFixDirectionSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            InvalidFixDirectionSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="InvalidMoveAnimationSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            InvalidMoveAnimationSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="InvalidReadinessAnimationSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            InvalidReadinessAnimationSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="InvalidSnakeSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            InvalidSnakeSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="JumpSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            JumpSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookDownSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookDownSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookLeftSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookLeftSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookLeftDownSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookLeftDownSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookLeftUpSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookLeftUpSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookRightSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookRightSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookRightDownSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookRightDownSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookRightUpSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookRightUpSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="LookUpSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            LookUpSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveAwayFromHeroSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveAwayFromHeroSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveDownSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveDownSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveLeftSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveLeftSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveLeftDownSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveLeftDownSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveLeftUpSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveLeftUpSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveRandomSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveRandomSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveRightSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveRightSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveRightDownSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveRightDownSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveRightUpSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveRightUpSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveTowardHeroSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveTowardHeroSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="MoveUpSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            MoveUpSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="PlaySESettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            PlaySESettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="SetAnimateSpeedSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            SetAnimateSpeedSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="SetMoveFrequencySettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            SetMoveFrequencySettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="SetMoveSpeedSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            SetMoveSpeedSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="SetStepFullSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            SetStepFullSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="SetStepHalfSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            SetStepHalfSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="StepBackwardSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            StepBackwardSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="StepForwardSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            StepForwardSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="TurnLeftSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            TurnLeftSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="TurnLorRSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            TurnLorRSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="TurnRandomSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            TurnRandomSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="TurnRightSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            TurnRightSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="TurnRoundSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            TurnRoundSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="TurnTailSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            TurnTailSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ValidDrawForefrontSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ValidDrawForefrontSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ValidFixDirectionSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ValidFixDirectionSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ValidMoveAnimationSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ValidMoveAnimationSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ValidReadinessAnimationSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ValidReadinessAnimationSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="ValidSnakeSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            ValidSnakeSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        /// <summary>
        ///     <see cref="WaitMoveCommandSettings"/> からの暗黙的型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        [return: NotNullIfNotNull(nameof(src))]
        public static implicit operator CharaMoveCommandSettings?(
            WaitMoveCommandSettings? src
        )
            => src is null
                ? null
                : new CharaMoveCommandSettings(
                    (ICharaMoveCommandSettings)src
                );

        #endregion

        #endregion
    }

    [Model(Description = "動作指定コマンド")]
    public partial class CharaMoveCommand : ICharaMoveCommand
    {
        #region Computed

        #region public

        /// <summary>変数の数</summary>
        [ImmutableProperty]
        [Pure]
        public int ValueLength => Impl.ValueLength;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>動作指定コマンド種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "default! /* 具象クラス別コンストラクタで設定する */")]
        public CharaMoveCommandCode CommandCode => Impl.CommandCode;

        /// <summary>変数の数</summary>
        [ImmutableProperty]
        public byte ValueLengthByte => Impl.ValueLengthByte;

        /// <summary>コマンド設定値リスト</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "System.Array.Empty<CharaMoveCommandValue>()")]
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => Impl.ListCommandValues;

        #endregion

        #region private

        private ICharaMoveCommand Impl { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        private CharaMoveCommand(ICharaMoveCommand impl)
        {
            Impl = impl;
            PropagatePropertyChangeEvent(
                Impl
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <remarks>
        ///     このクラスのインスタンスは直接作成せず <see cref="CharaMoveCommandFactory"/> から作成する。
        /// </remarks>
        /// <param name="settings">プロパティインタフェース</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合、
        ///     または <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/>.<see cref="ICharaMoveCommandSettings.ListCommandValues"/> の要素数が
        ///     不適切な場合。
        /// </exception>
        internal CharaMoveCommand(ICharaMoveCommandSettings settings) : this(
            new Func<ICharaMoveCommand>(() =>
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

                    throw new ArgumentException(
                        ErrorMessage.InvalidAnyCast(
                            nameof(settings),
                            nameof(IAddValueSettings),
                            nameof(IApproachEventSettings),
                            nameof(IApproachPositionSettings),
                            nameof(IAssignValueSettings),
                            nameof(IChangeGraphicSettings),
                            nameof(IChangeHeightSettings),
                            nameof(IChangePatternFifthSettings),
                            nameof(IChangePatternFirstSettings),
                            nameof(IChangePatternFourthSettings),
                            nameof(IChangePatternSecondSettings),
                            nameof(IChangePatternThirdSettings),
                            nameof(IChangePenetrationSettings),
                            nameof(IInvalidDrawForefrontSettings),
                            nameof(IInvalidFixDirectionSettings),
                            nameof(IInvalidMoveAnimationSettings),
                            nameof(IInvalidReadinessAnimationSettings),
                            nameof(IInvalidSnakeSettings),
                            nameof(IJumpSettings),
                            nameof(ILookDownSettings),
                            nameof(ILookLeftSettings),
                            nameof(ILookLeftDownSettings),
                            nameof(ILookLeftUpSettings),
                            nameof(ILookRightSettings),
                            nameof(ILookRightDownSettings),
                            nameof(ILookRightUpSettings),
                            nameof(ILookUpSettings),
                            nameof(IMoveAwayFromHeroSettings),
                            nameof(IMoveDownSettings),
                            nameof(IMoveLeftSettings),
                            nameof(IMoveLeftDownSettings),
                            nameof(IMoveLeftUpSettings),
                            nameof(IMoveRandomSettings),
                            nameof(IMoveRightSettings),
                            nameof(IMoveRightDownSettings),
                            nameof(IMoveRightUpSettings),
                            nameof(IMoveTowardHeroSettings),
                            nameof(IMoveUpSettings),
                            nameof(IPlaySESettings),
                            nameof(ISetAnimateSpeedSettings),
                            nameof(ISetMoveFrequencySettings),
                            nameof(ISetMoveSpeedSettings),
                            nameof(ISetStepFullSettings),
                            nameof(ISetStepHalfSettings),
                            nameof(IStepBackwardSettings),
                            nameof(IStepForwardSettings),
                            nameof(ITurnLeftSettings),
                            nameof(ITurnLorRSettings),
                            nameof(ITurnRandomSettings),
                            nameof(ITurnRightSettings),
                            nameof(ITurnRoundSettings),
                            nameof(ITurnTailSettings),
                            nameof(IValidDrawForefrontSettings),
                            nameof(IValidFixDirectionSettings),
                            nameof(IValidMoveAnimationSettings),
                            nameof(IValidReadinessAnimationSettings),
                            nameof(IValidSnakeSettings),
                            nameof(IWaitMoveCommandSettings)
                        )
                    );
                }
            )()
        )
        {
        }

        /// <summary>
        ///     読取専用クラスの DeepClone メソッド専用のコピーコンストラクタ
        /// </summary>
        /// <param name="src"></param>
        internal CharaMoveCommand(ReadOnlyCharaMoveCommand src)
            : this((ICharaMoveCommand)src.MutableInstance.DeepClone())
        {
        }

        /// <summary>
        ///     編集可能クラスの DeepClone メソッド専用のコピーコンストラクタ
        /// </summary>
        /// <param name="src"></param>
        private CharaMoveCommand(CharaMoveCommand src)
            : this(
                new Func<ICharaMoveCommand>(() =>
                    {
                        return src.Impl switch
                        {
                            AddValue addValue
                                => addValue.DeepClone(),
                            ApproachEvent approachEvent
                                => approachEvent.DeepClone(),
                            ApproachPosition approachPosition
                                => approachPosition.DeepClone(),
                            AssignValue assignValue
                                => assignValue.DeepClone(),
                            ChangeGraphic changeGraphic
                                => changeGraphic.DeepClone(),
                            ChangeHeight changeHeight
                                => changeHeight.DeepClone(),
                            ChangePatternFifth changePatternFifth
                                => changePatternFifth.DeepClone(),
                            ChangePatternFirst changePatternFirst
                                => changePatternFirst.DeepClone(),
                            ChangePatternFourth changePatternFourth
                                => changePatternFourth.DeepClone(),
                            ChangePatternSecond changePatternSecond
                                => changePatternSecond.DeepClone(),
                            ChangePatternThird changePatternThird
                                => changePatternThird.DeepClone(),
                            ChangePenetration changePenetration
                                => changePenetration.DeepClone(),
                            InvalidDrawForefront invalidDrawForefront
                                => invalidDrawForefront.DeepClone(),
                            InvalidFixDirection invalidFixDirection
                                => invalidFixDirection.DeepClone(),
                            InvalidMoveAnimation invalidMoveAnimation
                                => invalidMoveAnimation.DeepClone(),
                            InvalidReadinessAnimation invalidReadinessAnimation
                                => invalidReadinessAnimation.DeepClone(),
                            InvalidSnake invalidSnake
                                => invalidSnake.DeepClone(),
                            Jump jump
                                => jump.DeepClone(),
                            LookDown lookDown
                                => lookDown.DeepClone(),
                            LookLeft lookLeft
                                => lookLeft.DeepClone(),
                            LookLeftDown lookLeftDown
                                => lookLeftDown.DeepClone(),
                            LookLeftUp lookLeftUp
                                => lookLeftUp.DeepClone(),
                            LookRight lookRight
                                => lookRight.DeepClone(),
                            LookRightDown lookRightDown
                                => lookRightDown.DeepClone(),
                            LookRightUp lookRightUp
                                => lookRightUp.DeepClone(),
                            LookUp lookUp
                                => lookUp.DeepClone(),
                            MoveAwayFromHero moveAwayFromHero
                                => moveAwayFromHero.DeepClone(),
                            MoveDown moveDown
                                => moveDown.DeepClone(),
                            MoveLeft moveLeft
                                => moveLeft.DeepClone(),
                            MoveLeftDown moveLeftDown
                                => moveLeftDown.DeepClone(),
                            MoveLeftUp moveLeftUp
                                => moveLeftUp.DeepClone(),
                            MoveRandom moveRandom
                                => moveRandom.DeepClone(),
                            MoveRight moveRight
                                => moveRight.DeepClone(),
                            MoveRightDown moveRightDown
                                => moveRightDown.DeepClone(),
                            MoveRightUp moveRightUp
                                => moveRightUp.DeepClone(),
                            MoveTowardHero moveTowardHero
                                => moveTowardHero.DeepClone(),
                            MoveUp moveUp
                                => moveUp.DeepClone(),
                            PlaySE playSE
                                => playSE.DeepClone(),
                            SetAnimateSpeed setAnimateSpeed
                                => setAnimateSpeed.DeepClone(),
                            SetMoveFrequency setMoveFrequency
                                => setMoveFrequency.DeepClone(),
                            SetMoveSpeed setMoveSpeed
                                => setMoveSpeed.DeepClone(),
                            SetStepFull setStepFull
                                => setStepFull.DeepClone(),
                            SetStepHalf setStepHalf
                                => setStepHalf.DeepClone(),
                            StepBackward stepBackward
                                => stepBackward.DeepClone(),
                            StepForward stepForward
                                => stepForward.DeepClone(),
                            TurnLeft turnLeft
                                => turnLeft.DeepClone(),
                            TurnLorR turnLorR
                                => turnLorR.DeepClone(),
                            TurnRandom turnRandom
                                => turnRandom.DeepClone(),
                            TurnRight turnRight
                                => turnRight.DeepClone(),
                            TurnRound turnRound
                                => turnRound.DeepClone(),
                            TurnTail turnTail
                                => turnTail.DeepClone(),
                            ValidDrawForefront validDrawForefront
                                => validDrawForefront.DeepClone(),
                            ValidFixDirection validFixDirection
                                => validFixDirection.DeepClone(),
                            ValidMoveAnimation validMoveAnimation
                                => validMoveAnimation.DeepClone(),
                            ValidReadinessAnimation validReadinessAnimation
                                => validReadinessAnimation.DeepClone(),
                            ValidSnake validSnake
                                => validSnake.DeepClone(),
                            WaitMoveCommand waitMoveCommand
                                => waitMoveCommand.DeepClone(),
                            _ => throw new InvalidOperationException(),
                        };
                    }
                )()
            )
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     数値変数の値を取得する。
        /// </summary>
        /// <param name="index">[Range(0, 変数の数-1)] 変数インデックス</param>
        /// <returns>取得した数値</returns>
        /// <exception cref="ArgumentOutOfRangeException">インデックスが指定範囲以外の場合。</exception>
        [ImmutableMethod]
        [Pure]
        public CharaMoveCommandValue GetNumberValue(int index)
            => Impl.GetNumberValue(index);

        /// <summary>
        ///     数値変数の値を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 変数の数-1)] 変数インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> が <see langword="null"/> の場合。</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     インデックスが指定範囲以外の場合、または <paramref name="value"/> がコマンドの設定値として不適切な場合。
        /// </exception>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
            => Impl.SetNumberValue(index, value);

        /// <inheritdoc/>
        public bool ItemEquals(ICharaMoveCommandSettings? other)
            => Impl.ItemEquals(other);

        /// <inheritdoc/>
        [ImmutableMethod]
        public bool ItemEquals(IReadOnlyCharaMoveCommand? other)
            => Impl.ItemEquals(other);

        /// <summary>
        ///     VersionConfigにセットされたバージョンとイベントコマンドの内容を確認し、
        ///     イベントコマンドの内容が設定バージョンに対応していないものであれば警告ログを出力する。
        /// </summary>
        [ImmutableMethod]
        [Obsolete("バージョンチェック処理・警告表示は処理を見直す")]
        public void OutputVersionWarningLogIfNeed()
            => Impl.OutputVersionWarningLogIfNeed();

        #region TryCast

        #region Settings

        /// <inheritdoc/>
        public bool TryCastAddValueSettings([NotNullWhen(true)] out IAddValueSettings? result)
            => Impl.TryCastAddValueSettings(out result);

        /// <inheritdoc/>
        public bool TryCastApproachEventSettings([NotNullWhen(true)] out IApproachEventSettings? result)
            => Impl.TryCastApproachEventSettings(out result);

        /// <inheritdoc/>
        public bool TryCastApproachPositionSettings([NotNullWhen(true)] out IApproachPositionSettings? result)
            => Impl.TryCastApproachPositionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastAssignValueSettings([NotNullWhen(true)] out IAssignValueSettings? result)
            => Impl.TryCastAssignValueSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangeGraphicSettings([NotNullWhen(true)] out IChangeGraphicSettings? result)
            => Impl.TryCastChangeGraphicSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangeHeightSettings([NotNullWhen(true)] out IChangeHeightSettings? result)
            => Impl.TryCastChangeHeightSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangePatternFifthSettings([NotNullWhen(true)] out IChangePatternFifthSettings? result)
            => Impl.TryCastChangePatternFifthSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangePatternFirstSettings([NotNullWhen(true)] out IChangePatternFirstSettings? result)
            => Impl.TryCastChangePatternFirstSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangePatternFourthSettings([NotNullWhen(true)] out IChangePatternFourthSettings? result)
            => Impl.TryCastChangePatternFourthSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangePatternSecondSettings([NotNullWhen(true)] out IChangePatternSecondSettings? result)
            => Impl.TryCastChangePatternSecondSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangePatternThirdSettings([NotNullWhen(true)] out IChangePatternThirdSettings? result)
            => Impl.TryCastChangePatternThirdSettings(out result);

        /// <inheritdoc/>
        public bool TryCastChangePenetrationSettings([NotNullWhen(true)] out IChangePenetrationSettings? result)
            => Impl.TryCastChangePenetrationSettings(out result);

        /// <inheritdoc/>
        public bool TryCastInvalidDrawForefrontSettings([NotNullWhen(true)] out IInvalidDrawForefrontSettings? result)
            => Impl.TryCastInvalidDrawForefrontSettings(out result);

        /// <inheritdoc/>
        public bool TryCastInvalidFixDirectionSettings([NotNullWhen(true)] out IInvalidFixDirectionSettings? result)
            => Impl.TryCastInvalidFixDirectionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastInvalidMoveAnimationSettings([NotNullWhen(true)] out IInvalidMoveAnimationSettings? result)
            => Impl.TryCastInvalidMoveAnimationSettings(out result);

        /// <inheritdoc/>
        public bool TryCastInvalidReadinessAnimationSettings(
            [NotNullWhen(true)] out IInvalidReadinessAnimationSettings? result
        )
            => Impl.TryCastInvalidReadinessAnimationSettings(out result);

        /// <inheritdoc/>
        public bool TryCastInvalidSnakeSettings([NotNullWhen(true)] out IInvalidSnakeSettings? result)
            => Impl.TryCastInvalidSnakeSettings(out result);

        /// <inheritdoc/>
        public bool TryCastJumpSettings([NotNullWhen(true)] out IJumpSettings? result)
            => Impl.TryCastJumpSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookDownSettings([NotNullWhen(true)] out ILookDownSettings? result)
            => Impl.TryCastLookDownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookLeftSettings([NotNullWhen(true)] out ILookLeftSettings? result)
            => Impl.TryCastLookLeftSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookLeftDownSettings([NotNullWhen(true)] out ILookLeftDownSettings? result)
            => Impl.TryCastLookLeftDownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookLeftUpSettings([NotNullWhen(true)] out ILookLeftUpSettings? result)
            => Impl.TryCastLookLeftUpSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookRightSettings([NotNullWhen(true)] out ILookRightSettings? result)
            => Impl.TryCastLookRightSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookRightDownSettings([NotNullWhen(true)] out ILookRightDownSettings? result)
            => Impl.TryCastLookRightDownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookRightUpSettings([NotNullWhen(true)] out ILookRightUpSettings? result)
            => Impl.TryCastLookRightUpSettings(out result);

        /// <inheritdoc/>
        public bool TryCastLookUpSettings([NotNullWhen(true)] out ILookUpSettings? result)
            => Impl.TryCastLookUpSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveAwayFromHeroSettings([NotNullWhen(true)] out IMoveAwayFromHeroSettings? result)
            => Impl.TryCastMoveAwayFromHeroSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveDownSettings([NotNullWhen(true)] out IMoveDownSettings? result)
            => Impl.TryCastMoveDownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveLeftSettings([NotNullWhen(true)] out IMoveLeftSettings? result)
            => Impl.TryCastMoveLeftSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveLeftDownSettings([NotNullWhen(true)] out IMoveLeftDownSettings? result)
            => Impl.TryCastMoveLeftDownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveLeftUpSettings([NotNullWhen(true)] out IMoveLeftUpSettings? result)
            => Impl.TryCastMoveLeftUpSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveRandomSettings([NotNullWhen(true)] out IMoveRandomSettings? result)
            => Impl.TryCastMoveRandomSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveRightSettings([NotNullWhen(true)] out IMoveRightSettings? result)
            => Impl.TryCastMoveRightSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveRightDownSettings([NotNullWhen(true)] out IMoveRightDownSettings? result)
            => Impl.TryCastMoveRightDownSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveRightUpSettings([NotNullWhen(true)] out IMoveRightUpSettings? result)
            => Impl.TryCastMoveRightUpSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveTowardHeroSettings([NotNullWhen(true)] out IMoveTowardHeroSettings? result)
            => Impl.TryCastMoveTowardHeroSettings(out result);

        /// <inheritdoc/>
        public bool TryCastMoveUpSettings([NotNullWhen(true)] out IMoveUpSettings? result)
            => Impl.TryCastMoveUpSettings(out result);

        /// <inheritdoc/>
        public bool TryCastPlaySESettings([NotNullWhen(true)] out IPlaySESettings? result)
            => Impl.TryCastPlaySESettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetAnimateSpeedSettings([NotNullWhen(true)] out ISetAnimateSpeedSettings? result)
            => Impl.TryCastSetAnimateSpeedSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetMoveFrequencySettings([NotNullWhen(true)] out ISetMoveFrequencySettings? result)
            => Impl.TryCastSetMoveFrequencySettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetMoveSpeedSettings([NotNullWhen(true)] out ISetMoveSpeedSettings? result)
            => Impl.TryCastSetMoveSpeedSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStepFullSettings([NotNullWhen(true)] out ISetStepFullSettings? result)
            => Impl.TryCastSetStepFullSettings(out result);

        /// <inheritdoc/>
        public bool TryCastSetStepHalfSettings([NotNullWhen(true)] out ISetStepHalfSettings? result)
            => Impl.TryCastSetStepHalfSettings(out result);

        /// <inheritdoc/>
        public bool TryCastStepBackwardSettings([NotNullWhen(true)] out IStepBackwardSettings? result)
            => Impl.TryCastStepBackwardSettings(out result);

        /// <inheritdoc/>
        public bool TryCastStepForwardSettings([NotNullWhen(true)] out IStepForwardSettings? result)
            => Impl.TryCastStepForwardSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTurnLeftSettings([NotNullWhen(true)] out ITurnLeftSettings? result)
            => Impl.TryCastTurnLeftSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTurnLorRSettings([NotNullWhen(true)] out ITurnLorRSettings? result)
            => Impl.TryCastTurnLorRSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTurnRandomSettings([NotNullWhen(true)] out ITurnRandomSettings? result)
            => Impl.TryCastTurnRandomSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTurnRightSettings([NotNullWhen(true)] out ITurnRightSettings? result)
            => Impl.TryCastTurnRightSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTurnRoundSettings([NotNullWhen(true)] out ITurnRoundSettings? result)
            => Impl.TryCastTurnRoundSettings(out result);

        /// <inheritdoc/>
        public bool TryCastTurnTailSettings([NotNullWhen(true)] out ITurnTailSettings? result)
            => Impl.TryCastTurnTailSettings(out result);

        /// <inheritdoc/>
        public bool TryCastValidDrawForefrontSettings([NotNullWhen(true)] out IValidDrawForefrontSettings? result)
            => Impl.TryCastValidDrawForefrontSettings(out result);

        /// <inheritdoc/>
        public bool TryCastValidFixDirectionSettings([NotNullWhen(true)] out IValidFixDirectionSettings? result)
            => Impl.TryCastValidFixDirectionSettings(out result);

        /// <inheritdoc/>
        public bool TryCastValidMoveAnimationSettings([NotNullWhen(true)] out IValidMoveAnimationSettings? result)
            => Impl.TryCastValidMoveAnimationSettings(out result);

        /// <inheritdoc/>
        public bool TryCastValidReadinessAnimationSettings(
            [NotNullWhen(true)] out IValidReadinessAnimationSettings? result
        )
            => Impl.TryCastValidReadinessAnimationSettings(out result);

        /// <inheritdoc/>
        public bool TryCastValidSnakeSettings([NotNullWhen(true)] out IValidSnakeSettings? result)
            => Impl.TryCastValidSnakeSettings(out result);

        /// <inheritdoc/>
        public bool TryCastWaitMoveCommandSettings([NotNullWhen(true)] out IWaitMoveCommandSettings? result)
            => Impl.TryCastWaitMoveCommandSettings(out result);

        #endregion

        #region MutableClass

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAddValue([NotNullWhen(true)] out AddValue? result)
            => Impl.TryCastAddValue(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachEvent([NotNullWhen(true)] out ApproachEvent? result)
            => Impl.TryCastApproachEvent(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachPosition([NotNullWhen(true)] out ApproachPosition? result)
            => Impl.TryCastApproachPosition(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAssignValue([NotNullWhen(true)] out AssignValue? result)
            => Impl.TryCastAssignValue(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeGraphic([NotNullWhen(true)] out ChangeGraphic? result)
            => Impl.TryCastChangeGraphic(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeHeight([NotNullWhen(true)] out ChangeHeight? result)
            => Impl.TryCastChangeHeight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFifth([NotNullWhen(true)] out ChangePatternFifth? result)
            => Impl.TryCastChangePatternFifth(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFirst([NotNullWhen(true)] out ChangePatternFirst? result)
            => Impl.TryCastChangePatternFirst(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFourth([NotNullWhen(true)] out ChangePatternFourth? result)
            => Impl.TryCastChangePatternFourth(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternSecond([NotNullWhen(true)] out ChangePatternSecond? result)
            => Impl.TryCastChangePatternSecond(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternThird([NotNullWhen(true)] out ChangePatternThird? result)
            => Impl.TryCastChangePatternThird(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePenetration([NotNullWhen(true)] out ChangePenetration? result)
            => Impl.TryCastChangePenetration(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidDrawForefront([NotNullWhen(true)] out InvalidDrawForefront? result)
            => Impl.TryCastInvalidDrawForefront(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidFixDirection([NotNullWhen(true)] out InvalidFixDirection? result)
            => Impl.TryCastInvalidFixDirection(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidMoveAnimation([NotNullWhen(true)] out InvalidMoveAnimation? result)
            => Impl.TryCastInvalidMoveAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidReadinessAnimation([NotNullWhen(true)] out InvalidReadinessAnimation? result)
            => Impl.TryCastInvalidReadinessAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidSnake([NotNullWhen(true)] out InvalidSnake? result)
            => Impl.TryCastInvalidSnake(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastJump([NotNullWhen(true)] out Jump? result)
            => Impl.TryCastJump(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookDown([NotNullWhen(true)] out LookDown? result)
            => Impl.TryCastLookDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeft([NotNullWhen(true)] out LookLeft? result)
            => Impl.TryCastLookLeft(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftDown([NotNullWhen(true)] out LookLeftDown? result)
            => Impl.TryCastLookLeftDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftUp([NotNullWhen(true)] out LookLeftUp? result)
            => Impl.TryCastLookLeftUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRight([NotNullWhen(true)] out LookRight? result)
            => Impl.TryCastLookRight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightDown([NotNullWhen(true)] out LookRightDown? result)
            => Impl.TryCastLookRightDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightUp([NotNullWhen(true)] out LookRightUp? result)
            => Impl.TryCastLookRightUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookUp([NotNullWhen(true)] out LookUp? result)
            => Impl.TryCastLookUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveAwayFromHero([NotNullWhen(true)] out MoveAwayFromHero? result)
            => Impl.TryCastMoveAwayFromHero(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveDown([NotNullWhen(true)] out MoveDown? result)
            => Impl.TryCastMoveDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeft([NotNullWhen(true)] out MoveLeft? result)
            => Impl.TryCastMoveLeft(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftDown([NotNullWhen(true)] out MoveLeftDown? result)
            => Impl.TryCastMoveLeftDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftUp([NotNullWhen(true)] out MoveLeftUp? result)
            => Impl.TryCastMoveLeftUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRandom([NotNullWhen(true)] out MoveRandom? result)
            => Impl.TryCastMoveRandom(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRight([NotNullWhen(true)] out MoveRight? result)
            => Impl.TryCastMoveRight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightDown([NotNullWhen(true)] out MoveRightDown? result)
            => Impl.TryCastMoveRightDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightUp([NotNullWhen(true)] out MoveRightUp? result)
            => Impl.TryCastMoveRightUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveTowardHero([NotNullWhen(true)] out MoveTowardHero? result)
            => Impl.TryCastMoveTowardHero(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveUp([NotNullWhen(true)] out MoveUp? result)
            => Impl.TryCastMoveUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastPlaySE([NotNullWhen(true)] out PlaySE? result)
            => Impl.TryCastPlaySE(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetAnimateSpeed([NotNullWhen(true)] out SetAnimateSpeed? result)
            => Impl.TryCastSetAnimateSpeed(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveFrequency([NotNullWhen(true)] out SetMoveFrequency? result)
            => Impl.TryCastSetMoveFrequency(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveSpeed([NotNullWhen(true)] out SetMoveSpeed? result)
            => Impl.TryCastSetMoveSpeed(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepFull([NotNullWhen(true)] out SetStepFull? result)
            => Impl.TryCastSetStepFull(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepHalf([NotNullWhen(true)] out SetStepHalf? result)
            => Impl.TryCastSetStepHalf(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepBackward([NotNullWhen(true)] out StepBackward? result)
            => Impl.TryCastStepBackward(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepForward([NotNullWhen(true)] out StepForward? result)
            => Impl.TryCastStepForward(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLeft([NotNullWhen(true)] out TurnLeft? result)
            => Impl.TryCastTurnLeft(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLorR([NotNullWhen(true)] out TurnLorR? result)
            => Impl.TryCastTurnLorR(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRandom([NotNullWhen(true)] out TurnRandom? result)
            => Impl.TryCastTurnRandom(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRight([NotNullWhen(true)] out TurnRight? result)
            => Impl.TryCastTurnRight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRound([NotNullWhen(true)] out TurnRound? result)
            => Impl.TryCastTurnRound(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnTail([NotNullWhen(true)] out TurnTail? result)
            => Impl.TryCastTurnTail(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidDrawForefront([NotNullWhen(true)] out ValidDrawForefront? result)
            => Impl.TryCastValidDrawForefront(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidFixDirection([NotNullWhen(true)] out ValidFixDirection? result)
            => Impl.TryCastValidFixDirection(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidMoveAnimation([NotNullWhen(true)] out ValidMoveAnimation? result)
            => Impl.TryCastValidMoveAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidReadinessAnimation([NotNullWhen(true)] out ValidReadinessAnimation? result)
            => Impl.TryCastValidReadinessAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidSnake([NotNullWhen(true)] out ValidSnake? result)
            => Impl.TryCastValidSnake(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastWaitMoveCommand([NotNullWhen(true)] out WaitMoveCommand? result)
            => Impl.TryCastWaitMoveCommand(out result);

        #endregion

        #region ImmutableClass

        bool IReadOnlyCharaMoveCommand.TryCastAddValue([NotNullWhen(true)] out ReadOnlyAddValue? result)
            => Impl.TryCastAddValue(out result);

        bool IReadOnlyCharaMoveCommand.TryCastApproachEvent([NotNullWhen(true)] out ReadOnlyApproachEvent? result)
            => Impl.TryCastApproachEvent(out result);

        bool IReadOnlyCharaMoveCommand.TryCastApproachPosition([NotNullWhen(true)] out ReadOnlyApproachPosition? result)
            => Impl.TryCastApproachPosition(out result);

        bool IReadOnlyCharaMoveCommand.TryCastAssignValue([NotNullWhen(true)] out ReadOnlyAssignValue? result)
            => Impl.TryCastAssignValue(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangeGraphic([NotNullWhen(true)] out ReadOnlyChangeGraphic? result)
            => Impl.TryCastChangeGraphic(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangeHeight([NotNullWhen(true)] out ReadOnlyChangeHeight? result)
            => Impl.TryCastChangeHeight(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangePatternFifth(
            [NotNullWhen(true)] out ReadOnlyChangePatternFifth? result
        )
            => Impl.TryCastChangePatternFifth(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangePatternFirst(
            [NotNullWhen(true)] out ReadOnlyChangePatternFirst? result
        )
            => Impl.TryCastChangePatternFirst(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangePatternFourth(
            [NotNullWhen(true)] out ReadOnlyChangePatternFourth? result
        )
            => Impl.TryCastChangePatternFourth(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangePatternSecond(
            [NotNullWhen(true)] out ReadOnlyChangePatternSecond? result
        )
            => Impl.TryCastChangePatternSecond(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangePatternThird(
            [NotNullWhen(true)] out ReadOnlyChangePatternThird? result
        )
            => Impl.TryCastChangePatternThird(out result);

        bool IReadOnlyCharaMoveCommand.TryCastChangePenetration(
            [NotNullWhen(true)] out ReadOnlyChangePenetration? result
        )
            => Impl.TryCastChangePenetration(out result);

        bool IReadOnlyCharaMoveCommand.TryCastInvalidDrawForefront(
            [NotNullWhen(true)] out ReadOnlyInvalidDrawForefront? result
        )
            => Impl.TryCastInvalidDrawForefront(out result);

        bool IReadOnlyCharaMoveCommand.TryCastInvalidFixDirection(
            [NotNullWhen(true)] out ReadOnlyInvalidFixDirection? result
        )
            => Impl.TryCastInvalidFixDirection(out result);

        bool IReadOnlyCharaMoveCommand.TryCastInvalidMoveAnimation(
            [NotNullWhen(true)] out ReadOnlyInvalidMoveAnimation? result
        )
            => Impl.TryCastInvalidMoveAnimation(out result);

        bool IReadOnlyCharaMoveCommand.TryCastInvalidReadinessAnimation(
            [NotNullWhen(true)] out ReadOnlyInvalidReadinessAnimation? result
        )
            => Impl.TryCastInvalidReadinessAnimation(out result);

        bool IReadOnlyCharaMoveCommand.TryCastInvalidSnake([NotNullWhen(true)] out ReadOnlyInvalidSnake? result)
            => Impl.TryCastInvalidSnake(out result);

        bool IReadOnlyCharaMoveCommand.TryCastJump([NotNullWhen(true)] out ReadOnlyJump? result)
            => Impl.TryCastJump(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookDown([NotNullWhen(true)] out ReadOnlyLookDown? result)
            => Impl.TryCastLookDown(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookLeft([NotNullWhen(true)] out ReadOnlyLookLeft? result)
            => Impl.TryCastLookLeft(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookLeftDown([NotNullWhen(true)] out ReadOnlyLookLeftDown? result)
            => Impl.TryCastLookLeftDown(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookLeftUp([NotNullWhen(true)] out ReadOnlyLookLeftUp? result)
            => Impl.TryCastLookLeftUp(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookRight([NotNullWhen(true)] out ReadOnlyLookRight? result)
            => Impl.TryCastLookRight(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookRightDown([NotNullWhen(true)] out ReadOnlyLookRightDown? result)
            => Impl.TryCastLookRightDown(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookRightUp([NotNullWhen(true)] out ReadOnlyLookRightUp? result)
            => Impl.TryCastLookRightUp(out result);

        bool IReadOnlyCharaMoveCommand.TryCastLookUp([NotNullWhen(true)] out ReadOnlyLookUp? result)
            => Impl.TryCastLookUp(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveAwayFromHero([NotNullWhen(true)] out ReadOnlyMoveAwayFromHero? result)
            => Impl.TryCastMoveAwayFromHero(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveDown([NotNullWhen(true)] out ReadOnlyMoveDown? result)
            => Impl.TryCastMoveDown(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveLeft([NotNullWhen(true)] out ReadOnlyMoveLeft? result)
            => Impl.TryCastMoveLeft(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveLeftDown([NotNullWhen(true)] out ReadOnlyMoveLeftDown? result)
            => Impl.TryCastMoveLeftDown(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveLeftUp([NotNullWhen(true)] out ReadOnlyMoveLeftUp? result)
            => Impl.TryCastMoveLeftUp(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveRandom([NotNullWhen(true)] out ReadOnlyMoveRandom? result)
            => Impl.TryCastMoveRandom(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveRight([NotNullWhen(true)] out ReadOnlyMoveRight? result)
            => Impl.TryCastMoveRight(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveRightDown([NotNullWhen(true)] out ReadOnlyMoveRightDown? result)
            => Impl.TryCastMoveRightDown(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveRightUp([NotNullWhen(true)] out ReadOnlyMoveRightUp? result)
            => Impl.TryCastMoveRightUp(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveTowardHero([NotNullWhen(true)] out ReadOnlyMoveTowardHero? result)
            => Impl.TryCastMoveTowardHero(out result);

        bool IReadOnlyCharaMoveCommand.TryCastMoveUp([NotNullWhen(true)] out ReadOnlyMoveUp? result)
            => Impl.TryCastMoveUp(out result);

        bool IReadOnlyCharaMoveCommand.TryCastPlaySE([NotNullWhen(true)] out ReadOnlyPlaySE? result)
            => Impl.TryCastPlaySE(out result);

        bool IReadOnlyCharaMoveCommand.TryCastSetAnimateSpeed([NotNullWhen(true)] out ReadOnlySetAnimateSpeed? result)
            => Impl.TryCastSetAnimateSpeed(out result);

        bool IReadOnlyCharaMoveCommand.TryCastSetMoveFrequency([NotNullWhen(true)] out ReadOnlySetMoveFrequency? result)
            => Impl.TryCastSetMoveFrequency(out result);

        bool IReadOnlyCharaMoveCommand.TryCastSetMoveSpeed([NotNullWhen(true)] out ReadOnlySetMoveSpeed? result)
            => Impl.TryCastSetMoveSpeed(out result);

        bool IReadOnlyCharaMoveCommand.TryCastSetStepFull([NotNullWhen(true)] out ReadOnlySetStepFull? result)
            => Impl.TryCastSetStepFull(out result);

        bool IReadOnlyCharaMoveCommand.TryCastSetStepHalf([NotNullWhen(true)] out ReadOnlySetStepHalf? result)
            => Impl.TryCastSetStepHalf(out result);

        bool IReadOnlyCharaMoveCommand.TryCastStepBackward([NotNullWhen(true)] out ReadOnlyStepBackward? result)
            => Impl.TryCastStepBackward(out result);

        bool IReadOnlyCharaMoveCommand.TryCastStepForward([NotNullWhen(true)] out ReadOnlyStepForward? result)
            => Impl.TryCastStepForward(out result);

        bool IReadOnlyCharaMoveCommand.TryCastTurnLeft([NotNullWhen(true)] out ReadOnlyTurnLeft? result)
            => Impl.TryCastTurnLeft(out result);

        bool IReadOnlyCharaMoveCommand.TryCastTurnLorR([NotNullWhen(true)] out ReadOnlyTurnLorR? result)
            => Impl.TryCastTurnLorR(out result);

        bool IReadOnlyCharaMoveCommand.TryCastTurnRandom([NotNullWhen(true)] out ReadOnlyTurnRandom? result)
            => Impl.TryCastTurnRandom(out result);

        bool IReadOnlyCharaMoveCommand.TryCastTurnRight([NotNullWhen(true)] out ReadOnlyTurnRight? result)
            => Impl.TryCastTurnRight(out result);

        bool IReadOnlyCharaMoveCommand.TryCastTurnRound([NotNullWhen(true)] out ReadOnlyTurnRound? result)
            => Impl.TryCastTurnRound(out result);

        bool IReadOnlyCharaMoveCommand.TryCastTurnTail([NotNullWhen(true)] out ReadOnlyTurnTail? result)
            => Impl.TryCastTurnTail(out result);

        bool IReadOnlyCharaMoveCommand.TryCastValidDrawForefront(
            [NotNullWhen(true)] out ReadOnlyValidDrawForefront? result
        )
            => Impl.TryCastValidDrawForefront(out result);

        bool IReadOnlyCharaMoveCommand.TryCastValidFixDirection(
            [NotNullWhen(true)] out ReadOnlyValidFixDirection? result
        )
            => Impl.TryCastValidFixDirection(out result);

        bool IReadOnlyCharaMoveCommand.TryCastValidMoveAnimation(
            [NotNullWhen(true)] out ReadOnlyValidMoveAnimation? result
        )
            => Impl.TryCastValidMoveAnimation(out result);

        bool IReadOnlyCharaMoveCommand.TryCastValidReadinessAnimation(
            [NotNullWhen(true)] out ReadOnlyValidReadinessAnimation? result
        )
            => Impl.TryCastValidReadinessAnimation(out result);

        bool IReadOnlyCharaMoveCommand.TryCastValidSnake([NotNullWhen(true)] out ReadOnlyValidSnake? result)
            => Impl.TryCastValidSnake(out result);

        bool IReadOnlyCharaMoveCommand.TryCastWaitMoveCommand([NotNullWhen(true)] out ReadOnlyWaitMoveCommand? result)
            => Impl.TryCastWaitMoveCommand(out result);

        #endregion

        #endregion

        #endregion

        #endregion
    }

    public partial class ReadOnlyCharaMoveCommand : IReadOnlyCharaMoveCommand
    {
        #region TryCast

        #region Settings

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAddValueSettings([NotNullWhen(true)] out IAddValueSettings? result)
            => MutableInstance.TryCastAddValueSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachEventSettings([NotNullWhen(true)] out IApproachEventSettings? result)
            => MutableInstance.TryCastApproachEventSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachPositionSettings([NotNullWhen(true)] out IApproachPositionSettings? result)
            => MutableInstance.TryCastApproachPositionSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAssignValueSettings([NotNullWhen(true)] out IAssignValueSettings? result)
            => MutableInstance.TryCastAssignValueSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeGraphicSettings([NotNullWhen(true)] out IChangeGraphicSettings? result)
            => MutableInstance.TryCastChangeGraphicSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeHeightSettings([NotNullWhen(true)] out IChangeHeightSettings? result)
            => MutableInstance.TryCastChangeHeightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFifthSettings([NotNullWhen(true)] out IChangePatternFifthSettings? result)
            => MutableInstance.TryCastChangePatternFifthSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFirstSettings([NotNullWhen(true)] out IChangePatternFirstSettings? result)
            => MutableInstance.TryCastChangePatternFirstSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFourthSettings([NotNullWhen(true)] out IChangePatternFourthSettings? result)
            => MutableInstance.TryCastChangePatternFourthSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternSecondSettings([NotNullWhen(true)] out IChangePatternSecondSettings? result)
            => MutableInstance.TryCastChangePatternSecondSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternThirdSettings([NotNullWhen(true)] out IChangePatternThirdSettings? result)
            => MutableInstance.TryCastChangePatternThirdSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePenetrationSettings([NotNullWhen(true)] out IChangePenetrationSettings? result)
            => MutableInstance.TryCastChangePenetrationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidDrawForefrontSettings([NotNullWhen(true)] out IInvalidDrawForefrontSettings? result)
            => MutableInstance.TryCastInvalidDrawForefrontSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidFixDirectionSettings([NotNullWhen(true)] out IInvalidFixDirectionSettings? result)
            => MutableInstance.TryCastInvalidFixDirectionSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidMoveAnimationSettings([NotNullWhen(true)] out IInvalidMoveAnimationSettings? result)
            => MutableInstance.TryCastInvalidMoveAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidReadinessAnimationSettings(
            [NotNullWhen(true)] out IInvalidReadinessAnimationSettings? result
        ) => MutableInstance.TryCastInvalidReadinessAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidSnakeSettings([NotNullWhen(true)] out IInvalidSnakeSettings? result)
            => MutableInstance.TryCastInvalidSnakeSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastJumpSettings([NotNullWhen(true)] out IJumpSettings? result)
            => MutableInstance.TryCastJumpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookDownSettings([NotNullWhen(true)] out ILookDownSettings? result)
            => MutableInstance.TryCastLookDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftSettings([NotNullWhen(true)] out ILookLeftSettings? result)
            => MutableInstance.TryCastLookLeftSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftDownSettings([NotNullWhen(true)] out ILookLeftDownSettings? result)
            => MutableInstance.TryCastLookLeftDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftUpSettings([NotNullWhen(true)] out ILookLeftUpSettings? result)
            => MutableInstance.TryCastLookLeftUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightSettings([NotNullWhen(true)] out ILookRightSettings? result)
            => MutableInstance.TryCastLookRightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightDownSettings([NotNullWhen(true)] out ILookRightDownSettings? result)
            => MutableInstance.TryCastLookRightDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightUpSettings([NotNullWhen(true)] out ILookRightUpSettings? result)
            => MutableInstance.TryCastLookRightUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookUpSettings([NotNullWhen(true)] out ILookUpSettings? result)
            => MutableInstance.TryCastLookUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveAwayFromHeroSettings([NotNullWhen(true)] out IMoveAwayFromHeroSettings? result)
            => MutableInstance.TryCastMoveAwayFromHeroSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveDownSettings([NotNullWhen(true)] out IMoveDownSettings? result)
            => MutableInstance.TryCastMoveDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftSettings([NotNullWhen(true)] out IMoveLeftSettings? result)
            => MutableInstance.TryCastMoveLeftSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftDownSettings([NotNullWhen(true)] out IMoveLeftDownSettings? result)
            => MutableInstance.TryCastMoveLeftDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftUpSettings([NotNullWhen(true)] out IMoveLeftUpSettings? result)
            => MutableInstance.TryCastMoveLeftUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRandomSettings([NotNullWhen(true)] out IMoveRandomSettings? result)
            => MutableInstance.TryCastMoveRandomSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightSettings([NotNullWhen(true)] out IMoveRightSettings? result)
            => MutableInstance.TryCastMoveRightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightDownSettings([NotNullWhen(true)] out IMoveRightDownSettings? result)
            => MutableInstance.TryCastMoveRightDownSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightUpSettings([NotNullWhen(true)] out IMoveRightUpSettings? result)
            => MutableInstance.TryCastMoveRightUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveTowardHeroSettings([NotNullWhen(true)] out IMoveTowardHeroSettings? result)
            => MutableInstance.TryCastMoveTowardHeroSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveUpSettings([NotNullWhen(true)] out IMoveUpSettings? result)
            => MutableInstance.TryCastMoveUpSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastPlaySESettings([NotNullWhen(true)] out IPlaySESettings? result)
            => MutableInstance.TryCastPlaySESettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetAnimateSpeedSettings([NotNullWhen(true)] out ISetAnimateSpeedSettings? result)
            => MutableInstance.TryCastSetAnimateSpeedSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveFrequencySettings([NotNullWhen(true)] out ISetMoveFrequencySettings? result)
            => MutableInstance.TryCastSetMoveFrequencySettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveSpeedSettings([NotNullWhen(true)] out ISetMoveSpeedSettings? result)
            => MutableInstance.TryCastSetMoveSpeedSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepFullSettings([NotNullWhen(true)] out ISetStepFullSettings? result)
            => MutableInstance.TryCastSetStepFullSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepHalfSettings([NotNullWhen(true)] out ISetStepHalfSettings? result)
            => MutableInstance.TryCastSetStepHalfSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepBackwardSettings([NotNullWhen(true)] out IStepBackwardSettings? result)
            => MutableInstance.TryCastStepBackwardSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepForwardSettings([NotNullWhen(true)] out IStepForwardSettings? result)
            => MutableInstance.TryCastStepForwardSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLeftSettings([NotNullWhen(true)] out ITurnLeftSettings? result)
            => MutableInstance.TryCastTurnLeftSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLorRSettings([NotNullWhen(true)] out ITurnLorRSettings? result)
            => MutableInstance.TryCastTurnLorRSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRandomSettings([NotNullWhen(true)] out ITurnRandomSettings? result)
            => MutableInstance.TryCastTurnRandomSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRightSettings([NotNullWhen(true)] out ITurnRightSettings? result)
            => MutableInstance.TryCastTurnRightSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRoundSettings([NotNullWhen(true)] out ITurnRoundSettings? result)
            => MutableInstance.TryCastTurnRoundSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnTailSettings([NotNullWhen(true)] out ITurnTailSettings? result)
            => MutableInstance.TryCastTurnTailSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidDrawForefrontSettings([NotNullWhen(true)] out IValidDrawForefrontSettings? result)
            => MutableInstance.TryCastValidDrawForefrontSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidFixDirectionSettings([NotNullWhen(true)] out IValidFixDirectionSettings? result)
            => MutableInstance.TryCastValidFixDirectionSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidMoveAnimationSettings([NotNullWhen(true)] out IValidMoveAnimationSettings? result)
            => MutableInstance.TryCastValidMoveAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidReadinessAnimationSettings(
            [NotNullWhen(true)] out IValidReadinessAnimationSettings? result
        ) => MutableInstance.TryCastValidReadinessAnimationSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidSnakeSettings([NotNullWhen(true)] out IValidSnakeSettings? result)
            => MutableInstance.TryCastValidSnakeSettings(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastWaitMoveCommandSettings([NotNullWhen(true)] out IWaitMoveCommandSettings? result)
            => MutableInstance.TryCastWaitMoveCommandSettings(out result);

        #endregion

        #region Immutable

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAddValue([NotNullWhen(true)] out ReadOnlyAddValue? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastAddValue(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachEvent([NotNullWhen(true)] out ReadOnlyApproachEvent? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastApproachEvent(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastApproachPosition([NotNullWhen(true)] out ReadOnlyApproachPosition? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastApproachPosition(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastAssignValue([NotNullWhen(true)] out ReadOnlyAssignValue? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastAssignValue(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeGraphic([NotNullWhen(true)] out ReadOnlyChangeGraphic? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangeGraphic(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangeHeight([NotNullWhen(true)] out ReadOnlyChangeHeight? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangeHeight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFifth([NotNullWhen(true)] out ReadOnlyChangePatternFifth? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangePatternFifth(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFirst([NotNullWhen(true)] out ReadOnlyChangePatternFirst? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangePatternFirst(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternFourth([NotNullWhen(true)] out ReadOnlyChangePatternFourth? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangePatternFourth(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternSecond([NotNullWhen(true)] out ReadOnlyChangePatternSecond? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangePatternSecond(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePatternThird([NotNullWhen(true)] out ReadOnlyChangePatternThird? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangePatternThird(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastChangePenetration([NotNullWhen(true)] out ReadOnlyChangePenetration? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastChangePenetration(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidDrawForefront([NotNullWhen(true)] out ReadOnlyInvalidDrawForefront? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastInvalidDrawForefront(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidFixDirection([NotNullWhen(true)] out ReadOnlyInvalidFixDirection? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastInvalidFixDirection(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidMoveAnimation([NotNullWhen(true)] out ReadOnlyInvalidMoveAnimation? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastInvalidMoveAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidReadinessAnimation([NotNullWhen(true)] out ReadOnlyInvalidReadinessAnimation? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastInvalidReadinessAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastInvalidSnake([NotNullWhen(true)] out ReadOnlyInvalidSnake? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastInvalidSnake(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastJump([NotNullWhen(true)] out ReadOnlyJump? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastJump(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookDown([NotNullWhen(true)] out ReadOnlyLookDown? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeft([NotNullWhen(true)] out ReadOnlyLookLeft? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookLeft(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftDown([NotNullWhen(true)] out ReadOnlyLookLeftDown? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookLeftDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookLeftUp([NotNullWhen(true)] out ReadOnlyLookLeftUp? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookLeftUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRight([NotNullWhen(true)] out ReadOnlyLookRight? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookRight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightDown([NotNullWhen(true)] out ReadOnlyLookRightDown? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookRightDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookRightUp([NotNullWhen(true)] out ReadOnlyLookRightUp? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookRightUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastLookUp([NotNullWhen(true)] out ReadOnlyLookUp? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastLookUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveAwayFromHero([NotNullWhen(true)] out ReadOnlyMoveAwayFromHero? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveAwayFromHero(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveDown([NotNullWhen(true)] out ReadOnlyMoveDown? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeft([NotNullWhen(true)] out ReadOnlyMoveLeft? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveLeft(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftDown([NotNullWhen(true)] out ReadOnlyMoveLeftDown? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveLeftDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveLeftUp([NotNullWhen(true)] out ReadOnlyMoveLeftUp? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveLeftUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRandom([NotNullWhen(true)] out ReadOnlyMoveRandom? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveRandom(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRight([NotNullWhen(true)] out ReadOnlyMoveRight? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveRight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightDown([NotNullWhen(true)] out ReadOnlyMoveRightDown? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveRightDown(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveRightUp([NotNullWhen(true)] out ReadOnlyMoveRightUp? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveRightUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveTowardHero([NotNullWhen(true)] out ReadOnlyMoveTowardHero? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveTowardHero(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastMoveUp([NotNullWhen(true)] out ReadOnlyMoveUp? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastMoveUp(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastPlaySE([NotNullWhen(true)] out ReadOnlyPlaySE? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastPlaySE(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetAnimateSpeed([NotNullWhen(true)] out ReadOnlySetAnimateSpeed? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastSetAnimateSpeed(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveFrequency([NotNullWhen(true)] out ReadOnlySetMoveFrequency? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastSetMoveFrequency(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetMoveSpeed([NotNullWhen(true)] out ReadOnlySetMoveSpeed? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastSetMoveSpeed(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepFull([NotNullWhen(true)] out ReadOnlySetStepFull? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastSetStepFull(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastSetStepHalf([NotNullWhen(true)] out ReadOnlySetStepHalf? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastSetStepHalf(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepBackward([NotNullWhen(true)] out ReadOnlyStepBackward? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastStepBackward(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastStepForward([NotNullWhen(true)] out ReadOnlyStepForward? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastStepForward(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLeft([NotNullWhen(true)] out ReadOnlyTurnLeft? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastTurnLeft(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnLorR([NotNullWhen(true)] out ReadOnlyTurnLorR? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastTurnLorR(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRandom([NotNullWhen(true)] out ReadOnlyTurnRandom? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastTurnRandom(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRight([NotNullWhen(true)] out ReadOnlyTurnRight? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastTurnRight(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnRound([NotNullWhen(true)] out ReadOnlyTurnRound? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastTurnRound(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastTurnTail([NotNullWhen(true)] out ReadOnlyTurnTail? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastTurnTail(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidDrawForefront([NotNullWhen(true)] out ReadOnlyValidDrawForefront? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastValidDrawForefront(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidFixDirection([NotNullWhen(true)] out ReadOnlyValidFixDirection? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastValidFixDirection(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidMoveAnimation([NotNullWhen(true)] out ReadOnlyValidMoveAnimation? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastValidMoveAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidReadinessAnimation([NotNullWhen(true)] out ReadOnlyValidReadinessAnimation? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastValidReadinessAnimation(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastValidSnake([NotNullWhen(true)] out ReadOnlyValidSnake? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastValidSnake(out result);

        /// <inheritdoc/>
        [Pure]
        public bool TryCastWaitMoveCommand([NotNullWhen(true)] out ReadOnlyWaitMoveCommand? result)
            => ((IReadOnlyCharaMoveCommand)MutableInstance).TryCastWaitMoveCommand(out result);

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : ICharaMoveCommand.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     【読取専用】キャラ動作指定コマンドインタフェース
    /// </summary>
    /// <remarks>
    ///     <see cref="ReadOnlyAddValue"/>,
    ///     <see cref="ReadOnlyApproachEvent"/>,
    ///     <see cref="ReadOnlyApproachPosition"/>,
    ///     <see cref="ReadOnlyAssignValue"/>,
    ///     <see cref="ReadOnlyChangeGraphic"/>,
    ///     <see cref="ReadOnlyChangeHeight"/>,
    ///     <see cref="ReadOnlyChangePatternFifth"/>,
    ///     <see cref="ReadOnlyChangePatternFirst"/>,
    ///     <see cref="ReadOnlyChangePatternFourth"/>,
    ///     <see cref="ReadOnlyChangePatternSecond"/>,
    ///     <see cref="ReadOnlyChangePatternThird"/>,
    ///     <see cref="ReadOnlyChangePenetration"/>,
    ///     <see cref="ReadOnlyInvalidDrawForefront"/>,
    ///     <see cref="ReadOnlyInvalidFixDirection"/>,
    ///     <see cref="ReadOnlyInvalidMoveAnimation"/>,
    ///     <see cref="ReadOnlyInvalidReadinessAnimation"/>,
    ///     <see cref="ReadOnlyInvalidSnake"/>,
    ///     <see cref="ReadOnlyJump"/>,
    ///     <see cref="ReadOnlyLookDown"/>,
    ///     <see cref="ReadOnlyLookLeft"/>,
    ///     <see cref="ReadOnlyLookLeftDown"/>,
    ///     <see cref="ReadOnlyLookLeftUp"/>,
    ///     <see cref="ReadOnlyLookRight"/>,
    ///     <see cref="ReadOnlyLookRightDown"/>,
    ///     <see cref="ReadOnlyLookRightUp"/>,
    ///     <see cref="ReadOnlyLookUp"/>,
    ///     <see cref="ReadOnlyMoveAwayFromHero"/>,
    ///     <see cref="ReadOnlyMoveDown"/>,
    ///     <see cref="ReadOnlyMoveLeft"/>,
    ///     <see cref="ReadOnlyMoveLeftDown"/>,
    ///     <see cref="ReadOnlyMoveLeftUp"/>,
    ///     <see cref="ReadOnlyMoveRandom"/>,
    ///     <see cref="ReadOnlyMoveRight"/>,
    ///     <see cref="ReadOnlyMoveRightDown"/>,
    ///     <see cref="ReadOnlyMoveRightUp"/>,
    ///     <see cref="ReadOnlyMoveTowardHero"/>,
    ///     <see cref="ReadOnlyMoveUp"/>,
    ///     <see cref="ReadOnlyPlaySE"/>,
    ///     <see cref="ReadOnlySetAnimateSpeed"/>,
    ///     <see cref="ReadOnlySetMoveFrequency"/>,
    ///     <see cref="ReadOnlySetMoveSpeed"/>,
    ///     <see cref="ReadOnlySetStepFull"/>,
    ///     <see cref="ReadOnlySetStepHalf"/>,
    ///     <see cref="ReadOnlyStepBackward"/>,
    ///     <see cref="ReadOnlyStepForward"/>,
    ///     <see cref="ReadOnlyTurnLeft"/>,
    ///     <see cref="ReadOnlyTurnLorR"/>,
    ///     <see cref="ReadOnlyTurnRandom"/>,
    ///     <see cref="ReadOnlyTurnRight"/>,
    ///     <see cref="ReadOnlyTurnRound"/>,
    ///     <see cref="ReadOnlyTurnTail"/>,
    ///     <see cref="ReadOnlyValidDrawForefront"/>,
    ///     <see cref="ReadOnlyValidFixDirection"/>,
    ///     <see cref="ReadOnlyValidMoveAnimation"/>,
    ///     <see cref="ReadOnlyValidReadinessAnimation"/>,
    ///     <see cref="ReadOnlyValidSnake"/>,
    ///     <see cref="ReadOnlyWaitMoveCommand"/>
    ///     のいずれかにキャスト可能。
    /// </remarks>
    public interface IReadOnlyCharaMoveCommand :
        ICharaMoveCommandSettings,
        INotifyPropertyChanged,
        IEqualityComparable<IReadOnlyCharaMoveCommand>
    {
        /// <summary>変数の数（Byte）</summary>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [Pure]
        byte ValueLengthByte { get; }

        /// <summary>変数の数</summary>
        [Pure]
        int ValueLength { get; }

        /// <summary>インデックスを指定して数値を取得する。</summary>
        /// <param name="index">インデックス</param>
        /// <returns>インデックスに対応した数値</returns>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [Pure]
        CharaMoveCommandValue GetNumberValue(int index);

        /// <summary>
        ///     VersionConfigにセットされたバージョンとイベントコマンドの内容を確認し、
        ///     イベントコマンドの内容が設定バージョンに対応していないものであれば警告ログを出力する。
        /// </summary>
        [Obsolete("バージョンチェック処理・警告表示は処理を見直す")]
        void OutputVersionWarningLogIfNeed();

        #region TryCast

        /// <summary>
        ///     <see cref="ReadOnlyAddValue"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastAddValue(
            [NotNullWhen(true)] out ReadOnlyAddValue? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyApproachEvent"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastApproachEvent(
            [NotNullWhen(true)] out ReadOnlyApproachEvent? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyApproachPosition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastApproachPosition(
            [NotNullWhen(true)] out ReadOnlyApproachPosition? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyAssignValue"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastAssignValue(
            [NotNullWhen(true)] out ReadOnlyAssignValue? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangeGraphic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeGraphic(
            [NotNullWhen(true)] out ReadOnlyChangeGraphic? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangeHeight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeHeight(
            [NotNullWhen(true)] out ReadOnlyChangeHeight? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangePatternFifth"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternFifth(
            [NotNullWhen(true)] out ReadOnlyChangePatternFifth? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangePatternFirst"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternFirst(
            [NotNullWhen(true)] out ReadOnlyChangePatternFirst? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangePatternFourth"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternFourth(
            [NotNullWhen(true)] out ReadOnlyChangePatternFourth? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangePatternSecond"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternSecond(
            [NotNullWhen(true)] out ReadOnlyChangePatternSecond? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangePatternThird"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternThird(
            [NotNullWhen(true)] out ReadOnlyChangePatternThird? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyChangePenetration"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePenetration(
            [NotNullWhen(true)] out ReadOnlyChangePenetration? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyInvalidDrawForefront"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidDrawForefront(
            [NotNullWhen(true)] out ReadOnlyInvalidDrawForefront? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyInvalidFixDirection"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidFixDirection(
            [NotNullWhen(true)] out ReadOnlyInvalidFixDirection? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyInvalidMoveAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidMoveAnimation(
            [NotNullWhen(true)] out ReadOnlyInvalidMoveAnimation? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyInvalidReadinessAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidReadinessAnimation(
            [NotNullWhen(true)] out ReadOnlyInvalidReadinessAnimation? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyInvalidSnake"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidSnake(
            [NotNullWhen(true)] out ReadOnlyInvalidSnake? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyJump"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastJump(
            [NotNullWhen(true)] out ReadOnlyJump? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookDown(
            [NotNullWhen(true)] out ReadOnlyLookDown? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookLeft"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookLeft(
            [NotNullWhen(true)] out ReadOnlyLookLeft? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookLeftDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookLeftDown(
            [NotNullWhen(true)] out ReadOnlyLookLeftDown? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookLeftUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookLeftUp(
            [NotNullWhen(true)] out ReadOnlyLookLeftUp? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookRight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookRight(
            [NotNullWhen(true)] out ReadOnlyLookRight? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookRightDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookRightDown(
            [NotNullWhen(true)] out ReadOnlyLookRightDown? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookRightUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookRightUp(
            [NotNullWhen(true)] out ReadOnlyLookRightUp? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyLookUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookUp(
            [NotNullWhen(true)] out ReadOnlyLookUp? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveAwayFromHero"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveAwayFromHero(
            [NotNullWhen(true)] out ReadOnlyMoveAwayFromHero? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDown(
            [NotNullWhen(true)] out ReadOnlyMoveDown? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveLeft"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveLeft(
            [NotNullWhen(true)] out ReadOnlyMoveLeft? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveLeftDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveLeftDown(
            [NotNullWhen(true)] out ReadOnlyMoveLeftDown? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveLeftUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveLeftUp(
            [NotNullWhen(true)] out ReadOnlyMoveLeftUp? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveRandom"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRandom(
            [NotNullWhen(true)] out ReadOnlyMoveRandom? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveRight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRight(
            [NotNullWhen(true)] out ReadOnlyMoveRight? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveRightDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRightDown(
            [NotNullWhen(true)] out ReadOnlyMoveRightDown? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveRightUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRightUp(
            [NotNullWhen(true)] out ReadOnlyMoveRightUp? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveTowardHero"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveTowardHero(
            [NotNullWhen(true)] out ReadOnlyMoveTowardHero? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyMoveUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveUp(
            [NotNullWhen(true)] out ReadOnlyMoveUp? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyPlaySE"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPlaySE(
            [NotNullWhen(true)] out ReadOnlyPlaySE? result
        );

        /// <summary>
        ///     <see cref="ReadOnlySetAnimateSpeed"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetAnimateSpeed(
            [NotNullWhen(true)] out ReadOnlySetAnimateSpeed? result
        );

        /// <summary>
        ///     <see cref="ReadOnlySetMoveFrequency"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetMoveFrequency(
            [NotNullWhen(true)] out ReadOnlySetMoveFrequency? result
        );

        /// <summary>
        ///     <see cref="ReadOnlySetMoveSpeed"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetMoveSpeed(
            [NotNullWhen(true)] out ReadOnlySetMoveSpeed? result
        );

        /// <summary>
        ///     <see cref="ReadOnlySetStepFull"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStepFull(
            [NotNullWhen(true)] out ReadOnlySetStepFull? result
        );

        /// <summary>
        ///     <see cref="ReadOnlySetStepHalf"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStepHalf(
            [NotNullWhen(true)] out ReadOnlySetStepHalf? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyStepBackward"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStepBackward(
            [NotNullWhen(true)] out ReadOnlyStepBackward? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyStepForward"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStepForward(
            [NotNullWhen(true)] out ReadOnlyStepForward? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyTurnLeft"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnLeft(
            [NotNullWhen(true)] out ReadOnlyTurnLeft? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyTurnLorR"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnLorR(
            [NotNullWhen(true)] out ReadOnlyTurnLorR? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyTurnRandom"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnRandom(
            [NotNullWhen(true)] out ReadOnlyTurnRandom? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyTurnRight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnRight(
            [NotNullWhen(true)] out ReadOnlyTurnRight? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyTurnRound"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnRound(
            [NotNullWhen(true)] out ReadOnlyTurnRound? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyTurnTail"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnTail(
            [NotNullWhen(true)] out ReadOnlyTurnTail? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyValidDrawForefront"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidDrawForefront(
            [NotNullWhen(true)] out ReadOnlyValidDrawForefront? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyValidFixDirection"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidFixDirection(
            [NotNullWhen(true)] out ReadOnlyValidFixDirection? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyValidMoveAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidMoveAnimation(
            [NotNullWhen(true)] out ReadOnlyValidMoveAnimation? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyValidReadinessAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidReadinessAnimation(
            [NotNullWhen(true)] out ReadOnlyValidReadinessAnimation? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyValidSnake"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidSnake(
            [NotNullWhen(true)] out ReadOnlyValidSnake? result
        );

        /// <summary>
        ///     <see cref="ReadOnlyWaitMoveCommand"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitMoveCommand(
            [NotNullWhen(true)] out ReadOnlyWaitMoveCommand? result
        );

        #endregion
    }

    /// <summary>
    ///     キャラ動作指定コマンドインタフェース
    /// </summary>
    /// <remarks>
    ///     <see cref="AddValue"/>,
    ///     <see cref="ApproachEvent"/>,
    ///     <see cref="ApproachPosition"/>,
    ///     <see cref="AssignValue"/>,
    ///     <see cref="ChangeGraphic"/>,
    ///     <see cref="ChangeHeight"/>,
    ///     <see cref="ChangePatternFifth"/>,
    ///     <see cref="ChangePatternFirst"/>,
    ///     <see cref="ChangePatternFourth"/>,
    ///     <see cref="ChangePatternSecond"/>,
    ///     <see cref="ChangePatternThird"/>,
    ///     <see cref="ChangePenetration"/>,
    ///     <see cref="InvalidDrawForefront"/>,
    ///     <see cref="InvalidFixDirection"/>,
    ///     <see cref="InvalidMoveAnimation"/>,
    ///     <see cref="InvalidReadinessAnimation"/>,
    ///     <see cref="InvalidSnake"/>,
    ///     <see cref="Jump"/>,
    ///     <see cref="LookDown"/>,
    ///     <see cref="LookLeft"/>,
    ///     <see cref="LookLeftDown"/>,
    ///     <see cref="LookLeftUp"/>,
    ///     <see cref="LookRight"/>,
    ///     <see cref="LookRightDown"/>,
    ///     <see cref="LookRightUp"/>,
    ///     <see cref="LookUp"/>,
    ///     <see cref="MoveAwayFromHero"/>,
    ///     <see cref="MoveDown"/>,
    ///     <see cref="MoveLeft"/>,
    ///     <see cref="MoveLeftDown"/>,
    ///     <see cref="MoveLeftUp"/>,
    ///     <see cref="MoveRandom"/>,
    ///     <see cref="MoveRight"/>,
    ///     <see cref="MoveRightDown"/>,
    ///     <see cref="MoveRightUp"/>,
    ///     <see cref="MoveTowardHero"/>,
    ///     <see cref="MoveUp"/>,
    ///     <see cref="PlaySE"/>,
    ///     <see cref="SetAnimateSpeed"/>,
    ///     <see cref="SetMoveFrequency"/>,
    ///     <see cref="SetMoveSpeed"/>,
    ///     <see cref="SetStepFull"/>,
    ///     <see cref="SetStepHalf"/>,
    ///     <see cref="StepBackward"/>,
    ///     <see cref="StepForward"/>,
    ///     <see cref="TurnLeft"/>,
    ///     <see cref="TurnLorR"/>,
    ///     <see cref="TurnRandom"/>,
    ///     <see cref="TurnRight"/>,
    ///     <see cref="TurnRound"/>,
    ///     <see cref="TurnTail"/>,
    ///     <see cref="ValidDrawForefront"/>,
    ///     <see cref="ValidFixDirection"/>,
    ///     <see cref="ValidMoveAnimation"/>,
    ///     <see cref="ValidReadinessAnimation"/>,
    ///     <see cref="ValidSnake"/>,
    ///     <see cref="WaitMoveCommand"/>
    ///     のいずれかにキャスト可能。
    /// </remarks>
    public interface ICharaMoveCommand : IReadOnlyCharaMoveCommand
    {
        /// <summary>インデックスを指定して数値を設定する。</summary>
        /// <param name="index">インデックス</param>
        /// <param name="value">設定する値</param>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> が <see langword="null"/> の場合。</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲以外の場合、
        ///     または <paramref name="value"/> がコマンドの設定値として不適切な場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        void SetNumberValue(int index, CharaMoveCommandValue value);

        #region TryCast

        /// <summary>
        ///     <see cref="AddValue"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastAddValue(
            [NotNullWhen(true)] out AddValue? result
        );

        /// <summary>
        ///     <see cref="ApproachEvent"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastApproachEvent(
            [NotNullWhen(true)] out ApproachEvent? result
        );

        /// <summary>
        ///     <see cref="ApproachPosition"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastApproachPosition(
            [NotNullWhen(true)] out ApproachPosition? result
        );

        /// <summary>
        ///     <see cref="AssignValue"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastAssignValue(
            [NotNullWhen(true)] out AssignValue? result
        );

        /// <summary>
        ///     <see cref="ChangeGraphic"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeGraphic(
            [NotNullWhen(true)] out ChangeGraphic? result
        );

        /// <summary>
        ///     <see cref="ChangeHeight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangeHeight(
            [NotNullWhen(true)] out ChangeHeight? result
        );

        /// <summary>
        ///     <see cref="ChangePatternFifth"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternFifth(
            [NotNullWhen(true)] out ChangePatternFifth? result
        );

        /// <summary>
        ///     <see cref="ChangePatternFirst"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternFirst(
            [NotNullWhen(true)] out ChangePatternFirst? result
        );

        /// <summary>
        ///     <see cref="ChangePatternFourth"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternFourth(
            [NotNullWhen(true)] out ChangePatternFourth? result
        );

        /// <summary>
        ///     <see cref="ChangePatternSecond"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternSecond(
            [NotNullWhen(true)] out ChangePatternSecond? result
        );

        /// <summary>
        ///     <see cref="ChangePatternThird"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePatternThird(
            [NotNullWhen(true)] out ChangePatternThird? result
        );

        /// <summary>
        ///     <see cref="ChangePenetration"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastChangePenetration(
            [NotNullWhen(true)] out ChangePenetration? result
        );

        /// <summary>
        ///     <see cref="InvalidDrawForefront"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidDrawForefront(
            [NotNullWhen(true)] out InvalidDrawForefront? result
        );

        /// <summary>
        ///     <see cref="InvalidFixDirection"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidFixDirection(
            [NotNullWhen(true)] out InvalidFixDirection? result
        );

        /// <summary>
        ///     <see cref="InvalidMoveAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidMoveAnimation(
            [NotNullWhen(true)] out InvalidMoveAnimation? result
        );

        /// <summary>
        ///     <see cref="InvalidReadinessAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidReadinessAnimation(
            [NotNullWhen(true)] out InvalidReadinessAnimation? result
        );

        /// <summary>
        ///     <see cref="InvalidSnake"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastInvalidSnake(
            [NotNullWhen(true)] out InvalidSnake? result
        );

        /// <summary>
        ///     <see cref="Jump"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastJump(
            [NotNullWhen(true)] out Jump? result
        );

        /// <summary>
        ///     <see cref="LookDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookDown(
            [NotNullWhen(true)] out LookDown? result
        );

        /// <summary>
        ///     <see cref="LookLeft"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookLeft(
            [NotNullWhen(true)] out LookLeft? result
        );

        /// <summary>
        ///     <see cref="LookLeftDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookLeftDown(
            [NotNullWhen(true)] out LookLeftDown? result
        );

        /// <summary>
        ///     <see cref="LookLeftUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookLeftUp(
            [NotNullWhen(true)] out LookLeftUp? result
        );

        /// <summary>
        ///     <see cref="LookRight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookRight(
            [NotNullWhen(true)] out LookRight? result
        );

        /// <summary>
        ///     <see cref="LookRightDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookRightDown(
            [NotNullWhen(true)] out LookRightDown? result
        );

        /// <summary>
        ///     <see cref="LookRightUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookRightUp(
            [NotNullWhen(true)] out LookRightUp? result
        );

        /// <summary>
        ///     <see cref="LookUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastLookUp(
            [NotNullWhen(true)] out LookUp? result
        );

        /// <summary>
        ///     <see cref="MoveAwayFromHero"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveAwayFromHero(
            [NotNullWhen(true)] out MoveAwayFromHero? result
        );

        /// <summary>
        ///     <see cref="MoveDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveDown(
            [NotNullWhen(true)] out MoveDown? result
        );

        /// <summary>
        ///     <see cref="MoveLeft"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveLeft(
            [NotNullWhen(true)] out MoveLeft? result
        );

        /// <summary>
        ///     <see cref="MoveLeftDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveLeftDown(
            [NotNullWhen(true)] out MoveLeftDown? result
        );

        /// <summary>
        ///     <see cref="MoveLeftUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveLeftUp(
            [NotNullWhen(true)] out MoveLeftUp? result
        );

        /// <summary>
        ///     <see cref="MoveRandom"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRandom(
            [NotNullWhen(true)] out MoveRandom? result
        );

        /// <summary>
        ///     <see cref="MoveRight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRight(
            [NotNullWhen(true)] out MoveRight? result
        );

        /// <summary>
        ///     <see cref="MoveRightDown"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRightDown(
            [NotNullWhen(true)] out MoveRightDown? result
        );

        /// <summary>
        ///     <see cref="MoveRightUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveRightUp(
            [NotNullWhen(true)] out MoveRightUp? result
        );

        /// <summary>
        ///     <see cref="MoveTowardHero"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveTowardHero(
            [NotNullWhen(true)] out MoveTowardHero? result
        );

        /// <summary>
        ///     <see cref="MoveUp"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastMoveUp(
            [NotNullWhen(true)] out MoveUp? result
        );

        /// <summary>
        ///     <see cref="PlaySE"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastPlaySE(
            [NotNullWhen(true)] out PlaySE? result
        );

        /// <summary>
        ///     <see cref="SetAnimateSpeed"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetAnimateSpeed(
            [NotNullWhen(true)] out SetAnimateSpeed? result
        );

        /// <summary>
        ///     <see cref="SetMoveFrequency"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetMoveFrequency(
            [NotNullWhen(true)] out SetMoveFrequency? result
        );

        /// <summary>
        ///     <see cref="SetMoveSpeed"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetMoveSpeed(
            [NotNullWhen(true)] out SetMoveSpeed? result
        );

        /// <summary>
        ///     <see cref="SetStepFull"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStepFull(
            [NotNullWhen(true)] out SetStepFull? result
        );

        /// <summary>
        ///     <see cref="SetStepHalf"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastSetStepHalf(
            [NotNullWhen(true)] out SetStepHalf? result
        );

        /// <summary>
        ///     <see cref="StepBackward"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStepBackward(
            [NotNullWhen(true)] out StepBackward? result
        );

        /// <summary>
        ///     <see cref="StepForward"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastStepForward(
            [NotNullWhen(true)] out StepForward? result
        );

        /// <summary>
        ///     <see cref="TurnLeft"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnLeft(
            [NotNullWhen(true)] out TurnLeft? result
        );

        /// <summary>
        ///     <see cref="TurnLorR"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnLorR(
            [NotNullWhen(true)] out TurnLorR? result
        );

        /// <summary>
        ///     <see cref="TurnRandom"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnRandom(
            [NotNullWhen(true)] out TurnRandom? result
        );

        /// <summary>
        ///     <see cref="TurnRight"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnRight(
            [NotNullWhen(true)] out TurnRight? result
        );

        /// <summary>
        ///     <see cref="TurnRound"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnRound(
            [NotNullWhen(true)] out TurnRound? result
        );

        /// <summary>
        ///     <see cref="TurnTail"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastTurnTail(
            [NotNullWhen(true)] out TurnTail? result
        );

        /// <summary>
        ///     <see cref="ValidDrawForefront"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidDrawForefront(
            [NotNullWhen(true)] out ValidDrawForefront? result
        );

        /// <summary>
        ///     <see cref="ValidFixDirection"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidFixDirection(
            [NotNullWhen(true)] out ValidFixDirection? result
        );

        /// <summary>
        ///     <see cref="ValidMoveAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidMoveAnimation(
            [NotNullWhen(true)] out ValidMoveAnimation? result
        );

        /// <summary>
        ///     <see cref="ValidReadinessAnimation"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidReadinessAnimation(
            [NotNullWhen(true)] out ValidReadinessAnimation? result
        );

        /// <summary>
        ///     <see cref="ValidSnake"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastValidSnake(
            [NotNullWhen(true)] out ValidSnake? result
        );

        /// <summary>
        ///     <see cref="WaitMoveCommand"/> にキャストする。
        /// </summary>
        /// <param name="result">キャスト結果</param>
        /// <returns>キャスト成否</returns>
        [Pure]
        public bool TryCastWaitMoveCommand(
            [NotNullWhen(true)] out WaitMoveCommand? result
        );

        #endregion
    }
}

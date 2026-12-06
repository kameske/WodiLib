// ========================================
// Project Name : WodiLib
// File Name    : SetVariableBase.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal record SetVariableInternalSettings
    {
        /// <summary>左辺（代入先）</summary>
        public int LeftSide { get; init; } = 2000000;

        /// <summary>代入演算子</summary>
        public NumberAssignmentOperator AssignmentOperator { get; init; } = NumberAssignmentOperator.Assign;

        /// <summary>右辺その1</summary>
        public int RightSide1 { get; init; } = 0;

        /// <summary>計算演算子</summary>
        public CalculateOperator CalculateOperator { get; init; } = CalculateOperator.Addition;

        /// <summary>右辺その2</summary>
        public int RightSide2 { get; init; } = 0;

        /// <summary>計算結果を±999999以内に収める</summary>
        public bool IsRoundMillion { get; init; } = false;

        /// <summary>実数計算</summary>
        public bool IsCalcReal { get; init; } = false;

        /// <summary>左辺）X番の変数呼び出し</summary>
        public bool IsUseVariableXLeft { get; init; } = false;

        /// <summary>右辺1）データを呼ばない</summary>
        public bool IsNotReferRight1 { get; init; } = false;

        /// <summary>右辺1）X番の変数呼び出し</summary>
        public bool IsUseVariableXRight1 { get; init; } = false;

        /// <summary>右辺2）データを呼ばない</summary>
        public bool IsNotReferRight2 { get; init; } = false;

        /// <summary>右辺2）X番の変数呼び出し</summary>
        public bool IsUseVariableXRight2 { get; init; } = false;

        /// <summary>連続変数操作フラグ</summary>
        public bool IsMultiTarget { get; init; } = false;

        /// <summary>連続操作変数の数</summary>
        public int OperationSeqValue { get; init; } = 0;
    }

    /// <summary>
    ///     イベントコマンド・変数操作共通ベースクラス
    /// </summary>
    internal class SetVariableInternal : ModelBase
    {
        #region Properties

        #region public

        /// <summary>文字列変数個数</summary>
        [Pure]
        public byte StringVariableCount => 0x00;

        /// <summary>左辺（代入先）</summary>
        public int LeftSide
        {
            [Pure] get => leftSide;
            set => SetField(ref leftSide, value);
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public NumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => assignmentOperator;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AssignmentOperator));

                SetField(ref assignmentOperator, value);
            }
        }

        /// <summary>右辺その1</summary>
        public int RightSide1
        {
            [Pure] get => rightSide1;
            set => SetField(ref rightSide1, value);
        }

        /// <summary>計算演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public CalculateOperator CalculateOperator
        {
            [Pure] get => calculateOperator;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(CalculateOperator));

                SetField(ref calculateOperator, value);
            }
        }

        /// <summary>右辺その2</summary>
        public int RightSide2
        {
            [Pure] get => rightSide2;
            set => SetField(ref rightSide2, value);
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        public bool IsRoundMillion
        {
            [Pure] get => isRoundMillion;
            set => SetField(ref isRoundMillion, value);
        }

        /// <summary>実数計算</summary>
        public bool IsCalcReal
        {
            [Pure] get => isCalcReal;
            set => SetField(ref isCalcReal, value);
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        public bool IsUseVariableXLeft
        {
            [Pure] get => isUseVariableXLeft;
            set => SetField(ref isUseVariableXLeft, value);
        }

        /// <summary>右辺1）データを呼ばない</summary>
        public bool IsNotReferRight1
        {
            [Pure] get => isNotReferRight1;
            set => SetField(ref isNotReferRight1, value);
        }

        /// <summary>右辺1）X番の変数呼び出し</summary>
        public bool IsUseVariableXRight1
        {
            [Pure] get => isUseVariableXRight1;
            set => SetField(ref isUseVariableXRight1, value);
        }

        /// <summary>右辺2）データを呼ばない</summary>
        public bool IsNotReferRight2
        {
            [Pure] get => isNotReferRight2;
            set => SetField(ref isNotReferRight2, value);
        }

        /// <summary>右辺2）X番の変数呼び出し</summary>
        public bool IsUseVariableXRight2
        {
            [Pure] get => isUseVariableXRight2;
            set => SetField(ref isUseVariableXRight2, value);
        }

        /// <summary>連続変数操作フラグ</summary>
        public bool IsMultiTarget
        {
            [Pure] get => isMultiTarget;
            set => SetField(ref isMultiTarget, value);
        }

        /// <summary>連続操作変数の数</summary>
        public int OperationSeqValue
        {
            [Pure] get => operationSeqValue;
            set => SetField(ref operationSeqValue, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int leftSide;

        private NumberAssignmentOperator assignmentOperator;

        private int rightSide1;
        private CalculateOperator calculateOperator;
        private int rightSide2;

        private bool isRoundMillion;
        private bool isCalcReal;

        private bool isUseVariableXLeft;

        private bool isNotReferRight1;
        private bool isUseVariableXRight1;

        private bool isNotReferRight2;
        private bool isUseVariableXRight2;

        private bool isMultiTarget;

        private int operationSeqValue;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">各プロパティ</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合、または
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public SetVariableInternal(SetVariableInternalSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AssignmentOperator is null,
                nameof(settings),
                nameof(settings.AssignmentOperator)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.CalculateOperator is null,
                nameof(settings),
                nameof(settings.CalculateOperator)
            );

            leftSide = settings.LeftSide;
            assignmentOperator = settings.AssignmentOperator;
            rightSide1 = settings.RightSide1;
            calculateOperator = settings.CalculateOperator;
            rightSide2 = settings.RightSide2;
            isRoundMillion = settings.IsRoundMillion;
            isCalcReal = settings.IsCalcReal;
            isUseVariableXLeft = settings.IsUseVariableXLeft;
            isNotReferRight1 = settings.IsNotReferRight1;
            isUseVariableXRight1 = settings.IsUseVariableXRight1;
            isNotReferRight2 = settings.IsNotReferRight2;
            isUseVariableXRight2 = settings.IsUseVariableXRight2;
            isMultiTarget = settings.IsMultiTarget;
            operationSeqValue = settings.OperationSeqValue;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        public void SetSafetyStringVariable(int index, string value)
        {
            throw new ArgumentOutOfRangeException();
        }

        #endregion

        #endregion
    }
}

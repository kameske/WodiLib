using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class SetVariable
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetVariableInternal SetVariableImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberAssignmentOperator.Assign")]
        public NumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetVariableImpl.AssignmentOperator;
            set => SetVariableImpl.AssignmentOperator = value;
        }

        /// <summary>右辺その1</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int RightSide1
        {
            [Pure] get => SetVariableImpl.RightSide1;
            set => SetVariableImpl.RightSide1 = value;
        }

        /// <summary>計算演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "CalculateOperator.Addition")]
        public CalculateOperator CalculateOperator
        {
            [Pure] get => SetVariableImpl.CalculateOperator;
            set => SetVariableImpl.CalculateOperator = value;
        }

        /// <summary>右辺その2</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int RightSide2
        {
            [Pure] get => SetVariableImpl.RightSide2;
            set => SetVariableImpl.RightSide2 = value;
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRoundMillion
        {
            [Pure] get => SetVariableImpl.IsRoundMillion;
            set => SetVariableImpl.IsRoundMillion = value;
        }

        /// <summary>実数計算</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsCalcReal
        {
            [Pure] get => SetVariableImpl.IsCalcReal;
            set => SetVariableImpl.IsCalcReal = value;
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXLeft
        {
            [Pure] get => SetVariableImpl.IsUseVariableXLeft;
            set => SetVariableImpl.IsUseVariableXLeft = value;
        }

        /// <summary>右辺1）データを呼ばない</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsNotReferRight1
        {
            [Pure] get => SetVariableImpl.IsNotReferRight1;
            set => SetVariableImpl.IsNotReferRight1 = value;
        }

        /// <summary>右辺1）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXRight1
        {
            [Pure] get => SetVariableImpl.IsUseVariableXRight1;
            set => SetVariableImpl.IsUseVariableXRight1 = value;
        }

        /// <summary>右辺2）データを呼ばない</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsNotReferRight2
        {
            [Pure] get => SetVariableImpl.IsNotReferRight2;
            set => SetVariableImpl.IsNotReferRight2 = value;
        }

        /// <summary>右辺2）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXRight2
        {
            [Pure] get => SetVariableImpl.IsUseVariableXRight2;
            set => SetVariableImpl.IsUseVariableXRight2 = value;
        }

        /// <summary>連続変数操作フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsMultiTarget
        {
            [Pure] get => SetVariableImpl.IsMultiTarget;
            set => SetVariableImpl.IsMultiTarget = value;
        }

        /// <summary>連続操作変数の数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int OperationSeqValue
        {
            [Pure] get => SetVariableImpl.OperationSeqValue;
            set => SetVariableImpl.OperationSeqValue = value;
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => SetVariableImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
            => SetVariableImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SetVariableChangeableDB
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetVariableInternal SetVariableImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberAssignmentOperator.Assign")]
        public NumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetVariableImpl.AssignmentOperator;
            set => SetVariableImpl.AssignmentOperator = value;
        }

        /// <summary>右辺その1</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int RightSide1
        {
            [Pure] get => SetVariableImpl.RightSide1;
            set => SetVariableImpl.RightSide1 = value;
        }

        /// <summary>計算演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "CalculateOperator.Addition")]
        public CalculateOperator CalculateOperator
        {
            [Pure] get => SetVariableImpl.CalculateOperator;
            set => SetVariableImpl.CalculateOperator = value;
        }

        /// <summary>右辺その2</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int RightSide2
        {
            [Pure] get => SetVariableImpl.RightSide2;
            set => SetVariableImpl.RightSide2 = value;
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRoundMillion
        {
            [Pure] get => SetVariableImpl.IsRoundMillion;
            set => SetVariableImpl.IsRoundMillion = value;
        }

        /// <summary>実数計算</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsCalcReal
        {
            [Pure] get => SetVariableImpl.IsCalcReal;
            set => SetVariableImpl.IsCalcReal = value;
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXLeft
        {
            [Pure] get => SetVariableImpl.IsUseVariableXLeft;
            set => SetVariableImpl.IsUseVariableXLeft = value;
        }

        /// <summary>右辺1）データを呼ばない</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsNotReferRight1
        {
            [Pure] get => SetVariableImpl.IsNotReferRight1;
            set => SetVariableImpl.IsNotReferRight1 = value;
        }

        /// <summary>右辺1）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXRight1
        {
            [Pure] get => SetVariableImpl.IsUseVariableXRight1;
            set => SetVariableImpl.IsUseVariableXRight1 = value;
        }

        /// <summary>右辺2）データを呼ばない</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsNotReferRight2
        {
            [Pure] get => SetVariableImpl.IsNotReferRight2;
            set => SetVariableImpl.IsNotReferRight2 = value;
        }

        /// <summary>右辺2）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXRight2
        {
            [Pure] get => SetVariableImpl.IsUseVariableXRight2;
            set => SetVariableImpl.IsUseVariableXRight2 = value;
        }

        /// <summary>連続変数操作フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsMultiTarget
        {
            [Pure] get => SetVariableImpl.IsMultiTarget;
            set => SetVariableImpl.IsMultiTarget = value;
        }

        /// <summary>連続操作変数の数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int OperationSeqValue
        {
            [Pure] get => SetVariableImpl.OperationSeqValue;
            set => SetVariableImpl.OperationSeqValue = value;
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => SetVariableImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
            => SetVariableImpl.SetSafetyStringVariable(index, value);
    }
}

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class SetVariablePlusChara
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetVariablePlusInternal SetVariablePlusImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetVariablePlusImpl.LeftSide;
            set => SetVariablePlusImpl.LeftSide = value;
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXLeft
        {
            [Pure] get => SetVariablePlusImpl.IsUseVariableXLeft;
            set => SetVariablePlusImpl.IsUseVariableXLeft = value;
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRoundMillion
        {
            [Pure] get => SetVariablePlusImpl.IsRoundMillion;
            set => SetVariablePlusImpl.IsRoundMillion = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusAssignmentOperator.Assign")]
        public NumberPlusAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetVariablePlusImpl.AssignmentOperator;
            set => SetVariablePlusImpl.AssignmentOperator = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 3～4)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SetVariablePlusImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 3～4)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SetVariablePlusImpl.SetSafetyNumberVariable(index, value);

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
            => SetVariablePlusImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
            => SetVariablePlusImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SetVariablePlusEtc
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetVariablePlusInternal SetVariablePlusImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetVariablePlusImpl.LeftSide;
            set => SetVariablePlusImpl.LeftSide = value;
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXLeft
        {
            [Pure] get => SetVariablePlusImpl.IsUseVariableXLeft;
            set => SetVariablePlusImpl.IsUseVariableXLeft = value;
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRoundMillion
        {
            [Pure] get => SetVariablePlusImpl.IsRoundMillion;
            set => SetVariablePlusImpl.IsRoundMillion = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusAssignmentOperator.Assign")]
        public NumberPlusAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetVariablePlusImpl.AssignmentOperator;
            set => SetVariablePlusImpl.AssignmentOperator = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 3～4)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SetVariablePlusImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 3～4)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SetVariablePlusImpl.SetSafetyNumberVariable(index, value);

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
            => SetVariablePlusImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
            => SetVariablePlusImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SetVariablePlusPicture
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetVariablePlusInternal SetVariablePlusImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetVariablePlusImpl.LeftSide;
            set => SetVariablePlusImpl.LeftSide = value;
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXLeft
        {
            [Pure] get => SetVariablePlusImpl.IsUseVariableXLeft;
            set => SetVariablePlusImpl.IsUseVariableXLeft = value;
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRoundMillion
        {
            [Pure] get => SetVariablePlusImpl.IsRoundMillion;
            set => SetVariablePlusImpl.IsRoundMillion = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusAssignmentOperator.Assign")]
        public NumberPlusAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetVariablePlusImpl.AssignmentOperator;
            set => SetVariablePlusImpl.AssignmentOperator = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 3～4)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SetVariablePlusImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 3～4)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SetVariablePlusImpl.SetSafetyNumberVariable(index, value);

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
            => SetVariablePlusImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
            => SetVariablePlusImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SetVariablePlusPosition
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetVariablePlusInternal SetVariablePlusImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetVariablePlusImpl.LeftSide;
            set => SetVariablePlusImpl.LeftSide = value;
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsUseVariableXLeft
        {
            [Pure] get => SetVariablePlusImpl.IsUseVariableXLeft;
            set => SetVariablePlusImpl.IsUseVariableXLeft = value;
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRoundMillion
        {
            [Pure] get => SetVariablePlusImpl.IsRoundMillion;
            set => SetVariablePlusImpl.IsRoundMillion = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusAssignmentOperator.Assign")]
        public NumberPlusAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetVariablePlusImpl.AssignmentOperator;
            set => SetVariablePlusImpl.AssignmentOperator = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 3～4)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SetVariablePlusImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 3～4)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SetVariablePlusImpl.SetSafetyNumberVariable(index, value);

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
            => SetVariablePlusImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
            => SetVariablePlusImpl.SetSafetyStringVariable(index, value);
    }

}
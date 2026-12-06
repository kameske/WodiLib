using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    public partial class KeyInputBasic
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal KeyInputInternal KeyInputImpl { get; }

        /// <inheritdoc cref="KeyInputInternal.LeftSide"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LeftSide
        {
            [Pure] get => KeyInputImpl.LeftSide;
            set => KeyInputImpl.LeftSide = value;
        }

        /// <inheritdoc cref="KeyInputInternal.IsWaitForInput"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsWaitForInput
        {
            [Pure] get => KeyInputImpl.IsWaitForInput;
            set => KeyInputImpl.IsWaitForInput = value;
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => KeyInputImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => KeyInputImpl.SetSafetyStringVariable(index, value);
    }

    public partial class KeyInputKeyboard
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal KeyInputInternal KeyInputImpl { get; }

        /// <inheritdoc cref="KeyInputInternal.LeftSide"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LeftSide
        {
            [Pure] get => KeyInputImpl.LeftSide;
            set => KeyInputImpl.LeftSide = value;
        }

        /// <inheritdoc cref="KeyInputInternal.IsWaitForInput"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsWaitForInput
        {
            [Pure] get => KeyInputImpl.IsWaitForInput;
            set => KeyInputImpl.IsWaitForInput = value;
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => KeyInputImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => KeyInputImpl.SetSafetyStringVariable(index, value);
    }

    public partial class KeyInputMouse
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal KeyInputInternal KeyInputImpl { get; }

        /// <inheritdoc cref="KeyInputInternal.LeftSide"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LeftSide
        {
            [Pure] get => KeyInputImpl.LeftSide;
            set => KeyInputImpl.LeftSide = value;
        }

        /// <inheritdoc cref="KeyInputInternal.IsWaitForInput"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsWaitForInput
        {
            [Pure] get => KeyInputImpl.IsWaitForInput;
            set => KeyInputImpl.IsWaitForInput = value;
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => KeyInputImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => KeyInputImpl.SetSafetyStringVariable(index, value);
    }

    public partial class KeyInputPad
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal KeyInputInternal KeyInputImpl { get; }

        /// <inheritdoc cref="KeyInputInternal.LeftSide"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LeftSide
        {
            [Pure] get => KeyInputImpl.LeftSide;
            set => KeyInputImpl.LeftSide = value;
        }

        /// <inheritdoc cref="KeyInputInternal.IsWaitForInput"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsWaitForInput
        {
            [Pure] get => KeyInputImpl.IsWaitForInput;
            set => KeyInputImpl.IsWaitForInput = value;
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => KeyInputImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 0)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => KeyInputImpl.SetSafetyStringVariable(index, value);
    }

}
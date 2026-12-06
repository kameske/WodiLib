using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class SoundPlayback
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SoundInternal SoundImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public EventCommandSoundExecType ExecType => SoundImpl.ExecType;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte NumberVariableCountMin => SoundImpl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => SoundImpl.StringVariableCount;

        /// <summary>処理対象</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioType.Bgm")]
        public AudioType AudioType
        {
            [Pure] get => SoundImpl.AudioType;
            set => SoundImpl.AudioType = value;
        }

        /// <summary>BGM/BGS/SEデータID</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "-1")]
        public int SoundId
        {
            [Pure] get => SoundImpl.SoundId;
            set => SoundImpl.SoundId = value;
        }

        /// <summary>指定方法</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioSpecification.FileName")]
        public AudioSpecification Specification
        {
            [Pure] get => SoundImpl.Specification;
            set => SoundImpl.Specification = value;
        }

        /// <summary>フェード時間</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int FadeTime
        {
            [Pure] get => SoundImpl.FadeTime;
            set => SoundImpl.FadeTime = value;
        }

        /// <summary>参照変数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int NumberVariable
        {
            [Pure] get => SoundImpl.NumberVariable;
            set => SoundImpl.NumberVariable = value;
        }

        /// <summary>再生箇所</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int StartTime
        {
            [Pure] get => SoundImpl.StartTime;
            set => SoundImpl.StartTime = value;
        }

        /// <summary>音量</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Volume
        {
            [Pure] get => SoundImpl.Volume;
            set => SoundImpl.Volume = value;
        }

        /// <summary>周波数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Frequency
        {
            [Pure] get => SoundImpl.Frequency;
            set => SoundImpl.Frequency = value;
        }

        /// <summary>ループ位置（MIDIの場合、キー）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LoopPoint
        {
            [Pure] get => SoundImpl.LoopPoint;
            set => SoundImpl.LoopPoint = value;
        }

        /// <summary>音声ファイル名</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string AudioFileName
        {
            [Pure] get => SoundImpl.AudioFileName;
            set => SoundImpl.AudioFileName = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SoundImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SoundImpl.SetSafetyNumberVariable(index, value);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => SoundImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => SoundImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SoundPreload
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SoundInternal SoundImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public EventCommandSoundExecType ExecType => SoundImpl.ExecType;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte NumberVariableCountMin => SoundImpl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => SoundImpl.StringVariableCount;

        /// <summary>処理対象</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioType.Bgm")]
        public AudioType AudioType
        {
            [Pure] get => SoundImpl.AudioType;
            set => SoundImpl.AudioType = value;
        }

        /// <summary>BGM/BGS/SEデータID</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "-1")]
        public int SoundId
        {
            [Pure] get => SoundImpl.SoundId;
            set => SoundImpl.SoundId = value;
        }

        /// <summary>指定方法</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioSpecification.FileName")]
        public AudioSpecification Specification
        {
            [Pure] get => SoundImpl.Specification;
            set => SoundImpl.Specification = value;
        }

        /// <summary>フェード時間</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int FadeTime
        {
            [Pure] get => SoundImpl.FadeTime;
            set => SoundImpl.FadeTime = value;
        }

        /// <summary>参照変数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int NumberVariable
        {
            [Pure] get => SoundImpl.NumberVariable;
            set => SoundImpl.NumberVariable = value;
        }

        /// <summary>再生箇所</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int StartTime
        {
            [Pure] get => SoundImpl.StartTime;
            set => SoundImpl.StartTime = value;
        }

        /// <summary>音量</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Volume
        {
            [Pure] get => SoundImpl.Volume;
            set => SoundImpl.Volume = value;
        }

        /// <summary>周波数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Frequency
        {
            [Pure] get => SoundImpl.Frequency;
            set => SoundImpl.Frequency = value;
        }

        /// <summary>ループ位置（MIDIの場合、キー）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LoopPoint
        {
            [Pure] get => SoundImpl.LoopPoint;
            set => SoundImpl.LoopPoint = value;
        }

        /// <summary>音声ファイル名</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string AudioFileName
        {
            [Pure] get => SoundImpl.AudioFileName;
            set => SoundImpl.AudioFileName = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SoundImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SoundImpl.SetSafetyNumberVariable(index, value);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => SoundImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => SoundImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SoundReleaseAll
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SoundInternal SoundImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public EventCommandSoundExecType ExecType => SoundImpl.ExecType;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte NumberVariableCountMin => SoundImpl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => SoundImpl.StringVariableCount;

        /// <summary>処理対象</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioType.Bgm")]
        public AudioType AudioType
        {
            [Pure] get => SoundImpl.AudioType;
            set => SoundImpl.AudioType = value;
        }

        /// <summary>BGM/BGS/SEデータID</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "-1")]
        public int SoundId
        {
            [Pure] get => SoundImpl.SoundId;
            set => SoundImpl.SoundId = value;
        }

        /// <summary>指定方法</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioSpecification.FileName")]
        public AudioSpecification Specification
        {
            [Pure] get => SoundImpl.Specification;
            set => SoundImpl.Specification = value;
        }

        /// <summary>フェード時間</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int FadeTime
        {
            [Pure] get => SoundImpl.FadeTime;
            set => SoundImpl.FadeTime = value;
        }

        /// <summary>参照変数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int NumberVariable
        {
            [Pure] get => SoundImpl.NumberVariable;
            set => SoundImpl.NumberVariable = value;
        }

        /// <summary>再生箇所</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int StartTime
        {
            [Pure] get => SoundImpl.StartTime;
            set => SoundImpl.StartTime = value;
        }

        /// <summary>音量</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Volume
        {
            [Pure] get => SoundImpl.Volume;
            set => SoundImpl.Volume = value;
        }

        /// <summary>周波数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Frequency
        {
            [Pure] get => SoundImpl.Frequency;
            set => SoundImpl.Frequency = value;
        }

        /// <summary>ループ位置（MIDIの場合、キー）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LoopPoint
        {
            [Pure] get => SoundImpl.LoopPoint;
            set => SoundImpl.LoopPoint = value;
        }

        /// <summary>音声ファイル名</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string AudioFileName
        {
            [Pure] get => SoundImpl.AudioFileName;
            set => SoundImpl.AudioFileName = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SoundImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SoundImpl.SetSafetyNumberVariable(index, value);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => SoundImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => SoundImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SoundReleaseManual
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SoundInternal SoundImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        public EventCommandSoundExecType ExecType => SoundImpl.ExecType;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte NumberVariableCountMin => SoundImpl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        public byte StringVariableCountMin => SoundImpl.StringVariableCount;

        /// <summary>処理対象</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioType.Bgm")]
        public AudioType AudioType
        {
            [Pure] get => SoundImpl.AudioType;
            set => SoundImpl.AudioType = value;
        }

        /// <summary>BGM/BGS/SEデータID</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "-1")]
        public int SoundId
        {
            [Pure] get => SoundImpl.SoundId;
            set => SoundImpl.SoundId = value;
        }

        /// <summary>指定方法</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "AudioSpecification.FileName")]
        public AudioSpecification Specification
        {
            [Pure] get => SoundImpl.Specification;
            set => SoundImpl.Specification = value;
        }

        /// <summary>フェード時間</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int FadeTime
        {
            [Pure] get => SoundImpl.FadeTime;
            set => SoundImpl.FadeTime = value;
        }

        /// <summary>参照変数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int NumberVariable
        {
            [Pure] get => SoundImpl.NumberVariable;
            set => SoundImpl.NumberVariable = value;
        }

        /// <summary>再生箇所</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int StartTime
        {
            [Pure] get => SoundImpl.StartTime;
            set => SoundImpl.StartTime = value;
        }

        /// <summary>音量</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Volume
        {
            [Pure] get => SoundImpl.Volume;
            set => SoundImpl.Volume = value;
        }

        /// <summary>周波数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Frequency
        {
            [Pure] get => SoundImpl.Frequency;
            set => SoundImpl.Frequency = value;
        }

        /// <summary>ループ位置（MIDIの場合、キー）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int LoopPoint
        {
            [Pure] get => SoundImpl.LoopPoint;
            set => SoundImpl.LoopPoint = value;
        }

        /// <summary>音声ファイル名</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string AudioFileName
        {
            [Pure] get => SoundImpl.AudioFileName;
            set => SoundImpl.AudioFileName = value;
        }

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => SoundImpl.GetSafetyNumberVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
            => SoundImpl.SetSafetyNumberVariable(index, value);

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => SoundImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
            => SoundImpl.SetSafetyStringVariable(index, value);
    }
}

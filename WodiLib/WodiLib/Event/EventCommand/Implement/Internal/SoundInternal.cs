// ========================================
// Project Name : WodiLib
// File Name    : SoundBase.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal record SoundInternalSettings
    {
        public EventCommandCode EventCommandCode { get; init; } = null!;

        /// <summary>処理対象</summary>
        public AudioType AudioType { get; init; } = AudioType.Bgm;

        /// <summary>BGM/BGS/SEデータID</summary>
        public int SoundId { get; init; } = -1;

        /// <summary>指定方法</summary>
        public AudioSpecification Specification { get; init; } = AudioSpecification.FileName;

        /// <summary>フェード時間</summary>
        public int FadeTime { get; init; }

        /// <summary>参照変数</summary>
        public int NumberVariable { get; init; }

        /// <summary>再生箇所</summary>
        public int StartTime { get; init; }

        /// <summary>音量</summary>
        public int Volume { get; init; } = 100;

        /// <summary>周波数</summary>
        public int Frequency { get; init; } = 100;

        /// <summary>ループ位置（MIDIの場合、キー）</summary>
        public int LoopPoint { get; init; } = 0;

        /// <summary>音声ファイル名</summary>
        public string AudioFileName { get; init; } = "";

        /// <summary>処理内容コード値</summary>
        public EventCommandSoundExecType ExecType { get; init; } = null!;

        /// <summary>イベントコマンド文字列・詳細表示フラグ</summary>
        public bool UseDetailStringByEventCommandSentence { get; init; }

        /// <summary>イベントコマンド文字列・停止時処理時間表示フラグ</summary>
        public bool UseDurationStrIfStop { get; init; }
    }

    /// <summary>
    ///     イベントコマンド・サウンド共通ベースクラス
    /// </summary>
    internal class SoundInternal : ModelBase
    {
        #region Properties

        #region public

        [Pure] public EventCommandCode EventCommandCode { get; }

        /// <summary>処理内容コード値</summary>
        [Pure]
        public EventCommandSoundExecType ExecType { get; }

        [Pure]
        public byte NumberVariableCount
        {
            get
            {
                if (Specification == AudioSpecification.FileName)
                {
                    if (AudioType == AudioType.Bgm || AudioType == AudioType.Bgs) return 0x08;
                    return 0x07;
                }

                if (Specification == AudioSpecification.SdbDirect)
                {
                    if (ExecType == EventCommandSoundExecType.PlayBack) return 0x05;
                    return 0x02;
                }

                if (ExecType == EventCommandSoundExecType.PlayBack) return 0x05;
                return 0x04;
            }
        }

        [Pure]
        public byte StringVariableCount
            => (byte)(Specification == AudioSpecification.FileName
                ? 0x01
                : 0x00);

        /// <summary>処理対象</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public AudioType AudioType
        {
            [Pure] get => audioType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AudioType));

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(ref audioType, value),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>BGM/BGS/SEデータID</summary>
        public int SoundId
        {
            [Pure] get => soundId;
            set => SetField(ref soundId, value);
        }

        /// <summary>指定方法</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public AudioSpecification Specification
        {
            [Pure] get => specification;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Specification));

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                        (nameof(StringVariableCount), () => StringVariableCount),
                    },
                    () => SetField(ref specification, value),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>フェード時間</summary>
        public int FadeTime
        {
            [Pure] get => fadeTime;
            set => SetField(ref fadeTime, value);
        }

        /// <summary>参照変数</summary>
        public int NumberVariable
        {
            [Pure] get => numberVariable;
            set => SetField(ref numberVariable, value);
        }

        /// <summary>再生箇所</summary>
        public int StartTime
        {
            [Pure] get => startTime;
            set => SetField(ref startTime, value);
        }

        /// <summary>音量</summary>
        public int Volume
        {
            [Pure] get => volume;
            set => SetField(ref volume, value);
        }

        /// <summary>周波数</summary>
        public int Frequency
        {
            [Pure] get => frequency;
            set => SetField(ref frequency, value);
        }

        /// <summary>ループ位置（MIDIの場合、キー）</summary>
        public int LoopPoint
        {
            [Pure] get => loopPoint;
            set => SetField(ref loopPoint, value);
        }

        /// <summary>音声ファイル名</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public string AudioFileName
        {
            [Pure] get => audioFileName;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AudioFileName));

                SetField(ref audioFileName, value);
            }
        }

        #endregion

        #region internal

        /// <summary>イベントコマンド文字列・詳細表示フラグ</summary>
        internal bool UseDetailStringByEventCommandSentence { get; }

        /// <summary>イベントコマンド文字列・停止時処理時間表示フラグ</summary>
        internal bool UseDurationStrIfStop { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private AudioType audioType;

        private int soundId;

        private AudioSpecification specification;

        private int fadeTime;

        private int numberVariable;

        private int startTime;

        private int volume;

        private int frequency;

        private int loopPoint;

        private string audioFileName;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合、または
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public SoundInternal(SoundInternalSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ExecType is null,
                nameof(settings),
                nameof(settings.ExecType)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AudioType is null,
                nameof(settings),
                nameof(settings.AudioType)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Specification is null,
                nameof(settings),
                nameof(settings.Specification)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AudioFileName is null,
                nameof(settings),
                nameof(settings.AudioFileName)
            );

            EventCommandCode = settings.EventCommandCode;
            ExecType = settings.ExecType;
            audioType = settings.AudioType;
            soundId = settings.SoundId;
            specification = settings.Specification;
            fadeTime = settings.FadeTime;
            numberVariable = settings.NumberVariable;
            startTime = settings.StartTime;
            volume = settings.Volume;
            frequency = settings.Frequency;
            loopPoint = settings.LoopPoint;
            audioFileName = settings.AudioFileName;
            UseDetailStringByEventCommandSentence = settings.UseDetailStringByEventCommandSentence;
            UseDurationStrIfStop = settings.UseDurationStrIfStop;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, NumberVariableCount - 1),
                nameof(index),
                index,
                0,
                NumberVariableCount - 1
            );
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                {
                    var byte0 = (byte)(AudioType.Code + ExecType.Code);
                    var idBytes = SoundId.ToBytes(Endian.Little);
                    var byte1 = idBytes[0];
                    var byte2 = idBytes[1];
                    var byte3 = Specification.Code;
                    return new[] { byte0, byte1, byte2, byte3 }.ToInt32(Endian.Little);
                }

                case 2:
                    return FadeTime;

                case 3:
                    return Specification == AudioSpecification.SdbRefer
                        ? NumberVariable
                        : 0;
                case 4:
                    return StartTime;

                case 5:
                    return Volume;

                case 6:
                    return Frequency;

                case 7:
                    return LoopPoint;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount, index)
                    );
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="StringVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, StringVariableCount - 1),
                nameof(index),
                index,
                0,
                StringVariableCount - 1
            );

            // 文字列引数はファイル名指定の場合の読み込みファイル名のみ
            return AudioFileName;
        }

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
        {
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(1, NumberVariableCount - 1),
                nameof(index),
                index,
                1,
                NumberVariableCount - 1
            );

            switch (index)
            {
                case 1:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    AudioType = AudioType.FromByte((byte)(bytes[0] & 0xF0));
                    // 2,3バイト目がともに 0xFF の場合、データID=-1（停止）
                    if (bytes[1] == 0xFF && bytes[2] == 0xFF)
                    {
                        SoundId = -1;
                    }
                    else
                    {
                        SoundId = new byte[] { bytes[1], bytes[2], 0x00, 0x00 }.ToInt32(Endian.Little);
                    }

                    // Ver2.24以降、"停止"の場合は4バイト目も 0xFF が格納される。
                    // この場合、指定方法はDB直接指定のみ
                    Specification = bytes[3] != 0xFF
                        ? AudioSpecification.FromByte(bytes[3])
                        : AudioSpecification.SdbDirect;

                    return;
                }

                case 2:
                    FadeTime = value;
                    return;

                case 3:
                    NumberVariable = value;
                    return;

                case 4:
                    StartTime = value;
                    return;

                case 5:
                    Volume = value;
                    return;

                case 6:
                    Frequency = value;
                    return;

                case 7:
                    LoopPoint = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, NumberVariableCount, index)
                    );
            }
        }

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
        public void SetSafetyStringVariable(int index, string value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, StringVariableCount - 1),
                nameof(index),
                index,
                0,
                StringVariableCount - 1
            );

            // 文字列引数はファイル名指定の場合の読み込みファイル名のみ
            AudioFileName = value;
        }

        #endregion

        #endregion
    }
}

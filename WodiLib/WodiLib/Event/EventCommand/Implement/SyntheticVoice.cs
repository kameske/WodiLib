// ========================================
// Project Name : WodiLib
// File Name    : SyntheticVoice.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・合成音声")]
    public partial class SyntheticVoice
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>読む速さ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int PlaybackSpeed
        {
            [Pure] get => playbackSpeed;
            set => SetField(ref playbackSpeed, value);
        }

        /// <summary>音量</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int Volume
        {
            [Pure] get => volume;
            set => SetField(ref volume, value);
        }

        /// <summary>声の高さ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int VoiceTone
        {
            [Pure] get => voiceTone;
            set => SetField(ref voiceTone, value);
        }

        /// <summary>再生遅延</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int Delay
        {
            [Pure] get => delay;
            set => SetField(ref delay, value);
        }

        /// <summary>再生文章</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string PlaybackText
        {
            [Pure] get => playbackText;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(PlaybackText));

                SetField(ref playbackText, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int playbackSpeed;

        private int volume;

        private int voiceTone;

        private int delay;

        private string playbackText;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public SyntheticVoice(ISyntheticVoiceSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Indent is null,
                nameof(settings),
                nameof(settings.Indent)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ExpansionString is null,
                nameof(settings),
                nameof(settings.ExpansionString)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.PlaybackText is null,
                nameof(settings),
                nameof(settings.PlaybackText)
            );

            playbackSpeed = settings.PlaybackSpeed;
            volume = settings.Volume;
            voiceTone = settings.VoiceTone;
            delay = settings.Delay;
            playbackText = settings.PlaybackText;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x05,
                stringVariableCountGetter: () => 0x01,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SyntheticVoice() : this(new SyntheticVoiceSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 4)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                    return PlaybackSpeed;

                case 2:
                    return Volume;

                case 3:
                    return VoiceTone;

                case 4:
                    return Delay;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 4, index)
                    );
            }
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
        {
            if (index == 0) return PlaybackText;
            throw new ArgumentOutOfRangeException(
                ErrorMessage.OutOfRange(nameof(index), 0, 0, index)
            );
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 4)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            switch (index)
            {
                case 1:
                    PlaybackSpeed = value;
                    return;

                case 2:
                    Volume = value;
                    return;

                case 3:
                    VoiceTone = value;
                    return;

                case 4:
                    Delay = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 4, index)
                    );
            }
        }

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
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            if (index == 0)
            {
                PlaybackText = value;
                return;
            }

            throw new ArgumentOutOfRangeException(
                ErrorMessage.OutOfRange(nameof(index), 0, 0, index)
            );
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsGreaterVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_GreaterVer2_00();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISyntheticVoiceSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && PlaybackSpeed == other.PlaybackSpeed
                   && Volume == other.Volume
                   && VoiceTone == other.VoiceTone
                   && Delay == other.Delay
                   && PlaybackText == other.PlaybackText
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00以上 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_GreaterVer2_00()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotGreaterInCommand(
                        $"{nameof(SyntheticVoice)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_00
                    )
                );
        }

        #endregion

        #endregion
    }
}

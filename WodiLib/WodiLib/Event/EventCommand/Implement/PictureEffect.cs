// ========================================
// Project Name : WodiLib
// File Name    : PictureEffect.cs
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
    [Model(Description = "イベントコマンド・ピクチャエフェクト")]
    public partial class PictureEffect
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

        /// <summary>ピクチャ番号（開始）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumberStart
        {
            [Pure] get => pictureNumberStart;
            set => SetField(ref pictureNumberStart, value);
        }

        /// <summary>連続ピクチャ操作フラグ</summary>
        // ピクチャ表示・移動コマンドと違い、このフラグは個別に管理されていない
        [ImmutableProperty]
        public bool IsMultiTarget => pictureNumberEnd != pictureNumberStart;

        /// <summary>ピクチャ番号（終了）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumberEnd
        {
            [Pure] get => pictureNumberEnd;
            set => SetField(ref pictureNumberEnd, value);
        }

        /// <summary>エフェクト種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "PictureEffectType.Flush")]
        public PictureEffectType EffectType
        {
            [Pure] get => effectType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(EffectType));

                SetField(ref effectType, value);
            }
        }

        /// <summary>数値引数1</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int NumberArg1
        {
            [Pure] get => numberArg1;
            set => SetField(ref numberArg1, value);
        }

        /// <summary>数値引数2</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int NumberArg2
        {
            [Pure] get => numberArg2;
            set => SetField(ref numberArg2, value);
        }

        /// <summary>数値引数3</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int NumberArg3
        {
            [Pure] get => numberArg3;
            set => SetField(ref numberArg3, value);
        }

        /// <summary>処理時間/間隔</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int ProcessTime
        {
            [Pure] get => processTime;
            set => SetField(ref processTime, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int pictureNumberStart;
        private int pictureNumberEnd;
        private PictureEffectType effectType;
        private int numberArg1;
        private int numberArg2;
        private int numberArg3;
        private int processTime;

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
        public PictureEffect(IPictureEffectSettings settings)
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
                settings.EffectType is null,
                nameof(settings),
                nameof(settings.EffectType)
            );

            pictureNumberStart = settings.PictureNumberStart;
            pictureNumberEnd = settings.PictureNumberEnd;
            effectType = settings.EffectType;
            numberArg1 = settings.NumberArg1;
            numberArg2 = settings.NumberArg2;
            numberArg3 = settings.NumberArg3;
            processTime = settings.ProcessTime;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x08,
                stringVariableCountGetter: () => 0x00,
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
        public PictureEffect() : this(new PictureEffectSettings())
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
        /// <param name="index">[Range(0, 7)] インデックス</param>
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
                    var byte0 = (byte)(EffectType.Code + EventCommandConstant.Effect.TargetCode.Picture);
                    return new byte[] { byte0, 0x00, 0x00, 0x00 }.ToInt32(Endian.Little);

                case 2:
                    return ProcessTime;

                case 3:
                    return PictureNumberStart;

                case 4:
                    return PictureNumberEnd;

                case 5:
                    return NumberArg1;

                case 6:
                    return NumberArg2;

                case 7:
                    return NumberArg3;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 7, index)
                    );
            }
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
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 7)] インデックス</param>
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
                {
                    var bytes = value.ToBytes(Endian.Little);
                    EffectType = PictureEffectType.FromByte(bytes[0]);
                    return;
                }

                case 2:
                    ProcessTime = value;
                    return;

                case 3:
                    PictureNumberStart = value;
                    return;

                case 4:
                    PictureNumberEnd = value;
                    return;

                case 5:
                    NumberArg1 = value;
                    return;

                case 6:
                    NumberArg2 = value;
                    return;

                case 7:
                    NumberArg3 = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 7, index)
                    );
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetSafetyStringVariable(int index, string value)
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IPictureEffectSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && PictureNumberStart == other.PictureNumberStart
                   && PictureNumberEnd == other.PictureNumberEnd
                   && EffectType == other.EffectType
                   && NumberArg1 == other.NumberArg1
                   && NumberArg2 == other.NumberArg2
                   && NumberArg3 == other.NumberArg3
                   && ProcessTime == other.ProcessTime
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            if (EffectType == PictureEffectType.SwitchFlicker)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(PictureEffect)}.{nameof(EffectType)}",
                            $"{PictureEffectType.SwitchFlicker}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (EffectType == PictureEffectType.SwitchAutoFlush)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(PictureEffect)}.{nameof(EffectType)}",
                            $"{PictureEffectType.SwitchAutoFlush}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (EffectType == PictureEffectType.AutoEnlarge)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(PictureEffect)}.{nameof(EffectType)}",
                            $"{PictureEffectType.AutoEnlarge}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (EffectType == PictureEffectType.AutoPatternSwitchRoundTrip)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(PictureEffect)}.{nameof(EffectType)}",
                            $"{PictureEffectType.AutoPatternSwitchRoundTrip}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (EffectType == PictureEffectType.AutoPatternSwitchOnce)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(PictureEffect)}.{nameof(EffectType)}",
                            $"{PictureEffectType.AutoPatternSwitchOnce}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (EffectType == PictureEffectType.AutoPatternSwitchLoop)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(PictureEffect)}.{nameof(EffectType)}",
                            $"{PictureEffectType.AutoPatternSwitchLoop}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }
        }

        #endregion

        #endregion
    }
}

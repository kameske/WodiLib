// ========================================
// Project Name : WodiLib
// File Name    : SetVariablePlusPicture.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・変数操作+（ピクチャ番号）")]
    public partial class SetVariablePlusPicture
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <summary>ピクチャ番号</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumber
        {
            [Pure] get => pictureNumber;
            set => SetField(ref pictureNumber, value);
        }

        /// <summary>取得情報種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusPictureInfoType.PositionX")]
        public NumberPlusPictureInfoType InfoType
        {
            [Pure] get => infoType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(InfoType));

                SetField(ref infoType, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int pictureNumber;

        private NumberPlusPictureInfoType infoType;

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
        public SetVariablePlusPicture(ISetVariablePlusPictureSettings settings)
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
                settings.InfoType is null,
                nameof(settings),
                nameof(settings.InfoType)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AssignmentOperator is null,
                nameof(settings),
                nameof(settings.AssignmentOperator)
            );

            pictureNumber = settings.PictureNumber;
            infoType = settings.InfoType;

            SetVariablePlusImpl = new SetVariablePlusInternal(
                new SetVariablePlusInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    LeftSide = settings.LeftSide,
                    IsUseVariableXLeft = settings.IsUseVariableXLeft,
                    IsRoundMillion = settings.IsRoundMillion,
                    AssignmentOperator = settings.AssignmentOperator,
                    ExecCode = EventCommandConstant.SetVariablePlus.ExecCode.Picture,
                    InfoOptionFlagGetter = DelegateCache.DefaultGetter<byte>(),
                    InfoOptionFlagSetter = DelegateCache.EmptySetter<byte>(),
                    InfoTypeCodeGetter = DelegateCache.DefaultGetter<byte>(),
                    InfoTypeCodeSetter = DelegateCache.EmptySetter<byte>(),
                    TargetCodeGetter = () => PictureNumber,
                    TargetCodeSetter = v => PictureNumber = v,
                    TargetDetailCodeGetter = () => InfoType.Code,
                    TargetDetailCodeSetter = v => InfoType = NumberPlusPictureInfoType.FromValue(v),
                    NumberVariableCountGetter = () => 0x05,
                }
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => SetVariablePlusImpl.NumberVariableCount,
                stringVariableCountGetter: () => SetVariablePlusImpl.StringVariableCount,
                safetyNumberVariableGetter: SetVariablePlusImpl.GetSafetyNumberVariable,
                safetyStringVariableGetter: SetVariablePlusImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: SetVariablePlusImpl.SetSafetyNumberVariable,
                safetyStringVariableSetter: SetVariablePlusImpl.SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(SetVariablePlusImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SetVariablePlusPicture() : this(new SetVariablePlusPictureSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }

            if (VersionConfig.IsGreaterVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_GreaterVer2_00();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetVariablePlusPictureSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && PictureNumber == other.PictureNumber
                   && InfoType == other.InfoType
                   && LeftSide == other.LeftSide
                   && IsUseVariableXLeft == other.IsUseVariableXLeft
                   && IsRoundMillion == other.IsRoundMillion
                   && AssignmentOperator == other.AssignmentOperator
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            if (InfoType == NumberPlusPictureInfoType.ZoomWidth)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.ZoomWidth}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.ZoomWidth)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.ZoomHeight}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeLeftUpX)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeLeftUpX}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeLeftUpY)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeLeftUpY}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeLeftDownX)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeLeftDownX}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeLeftDownY)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeLeftDownY}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeRightDownX)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeRightDownX}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeRightDownY)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeRightDownY}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeRightDownX)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeRightDownX}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusPictureInfoType.FreeModeRightDownY)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.FreeModeRightDownY}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }
        }

        private void OutputVersionWarningLogIfNeed_GreaterVer2_00()
        {
            if (InfoType == NumberPlusPictureInfoType.Zoom)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotGreaterInCommandSetting(
                            $"{nameof(SetVariablePlusPicture)}.{nameof(InfoType)}",
                            $"{NumberPlusPictureInfoType.Zoom}",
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

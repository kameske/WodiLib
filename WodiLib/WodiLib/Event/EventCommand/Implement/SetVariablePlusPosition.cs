// ========================================
// Project Name : WodiLib
// File Name    : SetVariablePlusPosition.cs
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
    [Model(Description = "イベントコマンド・変数操作+（位置）")]
    public partial class SetVariablePlusPosition
    {
        #region Constants

        private const byte FlgPrecise = 0x20;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <summary>X座標</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PositionX
        {
            [Pure] get => positionX;
            set => SetField(ref positionX, value);
        }

        /// <summary>Y座標</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PositionY
        {
            [Pure] get => positionY;
            set => SetField(ref positionY, value);
        }

        /// <summary>精密座標フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsPrecise
        {
            [Pure] get => isPrecise;
            set => SetField(ref isPrecise, value);
        }

        /// <summary>取得情報種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusPositionInfoType.EventId")]
        public NumberPlusPositionInfoType InfoType
        {
            [Pure] get => infoType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(InfoType));

                SetField(ref infoType, value);
            }
        }

        #endregion

        #region private

        /// <summary>取得情報オプションフラグ</summary>
        private byte InfoOptionFlag
        {
            [Pure]
            get => (byte)(IsPrecise
                ? FlgPrecise
                : 0x00);
            set => IsPrecise = (value & FlgPrecise) != 0;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int positionX;

        private int positionY;

        private bool isPrecise;

        private NumberPlusPositionInfoType infoType;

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
        public SetVariablePlusPosition(ISetVariablePlusPositionSettings settings)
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

            positionX = settings.PositionX;
            positionY = settings.PositionY;
            isPrecise = settings.IsPrecise;
            infoType = settings.InfoType;

            SetVariablePlusImpl = new SetVariablePlusInternal(
                new SetVariablePlusInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    LeftSide = settings.LeftSide,
                    IsUseVariableXLeft = settings.IsUseVariableXLeft,
                    IsRoundMillion = settings.IsRoundMillion,
                    AssignmentOperator = settings.AssignmentOperator,
                    ExecCode = EventCommandConstant.SetVariablePlus.ExecCode.Position,
                    InfoOptionFlagGetter = () => InfoOptionFlag,
                    InfoOptionFlagSetter = v => InfoOptionFlag = v,
                    InfoTypeCodeGetter = () => InfoType.Code,
                    InfoTypeCodeSetter = v => InfoType = NumberPlusPositionInfoType.FromByte(v),
                    TargetCodeGetter = () => PositionX,
                    TargetCodeSetter = v => PositionX = v,
                    TargetDetailCodeGetter = () => PositionY,
                    TargetDetailCodeSetter = v => PositionY = v,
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
        public SetVariablePlusPosition() : this(new SetVariablePlusPositionSettings())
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
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver1_30))
            {
                OutputVersionWarningLogIfNeed_UnderVer1_30();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetVariablePlusPositionSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && PositionX == other.PositionX
                   && PositionY == other.PositionY
                   && IsPrecise == other.IsPrecise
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
        ///     設定バージョン = 1.30未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer1_30()
        {
            if (InfoType == NumberPlusPositionInfoType.Layer1ChipNumber)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPosition)}.{nameof(InfoType)}",
                            $"{nameof(NumberPlusPositionInfoType.Layer1ChipNumber)}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver1_30
                        )
                    );
            }

            if (InfoType == NumberPlusPositionInfoType.Layer2ChipNumber)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPosition)}.{nameof(InfoType)}",
                            $"{nameof(NumberPlusPositionInfoType.Layer2ChipNumber)}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver1_30
                        )
                    );
            }

            if (InfoType == NumberPlusPositionInfoType.Layer3ChipNumber)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPosition)}.{nameof(InfoType)}",
                            $"{nameof(NumberPlusPositionInfoType.Layer3ChipNumber)}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver1_30
                        )
                    );
            }

            if (InfoType == NumberPlusPositionInfoType.Layer1TileTag)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPosition)}.{nameof(InfoType)}",
                            $"{nameof(NumberPlusPositionInfoType.Layer1TileTag)}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver1_30
                        )
                    );
            }

            if (InfoType == NumberPlusPositionInfoType.Layer2TileTag)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPosition)}.{nameof(InfoType)}",
                            $"{nameof(NumberPlusPositionInfoType.Layer2TileTag)}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver1_30
                        )
                    );
            }

            if (InfoType == NumberPlusPositionInfoType.Layer3TileTag)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusPosition)}.{nameof(InfoType)}",
                            $"{nameof(NumberPlusPositionInfoType.Layer3TileTag)}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver1_30
                        )
                    );
            }
        }

        #endregion

        #endregion
    }
}

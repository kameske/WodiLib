// ========================================
// Project Name : WodiLib
// File Name    : SetVariablePlusEtc.cs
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
    [Model(Description = "イベントコマンド・変数操作+（その他）")]
    public partial class SetVariablePlusEtc
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <summary>取得情報種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusEtcInfoType.CurrentMapId")]
        public NumberPlusEtcInfoType InfoType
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

        private NumberPlusEtcInfoType infoType;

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
        public SetVariablePlusEtc(ISetVariablePlusEtcSettings settings)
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

            infoType = settings.InfoType;

            SetVariablePlusImpl = new SetVariablePlusInternal(
                new SetVariablePlusInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    LeftSide = settings.LeftSide,
                    IsUseVariableXLeft = settings.IsUseVariableXLeft,
                    IsRoundMillion = settings.IsRoundMillion,
                    AssignmentOperator = settings.AssignmentOperator,
                    ExecCode = EventCommandConstant.SetVariablePlus.ExecCode.Etc,
                    InfoOptionFlagGetter = DelegateCache.DefaultGetter<byte>(),
                    InfoOptionFlagSetter = DelegateCache.EmptySetter<byte>(),
                    InfoTypeCodeGetter = DelegateCache.DefaultGetter<byte>(),
                    InfoTypeCodeSetter = DelegateCache.EmptySetter<byte>(),
                    TargetCodeGetter = () => InfoType.Code,
                    TargetCodeSetter = v => InfoType = NumberPlusEtcInfoType.FromCode(v),
                    TargetDetailCodeGetter = () => throw new NotSupportedException(),
                    TargetDetailCodeSetter = _ => throw new NotSupportedException(),
                    NumberVariableCountGetter = () => 0x04,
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
        public SetVariablePlusEtc() : this(new SetVariablePlusEtcSettings())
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
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetVariablePlusEtcSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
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
            if (InfoType == NumberPlusEtcInfoType.ActiveEventId)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusEtc)}.{nameof(InfoType)}",
                            $"{NumberPlusEtcInfoType.ActiveEventId}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }

            if (InfoType == NumberPlusEtcInfoType.ActiveEventLine)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusEtc)}.{nameof(InfoType)}",
                            $"{NumberPlusEtcInfoType.ActiveEventLine}",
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

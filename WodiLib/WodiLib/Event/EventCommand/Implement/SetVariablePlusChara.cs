// ========================================
// Project Name : WodiLib
// File Name    : SetVariablePlusChara.cs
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
    [Model(Description = "イベントコマンド・変数操作+（キャラ）")]
    public partial class SetVariablePlusChara
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <summary>対象イベントID</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int EventId
        {
            [Pure] get => eventId;
            set => SetField(ref eventId, value);
        }

        /// <summary>取得情報種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "NumberPlusCharaInfoType.XPositionStandard")]
        public NumberPlusCharaInfoType InfoType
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

        private int eventId;
        private NumberPlusCharaInfoType infoType;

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
        public SetVariablePlusChara(ISetVariablePlusCharaSettings settings)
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

            eventId = settings.EventId;
            infoType = settings.InfoType;

            SetVariablePlusImpl = new SetVariablePlusInternal(
                new SetVariablePlusInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    LeftSide = settings.LeftSide,
                    IsUseVariableXLeft = settings.IsUseVariableXLeft,
                    IsRoundMillion = settings.IsRoundMillion,
                    AssignmentOperator = settings.AssignmentOperator,
                    ExecCode = EventCommandConstant.SetVariablePlus.ExecCode.Chara,
                    InfoOptionFlagGetter = DelegateCache.DefaultGetter<byte>(),
                    InfoOptionFlagSetter = DelegateCache.EmptySetter<byte>(),
                    InfoTypeCodeGetter = DelegateCache.DefaultGetter<byte>(),
                    InfoTypeCodeSetter = DelegateCache.EmptySetter<byte>(),
                    TargetCodeGetter = () => EventId,
                    TargetCodeSetter = v => EventId = v,
                    TargetDetailCodeGetter = () => InfoType.Code,
                    TargetDetailCodeSetter = v => InfoType = NumberPlusCharaInfoType.FromCode(v),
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
        public SetVariablePlusChara() : this(new SetVariablePlusCharaSettings())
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
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_10))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_10();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetVariablePlusCharaSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && EventId == other.EventId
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
        ///     設定バージョン = 2.10未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_10()
        {
            if (InfoType == NumberPlusCharaInfoType.AnimationPattern)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusChara)}.{nameof(InfoType)}",
                            $"{NumberPlusCharaInfoType.AnimationPattern}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_10
                        )
                    );
            }

            if (InfoType == NumberPlusCharaInfoType.IsMoving)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(SetVariablePlusChara)}.{nameof(InfoType)}",
                            $"{NumberPlusCharaInfoType.IsMoving}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_10
                        )
                    );
            }
        }

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : PartyGraphicRemove.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・パーティ画像（削除）")]
    public partial class PartyGraphicRemove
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

        /// <summary>X人目</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int MemberId
        {
            [Pure] get => PartyGraphicImpl.TargetIndex;
            set => PartyGraphicImpl.TargetIndex = value;
        }

        /// <inheritdoc cref="PartyGraphicInternal.IsTargetingValue"/>
        [ImmutableProperty]
        [Pure]
        public bool IsTargetingValue => PartyGraphicImpl.IsTargetingValue;

        #endregion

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
        public PartyGraphicRemove(IPartyGraphicRemoveSettings settings)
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

            PartyGraphicImpl = new PartyGraphicInternal(
                settings.EventCommandCode,
                isTargetingValue: false,
                targetIndex: settings.MemberId,
                target: 0,
                execCodeGetter: () => EventCommandConstant.PartyGraphic.ExecCode.Remove,
                execCodeSetter: _ => { },
                numberVariableCountGetter: () => NumberVariableCount,
                stringVariableCountGetter: () => 0x00
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => 0x03,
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
            PropagatePropertyChangeEvent(
                PartyGraphicImpl,
                (_, propertyName) =>
                {
                    return propertyName switch
                    {
                        nameof(PartyGraphicInternal.TargetIndex) => new[] { nameof(MemberId) },
                        nameof(PartyGraphicInternal.IsTargetingValue) => new[] { nameof(IsTargetingValue) },
                        _ => Array.Empty<string>(),
                    };
                }
            );
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public PartyGraphicRemove() : this(new PartyGraphicRemoveSettings())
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
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IPartyGraphicRemoveSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && MemberId == other.MemberId
                ;
        }

        #endregion

        #endregion
    }
}

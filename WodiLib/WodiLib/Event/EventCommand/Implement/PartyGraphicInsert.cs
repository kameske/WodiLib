// ========================================
// Project Name : WodiLib
// File Name    : PartyGraphicInsert.cs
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
    [Model(Description = "イベントコマンド・パーティ画像（挿入）")]
    public partial class PartyGraphicInsert
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => 0x03;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => 0x00;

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
        [SettingsProperty(DefaultValue = "false")]
        public bool IsTargetingValue
        {
            [Pure] get => PartyGraphicImpl.IsTargetingValue;
            set => PartyGraphicImpl.IsTargetingValue = value;
        }

        /// <summary>読み込み画像ファイル名または変数</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public IntOrStr LoadGraphic
        {
            [Pure] get => PartyGraphicImpl.Target;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(LoadGraphic));

                PartyGraphicImpl.Target = value;
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        /// <summary>数値変数の数の通知元（値が変わったときだけ通知する）</summary>
        private readonly Publisher<int> numberVariableCountPublisher;

        /// <summary>文字列変数の数の通知元（値が変わったときだけ通知する）</summary>
        private readonly Publisher<int> stringVariableCountPublisher;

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
        public PartyGraphicInsert(IPartyGraphicInsertSettings settings)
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
                settings.LoadGraphic is null,
                nameof(settings),
                nameof(settings.LoadGraphic)
            );

            PartyGraphicImpl = new PartyGraphicInternal(
                settings.EventCommandCode,
                settings.IsTargetingValue,
                targetIndex: settings.MemberId,
                target: settings.LoadGraphic,
                execCodeGetter: () => EventCommandConstant.PartyGraphic.ExecCode.Insert,
                execCodeSetter: _ => { },
                numberVariableCountGetter: GetNumberVariableCount,
                stringVariableCountGetter: GetStringVariableCount
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: GetNumberVariableCount,
                stringVariableCountGetter: GetStringVariableCount,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            numberVariableCountPublisher = new Publisher<int>(NumberVariableCount);
            stringVariableCountPublisher = new Publisher<int>(StringVariableCount);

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
                        nameof(PartyGraphicInternal.Target) => new[] { nameof(LoadGraphic) },
                        _ => Array.Empty<string>(),
                    };
                }
            );
            PartyGraphicImpl.PropertyChanged += (_, _) => PublishVariableCounts();
            numberVariableCountPublisher.Subscribe(_ => NotifyPropertyChanged(nameof(NumberVariableCount)));
            stringVariableCountPublisher.Subscribe(_ => NotifyPropertyChanged(nameof(StringVariableCount)));
            PropagatePropertyChangeEvent(impl);
        }

        /// <summary>
        ///     数値変数・文字列変数の数を通知元に渡す。前回と値が変わった場合だけ変更通知が発生する。
        /// </summary>
        private void PublishVariableCounts()
        {
            numberVariableCountPublisher.Publish(NumberVariableCount);
            stringVariableCountPublisher.Publish(StringVariableCount);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public PartyGraphicInsert() : this(new PartyGraphicInsertSettings())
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
        public bool ItemEquals(IPartyGraphicInsertSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && MemberId == other.MemberId
                   && IsTargetingValue == other.IsTargetingValue
                   && (
                       IsTargetingValue
                           ? LoadGraphic.HasInt
                             && other.LoadGraphic.HasInt
                             && LoadGraphic.ToInt() == other.LoadGraphic.ToInt()
                           : LoadGraphic.HasStr
                             && other.LoadGraphic.HasStr
                             && LoadGraphic.ToStr() == other.LoadGraphic.ToStr()
                   )
                ;
        }

        #endregion

        #region private

        [Pure]
        private byte GetNumberVariableCount()
        {
            return (byte)(IsTargetingValue
                ? 0x04
                : 0x03);
        }

        [Pure]
        private byte GetStringVariableCount()
        {
            return (byte)(IsTargetingValue
                ? 0x00
                : 0x01);
        }

        #endregion

        #endregion
    }
}

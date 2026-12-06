// ========================================
// Project Name : WodiLib
// File Name    : CommonEventReserve.cs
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
    [Model(Description = "イベントコマンド・コモンイベント予約")]
    public partial class CommonEventReserve
    {
        #region Properties

        #region public

        /// <summary>イベントID</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int EventId
        {
            [Pure] get => CallCommonEventImpl.EventIdOrName.ToInt();
            set => CallCommonEventImpl.EventIdOrName = value;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        /// <summary>変更通知の判定用に保持する、直前の EventId</summary>
        private int lastNotifiedEventId;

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
        public CommonEventReserve(ICommonEventReserveSettings settings)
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
                settings.StringArg1 is null,
                nameof(settings),
                nameof(settings.StringArg1)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.StringArg2 is null,
                nameof(settings),
                nameof(settings.StringArg2)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.StringArg3 is null,
                nameof(settings),
                nameof(settings.StringArg3)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.StringArg4 is null,
                nameof(settings),
                nameof(settings.StringArg4)
            );

            CallCommonEventImpl = new CallCommonEventInternal(
                settings.EventCommandCode,
                isOrderByString: false
            )
            {
                EventIdOrName = settings.EventId,
                Page = settings.Page,
                IsGetReturnValue = settings.IsGetReturnValue,
                ResultOutputAddress = settings.ResultOutputAddress,
                IntArgValue = settings.IntArgValue,
                StrArgValue = settings.StrArgValue,
                IntArg1 = settings.IntArg1,
                IntArg2 = settings.IntArg2,
                IntArg3 = settings.IntArg3,
                IntArg4 = settings.IntArg4,
                IntArg5 = settings.IntArg5,
                StringArg1 = settings.StringArg1,
                StringArg2 = settings.StringArg2,
                StringArg3 = settings.StringArg3,
                StringArg4 = settings.StringArg4,
                StringArg5 = settings.StringArg5,
            };

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: CallCommonEventImpl.GetNumberVariableCount,
                stringVariableCountGetter: CallCommonEventImpl.GetStringVariableCount,
                safetyNumberVariableGetter: CallCommonEventImpl.GetSafetyNumberVariable,
                safetyStringVariableGetter: CallCommonEventImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: CallCommonEventImpl.SetSafetyNumberVariable,
                safetyStringVariableSetter: CallCommonEventImpl.SetSafetyStringVariable
            );

            lastNotifiedEventId = CallCommonEventImpl.EventIdOrName.ToInt();

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(
                CallCommonEventImpl,
                (_, propertyName) => propertyName switch
                {
                    nameof(CallCommonEventInternal.EventIdOrName) => GetEventIdChangedPropertyNames(),
                    _ => new[] { propertyName },
                }
            );
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public CommonEventReserve() : this(new CommonEventReserveSettings())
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
        public bool ItemEquals(ICommonEventReserveSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && EventId == other.EventId
                   && Page == other.Page
                   && IsGetReturnValue == other.IsGetReturnValue
                   && ResultOutputAddress == other.ResultOutputAddress
                   && IntArgValue == other.IntArgValue
                   && StrArgValue == other.StrArgValue
                   && (IntArgValue < 1 || IntArg1 == other.IntArg1)
                   && (IntArgValue < 2 || IntArg2 == other.IntArg2)
                   && (IntArgValue < 3 || IntArg3 == other.IntArg3)
                   && (IntArgValue < 4 || IntArg4 == other.IntArg4)
                   && (IntArgValue < 5 || IntArg5 == other.IntArg5)
                   && (StrArgValue < 1 || StringArg1 == other.StringArg1)
                   && (StrArgValue < 2 || StringArg2 == other.StringArg2)
                   && (StrArgValue < 3 || StringArg3 == other.StringArg3)
                   && (StrArgValue < 4 || StringArg4 == other.StringArg4)
                   && (StrArgValue < 5 || StringArg5 == other.StringArg5)
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     イベントID（数値部分）が変化した場合のみ、EventId の変更通知対象を返す。
        /// </summary>
        /// <returns>変更通知対象のプロパティ名</returns>
        private string[] GetEventIdChangedPropertyNames()
        {
            var current = CallCommonEventImpl.EventIdOrName.ToInt();
            if (current == lastNotifiedEventId) return System.Array.Empty<string>();

            lastNotifiedEventId = current;
            return new[] { nameof(EventId) };
        }

        #endregion

        #endregion
    }
}

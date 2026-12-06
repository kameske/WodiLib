// ========================================
// Project Name : WodiLib
// File Name    : CallCommonEventByName.cs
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
    [Model(Description = "イベントコマンド・コモンイベント（イベント名）")]
    public partial class CallCommonEventByName
    {
        #region Properties

        #region public

        /// <summary>コモンイベント名</summary>
        /// <exception cref="PropertyNullException"><see langword="null"/> をセットしようとした場合。</exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string EventName
        {
            [Pure] get => CallCommonEventImpl.EventIdOrName.ToStr();
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(EventName));
                CallCommonEventImpl.EventIdOrName = value;
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        /// <summary>変更通知の判定用に保持する、直前の EventName</summary>
        private string lastNotifiedEventName;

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
        public CallCommonEventByName(ICallCommonEventByNameSettings settings)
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
                settings.EventName is null,
                nameof(settings),
                nameof(settings.EventName)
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
                isOrderByString: true
            )
            {
                EventIdOrName = settings.EventName,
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

            lastNotifiedEventName = CallCommonEventImpl.EventIdOrName.HasStr
                ? CallCommonEventImpl.EventIdOrName.ToStr()
                : "";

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
                    nameof(CallCommonEventInternal.EventIdOrName) => GetEventNameChangedPropertyNames(),
                    _ => new[] { propertyName },
                }
            );
            PropagatePropertyChangeEvent(impl);
        }

        /// <summary>
        ///     イベント名（文字列部分）が変化した場合のみ、EventName の変更通知対象を返す。
        /// </summary>
        /// <returns>変更通知対象のプロパティ名</returns>
        private string[] GetEventNameChangedPropertyNames()
        {
            var current = CallCommonEventImpl.EventIdOrName.HasStr
                ? CallCommonEventImpl.EventIdOrName.ToStr()
                : "";
            if (current == lastNotifiedEventName) return System.Array.Empty<string>();

            lastNotifiedEventName = current;
            return new[] { nameof(EventName) };
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public CallCommonEventByName() : this(new CallCommonEventByNameSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region protected

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICallCommonEventByNameSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && EventName == other.EventName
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

        #endregion
    }
}

using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class CallCommonEventById
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal CallCommonEventInternal CallCommonEventImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => CallCommonEventImpl.NumberVariableCountMin;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => CallCommonEventImpl.StringVariableCountMin;

        /// <inheritdoc cref="CallCommonEventInternal.Page"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int Page
        {
            [Pure] get => CallCommonEventImpl.Page;
            set => CallCommonEventImpl.Page = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IsGetReturnValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsGetReturnValue
        {
            [Pure] get => CallCommonEventImpl.IsGetReturnValue;
            set => CallCommonEventImpl.IsGetReturnValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.ResultOutputAddress"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int ResultOutputAddress
        {
            [Pure] get => CallCommonEventImpl.ResultOutputAddress;
            set => CallCommonEventImpl.ResultOutputAddress = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArgValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArgValue
        {
            [Pure] get => CallCommonEventImpl.IntArgValue;
            set => CallCommonEventImpl.IntArgValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StrArgValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int StrArgValue
        {
            [Pure] get => CallCommonEventImpl.StrArgValue;
            set => CallCommonEventImpl.StrArgValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArgList"/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyCommonEventIntArgList))]
        [Pure]
        public CommonEventIntArgList IntArgList => CallCommonEventImpl.IntArgList;

        /// <inheritdoc cref="CallCommonEventInternal.IntArg1"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg1
        {
            [Pure] get => CallCommonEventImpl.IntArg1;
            set => CallCommonEventImpl.IntArg1 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg2"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg2
        {
            [Pure] get => CallCommonEventImpl.IntArg2;
            set => CallCommonEventImpl.IntArg2 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg3"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg3
        {
            [Pure] get => CallCommonEventImpl.IntArg3;
            set => CallCommonEventImpl.IntArg3 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg4"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg4
        {
            [Pure] get => CallCommonEventImpl.IntArg4;
            set => CallCommonEventImpl.IntArg4 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg5"/>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg5
        {
            [Pure] get => CallCommonEventImpl.IntArg5;
            set => CallCommonEventImpl.IntArg5 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StrArgList"/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyCommonEventStrArgList))]
        [Pure]
        public CommonEventStrArgList StrArgList => CallCommonEventImpl.StrArgList;

        /// <inheritdoc cref="CallCommonEventInternal.StringArg1"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg1
        {
            [Pure] get => CallCommonEventImpl.StringArg1;
            set => CallCommonEventImpl.StringArg1 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg2"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg2
        {
            [Pure] get => CallCommonEventImpl.StringArg2;
            set => CallCommonEventImpl.StringArg2 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg3"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg3
        {
            [Pure] get => CallCommonEventImpl.StringArg3;
            set => CallCommonEventImpl.StringArg3 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg4"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg4
        {
            [Pure] get => CallCommonEventImpl.StringArg4;
            set => CallCommonEventImpl.StringArg4 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg5"/>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        [SettingsProperty]
        public int StringArg5
        {
            [Pure] get => CallCommonEventImpl.StringArg5;
            set => CallCommonEventImpl.StringArg5 = value;
        }

        [ImmutableProperty] [Pure] internal bool IsOrderByString => CallCommonEventImpl.IsOrderByString;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => CallCommonEventImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index) => CallCommonEventImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => CallCommonEventImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => CallCommonEventImpl.SetSafetyStringVariable(index, value);
    }

    public partial class CallCommonEventByName
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal CallCommonEventInternal CallCommonEventImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => CallCommonEventImpl.NumberVariableCountMin;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => CallCommonEventImpl.StringVariableCountMin;

        /// <inheritdoc cref="CallCommonEventInternal.Page"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int Page
        {
            [Pure] get => CallCommonEventImpl.Page;
            set => CallCommonEventImpl.Page = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IsGetReturnValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsGetReturnValue
        {
            [Pure] get => CallCommonEventImpl.IsGetReturnValue;
            set => CallCommonEventImpl.IsGetReturnValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.ResultOutputAddress"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int ResultOutputAddress
        {
            [Pure] get => CallCommonEventImpl.ResultOutputAddress;
            set => CallCommonEventImpl.ResultOutputAddress = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArgValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArgValue
        {
            [Pure] get => CallCommonEventImpl.IntArgValue;
            set => CallCommonEventImpl.IntArgValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StrArgValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int StrArgValue
        {
            [Pure] get => CallCommonEventImpl.StrArgValue;
            set => CallCommonEventImpl.StrArgValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArgList"/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyCommonEventIntArgList))]
        [Pure]
        public CommonEventIntArgList IntArgList => CallCommonEventImpl.IntArgList;

        /// <inheritdoc cref="CallCommonEventInternal.IntArg1"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg1
        {
            [Pure] get => CallCommonEventImpl.IntArg1;
            set => CallCommonEventImpl.IntArg1 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg2"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg2
        {
            [Pure] get => CallCommonEventImpl.IntArg2;
            set => CallCommonEventImpl.IntArg2 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg3"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg3
        {
            [Pure] get => CallCommonEventImpl.IntArg3;
            set => CallCommonEventImpl.IntArg3 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg4"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg4
        {
            [Pure] get => CallCommonEventImpl.IntArg4;
            set => CallCommonEventImpl.IntArg4 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg5"/>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg5
        {
            [Pure] get => CallCommonEventImpl.IntArg5;
            set => CallCommonEventImpl.IntArg5 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StrArgList"/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyCommonEventStrArgList))]
        [Pure]
        public CommonEventStrArgList StrArgList => CallCommonEventImpl.StrArgList;

        /// <inheritdoc cref="CallCommonEventInternal.StringArg1"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg1
        {
            [Pure] get => CallCommonEventImpl.StringArg1;
            set => CallCommonEventImpl.StringArg1 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg2"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg2
        {
            [Pure] get => CallCommonEventImpl.StringArg2;
            set => CallCommonEventImpl.StringArg2 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg3"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg3
        {
            [Pure] get => CallCommonEventImpl.StringArg3;
            set => CallCommonEventImpl.StringArg3 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg4"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg4
        {
            [Pure] get => CallCommonEventImpl.StringArg4;
            set => CallCommonEventImpl.StringArg4 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg5"/>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        [SettingsProperty]
        public int StringArg5
        {
            [Pure] get => CallCommonEventImpl.StringArg5;
            set => CallCommonEventImpl.StringArg5 = value;
        }

        [ImmutableProperty] [Pure] internal bool IsOrderByString => CallCommonEventImpl.IsOrderByString;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => CallCommonEventImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index) => CallCommonEventImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => CallCommonEventImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => CallCommonEventImpl.SetSafetyStringVariable(index, value);
    }

    public partial class CommonEventReserve
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal CallCommonEventInternal CallCommonEventImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => CallCommonEventImpl.NumberVariableCountMin;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => CallCommonEventImpl.StringVariableCountMin;

        /// <inheritdoc cref="CallCommonEventInternal.Page"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int Page
        {
            [Pure] get => CallCommonEventImpl.Page;
            set => CallCommonEventImpl.Page = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IsGetReturnValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsGetReturnValue
        {
            [Pure] get => CallCommonEventImpl.IsGetReturnValue;
            set => CallCommonEventImpl.IsGetReturnValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.ResultOutputAddress"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int ResultOutputAddress
        {
            [Pure] get => CallCommonEventImpl.ResultOutputAddress;
            set => CallCommonEventImpl.ResultOutputAddress = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArgValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArgValue
        {
            [Pure] get => CallCommonEventImpl.IntArgValue;
            set => CallCommonEventImpl.IntArgValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StrArgValue"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int StrArgValue
        {
            [Pure] get => CallCommonEventImpl.StrArgValue;
            set => CallCommonEventImpl.StrArgValue = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArgList"/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyCommonEventIntArgList))]
        [Pure]
        public CommonEventIntArgList IntArgList => CallCommonEventImpl.IntArgList;

        /// <inheritdoc cref="CallCommonEventInternal.IntArg1"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg1
        {
            [Pure] get => CallCommonEventImpl.IntArg1;
            set => CallCommonEventImpl.IntArg1 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg2"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg2
        {
            [Pure] get => CallCommonEventImpl.IntArg2;
            set => CallCommonEventImpl.IntArg2 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg3"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg3
        {
            [Pure] get => CallCommonEventImpl.IntArg3;
            set => CallCommonEventImpl.IntArg3 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg4"/>
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg4
        {
            [Pure] get => CallCommonEventImpl.IntArg4;
            set => CallCommonEventImpl.IntArg4 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.IntArg5"/>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        [SettingsProperty]
        public int IntArg5
        {
            [Pure] get => CallCommonEventImpl.IntArg5;
            set => CallCommonEventImpl.IntArg5 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StrArgList"/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyCommonEventStrArgList))]
        [Pure]
        public CommonEventStrArgList StrArgList => CallCommonEventImpl.StrArgList;

        /// <inheritdoc cref="CallCommonEventInternal.StringArg1"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg1
        {
            [Pure] get => CallCommonEventImpl.StringArg1;
            set => CallCommonEventImpl.StringArg1 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg2"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg2
        {
            [Pure] get => CallCommonEventImpl.StringArg2;
            set => CallCommonEventImpl.StringArg2 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg3"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg3
        {
            [Pure] get => CallCommonEventImpl.StringArg3;
            set => CallCommonEventImpl.StringArg3 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg4"/>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new IntOrStr(\"\")")]
        public IntOrStr StringArg4
        {
            [Pure] get => CallCommonEventImpl.StringArg4;
            set => CallCommonEventImpl.StringArg4 = value;
        }

        /// <inheritdoc cref="CallCommonEventInternal.StringArg5"/>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableProperty]
        [SettingsProperty]
        public int StringArg5
        {
            [Pure] get => CallCommonEventImpl.StringArg5;
            set => CallCommonEventImpl.StringArg5 = value;
        }

        [ImmutableProperty] [Pure] internal bool IsOrderByString => CallCommonEventImpl.IsOrderByString;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => CallCommonEventImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index) => CallCommonEventImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => CallCommonEventImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => CallCommonEventImpl.SetSafetyStringVariable(index, value);
    }
}

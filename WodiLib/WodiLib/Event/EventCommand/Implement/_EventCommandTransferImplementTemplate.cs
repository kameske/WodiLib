using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    public partial record BlankSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class Blank
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record BreakChoiceForceSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class BreakChoiceForce
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record CallCommonEventByIdSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class CallCommonEventById
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record CallCommonEventByNameSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class CallCommonEventByName
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ChangeMapChipConfigSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ChangeMapChipConfig
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ChangeScreenColorSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ChangeScreenColor
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record CharacterEffectSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class CharacterEffect
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record CheckPointSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class CheckPoint
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ChoiceStartSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ChoiceStart
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ChoiceStartForkingCancelSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ChoiceStartForkingCancel
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ChoiceStartForkingForceExitSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ChoiceStartForkingForceExit
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ChoiceStartForkingLeftKeySettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ChoiceStartForkingLeftKey
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ChoiceStartForkingRightKeySettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ChoiceStartForkingRightKey
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ClearDebugTextSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ClearDebugText
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record CommentSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class Comment
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record CommonEventReserveSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class CommonEventReserve
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ConditionElseSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ConditionElse
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ConditionNumberStartSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ConditionNumberStart
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ConditionStringStartSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ConditionStringStart
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record CsvIOSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class CsvIO
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementClearDataSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementClearData
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementClearFieldSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementClearField
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetDataIdSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetDataId
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetDataLengthSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetDataLength
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetDataNameSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetDataName
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetFieldIdSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetFieldId
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetFieldLengthSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetFieldLength
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetFieldNameSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetFieldName
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetTypeIdSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetTypeId
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementGetTypeNameSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementGetTypeName
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementInputNumberSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementInputNumber
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementInputStringSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementInputString
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DBManagementOutputSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DBManagementOutput
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DebugTextSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DebugText
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DeviceInputControlSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class DeviceInputControl
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record DownloadSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class Download
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record EraseEventSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class EraseEvent
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ExecutionTransitionSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ExecutionTransition
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ForceExitEventSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ForceExitEvent
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ForkEndSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ForkEnd
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ForkStartSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ForkStart
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record GameEndSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class GameEnd
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record GoToTitleScreenSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class GoToTitleScreen
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record HaltNonPictureUpdateSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class HaltNonPictureUpdate
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record JumpToLabelSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class JumpToLabel
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record KeyInputAutoBasicSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class KeyInputAutoBasic
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record KeyInputAutoKeyboardSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class KeyInputAutoKeyboard
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record KeyInputAutoMouseSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class KeyInputAutoMouse
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record KeyInputBasicSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class KeyInputBasic
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record KeyInputKeyboardSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class KeyInputKeyboard
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record KeyInputMouseSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class KeyInputMouse
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record KeyInputPadSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class KeyInputPad
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record LoadSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class Load
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record LoadSpecificSaveDataSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class LoadSpecificSaveData
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record LoopBreakSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class LoopBreak
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record LoopContinueSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class LoopContinue
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record LoopEndSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class LoopEnd
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record LoopFiniteStartSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class LoopFiniteStart
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record LoopInfiniteStartSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class LoopInfiniteStart
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record MapEffectShakeSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class MapEffectShake
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record MapEffectZoomSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class MapEffectZoom
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record MessageSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class Message
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);
    }

    public partial record MoveDuringEventsOffSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class MoveDuringEventsOff
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record MoveDuringEventsOnSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class MoveDuringEventsOn
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record MoveRouteSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class MoveRoute
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record OverwriteMapChipsSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class OverwriteMapChips
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PartyGraphicInsertSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PartyGraphicInsert
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PartyGraphicRemoveSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PartyGraphicRemove
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PartyGraphicRemoveGraphicSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PartyGraphicRemoveGraphic
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PartyGraphicReplaceSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PartyGraphicReplace
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PartyGraphicSpecialSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PartyGraphicSpecial
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureDelayResetSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureDelayReset
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureEffectSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureEffect
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureEraseSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureErase
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureMoveSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureMove
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureShowLoadFileDirectSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureShowLoadFileDirect
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureShowLoadFileVariableSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureShowLoadFileVariable
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureShowSimpleWindowDirectSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureShowSimpleWindowDirect
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureShowSimpleWindowVariableSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureShowSimpleWindowVariable
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PictureShowStringSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PictureShowString
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record PreparationTransitionSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class PreparationTransition
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ResumeNonPictureUpdateSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ResumeNonPictureUpdate
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SaveSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class Save
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SaveSpecificSaveDataSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SaveSpecificSaveData
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record ScrollScreenSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class ScrollScreen
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetLabelSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetLabel
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetStringKeyboardInputSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetStringKeyboardInput
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetStringManualSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetStringManual
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetStringReferVarSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetStringReferVar
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetStringStringVarSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetStringStringVar
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetVariableSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetVariable
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetVariableChangeableDBSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetVariableChangeableDB
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetVariablePlusCharaSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetVariablePlusChara
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetVariablePlusEtcSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetVariablePlusEtc
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetVariablePlusPictureSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetVariablePlusPicture
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SetVariablePlusPositionSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SetVariablePlusPosition
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SoundPlaybackSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SoundPlayback
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SoundPreloadSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SoundPreload
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SoundReleaseAllSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SoundReleaseAll
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SoundReleaseManualSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SoundReleaseManual
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SpecialCheckPointSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SpecialCheckPoint
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record StandardKeyInputControlSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class StandardKeyInputControl
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record StopForceMessageSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class StopForceMessage
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SwitchChipSetSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SwitchChipSet
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record SyntheticVoiceSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class SyntheticVoice
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record TransferDestinationSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class TransferDestination
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record TransferSavedPositionSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class TransferSavedPosition
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record TransitionWithOptionSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class TransitionWithOption
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record UnknownSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class Unknown
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record WaitEventCommandSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class WaitEventCommand
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }

    public partial record WaitForMovementSettings
    {
        /// <inheritdoc/>
        public Indent Indent { get; set; } = new(0);

        /// <inheritdoc/>
        public string ExpansionString { get; set; } = "";
    }

    public partial class WaitForMovement
    {
        private readonly EventCommandInternal impl;

        bool IEventCommandInternal.IsNormalNumberArgIndex(int index) => impl.CheckIsNormalNumberArgIndex(index);

        bool IEventCommandInternal.IsNormalStringArgIndex(int index) => impl.CheckIsNormalStringArgIndex(index);

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public int RawEventCommandCode => impl.RawEventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public EventCommandCode EventCommandCode => impl.EventCommandCode;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCount => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCount => impl.StringVariableCount;

        /// <inheritdoc cref="IEventCommand.Indent"/>
        [ImmutableProperty]
        public Indent Indent
        {
            [Pure] get => impl.Indent;
            set => impl.Indent = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<int> AllNumberArgs => impl.AllNumberArgs;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public IEnumerable<string> AllStringArgs => impl.AllStringArgs;

        /// <inheritdoc cref="IEventCommand.ExpansionString"/>
        [ImmutableProperty]
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public string ExpansionString
        {
            [Pure] get => impl.ExpansionString;
            set => impl.ExpansionString = value;
        }

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionNumberArgList))]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionNumberArgListSettings),
            DefaultValue = "new EventCommandExpansionNumberArgListSettings()"
        )]
        [Pure]
        public EventCommandExpansionNumberArgList ExpansionNumberArgList => impl.ExpansionNumberArgList;

        [Pure]
        ReadOnlyEventCommandExpansionNumberArgList IReadOnlyEventCommand.ExpansionNumberArgList
            => ExpansionNumberArgList;

        /// <inheritdoc/>
        [ImmutableProperty(ReturnType = typeof(ReadOnlyEventCommandExpansionStringArgList))]
        [Pure]
        [SettingsProperty(
            ReturnType = typeof(IEventCommandExpansionStringArgListSettings),
            DefaultValue = "new EventCommandExpansionStringArgListSettings()"
        )]
        public EventCommandExpansionStringArgList ExpansionStringArgList => impl.ExpansionStringArgList;

        [Pure]
        ReadOnlyEventCommandExpansionStringArgList IReadOnlyEventCommand.ExpansionStringArgList
            => ExpansionStringArgList;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetNumberVariable(int index) => impl.GetNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetStringVariable(int index) => impl.GetStringVariable(index);

        /// <inheritdoc/>
        public void SetNumberVariable(int index, int value) => impl.SetNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetStringVariable(int index, string value) => impl.SetStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string ToEventCodeString() => impl.ToEventCodeString();
    }
}

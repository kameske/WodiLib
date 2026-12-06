using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    public partial class ChoiceStartForkingCancel
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal ChoiceStartForkingSpecialInternal ChoiceStartForkingSpecialImpl { get; }

        /// <inheritdoc cref="CallCommonEventInternal.NumberVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc cref="CallCommonEventInternal.StringVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChoiceStartForkingCancelSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                ;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => ChoiceStartForkingSpecialImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => ChoiceStartForkingSpecialImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => ChoiceStartForkingSpecialImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => ChoiceStartForkingSpecialImpl.SetSafetyStringVariable(index, value);
    }

    public partial class ChoiceStartForkingForceExit
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal ChoiceStartForkingSpecialInternal ChoiceStartForkingSpecialImpl { get; }

        /// <inheritdoc cref="CallCommonEventInternal.NumberVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc cref="CallCommonEventInternal.StringVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChoiceStartForkingForceExitSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                ;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => ChoiceStartForkingSpecialImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => ChoiceStartForkingSpecialImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => ChoiceStartForkingSpecialImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => ChoiceStartForkingSpecialImpl.SetSafetyStringVariable(index, value);
    }

    public partial class ChoiceStartForkingLeftKey
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal ChoiceStartForkingSpecialInternal ChoiceStartForkingSpecialImpl { get; }

        /// <inheritdoc cref="CallCommonEventInternal.NumberVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc cref="CallCommonEventInternal.StringVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChoiceStartForkingLeftKeySettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                ;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => ChoiceStartForkingSpecialImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => ChoiceStartForkingSpecialImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => ChoiceStartForkingSpecialImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => ChoiceStartForkingSpecialImpl.SetSafetyStringVariable(index, value);
    }

    public partial class ChoiceStartForkingRightKey
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal ChoiceStartForkingSpecialInternal ChoiceStartForkingSpecialImpl { get; }

        /// <inheritdoc cref="CallCommonEventInternal.NumberVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc cref="CallCommonEventInternal.StringVariableCountMin"/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IChoiceStartForkingRightKeySettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                ;
        }

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index) => ChoiceStartForkingSpecialImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => ChoiceStartForkingSpecialImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => ChoiceStartForkingSpecialImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => ChoiceStartForkingSpecialImpl.SetSafetyStringVariable(index, value);
    }
}

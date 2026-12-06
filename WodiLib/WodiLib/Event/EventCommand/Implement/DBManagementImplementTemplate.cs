
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    public partial class CsvIO
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementClearData
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementClearField
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetDataId
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetDataLength
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetDataName
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetFieldId
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetFieldLength
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetFieldName
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetTypeId
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementGetTypeName
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementInputNumber
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementInputString
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
    public partial class DBManagementOutput
    {
        internal DBManagementInternal DBManagementImpl { get; }

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => impl.NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => impl.StringVariableCount;

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
            => DBManagementImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void SetSafetyStringVariable(int index, string value)
            => DBManagementImpl.SetSafetyStringVariable(index, value);
    }
}

using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class SetStringKeyboardInput
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetStringInternal SetStringImpl { get; }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetStringImpl.LeftSide;
            set => SetStringImpl.LeftSide = value;
        }

        /// <summary>代入先を変数で指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsIndicateNumberVariable
        {
            [Pure] get => SetStringImpl.IsIndicateNumberVariable;
            set => SetStringImpl.IsIndicateNumberVariable = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "StringAssignmentOperator.Assign")]
        public StringAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetStringImpl.AssignmentOperator;
            set => SetStringImpl.AssignmentOperator = value;
        }

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public int GetSafetyNumberVariable(int index)
            => SetStringImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public string GetSafetyStringVariable(int index)
            => SetStringImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => SetStringImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => SetStringImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SetStringManual
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetStringInternal SetStringImpl { get; }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetStringImpl.LeftSide;
            set => SetStringImpl.LeftSide = value;
        }

        /// <summary>代入先を変数で指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsIndicateNumberVariable
        {
            [Pure] get => SetStringImpl.IsIndicateNumberVariable;
            set => SetStringImpl.IsIndicateNumberVariable = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "StringAssignmentOperator.Assign")]
        public StringAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetStringImpl.AssignmentOperator;
            set => SetStringImpl.AssignmentOperator = value;
        }

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public int GetSafetyNumberVariable(int index)
            => SetStringImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public string GetSafetyStringVariable(int index)
            => SetStringImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => SetStringImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => SetStringImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SetStringReferVar
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetStringInternal SetStringImpl { get; }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetStringImpl.LeftSide;
            set => SetStringImpl.LeftSide = value;
        }

        /// <summary>代入先を変数で指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsIndicateNumberVariable
        {
            [Pure] get => SetStringImpl.IsIndicateNumberVariable;
            set => SetStringImpl.IsIndicateNumberVariable = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "StringAssignmentOperator.Assign")]
        public StringAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetStringImpl.AssignmentOperator;
            set => SetStringImpl.AssignmentOperator = value;
        }

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public int GetSafetyNumberVariable(int index)
            => SetStringImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public string GetSafetyStringVariable(int index)
            => SetStringImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => SetStringImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => SetStringImpl.SetSafetyStringVariable(index, value);
    }

    public partial class SetStringStringVar
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal SetStringInternal SetStringImpl { get; }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => SetStringImpl.LeftSide;
            set => SetStringImpl.LeftSide = value;
        }

        /// <summary>代入先を変数で指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsIndicateNumberVariable
        {
            [Pure] get => SetStringImpl.IsIndicateNumberVariable;
            set => SetStringImpl.IsIndicateNumberVariable = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "StringAssignmentOperator.Assign")]
        public StringAssignmentOperator AssignmentOperator
        {
            [Pure] get => SetStringImpl.AssignmentOperator;
            set => SetStringImpl.AssignmentOperator = value;
        }

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public int GetSafetyNumberVariable(int index)
            => SetStringImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public string GetSafetyStringVariable(int index)
            => SetStringImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => SetStringImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => SetStringImpl.SetSafetyStringVariable(index, value);
    }

}
using System.Diagnostics.Contracts;
using WodiLib.Database;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class DBManagementInputNumber
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementInputInternal DBManagementInputImpl { get; }

        /// <summary>タイプID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr TypeId
        {
            [Pure] get => DBManagementInputImpl.TypeId;
            set => DBManagementInputImpl.TypeId = value;
        }

        /// <summary>データID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr DataId
        {
            [Pure] get => DBManagementInputImpl.DataId;
            set => DBManagementInputImpl.DataId = value;
        }

        /// <summary>項目ID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr FieldId
        {
            [Pure] get => DBManagementInputImpl.FieldId;
            set => DBManagementInputImpl.FieldId = value;
        }

        /// <summary>右辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRightSideReferX
        {
            [Pure] get => DBManagementInputImpl.IsRightSideReferX;
            set => DBManagementInputImpl.IsRightSideReferX = value;
        }

        /// <summary>タイプID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsTypeIdUseStr
        {
            [Pure] get => DBManagementInputImpl.IsTypeIdUseStr;
            set => DBManagementInputImpl.IsTypeIdUseStr = value;
        }

        /// <summary>データID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsDataIdUseStr
        {
            [Pure] get => DBManagementInputImpl.IsDataIdUseStr;
            set => DBManagementInputImpl.IsDataIdUseStr = value;
        }

        /// <summary>項目ID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsFieldIdUseStr
        {
            [Pure] get => DBManagementInputImpl.IsFieldIdUseStr;
            set => DBManagementInputImpl.IsFieldIdUseStr = value;
        }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [Pure]
        public DatabaseKind DatabaseKind => DBManagementInputImpl.DatabaseKind;
    }

    public partial class DBManagementInputString
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementInputInternal DBManagementInputImpl { get; }

        /// <summary>タイプID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr TypeId
        {
            [Pure] get => DBManagementInputImpl.TypeId;
            set => DBManagementInputImpl.TypeId = value;
        }

        /// <summary>データID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr DataId
        {
            [Pure] get => DBManagementInputImpl.DataId;
            set => DBManagementInputImpl.DataId = value;
        }

        /// <summary>項目ID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr FieldId
        {
            [Pure] get => DBManagementInputImpl.FieldId;
            set => DBManagementInputImpl.FieldId = value;
        }

        /// <summary>タイプID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsTypeIdUseStr
        {
            [Pure] get => DBManagementInputImpl.IsTypeIdUseStr;
            set => DBManagementInputImpl.IsTypeIdUseStr = value;
        }

        /// <summary>データID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsDataIdUseStr
        {
            [Pure] get => DBManagementInputImpl.IsDataIdUseStr;
            set => DBManagementInputImpl.IsDataIdUseStr = value;
        }

        /// <summary>項目ID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsFieldIdUseStr
        {
            [Pure] get => DBManagementInputImpl.IsFieldIdUseStr;
            set => DBManagementInputImpl.IsFieldIdUseStr = value;
        }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [Pure]
        public DatabaseKind DatabaseKind => DBManagementInputImpl.DatabaseKind;
    }
}

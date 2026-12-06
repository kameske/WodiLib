using System.Diagnostics.Contracts;
using WodiLib.Database;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class DBManagementGetDataId
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementGetDataLength
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementGetDataName
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementGetFieldId
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementGetFieldLength
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementGetFieldName
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementGetTypeId
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementGetTypeName
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }

    public partial class DBManagementOutput
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal DBManagementOutputInternal DBManagementOutputImpl { get; }

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.User")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementOutputImpl.DatabaseKind;
            set => DBManagementOutputImpl.DatabaseKind = value;
        }

        /// <summary>左辺（代入先）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "2000000")]
        public int LeftSide
        {
            [Pure] get => DBManagementOutputImpl.LeftSide;
            set => DBManagementOutputImpl.LeftSide = value;
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLeftSideReferX
        {
            [Pure] get => DBManagementOutputImpl.IsLeftSideReferX;
            set => DBManagementOutputImpl.IsLeftSideReferX = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBManagementOutputImpl.AssignmentOperator;
            set => DBManagementOutputImpl.AssignmentOperator = value;
        }
    }
}

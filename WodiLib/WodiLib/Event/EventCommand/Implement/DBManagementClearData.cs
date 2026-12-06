// ========================================
// Project Name : WodiLib
// File Name    : DBManagementClearData.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.Database;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・DB操作（全データ初期化）")]
    public partial class DBManagementClearData
    {
        #region Properties

        #region public

        /// <summary>DB種別</summary>
        [ImmutableProperty]
        public DatabaseKind DatabaseKind => DBManagementImpl.DatabaseKind;

        /// <summary>タイプID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr TypeId
        {
            [Pure] get => DBManagementImpl.TypeId;
            set => DBManagementImpl.TypeId = value;
        }

        /// <summary>タイプID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsTypeIdUseStr
        {
            [Pure] get => DBManagementImpl.IsTypeIdUseStr;
            set => DBManagementImpl.IsTypeIdUseStr = value;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private byte leftSideCode;
        private byte numberAssignOperationCode;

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
        public DBManagementClearData(IDBManagementClearDataSettings settings)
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
                settings.TypeId is null,
                nameof(settings),
                nameof(settings.TypeId)
            );

            DBManagementImpl = new DBManagementInternal(
                new DBManagementInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeId = settings.TypeId,
                    DataId = EventCommandConstant.DBManagement.IdSet.ClearData.DataId,
                    FieldId = EventCommandConstant.DBManagement.IdSet.ClearData.FieldId,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = false,
                    IsFieldIdUseStr = false,
                    LeftSideCodeGetter = () => leftSideCode,
                    LeftSideCodeSetter = v => leftSideCode = v,
                    // NumValueGetter = ,
                    // NumValueSetter = ,
                    // StrValueGetter = ,
                    // StrValueSetter = ,
                    IoModeGetter = () => EventCommandConstant.DBManagement.IoMode.Write,
                    // IoModeSetter = ,
                    NumberAssignOperationCodeGetter = () => numberAssignOperationCode,
                    NumberAssignOperationCodeSetter = v => numberAssignOperationCode = v,
                }
            );
            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => DBManagementImpl.StandardNumberVariableCount,
                stringVariableCountGetter: () => DBManagementImpl.StringVariableCount,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(
                DBManagementImpl,
                new[]
                {
                    nameof(TypeId),
                    nameof(IsTypeIdUseStr),
                    nameof(DatabaseKind),
                }
            );
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementClearData() : this(new DBManagementClearDataSettings())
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
        public bool ItemEquals(IDBManagementClearDataSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && DBManagementIdHelper.ItemEquals(TypeId, other.TypeId, other.IsTypeIdUseStr)
                   && IsTypeIdUseStr == other.IsTypeIdUseStr
                ;
        }

        #endregion

        #endregion
    }
}

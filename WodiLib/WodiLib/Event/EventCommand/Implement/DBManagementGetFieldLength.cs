// ========================================
// Project Name : WodiLib
// File Name    : DBManagementGetFieldLength.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・DB操作（項目数取得）")]
    public partial class DBManagementGetFieldLength
    {
        #region Properties

        #region public

        /// <summary>タイプID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr TypeId
        {
            [Pure] get => DBManagementOutputImpl.TypeId;
            set => DBManagementOutputImpl.TypeId = value;
        }

        /// <summary>データID</summary>
        /// <remarks>
        ///     データIDを設定することはできるが、設定した値は参照されない。
        /// </remarks>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int DataNumber
        {
            [Pure] get => DBManagementOutputImpl.DataId.ToInt();
            set => DBManagementOutputImpl.DataId = value;
        }

        /// <summary>タイプID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsTypeIdUseStr
        {
            [Pure] get => DBManagementOutputImpl.IsTypeIdUseStr;
            set => DBManagementOutputImpl.IsTypeIdUseStr = value;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int lastNotifiedDataNumber;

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
        public DBManagementGetFieldLength(IDBManagementGetFieldLengthSettings settings)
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

            DBManagementOutputImpl = new DBManagementOutputInternal(
                new DBManagementOutputInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    DatabaseKind = settings.DatabaseKind,
                    LeftSide = settings.LeftSide,
                    IsLeftSideReferX = settings.IsLeftSideReferX,
                    AssignmentOperator = settings.AssignmentOperator,
                    TypeId = settings.TypeId,
                    DataId = settings.DataNumber,
                    FieldId = EventCommandConstant.DBManagement.IdSet.GetFieldLength.FieldId,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = false,
                    IsFieldIdUseStr = false,
                }
            );

            DBManagementImpl = DBManagementOutputImpl.DBManagementImpl;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => DBManagementOutputImpl.NumberVariableCount,
                stringVariableCountGetter: () => DBManagementOutputImpl.StringVariableCount,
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
            PropagatePropertyChangeEvent(impl);

            lastNotifiedDataNumber = DataNumber;
            PropagatePropertyChangeEvent(
                DBManagementOutputImpl,
                (_, propertyName) =>
                {
                    if (propertyName == nameof(DBManagementOutputInternal.DataId))
                    {
                        // 内部プロパティ DataId のうちモデルが公開するのは数値部(DataNumber)のみ。
                        // 文字列部のみが変化した場合は DataNumber が変わらないため通知しない。
                        if (DataNumber == lastNotifiedDataNumber) return null;
                        lastNotifiedDataNumber = DataNumber;
                        return new[] { nameof(DataNumber) };
                    }

                    return new[] { propertyName };
                }
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementGetFieldLength() : this(new DBManagementGetFieldLengthSettings())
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
        public bool ItemEquals(IDBManagementGetFieldLengthSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && DatabaseKind == other.DatabaseKind
                   && LeftSide == other.LeftSide
                   && IsLeftSideReferX == other.IsLeftSideReferX
                   && AssignmentOperator == other.AssignmentOperator
                   && DBManagementIdHelper.ItemEquals(TypeId, other.TypeId, other.IsTypeIdUseStr)
                   && DataNumber == other.DataNumber
                   && IsTypeIdUseStr == other.IsTypeIdUseStr
                ;
        }

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : DBManagementInputNumber.cs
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
    [Model(Description = "イベントコマンド・DB操作（数値入力）")]
    public partial class DBManagementInputNumber
    {
        #region Properties

        #region public

        /// <summary>右辺</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int RightSide
        {
            [Pure] get => rightSide;
            set => SetField(ref rightSide, value);
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBNumberAssignmentOperator.Assign")]
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => assignmentOperator;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AssignmentOperator));

                SetField(ref assignmentOperator, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int rightSide;
        private DBNumberAssignmentOperator assignmentOperator;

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
        public DBManagementInputNumber(IDBManagementInputNumberSettings settings)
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
                settings.AssignmentOperator is null,
                nameof(settings),
                nameof(settings.AssignmentOperator)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.TypeId is null,
                nameof(settings),
                nameof(settings.TypeId)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.DataId is null,
                nameof(settings),
                nameof(settings.DataId)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.FieldId is null,
                nameof(settings),
                nameof(settings.FieldId)
            );

            rightSide = settings.RightSide;
            assignmentOperator = settings.AssignmentOperator;

            DBManagementInputImpl = new DBManagementInputInternal(
                new DBManagementInputInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    TypeId = settings.TypeId,
                    DataId = settings.DataId,
                    FieldId = settings.FieldId,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = settings.IsDataIdUseStr,
                    IsFieldIdUseStr = settings.IsFieldIdUseStr,
                    LeftSideCodeGetter = () => (byte)(IsRightSideReferX
                        ? 1
                        : 0),
                    LeftSideCodeSetter = v => IsRightSideReferX = v == 0x01,
                    NumValueGetter = () => RightSide,
                    NumValueSetter = v => RightSide = v,
                    // StrValueGetter = ,
                    // StrValueSetter = ,
                    NumberAssignOperationCodeGetter = () => AssignmentOperator.Code,
                    NumberAssignOperationCodeSetter = v => AssignmentOperator = DBNumberAssignmentOperator.FromByte(v),
                }
            );
            DBManagementImpl = DBManagementInputImpl.DBManagementImpl;

            // IsRightSideReferX は DBManagementInputImpl へ委譲するため、構築後に設定する。
            IsRightSideReferX = settings.IsRightSideReferX;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => DBManagementInputImpl.NumberVariableCount,
                stringVariableCountGetter: () => DBManagementInputImpl.StringVariableCount,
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
            PropagatePropertyChangeEvent(DBManagementInputImpl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementInputNumber() : this(new DBManagementInputNumberSettings())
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
        public bool ItemEquals(IDBManagementInputNumberSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && RightSide == other.RightSide
                   && AssignmentOperator == other.AssignmentOperator
                   && DBManagementIdHelper.ItemEquals(TypeId, other.TypeId, other.IsTypeIdUseStr)
                   && DBManagementIdHelper.ItemEquals(DataId, other.DataId, other.IsDataIdUseStr)
                   && DBManagementIdHelper.ItemEquals(FieldId, other.FieldId, other.IsFieldIdUseStr)
                   && IsRightSideReferX == other.IsRightSideReferX
                   && IsTypeIdUseStr == other.IsTypeIdUseStr
                   && IsDataIdUseStr == other.IsDataIdUseStr
                   && IsFieldIdUseStr == other.IsFieldIdUseStr
                ;
        }

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : DBManagementInputString.cs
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
    [Model(Description = "イベントコマンド・DB操作（文字入力）")]
    public partial class DBManagementInputString
    {
        #region Constants

        #region private

        private const byte LeftSideCode = 2;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "DBStringAssignmentOperator.Assign")]
        public DBStringAssignmentOperator AssignmentOperator
        {
            [Pure] get => DBStringAssignmentOperator.FromByte((byte)(numberAssignOperationCode + LeftSideCode));
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AssignmentOperator));

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(AssignmentOperator), () => AssignmentOperator),
                    },
                    () => numberAssignOperationCode = (byte)(value.Code & 0xF0),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>右辺</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string RightSide
        {
            [Pure] get => rightSide;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(RightSide));

                SetField(ref rightSide, value);
            }
        }

        #endregion

        #region internal

        [ImmutableProperty(Accessibility = "internal")]
        internal string StrValue
        {
            [Pure] get => strValue;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(StrValue));

                SetField(ref strValue, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private byte numberAssignOperationCode = 0;
        private string rightSide = "";

        private string strValue;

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
        public DBManagementInputString(IDBManagementInputStringSettings settings)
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
                settings.RightSide is null,
                nameof(settings),
                nameof(settings.RightSide)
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

            AssignmentOperator = settings.AssignmentOperator;
            RightSide = settings.RightSide;
            strValue = "";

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
                    LeftSideCodeGetter = () => LeftSideCode,
                    // LeftSideCodeSetter = ,
                    // NumValueGetter = ,
                    // NumValueSetter = ,
                    StrValueGetter = () => RightSide,
                    StrValueSetter = v => RightSide = v,
                    NumberAssignOperationCodeGetter = () => numberAssignOperationCode,
                    NumberAssignOperationCodeSetter = v =>
                        AssignmentOperator = DBStringAssignmentOperator.FromByte((byte)(v + LeftSideCode)),
                }
            );
            DBManagementImpl = DBManagementInputImpl.DBManagementImpl;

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
        public DBManagementInputString() : this(new DBManagementInputStringSettings())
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
        public bool ItemEquals(IDBManagementInputStringSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && AssignmentOperator == other.AssignmentOperator
                   && RightSide == other.RightSide
                   && DBManagementIdHelper.ItemEquals(TypeId, other.TypeId, other.IsTypeIdUseStr)
                   && DBManagementIdHelper.ItemEquals(DataId, other.DataId, other.IsDataIdUseStr)
                   && DBManagementIdHelper.ItemEquals(FieldId, other.FieldId, other.IsFieldIdUseStr)
                   && IsTypeIdUseStr == other.IsTypeIdUseStr
                   && IsDataIdUseStr == other.IsDataIdUseStr
                   && IsFieldIdUseStr == other.IsFieldIdUseStr
                ;
        }

        #endregion

        #endregion
    }
}

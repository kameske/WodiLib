// ========================================
// Project Name : WodiLib
// File Name    : DBManagementGetFieldId.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・DB操作（項目番号取得）")]
    public partial class DBManagementGetFieldId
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

        /// <summary>項目名</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string FieldName
        {
            [Pure] get => DBManagementOutputImpl.FieldId.ToStr();
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(FieldName));
                DBManagementOutputImpl.FieldId = value;
            }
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

        private string lastNotifiedFieldName = "";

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
        public DBManagementGetFieldId(IDBManagementGetFieldIdSettings settings)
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
                settings.FieldName is null,
                nameof(settings),
                nameof(settings.FieldName)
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
                    DataId = EventCommandConstant.DBManagement.IdSet.GetFieldX.DataId,
                    FieldId = settings.FieldName,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = false,
                    IsFieldIdUseStr = true,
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

            PropagatePropertyChangeEvent(
                DBManagementOutputImpl,
                (_, propertyName) =>
                {
                    if (propertyName == nameof(DBManagementOutputInternal.DataId)) return null;
                    return new[] { propertyName };
                }
            );

            // FieldId は DBManagementOutputInternal が伝播しないため、内部 DBManagementImpl を直接購読する。
            // モデルが公開するのは文字列部(FieldName)のみ。数値部のみの変化では通知しない。
            lastNotifiedFieldName = FieldName;
            PropagatePropertyChangeEvent(
                DBManagementImpl,
                (_, propertyName) =>
                {
                    if (propertyName != nameof(DBManagementOutputInternal.FieldId)) return null;
                    if (FieldName == lastNotifiedFieldName) return null;
                    lastNotifiedFieldName = FieldName;
                    return new[] { nameof(FieldName) };
                }
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementGetFieldId() : this(new DBManagementGetFieldIdSettings())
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
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_10))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_10();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IDBManagementGetFieldIdSettings? other)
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
                   && FieldName == other.FieldName
                   && IsTypeIdUseStr == other.IsTypeIdUseStr
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.10未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_10()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(DBManagementGetFieldId)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_10
                    )
                );
        }

        #endregion

        #endregion
    }
}

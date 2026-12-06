// ========================================
// Project Name : WodiLib
// File Name    : DBManagementGetDataId.cs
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
    [Model(Description = "イベントコマンド・DB操作（データ番号取得）")]
    public partial class DBManagementGetDataId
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

        /// <summary>データ名</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string DataName
        {
            [Pure] get => DBManagementOutputImpl.DataId.ToStr();
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(DataName));
                DBManagementOutputImpl.DataId = value;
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

        private string lastNotifiedDataName = "";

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
        public DBManagementGetDataId(IDBManagementGetDataIdSettings settings)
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
                settings.DataName is null,
                nameof(settings),
                nameof(settings.DataName)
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
                    DataId = settings.DataName,
                    FieldId = EventCommandConstant.DBManagement.IdSet.GetDataX.FieldId,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = true,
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

            lastNotifiedDataName = DataName;
            PropagatePropertyChangeEvent(
                DBManagementOutputImpl,
                (_, propertyName) =>
                {
                    if (propertyName == nameof(DBManagementOutputInternal.DataId))
                    {
                        // 内部プロパティ DataId のうちモデルが公開するのは文字列部(DataName)のみ。
                        // 数値部のみが変化した場合は DataName が変わらないため通知しない。
                        if (DataName == lastNotifiedDataName) return null;
                        lastNotifiedDataName = DataName;
                        return new[] { nameof(DataName) };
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
        public DBManagementGetDataId() : this(new DBManagementGetDataIdSettings())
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
                        $"{nameof(DBManagementGetDataId)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_10
                    )
                );
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IDBManagementGetDataIdSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && DBManagementIdHelper.ItemEquals(TypeId, other.TypeId, other.IsTypeIdUseStr)
                   && DataName == other.DataName
                   && IsTypeIdUseStr == other.IsTypeIdUseStr
                   && DatabaseKind == other.DatabaseKind
                   && LeftSide == other.LeftSide
                   && IsLeftSideReferX == other.IsLeftSideReferX
                   && AssignmentOperator == other.AssignmentOperator
                ;
        }

        #endregion

        #endregion
    }
}

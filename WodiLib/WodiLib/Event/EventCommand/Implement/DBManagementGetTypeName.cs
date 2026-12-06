// ========================================
// Project Name : WodiLib
// File Name    : DBManagementGetTypeName.cs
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
    [Model(Description = "イベントコマンド・DB操作（タイプ名取得）")]
    public partial class DBManagementGetTypeName
    {
        #region Properties

        #region public

        /// <summary>タイプ番号</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int TypeNumber
        {
            [Pure] get => DBManagementOutputImpl.TypeId.ToInt();
            set => DBManagementOutputImpl.TypeId = value;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int lastNotifiedTypeNumber;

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
        public DBManagementGetTypeName(IDBManagementGetTypeNameSettings settings)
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
                    TypeId = settings.TypeNumber,
                    DataId = EventCommandConstant.DBManagement.IdSet.GetTypeX.DataId,
                    FieldId = EventCommandConstant.DBManagement.IdSet.GetTypeX.FieldId,
                    IsTypeIdUseStr = false,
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

            lastNotifiedTypeNumber = TypeNumber;
            PropagatePropertyChangeEvent(
                DBManagementOutputImpl,
                (_, propertyName) =>
                {
                    if (propertyName == nameof(DBManagementOutputInternal.TypeId))
                    {
                        // 内部プロパティ TypeId のうちモデルが公開するのは数値部(TypeNumber)のみ。
                        // 文字列部のみが変化した場合は TypeNumber が変わらないため通知しない。
                        if (TypeNumber == lastNotifiedTypeNumber) return null;
                        lastNotifiedTypeNumber = TypeNumber;
                        return new[] { nameof(TypeNumber) };
                    }

                    if (propertyName == nameof(DBManagementOutputInternal.DataId)) return null;
                    if (propertyName == nameof(DBManagementOutputInternal.IsTypeIdUseStr)) return null;

                    return new[] { propertyName };
                }
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementGetTypeName() : this(new DBManagementGetTypeNameSettings())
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
        public bool ItemEquals(IDBManagementGetTypeNameSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && TypeNumber == other.TypeNumber
                   && DatabaseKind == other.DatabaseKind
                   && LeftSide == other.LeftSide
                   && IsLeftSideReferX == other.IsLeftSideReferX
                   && AssignmentOperator == other.AssignmentOperator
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
                        $"{nameof(DBManagementGetTypeName)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_10
                    )
                );
        }

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : CsvIO.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.Database;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・CSV入出力")]
    public partial class CsvIO
    {
        #region Properties

        #region public

        /// <summary>DB種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Database.DatabaseKind.Changeable")]
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementImpl.DatabaseKind;
            set => DBManagementImpl.DatabaseKind = value;
        }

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

        /// <summary>データID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public IntOrStr DataId
        {
            [Pure] get => DBManagementImpl.DataId;
            set => DBManagementImpl.DataId = value;
        }

        /// <summary>項目ID</summary>
        /// <remarks>
        ///     通常は設定しないが、ウディタ上で指定した値があれば設定する。
        /// </remarks>
        [EditorBrowsable(EditorBrowsableState.Never)]
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int FieldNumber
        {
            [Pure] get => DBManagementImpl.FieldId.ToInt();
            set => DBManagementImpl.FieldId = value;
        }

        /// <summary>CSV入出力モード</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "CsvIOMode.Input")]
        public CsvIOMode Mode
        {
            [Pure] get => mode;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Mode));

                SetField(ref mode, value);
                DBManagementImpl.IoMode = mode.Code;
            }
        }

        /// <summary>出力/入力ファイル名</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string FileName
        {
            [Pure] get => fileName;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(FileName));

                SetField(ref fileName, value);
            }
        }

        /// <summary>タイプID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsTypeIdUseStr
        {
            [Pure] get => DBManagementImpl.IsTypeIdUseStr;
            set => DBManagementImpl.IsTypeIdUseStr = value;
        }

        /// <summary>データID文字列指定フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsDataIdUseStr
        {
            [Pure] get => DBManagementImpl.IsDataIdUseStr;
            set => DBManagementImpl.IsDataIdUseStr = value;
        }

        /// <summary>出力/入力データ数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int ItemLength
        {
            [Pure] get => itemLength;
            set => SetField(ref itemLength, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private CsvIOMode mode;
        private int itemLength;
        private string fileName;

        /// <summary>最後に通知した項目番号</summary>
        private int lastNotifiedFieldNumber;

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
        public CsvIO(ICsvIOSettings settings)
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
                settings.Mode is null,
                nameof(settings),
                nameof(settings.Mode)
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
                settings.ExpansionString is null,
                nameof(settings),
                nameof(settings.ExpansionString)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.FileName is null,
                nameof(settings),
                nameof(settings.FileName)
            );

            DBManagementImpl = new DBManagementInternal(
                new DBManagementInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    DatabaseKind = settings.DatabaseKind,
                    TypeId = settings.TypeId,
                    DataId = settings.DataId,
                    FieldId = settings.FieldNumber,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = settings.IsDataIdUseStr,
                    IsFieldIdUseStr = false,
                    // LeftSideCodeGetter = ,
                    // LeftSideCodeSetter = ,
                    NumValueGetter = () => ItemLength,
                    NumValueSetter = v => ItemLength = v,
                    StrValueGetter = () => FileName,
                    StrValueSetter = v => FileName = v,
                    IoModeGetter = () => Mode.Code,
                    IoModeSetter = v => Mode = CsvIOMode.FromByte(v),
                    // NumberAssignOperationCodeGetter = ,
                    // NumberAssignOperationCodeSetter = ,
                }
            );
            mode = settings.Mode;
            itemLength = settings.ItemLength;
            fileName = settings.FileName;
            lastNotifiedFieldNumber = FieldNumber;

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => DBManagementImpl.StandardNumberVariableCount,
                stringVariableCountGetter: () => DBManagementImpl.StringVariableCount,
                safetyNumberVariableGetter: DBManagementImpl.GetSafetyNumberVariable,
                safetyStringVariableGetter: DBManagementImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: DBManagementImpl.SetSafetyNumberVariable,
                safetyStringVariableSetter: DBManagementImpl.SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            // 項目番号は名前の部分が変わっても値が変わらないため、値が変わった場合のみ通知する。
            // モード・入出力データ数・ファイル名は自身のプロパティで通知するため、内部の通知は伝播させない。
            PropagatePropertyChangeEvent(
                DBManagementImpl,
                (_, propertyName) => propertyName switch
                {
                    nameof(DBManagementInternal.TypeId) => new[] { nameof(TypeId) },
                    nameof(DBManagementInternal.DataId) => new[] { nameof(DataId) },
                    nameof(DBManagementInternal.FieldId) => GetFieldNumberChangedPropertyNames(),
                    nameof(DBManagementInternal.IsTypeIdUseStr) => new[] { nameof(IsTypeIdUseStr) },
                    nameof(DBManagementInternal.IsDataIdUseStr) => new[] { nameof(IsDataIdUseStr) },
                    nameof(DBManagementInternal.DatabaseKind) => new[] { nameof(DatabaseKind) },
                    _ => null,
                }
            );
            PropagatePropertyChangeEvent(impl);
        }

        /// <summary>
        ///     項目番号が変化した場合、通知するプロパティ名を返す。
        /// </summary>
        private string[] GetFieldNumberChangedPropertyNames()
        {
            var current = FieldNumber;
            if (current == lastNotifiedFieldNumber) return Array.Empty<string>();

            lastNotifiedFieldNumber = current;
            return new[] { nameof(FieldNumber) };
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public CsvIO() : this(new CsvIOSettings())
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
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ICsvIOSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && DBManagementIdHelper.ItemEquals(TypeId, other.TypeId, other.IsTypeIdUseStr)
                   && DBManagementIdHelper.ItemEquals(DataId, other.DataId, other.IsDataIdUseStr)
                   && FieldNumber == other.FieldNumber
                   && Mode == other.Mode
                   && FileName == other.FileName
                   && IsTypeIdUseStr == other.IsTypeIdUseStr
                   && IsDataIdUseStr == other.IsDataIdUseStr
                   && ItemLength == other.ItemLength
                   && DatabaseKind == other.DatabaseKind
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(CsvIO)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_00
                    )
                );
        }

        #endregion

        #endregion
    }
}

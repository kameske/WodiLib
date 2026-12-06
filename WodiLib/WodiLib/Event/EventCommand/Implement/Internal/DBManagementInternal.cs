// ========================================
// Project Name : WodiLib
// File Name    : DBManagementInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.Database;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal record DBManagementInternalSettings
    {
        /// <summary>イベントコマンドコード</summary>
        public EventCommandCode EventCommandCode { get; init; } = null!;

        /// <summary>DB種別</summary>
        public DatabaseKind DatabaseKind { get; init; } = null!;

        /// <summary>タイプID</summary>
        public IntOrStr TypeId { get; init; } = null!;

        /// <summary>データID</summary>
        public IntOrStr DataId { get; init; } = null!;

        /// <summary>項目ID</summary>
        public IntOrStr FieldId { get; init; } = null!;

        /// <summary>タイプID文字列指定フラグ</summary>
        public bool IsTypeIdUseStr { get; init; }

        /// <summary>データID文字列指定フラグ</summary>
        public bool IsDataIdUseStr { get; init; }

        /// <summary>項目ID文字列指定フラグ</summary>
        public bool IsFieldIdUseStr { get; init; }

        /// <summary>右辺内容コード</summary>
        public Func<byte> LeftSideCodeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>右辺内容コード</summary>
        public Action<byte> LeftSideCodeSetter { get; init; } = DelegateCache.EmptySetter<byte>();

        /// <summary>入出力値または代入先</summary>
        public Func<int> NumValueGetter { get; init; } = DelegateCache.DefaultGetter<int>();

        /// <summary>入出力値または代入先</summary>
        public Action<int> NumValueSetter { get; init; } = DelegateCache.EmptySetter<int>();

        /// <summary>代入文字列またはCSVファイル名</summary>
        public Func<string> StrValueGetter { get; init; } = DelegateCache.EmptyStringGetter();

        /// <summary>代入文字列またはCSVファイル名</summary>
        public Action<string> StrValueSetter { get; init; } = DelegateCache.EmptySetter<string>();

        /// <summary>読み書きモード</summary>
        public Func<byte> IoModeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>読み書きモード</summary>
        public Action<byte> IoModeSetter { get; init; } = DelegateCache.EmptySetter<byte>();

        /// <summary>代入演算子コード</summary>
        public Func<byte> NumberAssignOperationCodeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>代入演算子コード</summary>
        public Action<byte> NumberAssignOperationCodeSetter { get; init; } = DelegateCache.EmptySetter<byte>();
    }

    /// <summary>
    ///     イベントコマンド・DB操作共通処理委譲クラス
    /// </summary>
    internal class DBManagementInternal : ModelBase
    {
        #region Constants

        #region public

        /// <summary>標準数値変数個数</summary>
        [Pure]
        public byte StandardNumberVariableCount => 0x06;

        /// <summary>右辺が文字列の場合の数値変数個数</summary>
        [Pure]
        public byte StringRightSideNumberVariableCount => 0x05;

        /// <summary>標準文字列変数個数</summary>
        [Pure]
        public byte StandardStringVariableCount => 0x04;

        #endregion

        #region private

        /// <summary>右辺内容コード：文字列</summary>
        private const byte LEFT_SIDE_CODE_STRING = 0x02;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        [Pure]
        public byte NumberVariableCount
            => GetNumberVariableCount();

        [Pure]
        public byte StringVariableCount
            => GetStringVariableCount();

        [Pure] public byte NumberVariableCountMin => StringRightSideNumberVariableCount;

        [Pure] public byte StringVariableCountMin => StandardStringVariableCount;

        /// <summary>DB種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public DatabaseKind DatabaseKind
        {
            [Pure] get => databaseKind;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(DatabaseKind));

                SetField(ref databaseKind, value);
            }
        }

        /// <summary>タイプID</summary>
        /// <remarks>
        ///     <see cref="IsTypeIdUseStr"/> が <see langword="false"/> の場合は数値のみ、
        ///     <see langword="true"/> の場合は数値と文字列（名前）を保持する。<br/>
        ///     <see cref="IsTypeIdUseStr"/> が <see langword="false"/> のときに設定する値は数値を含まなければならない（文字列は捨てる）。
        ///     <see langword="true"/> のときに数値または文字列の一方のみを設定した場合、もう一方は現在の値を維持する。
        /// </remarks>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        /// <exception cref="PropertyException">
        ///     <see cref="IsTypeIdUseStr"/> が <see langword="false"/> のときに数値を含まない値をセットしようとした場合。
        /// </exception>
        public IntOrStr TypeId
        {
            [Pure] get => typeId;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(TypeId));
                if (value.InstanceIntOrStrType == IntOrStrType.None)
                {
                    throw new PropertyNullException(
                        ErrorMessage.NotNull(nameof(TypeId))
                    );
                }

                SetField(ref typeId, DBManagementIdHelper.Merge(typeId, value, IsTypeIdUseStr, nameof(TypeId)));
            }
        }

        /// <summary>データID</summary>
        /// <remarks>
        ///     <see cref="IsDataIdUseStr"/> が <see langword="false"/> の場合は数値のみ、
        ///     <see langword="true"/> の場合は数値と文字列（名前）を保持する。<br/>
        ///     <see cref="IsDataIdUseStr"/> が <see langword="false"/> のときに設定する値は数値を含まなければならない（文字列は捨てる）。
        ///     <see langword="true"/> のときに数値または文字列の一方のみを設定した場合、もう一方は現在の値を維持する。
        /// </remarks>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        /// <exception cref="PropertyException">
        ///     <see cref="IsDataIdUseStr"/> が <see langword="false"/> のときに数値を含まない値をセットしようとした場合。
        /// </exception>
        public IntOrStr DataId
        {
            [Pure] get => dataId;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(DataId));
                if (value.InstanceIntOrStrType == IntOrStrType.None)
                {
                    throw new PropertyNullException(
                        ErrorMessage.NotNull(nameof(DataId))
                    );
                }

                SetField(ref dataId, DBManagementIdHelper.Merge(dataId, value, IsDataIdUseStr, nameof(DataId)));
            }
        }

        /// <summary>項目ID</summary>
        /// <remarks>
        ///     <see cref="IsFieldIdUseStr"/> が <see langword="false"/> の場合は数値のみ、
        ///     <see langword="true"/> の場合は数値と文字列（名前）を保持する。<br/>
        ///     <see cref="IsFieldIdUseStr"/> が <see langword="false"/> のときに設定する値は数値を含まなければならない（文字列は捨てる）。
        ///     <see langword="true"/> のときに数値または文字列の一方のみを設定した場合、もう一方は現在の値を維持する。
        /// </remarks>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        /// <exception cref="PropertyException">
        ///     <see cref="IsFieldIdUseStr"/> が <see langword="false"/> のときに数値を含まない値をセットしようとした場合。
        /// </exception>
        public IntOrStr FieldId
        {
            [Pure] get => fieldId;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(FieldId));
                if (value.InstanceIntOrStrType == IntOrStrType.None)
                {
                    throw new PropertyNullException(
                        ErrorMessage.NotNull(nameof(FieldId))
                    );
                }

                SetField(ref fieldId, DBManagementIdHelper.Merge(fieldId, value, IsFieldIdUseStr, nameof(FieldId)));
            }
        }

        /// <summary>タイプID文字列指定フラグ</summary>
        /// <remarks>
        ///     <see langword="true"/> から <see langword="false"/> に変更すると、<see cref="TypeId"/> の文字列（名前）を捨てる。
        ///     <see langword="false"/> から <see langword="true"/> に変更すると、<see cref="TypeId"/> の数値を維持して文字列（名前）を空文字にする。
        /// </remarks>
        public bool IsTypeIdUseStr
        {
            [Pure] get => isTypeIdUseStr;
            set
            {
                if (isTypeIdUseStr == value) return;

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsTypeIdUseStr), () => isTypeIdUseStr),
                        (nameof(TypeId), () => typeId),
                    },
                    () =>
                    {
                        isTypeIdUseStr = value;
                        typeId = DBManagementIdHelper.ChangeUseStr(typeId, value);
                    },
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>データID文字列指定フラグ</summary>
        /// <remarks>
        ///     <see langword="true"/> から <see langword="false"/> に変更すると、<see cref="DataId"/> の文字列（名前）を捨てる。
        ///     <see langword="false"/> から <see langword="true"/> に変更すると、<see cref="DataId"/> の数値を維持して文字列（名前）を空文字にする。
        /// </remarks>
        public bool IsDataIdUseStr
        {
            [Pure] get => isDataIdUseStr;
            set
            {
                if (isDataIdUseStr == value) return;

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsDataIdUseStr), () => isDataIdUseStr),
                        (nameof(DataId), () => dataId),
                    },
                    () =>
                    {
                        isDataIdUseStr = value;
                        dataId = DBManagementIdHelper.ChangeUseStr(dataId, value);
                    },
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>項目ID文字列指定フラグ</summary>
        /// <remarks>
        ///     <see langword="true"/> から <see langword="false"/> に変更すると、<see cref="FieldId"/> の文字列（名前）を捨てる。
        ///     <see langword="false"/> から <see langword="true"/> に変更すると、<see cref="FieldId"/> の数値を維持して文字列（名前）を空文字にする。
        /// </remarks>
        public bool IsFieldIdUseStr
        {
            [Pure] get => isFieldIdUseStr;
            set
            {
                if (isFieldIdUseStr == value) return;

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsFieldIdUseStr), () => isFieldIdUseStr),
                        (nameof(FieldId), () => fieldId),
                    },
                    () =>
                    {
                        isFieldIdUseStr = value;
                        fieldId = DBManagementIdHelper.ChangeUseStr(fieldId, value);
                    },
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>入出力値または代入先</summary>
        public int NumValue
        {
            [Pure] get => numValueGetter.Invoke();
            set { SetField(value, () => numValueGetter.Invoke(), v => numValueSetter.Invoke(v)); }
        }

        /// <summary>代入文字列またはCSVファイル名</summary>
        protected string StrValue
        {
            [Pure] get => strValueGetter.Invoke();
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(StrValue));

                SetField(value, () => strValueGetter.Invoke(), v => strValueSetter.Invoke(v));
            }
        }

        /// <summary>右辺内容コード</summary>
        public byte LeftSideCode
        {
            [Pure] get => leftSideCodeGetter.Invoke();
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(NumberVariableCount), () => NumberVariableCount),
                    },
                    () => SetField(value, () => leftSideCodeGetter.Invoke(), v => leftSideCodeSetter.Invoke(v)),
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>読み書きモード</summary>
        public byte IoMode
        {
            [Pure] get => ioModeGetter.Invoke();
            set => SetField(value, () => ioModeGetter.Invoke(), v => ioModeSetter.Invoke(v));
        }

        /// <summary>代入演算子コード</summary>
        public byte NumberAssignOperationCode
        {
            [Pure] get => numberAssignOperationCodeGetter.Invoke();
            set => SetField(
                value,
                () => numberAssignOperationCodeGetter.Invoke(),
                v => numberAssignOperationCodeSetter.Invoke(v)
            );
        }

        #endregion

        #region private

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private DatabaseKind databaseKind;
        private IntOrStr typeId;
        private IntOrStr dataId;
        private IntOrStr fieldId;

        private bool isTypeIdUseStr;
        private bool isDataIdUseStr;
        private bool isFieldIdUseStr;

        private readonly Func<byte> leftSideCodeGetter;
        private readonly Action<byte> leftSideCodeSetter;
        private readonly Func<int> numValueGetter;
        private readonly Action<int> numValueSetter;
        private readonly Func<string> strValueGetter;
        private readonly Action<string> strValueSetter;
        private readonly Func<byte> ioModeGetter;
        private readonly Action<byte> ioModeSetter;
        private readonly Func<byte> numberAssignOperationCodeGetter;
        private readonly Action<byte> numberAssignOperationCodeSetter;

        private readonly EventCommandCode eventCommandCode;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementInternal(DBManagementInternalSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.DatabaseKind is null,
                nameof(settings),
                nameof(settings.DatabaseKind)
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
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.LeftSideCodeGetter is null,
                nameof(settings),
                nameof(settings.LeftSideCodeGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.LeftSideCodeSetter is null,
                nameof(settings),
                nameof(settings.LeftSideCodeSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.NumValueGetter is null,
                nameof(settings),
                nameof(settings.NumValueGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.NumValueSetter is null,
                nameof(settings),
                nameof(settings.NumValueSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.StrValueGetter is null,
                nameof(settings),
                nameof(settings.StrValueGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.StrValueSetter is null,
                nameof(settings),
                nameof(settings.StrValueSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.IoModeGetter is null,
                nameof(settings),
                nameof(settings.IoModeGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.IoModeSetter is null,
                nameof(settings),
                nameof(settings.IoModeSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.NumberAssignOperationCodeGetter is null,
                nameof(settings),
                nameof(settings.NumberAssignOperationCodeGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.NumberAssignOperationCodeSetter is null,
                nameof(settings),
                nameof(settings.NumberAssignOperationCodeSetter)
            );

            eventCommandCode = settings.EventCommandCode;
            databaseKind = settings.DatabaseKind;
            typeId = DBManagementIdHelper.NormalizeForConstruct(
                settings.TypeId,
                settings.IsTypeIdUseStr,
                $"{nameof(settings)}.{nameof(settings.TypeId)}"
            );
            dataId = DBManagementIdHelper.NormalizeForConstruct(
                settings.DataId,
                settings.IsDataIdUseStr,
                $"{nameof(settings)}.{nameof(settings.DataId)}"
            );
            fieldId = DBManagementIdHelper.NormalizeForConstruct(
                settings.FieldId,
                settings.IsFieldIdUseStr,
                $"{nameof(settings)}.{nameof(settings.FieldId)}"
            );
            isTypeIdUseStr = settings.IsTypeIdUseStr;
            isDataIdUseStr = settings.IsDataIdUseStr;
            isFieldIdUseStr = settings.IsFieldIdUseStr;
            leftSideCodeGetter = settings.LeftSideCodeGetter;
            leftSideCodeSetter = settings.LeftSideCodeSetter;
            numValueGetter = settings.NumValueGetter;
            numValueSetter = settings.NumValueSetter;
            strValueGetter = settings.StrValueGetter;
            strValueSetter = settings.StrValueSetter;
            ioModeGetter = settings.IoModeGetter;
            ioModeSetter = settings.IoModeSetter;
            numberAssignOperationCodeGetter = settings.NumberAssignOperationCodeGetter;
            numberAssignOperationCodeSetter = settings.NumberAssignOperationCodeSetter;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 5)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            switch (index)
            {
                case 0:
                    return eventCommandCode.Code;

                case 1: // DBタイプID（名前指定の場合も数値を保持する）
                    return typeId.HasInt
                        ? typeId.ToInt()
                        : 0;

                case 2: // DBデータID（名前指定の場合も数値を保持する）
                    return dataId.HasInt
                        ? dataId.ToInt()
                        : 0;

                case 3: // DB項目ID（名前指定の場合も数値を保持する）
                    return fieldId.HasInt
                        ? fieldId.ToInt()
                        : 0;

                case 4: // 各種フラグ
                {
                    var operationCode = (byte)(NumberAssignOperationCode + LeftSideCode);
                    var mode = (byte)(IoMode + databaseKind.Code);
                    var ustFlg = new NameUseStrFlag
                    {
                        TypeIdFlag = IsTypeIdUseStr,
                        DataIdFlag = IsDataIdUseStr,
                        ItemIdFlag = IsFieldIdUseStr,
                    };
                    byte[] bytes = { operationCode, mode, ustFlg.ToByte(), 0 };
                    return bytes.ToInt32(Endian.Little);
                }

                case 5: // 数値または代入先
                    return NumValue;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 5, index)
                    );
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 3)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            switch (index)
            {
                case 0: // 代入文字列またはCSVファイル名
                    return StrValue;

                case 1: // DBタイプ名（文字列指定でない場合は空文字）
                    return IsTypeIdUseStr && typeId.HasStr
                        ? typeId.ToStr()
                        : "";

                case 2: // DBデータ名（文字列指定でない場合は空文字）
                    return IsDataIdUseStr && dataId.HasStr
                        ? dataId.ToStr()
                        : "";

                case 3: // DB項目名（文字列指定でない場合は空文字）
                    return IsFieldIdUseStr && fieldId.HasStr
                        ? fieldId.ToStr()
                        : "";

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 3, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 5)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        public void SetSafetyNumberVariable(int index, int value)
        {
            switch (index)
            {
                case 1: // DBタイプID（名前指定の場合も名前を維持して数値を設定する）
                    TypeId = value;
                    return;

                case 2: // DBデータID（名前指定の場合も名前を維持して数値を設定する）
                    DataId = value;
                    return;

                case 3: // DB項目ID（名前指定の場合も名前を維持して数値を設定する）
                    FieldId = value;
                    return;

                case 4: // 各種フラグ
                {
                    var bytes = value.ToBytes(Endian.Little);
                    NumberAssignOperationCode = (byte)(bytes[0] & 0xF0);
                    LeftSideCode = (byte)(bytes[0] & 0x0F);

                    IoMode = (byte)(bytes[1] & 0xF0);
                    DatabaseKind = DatabaseKind.FromCode((byte)(bytes[1] & 0x0F));

                    var useStrFlag = new NameUseStrFlag(bytes[2]);
                    IsTypeIdUseStr = useStrFlag.TypeIdFlag;
                    IsDataIdUseStr = useStrFlag.DataIdFlag;
                    IsFieldIdUseStr = useStrFlag.ItemIdFlag;

                    return;
                }

                case 5: // 数値または代入先
                    NumValue = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 1, 5, index)
                    );
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 3)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        public void SetSafetyStringVariable(int index, string value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            switch (index)
            {
                case 0: // 代入文字列またはCSVファイル名
                    StrValue = value;
                    return;

                case 1: // DBタイプ名（番号指定の場合は空文字固定のため設定しない）
                    if (IsTypeIdUseStr) TypeId = value;
                    return;

                case 2: // DBデータ名（番号指定の場合は空文字固定のため設定しない）
                    if (IsDataIdUseStr) DataId = value;
                    return;

                case 3: // DB項目名（番号指定の場合は空文字固定のため設定しない）
                    if (IsFieldIdUseStr) FieldId = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, 3, index)
                    );
            }
        }

        public bool IsNormalNumberArgIndex(int index) => index < StandardNumberVariableCount;

        public bool IsNormalStringArgIndex(int index) => index < StandardStringVariableCount;

        #endregion

        #region private

        private byte GetNumberVariableCount()
        {
            return LeftSideCode == LEFT_SIDE_CODE_STRING
                ? StringRightSideNumberVariableCount
                : StandardNumberVariableCount;
        }

        private byte GetStringVariableCount()
            => StandardStringVariableCount;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Classes

        #region private

        /// <summary>
        ///     名前に文字列を使用するフラグ
        /// </summary>
        private class NameUseStrFlag
        {
            /// <summary>タイプIDビットフラグ</summary>
            private static readonly byte TypeIdFlagBit
                = EventCommandConstant.DBManagement.UseStringFlg.TypeIdFlagBit;

            /// <summary>データIDビットフラグ</summary>
            private static readonly byte DataIdFlagBit
                = EventCommandConstant.DBManagement.UseStringFlg.DataIdFlagBit;

            /// <summary>項目IDビットフラグ</summary>
            private static readonly byte ItemIdFlagBit
                = EventCommandConstant.DBManagement.UseStringFlg.ItemIdFlagBit;

            /// <summary>タイプID</summary>
            public bool TypeIdFlag { get; init; }

            /// <summary>データID</summary>
            public bool DataIdFlag { get; init; }

            /// <summary>項目ID</summary>
            public bool ItemIdFlag { get; init; }

            public NameUseStrFlag()
            {
            }

            public NameUseStrFlag(byte flag)
            {
                TypeIdFlag = (flag & TypeIdFlagBit) != 0;
                DataIdFlag = (flag & DataIdFlagBit) != 0;
                ItemIdFlag = (flag & ItemIdFlagBit) != 0;
            }

            public byte ToByte()
            {
                byte result = 0x00;
                if (TypeIdFlag) result += TypeIdFlagBit;
                if (DataIdFlag) result += DataIdFlagBit;
                if (ItemIdFlag) result += ItemIdFlagBit;
                return result;
            }
        }

        #endregion

        #endregion
    }
}

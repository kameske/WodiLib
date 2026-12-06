// ========================================
// Project Name : WodiLib
// File Name    : DBManagementInputInternal.cs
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
    internal record DBManagementInputInternalSettings
    {
        /// <summary>イベントコマンドコード</summary>
        public EventCommandCode EventCommandCode { get; init; } = null!;

        /// <summary>タイプID</summary>
        public IntOrStr TypeId { get; init; } = 0;

        /// <summary>データID</summary>
        public IntOrStr DataId { get; init; } = 0;

        /// <summary>項目ID</summary>
        public IntOrStr FieldId { get; init; } = 0;

        /// <summary>タイプID文字列指定フラグ</summary>
        public bool IsTypeIdUseStr { get; init; } = false;

        /// <summary>データID文字列指定フラグ</summary>
        public bool IsDataIdUseStr { get; init; } = false;

        /// <summary>項目ID文字列指定フラグ</summary>
        public bool IsFieldIdUseStr { get; init; } = false;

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

        /// <summary>代入演算子コード</summary>
        public Func<byte> NumberAssignOperationCodeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>代入演算子コード</summary>
        public Action<byte> NumberAssignOperationCodeSetter { get; init; } = DelegateCache.EmptySetter<byte>();
    }

    /// <summary>
    ///     イベントコマンド・DB操作（書き込み処理）共通処理委譲クラス
    /// </summary>
    internal class DBManagementInputInternal : ModelBase
    {
        #region Properties

        #region public

        [Pure] public byte NumberVariableCount => DBManagementImpl.NumberVariableCount;

        [Pure] public byte StringVariableCount => DBManagementImpl.StringVariableCount;

        [Pure] public byte NumberVariableCountMin => DBManagementImpl.NumberVariableCountMin;

        [Pure] public byte StringVariableCountMin => DBManagementImpl.StringVariableCountMin;

        /// <summary>タイプID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        public IntOrStr TypeId
        {
            [Pure] get => DBManagementImpl.TypeId;
            set => DBManagementImpl.TypeId = value;
        }

        /// <summary>データID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        public IntOrStr DataId
        {
            [Pure] get => DBManagementImpl.DataId;
            set => DBManagementImpl.DataId = value;
        }

        /// <summary>項目ID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> または IntOrStr.None をセットしようとした場合。
        /// </exception>
        public IntOrStr FieldId
        {
            [Pure] get => DBManagementImpl.FieldId;
            set => DBManagementImpl.FieldId = value;
        }

        /// <summary>右辺X番の変数呼び出し</summary>
        public bool IsRightSideReferX
        {
            [Pure] get => isRightSideReferX;
            set => SetField(ref isRightSideReferX, value);
        }

        /// <summary>タイプID文字列指定フラグ</summary>
        public bool IsTypeIdUseStr
        {
            [Pure] get => DBManagementImpl.IsTypeIdUseStr;
            set => DBManagementImpl.IsTypeIdUseStr = value;
        }

        /// <summary>データID文字列指定フラグ</summary>
        public bool IsDataIdUseStr
        {
            [Pure] get => DBManagementImpl.IsDataIdUseStr;
            set => DBManagementImpl.IsDataIdUseStr = value;
        }

        /// <summary>項目ID文字列指定フラグ</summary>
        public bool IsFieldIdUseStr
        {
            [Pure] get => DBManagementImpl.IsFieldIdUseStr;
            set => DBManagementImpl.IsFieldIdUseStr = value;
        }

        /// <summary>DB種別</summary>
        public DatabaseKind DatabaseKind => DBManagementImpl.DatabaseKind;

        #endregion

        #region internal

        internal DBManagementInternal DBManagementImpl { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isRightSideReferX;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementInputInternal(DBManagementInputInternalSettings settings)
        {
            DBManagementImpl = new DBManagementInternal(
                new DBManagementInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeId = settings.TypeId,
                    DataId = settings.DataId,
                    FieldId = settings.FieldId,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = settings.IsDataIdUseStr,
                    IsFieldIdUseStr = settings.IsFieldIdUseStr,
                    LeftSideCodeGetter = settings.LeftSideCodeGetter,
                    LeftSideCodeSetter = settings.LeftSideCodeSetter,
                    NumValueGetter = settings.NumValueGetter,
                    NumValueSetter = settings.NumValueSetter,
                    StrValueGetter = settings.StrValueGetter,
                    StrValueSetter = settings.StrValueSetter,
                    IoModeGetter = () => CsvIOMode.Input.Code,
                    // IoModeSetter = ,
                    NumberAssignOperationCodeGetter = settings.NumberAssignOperationCodeGetter,
                    NumberAssignOperationCodeSetter = settings.NumberAssignOperationCodeSetter,
                }
            );

            // 内包する DBManagementImpl が通知するプロパティ変更を自身の通知として伝播する。
            // （IsRightSideReferX は当クラスのフィールドが直接通知するため対象外）
            PropagatePropertyChangeEvent(
                DBManagementImpl,
                new[]
                {
                    nameof(TypeId),
                    nameof(DataId),
                    nameof(FieldId),
                    nameof(IsTypeIdUseStr),
                    nameof(IsDataIdUseStr),
                    nameof(IsFieldIdUseStr),
                }
            );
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
            => DBManagementImpl.GetSafetyNumberVariable(index);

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
            => DBManagementImpl.GetSafetyStringVariable(index);

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 5)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        public void SetSafetyNumberVariable(int index, int value)
            => DBManagementImpl.SetSafetyNumberVariable(index, value);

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
            => DBManagementImpl.SetSafetyStringVariable(index, value);

        #endregion

        #endregion
    }
}

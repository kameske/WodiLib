// ========================================
// Project Name : WodiLib
// File Name    : DBManagementOutputInternal.cs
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
    internal record DBManagementOutputInternalSettings
    {
        /// <summary>イベントコマンドコード</summary>
        public EventCommandCode EventCommandCode { get; init; } = null!;

        /// <summary>DB種別</summary>
        public DatabaseKind DatabaseKind { get; init; } = DatabaseKind.Changeable;

        /// <summary>左辺（代入先）</summary>
        public int LeftSide { get; init; } = 2000000;

        /// <summary>左辺X番の変数呼び出し</summary>
        public bool IsLeftSideReferX { get; init; } = false;

        /// <summary>代入演算子</summary>
        public DBNumberAssignmentOperator AssignmentOperator { get; init; } = DBNumberAssignmentOperator.Assign;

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
    }

    /// <summary>
    ///     イベントコマンド・DB操作（読み込み処理）共通処理委譲クラス
    /// </summary>
    internal class DBManagementOutputInternal : ModelBase
    {
        #region Properties

        #region public

        [Pure] public byte NumberVariableCount => DBManagementImpl.NumberVariableCount;

        [Pure] public byte StringVariableCount => DBManagementImpl.StringVariableCount;

        [Pure] public byte NumberVariableCountMin => DBManagementImpl.NumberVariableCountMin;

        [Pure] public byte StringVariableCountMin => DBManagementImpl.StringVariableCountMin;

        /// <summary>DB種別</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public DatabaseKind DatabaseKind
        {
            [Pure] get => DBManagementImpl.DatabaseKind;
            set => DBManagementImpl.DatabaseKind = value;
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public DBNumberAssignmentOperator AssignmentOperator
        {
            [Pure] get => assignmentOperator;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AssignmentOperator));

                SetField(ref assignmentOperator, value);
            }
        }

        /// <summary>左辺（代入先）</summary>
        public int LeftSide
        {
            [Pure] get => leftSide;
            set => SetField(ref leftSide, value);
        }

        /// <summary>左辺X番の変数呼び出し</summary>
        public bool IsLeftSideReferX
        {
            [Pure] get => isLeftSideReferX;
            set => SetField(ref isLeftSideReferX, value);
        }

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

        #endregion

        #region internal

        internal DBManagementInternal DBManagementImpl { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private DBNumberAssignmentOperator assignmentOperator = DBNumberAssignmentOperator.Assign;
        private int leftSide;
        private bool isLeftSideReferX;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public DBManagementOutputInternal(DBManagementOutputInternalSettings settings)
        {
            leftSide = settings.LeftSide;
            isLeftSideReferX = settings.IsLeftSideReferX;
            assignmentOperator = settings.AssignmentOperator;

            DBManagementImpl = new DBManagementInternal(
                new DBManagementInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    DatabaseKind = settings.DatabaseKind,
                    TypeId = settings.TypeId,
                    DataId = settings.DataId,
                    FieldId = settings.FieldId,
                    IsTypeIdUseStr = settings.IsTypeIdUseStr,
                    IsDataIdUseStr = settings.IsDataIdUseStr,
                    IsFieldIdUseStr = settings.IsFieldIdUseStr,
                    LeftSideCodeGetter = () => (byte)(IsLeftSideReferX
                        ? 1
                        : 0),
                    LeftSideCodeSetter = v => IsLeftSideReferX = v == 0x01,
                    NumValueGetter = () => LeftSide,
                    NumValueSetter = v => LeftSide = v,
                    // StrValueGetter = ,
                    // StrValueSetter = ,
                    IoModeGetter = () => EventCommandConstant.DBManagement.IoMode.Read,
                    // IoModeSetter = ,
                    NumberAssignOperationCodeGetter = () => AssignmentOperator.Code,
                    NumberAssignOperationCodeSetter = v => AssignmentOperator = DBNumberAssignmentOperator.FromByte(v),
                }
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
                    nameof(DataId),
                    nameof(IsTypeIdUseStr),
                    nameof(DatabaseKind),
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

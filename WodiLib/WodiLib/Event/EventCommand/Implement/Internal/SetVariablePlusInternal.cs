// ========================================
// Project Name : WodiLib
// File Name    : SetVariablePlusInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal record SetVariablePlusInternalSettings
    {
        public EventCommandCode EventCommandCode { get; init; } = null!;

        /// <summary>左辺（代入先）</summary>
        public int LeftSide { get; init; } = 2000000;

        /// <summary>左辺）X番の変数呼び出し</summary>
        public bool IsUseVariableXLeft { get; init; } = false;

        /// <summary>計算結果を±999999以内に収める</summary>
        public bool IsRoundMillion { get; init; } = false;

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public NumberPlusAssignmentOperator AssignmentOperator { get; init; } = NumberPlusAssignmentOperator.Assign;

        /// <summary>取得項目コード値</summary>
        public byte ExecCode { get; init; }

        /// <summary>取得情報オプションフラグ</summary>
        public Func<byte> InfoOptionFlagGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>取得情報オプションフラグ</summary>
        public Action<byte> InfoOptionFlagSetter { get; init; } = DelegateCache.EmptySetter<byte>();

        /// <summary>取得情報種別コード値</summary>
        public Func<byte> InfoTypeCodeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>取得情報種別コード値</summary>
        public Action<byte> InfoTypeCodeSetter { get; init; } = DelegateCache.EmptySetter<byte>();

        /// <summary>取得項目コード値</summary>
        public Func<int> TargetCodeGetter { get; init; } = DelegateCache.DefaultGetter<int>();

        /// <summary>取得項目コード値</summary>
        public Action<int> TargetCodeSetter { get; init; } = DelegateCache.EmptySetter<int>();

        /// <summary>取得情報コード値</summary>
        public Func<int> TargetDetailCodeGetter { get; init; } = DelegateCache.DefaultGetter<int>();

        /// <summary>取得情報コード値</summary>
        public Action<int> TargetDetailCodeSetter { get; init; } = DelegateCache.EmptySetter<int>();

        /// <summary>数値変数個数</summary>
        public Func<byte> NumberVariableCountGetter { get; init; } = DelegateCache.DefaultGetter<byte>();
    }

    /// <summary>
    ///     イベントコマンド・変数操作+共通ベースクラス
    /// </summary>
    internal class SetVariablePlusInternal : ModelBase
    {
        #region Constants

        private const byte FlgUseVariableXLeft = 0x10;
        private const byte FlgRoundMillion = 0x01;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        public EventCommandCode EventCommandCode { get; init; }

        public byte NumberVariableCount => NumberVariableCountGetter.Invoke();

        public byte StringVariableCount => 0x00;

        /// <summary>左辺（代入先）</summary>
        public int LeftSide
        {
            [Pure] get => leftSide;
            set => SetField(ref leftSide, value);
        }

        /// <summary>左辺）X番の変数呼び出し</summary>
        public bool IsUseVariableXLeft
        {
            [Pure] get => isUseVariableXLeft;
            set => SetField(ref isUseVariableXLeft, value);
        }

        /// <summary>計算結果を±999999以内に収める</summary>
        public bool IsRoundMillion
        {
            [Pure] get => isRoundMillion;
            set => SetField(ref isRoundMillion, value);
        }

        /// <summary>代入演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public NumberPlusAssignmentOperator AssignmentOperator
        {
            [Pure] get => assignmentOperator;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AssignmentOperator));

                SetField(ref assignmentOperator, value);
            }
        }

        #endregion

        #region private

        /// <summary>取得項目コード値</summary>
        private byte ExecCode { get; init; }

        /// <summary>取得情報オプションフラグ</summary>
        private Func<byte> InfoOptionFlagGetter { get; init; }

        /// <summary>取得情報オプションフラグ</summary>
        private Action<byte> InfoOptionFlagSetter { get; init; }

        /// <summary>取得情報種別コード値</summary>
        private Func<byte> InfoTypeCodeGetter { get; init; }

        /// <summary>取得情報種別コード値</summary>
        private Action<byte> InfoTypeCodeSetter { get; init; }

        /// <summary>取得項目コード値</summary>
        private Func<int> TargetCodeGetter { get; init; }

        /// <summary>取得項目コード値</summary>
        private Action<int> TargetCodeSetter { get; init; }

        /// <summary>取得情報コード値</summary>
        private Func<int> TargetDetailCodeGetter { get; init; }

        /// <summary>取得情報コード値</summary>
        private Action<int> TargetDetailCodeSetter { get; init; }

        private Func<byte> NumberVariableCountGetter { get; init; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int leftSide;
        private bool isUseVariableXLeft;
        private bool isRoundMillion;
        private NumberPlusAssignmentOperator assignmentOperator;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合、または
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public SetVariablePlusInternal(SetVariablePlusInternalSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AssignmentOperator is null,
                nameof(settings),
                nameof(settings.AssignmentOperator)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.InfoOptionFlagGetter is null,
                nameof(settings),
                nameof(settings.InfoOptionFlagGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.InfoOptionFlagSetter is null,
                nameof(settings),
                nameof(settings.InfoOptionFlagSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.InfoTypeCodeGetter is null,
                nameof(settings),
                nameof(settings.InfoTypeCodeGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.InfoTypeCodeSetter is null,
                nameof(settings),
                nameof(settings.InfoTypeCodeSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.TargetCodeGetter is null,
                nameof(settings),
                nameof(settings.TargetCodeGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.TargetCodeSetter is null,
                nameof(settings),
                nameof(settings.TargetCodeSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.TargetDetailCodeGetter is null,
                nameof(settings),
                nameof(settings.TargetDetailCodeGetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.TargetDetailCodeSetter is null,
                nameof(settings),
                nameof(settings.TargetDetailCodeSetter)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.NumberVariableCountGetter is null,
                nameof(settings),
                nameof(settings.NumberVariableCountGetter)
            );

            EventCommandCode = settings.EventCommandCode;
            leftSide = settings.LeftSide;
            isUseVariableXLeft = settings.IsUseVariableXLeft;
            isRoundMillion = settings.IsRoundMillion;
            assignmentOperator = settings.AssignmentOperator;
            InfoOptionFlagGetter = settings.InfoOptionFlagGetter;
            InfoOptionFlagSetter = settings.InfoOptionFlagSetter;
            ExecCode = settings.ExecCode;
            InfoTypeCodeGetter = settings.InfoTypeCodeGetter;
            InfoTypeCodeSetter = settings.InfoTypeCodeSetter;
            TargetCodeGetter = settings.TargetCodeGetter;
            TargetCodeSetter = settings.TargetCodeSetter;
            TargetDetailCodeGetter = settings.TargetDetailCodeGetter;
            TargetDetailCodeSetter = settings.TargetDetailCodeSetter;
            NumberVariableCountGetter = settings.NumberVariableCountGetter;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, 3～4)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            if (index < 0 || NumberVariableCount <= index) throw new ArgumentOutOfRangeException();
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                    return LeftSide;

                case 2:
                {
                    byte byte0 = 0x00;
                    if (IsUseVariableXLeft) byte0 += FlgUseVariableXLeft;
                    if (IsRoundMillion) byte0 += FlgRoundMillion;
                    byte0 += InfoOptionFlagGetter.Invoke();

                    var byte1 = (byte)(ExecCode + AssignmentOperator.Code);

                    var byte2 = InfoTypeCodeGetter.Invoke();

                    return new byte[] { byte0, byte1, byte2, 0x00 }.ToInt32(Endian.Little);
                }

                case 3:
                    return TargetCodeGetter.Invoke();

                case 4:
                    return TargetDetailCodeGetter.Invoke();

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount, index)
                    );
            }
        }


        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 3～4)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        public void SetSafetyNumberVariable(int index, int value)
        {
            if (index < 1 || NumberVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 1, NumberVariableCount, index)
                );
            switch (index)
            {
                case 1:
                    LeftSide = value;
                    return;

                case 2:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    InfoOptionFlagSetter.Invoke((byte)(bytes[0] & 0xF0));
                    IsUseVariableXLeft = (bytes[0] & FlgUseVariableXLeft) != 0;
                    IsRoundMillion = (bytes[0] & FlgRoundMillion) != 0;

                    // ExecCode は上書きしない
                    AssignmentOperator = NumberPlusAssignmentOperator.FromByte((byte)(bytes[1] & 0x0F));

                    InfoTypeCodeSetter.Invoke(bytes[2]);

                    return;
                }

                case 3:
                    TargetCodeSetter.Invoke(value);
                    return;

                case 4:
                    TargetDetailCodeSetter.Invoke(value);
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(
                            nameof(index),
                            1,
                            NumberVariableCount,
                            index
                        )
                    );
            }
        }


        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            throw new ArgumentOutOfRangeException();
        }


        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        public void SetSafetyStringVariable(int index, string value)
        {
            throw new ArgumentOutOfRangeException();
        }

        #endregion

        #endregion
    }
}

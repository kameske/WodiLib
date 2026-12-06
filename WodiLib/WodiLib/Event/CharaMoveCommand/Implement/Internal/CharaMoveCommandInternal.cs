// ========================================
// Project Name : WodiLib
// File Name    : CharaMoveCommandInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Linq;
using WodiLib.Sys;
using WodiLib.Sys.Collections;

namespace WodiLib.Event
{
    /// <summary>
    ///     <see cref="CharaMoveCommand"/> の実体。
    /// </summary>
    /// <remarks>
    ///     変数に関する処理を移譲するためのクラス。
    /// </remarks>
    internal class CharaMoveCommandInternal
    {
        #region Delegates

        /// <summary>
        ///     数値変数の数取得処理
        /// </summary>
        public delegate byte GetValueLengthByte();

        /// <summary>
        ///     コマンド設定値リスト変化コールバック
        /// </summary>
        /// <remarks>
        ///     呼び出し側でプロパティ変更通知を行う。
        /// </remarks>
        public delegate void OnCommandValueChanged(
            int index,
            CharaMoveCommandValue oldValue,
            CharaMoveCommandValue newValue
        );

        /// <summary>
        ///     コマンド設定値検証処理
        /// </summary>
        /// <remarks>
        ///     コマンド設定値リストを変更する前に呼び出される。
        ///     設定値が不適切な場合は例外を発生させる。
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="value"/> がコマンドの設定値として不適切な場合。
        /// </exception>
        public delegate void ValidateCommandValue(int index, CharaMoveCommandValue value);

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        public byte ValueLengthByte => valueLengthByteGetter();

        public SimpleList<CharaMoveCommandValue> ListCommandValues { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Computed Properties

        public int ValueLength => new byte[] { ValueLengthByte, 0x00, 0x00, 0x00 }.ToInt32(Endian.Little);

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private readonly GetValueLengthByte valueLengthByteGetter;
        private readonly OnCommandValueChanged handleCommandValueChanged;
        private readonly ValidateCommandValue? validateCommandValue;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        public CharaMoveCommandInternal(
            ICharaMoveCommandSettings settings,
            int valueLength,
            GetValueLengthByte valueLengthByteGetter,
            OnCommandValueChanged handleCommandValueChanged,
            ValidateCommandValue? validateCommandValue = null
        )
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentNotNull(valueLengthByteGetter is null, nameof(valueLengthByteGetter));
            ThrowHelper.ValidateArgumentNotNull(handleCommandValueChanged is null, nameof(handleCommandValueChanged));

            ThrowHelper.ValidateArgumentNotNull(
                settings.ListCommandValues is null,
                $"{nameof(settings)}.{nameof(settings.ListCommandValues)}"
            );
            var numberValues = settings.ListCommandValues.ToArray();
            ThrowHelper.ValidateArgumentItemsHasNotNull(
                numberValues.HasNullItem(),
                $"{nameof(settings)}.CommandValues"
            );

            ThrowHelper.ValidateArgumentUnsuitable(
                numberValues.Length != valueLength,
                $"{nameof(settings)}.CommandValues",
                $"要素数不適切:要素数は{valueLength}個である必要があります。"
            );

            ListCommandValues = new SimpleList<CharaMoveCommandValue>(
                new SimpleListValueBuilder<CharaMoveCommandValue>(_ => 0
                ),
                numberValues
            );
            this.valueLengthByteGetter = valueLengthByteGetter;
            this.handleCommandValueChanged = handleCommandValueChanged;
            this.validateCommandValue = validateCommandValue;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        /// <summary>
        ///     数値変数の値を取得する。
        /// </summary>
        /// <param name="index">[Range(0, 変数の数-1)] 変数インデックス</param>
        /// <returns>取得した数値</returns>
        /// <exception cref="ArgumentOutOfRangeException">インデックスが指定範囲以外の場合。</exception>
        public CharaMoveCommandValue GetNumberValue(int index)
        {
            if (!index.IsBetween(0, ValueLength - 1))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    $"存在しない変数を取得しようとしました。index: {index} maxLength: {ValueLengthByte} "
                );
            }

            return ListCommandValues[index];
        }

        /// <summary>
        ///     数値変数の値を設定する。
        /// </summary>
        /// <param name="index">[Range(0, 変数の数-1)] 変数インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> が <see langword="null"/> の場合。</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     インデックスが指定範囲以外の場合、または <paramref name="value"/> がコマンドの設定値として不適切な場合。
        /// </exception>
        public void SetNumberValue(int index, CharaMoveCommandValue value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            if (!index.IsBetween(0, ValueLength - 1))
            {
                throw new ArgumentOutOfRangeException(
                    nameof(index),
                    index,
                    $"存在しない変数を更新しようとしました。index: {index} maxLength: {ValueLength} "
                );
            }

            validateCommandValue?.Invoke(index, value);

            var oldValue = ListCommandValues[index];
            ListCommandValues[index] = value;

            // 値を編集したとき、プロパティ変更通知を行う
            if (value != oldValue)
            {
                handleCommandValueChanged(index, oldValue, value);
            }
        }

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : SetMoveFrequency.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial record SetMoveFrequencySettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => new CharaMoveCommandValue[]
        {
            Value.Code,
        };
    }

    [Model(Description = "動作指定：移動頻度を設定")]
    public partial class SetMoveFrequency
    {
        #region Constants

        #region private

        private const int VALUE_LENGHT = 1;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>頻度</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Event.MoveFrequency.Frame")]
        public MoveFrequency Value
        {
            [Pure] get => MoveFrequency.FromByte((byte)GetNumberValue(0).RawValue);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Value));

                SetNumberValue(0, value.Code);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private readonly CharaMoveCommandInternal impl;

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
        ///     <paramref name="settings"/> に不適切な <see langword="null"/> 要素が含まれる場合、
        ///     または <paramref name="settings"/>.<see cref="ICharaMoveCommandSettings.ListCommandValues"/> の要素数が
        ///     1個以外の場合。
        /// </exception>
        public SetMoveFrequency(ISetMoveFrequencySettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Value is null,
                nameof(settings),
                nameof(settings.Value)
            );

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: NotifyChangePropertyNamesInSetNumberValue,
                validateCommandValue: ValidateCommandValue
            );
        }

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SetMoveFrequency() : this(
            new SetMoveFrequencySettings
            {
                Value = MoveFrequency.Frame,
            }
        )
        {
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="value">加算値</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        public SetMoveFrequency(MoveFrequency value) : this(
            new Func<SetMoveFrequencySettings>(() =>
                {
                    ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

                    var result = new SetMoveFrequencySettings
                    {
                        Value = value,
                    };

                    return result;
                }
            )()
        )
        {
        }

        #endregion

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        [ImmutableMethod]
        [Obsolete("バージョンチェック処理・警告表示は処理を見直す")]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        #endregion

        #region private

        /// <summary>
        ///     コマンド設定値が <see cref="MoveFrequency"/> のコード値として適切であることを検証する。
        /// </summary>
        /// <param name="index">値インデックス（このコマンドの数値変数は index 0 のみ）</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="value"/> が <see cref="MoveFrequency"/> のコード値として不適切な場合。
        /// </exception>
        private static void ValidateCommandValue(int index, CharaMoveCommandValue value)
        {
            var code = value.RawValue;
            if (code.IsBetween(byte.MinValue, byte.MaxValue) && MoveFrequency.AllItems.Any(x => x.Code == code)) return;

            throw new ArgumentOutOfRangeException(
                nameof(value),
                value,
                ErrorMessage.InappropriateEnumSearchValue(nameof(MoveFrequency), "コード値")
            );
        }

        /// <summary>
        ///     <see cref="SetNumberValue"/> によって数値変数が書き換えられたとき、
        ///     プロパティ変更通知を行う。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="ValueLengthByte"/> - 1]値インデックス</param>
        /// <param name="oldValue">変化前の値</param>
        /// <param name="newValue">変化後の値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <param name="index">が指定範囲外の場合。</param>
        /// </exception>
        private void NotifyChangePropertyNamesInSetNumberValue(
            int index,
            CharaMoveCommandValue oldValue,
            CharaMoveCommandValue newValue
        )
        {
            switch (index)
            {
                case 0:
                    NotifyPropertyChanged(nameof(Value));
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        #endregion

        #endregion
    }
}

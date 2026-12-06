// ========================================
// Project Name : WodiLib
// File Name    : AddValue.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using WodiLib.Cmn;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial record AddValueSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => new CharaMoveCommandValue[]
        {
            TargetAddress.RawValue,
            Value,
        };
    }

    [Model(Description = "動作指定：加算")]
    public partial class AddValue
    {
        #region Constants

        #region private

        private const int VALUE_LENGHT = 2;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>
        ///     [Convertible(<see cref="NormalNumberVariableAddress"/>)]
        ///     [Convertible(<see cref="CalledEventVariableAddress"/>)]
        ///     対象アドレス
        /// </summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        /// <exception cref="PropertyOutOfRangeException">
        ///     指定範囲外の値をセットした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(
            DefaultValue = "WodiLib.Cmn.NormalNumberVariableAddress.MinValue"
        )]
        public VariableAddress TargetAddress
        {
            [Pure]
            get
            {
                var targetAddress = GetNumberValue(0).RawValue;
                if (targetAddress.IsBetween(NormalNumberVariableAddress.MinValue, NormalNumberVariableAddress.MaxValue))
                {
                    return targetAddress;
                }

                if (Owner is null) return targetAddress;

                return Owner.ConvertVariableAddress(targetAddress);
            }
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(TargetAddress));
                if (!value.RawValue.IsBetween(
                        NormalNumberVariableAddress.MinValue,
                        NormalNumberVariableAddress.MaxValue
                    )
                    && !CalledEventVariableAddress.CanCast(value))
                {
                    throw new PropertyOutOfRangeException(
                        ErrorMessage.Unsuitable(nameof(TargetAddress), $"値：{value}")
                    );
                }

                SetNumberValue(0, value.RawValue);
            }
        }

        /// <summary>
        ///     加算値
        /// </summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(
            DefaultValue = "new(0)"
        )]
        public CharaMoveCommandValue Value
        {
            [Pure] get => GetNumberValue(1);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Value));

                SetNumberValue(1, value);
            }
        }

        #endregion

        #region internal

        /// <summary>所有イベント種別</summary>
        /// <remarks>
        ///     上位（<see cref="CharaMoveCommandList"/> 等）から設定される内部の文脈情報のため、この値自体の変更は通知しない。<br/>
        ///     ただし <see cref="TargetAddress"/> の値はこの値によって変わるため、
        ///     <see cref="TargetAddress"/> の値が変わった場合は <see cref="TargetAddress"/> を通知する。
        /// </remarks>
        internal TargetAddressOwner? Owner
        {
            [Pure] get => owner;
            set
            {
                if (owner == value) return;

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(TargetAddress), () => TargetAddress),
                    },
                    () => owner = value,
                    NotifyPropertyChanged
                );
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private readonly CharaMoveCommandInternal impl;
        private TargetAddressOwner? owner;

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
        ///     2個以外の場合。
        /// </exception>
        public AddValue(IAddValueSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.TargetAddress is null,
                nameof(settings),
                nameof(settings.TargetAddress)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Value is null,
                nameof(settings),
                nameof(settings.Value)
            );

            impl = new CharaMoveCommandInternal(
                settings,
                VALUE_LENGHT,
                valueLengthByteGetter: () => VALUE_LENGHT,
                handleCommandValueChanged: NotifyChangePropertyNamesInSetNumberValue
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public AddValue() : this(
            new AddValueSettings
            {
                TargetAddress = NormalNumberVariableAddress.MinValue,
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
        public AddValue(CharaMoveCommandValue value) : this(
            new Func<AddValueSettings>(() =>
                {
                    ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

                    var result = new AddValueSettings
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
                    NotifyPropertyChanged(nameof(TargetAddress));
                    return;
                case 1:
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

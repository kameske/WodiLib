// ========================================
// Project Name : WodiLib
// File Name    : ApproachPosition.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial record ApproachPositionSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => new[]
        {
            PositionX,
            PositionY,
        };
    }

    [Model(Description = "動作指定：座標に接近")]
    public partial class ApproachPosition
    {
        #region Constants

        #region private

        private const int VALUE_LENGHT = 2;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>X座標</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new(0)")]
        public CharaMoveCommandValue PositionX
        {
            [Pure] get => GetNumberValue(0);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(PositionX));

                SetNumberValue(0, value);
            }
        }

        /// <summary>Y座標</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new(0)")]
        public CharaMoveCommandValue PositionY
        {
            [Pure] get => GetNumberValue(1);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(PositionY));

                SetNumberValue(1, value);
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
        ///     2個以外の場合。
        /// </exception>
        public ApproachPosition(IApproachPositionSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.PositionX is null,
                nameof(settings),
                nameof(settings.PositionX)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.PositionY is null,
                nameof(settings),
                nameof(settings.PositionY)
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
        public ApproachPosition() : this(new ApproachPositionSettings())
        {
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="positionX">X座標</param>
        /// <param name="positionY">Y座標</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="positionX"/>, <paramref name="positionX"/> が <see langword="null"/> の場合。
        /// </exception>
        public ApproachPosition(CharaMoveCommandValue positionX, CharaMoveCommandValue positionY) : this(
            new Func<ApproachPositionSettings>(() =>
                {
                    ThrowHelper.ValidateArgumentNotNull(positionX is null, nameof(positionX));
                    ThrowHelper.ValidateArgumentNotNull(positionY is null, nameof(positionY));

                    var result = new ApproachPositionSettings
                    {
                        PositionX = positionX,
                        PositionY = positionY,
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

        #region protected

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
                    NotifyPropertyChanged(nameof(PositionX));
                    return;
                case 1:
                    NotifyPropertyChanged(nameof(PositionY));
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        #endregion

        #endregion
    }
}

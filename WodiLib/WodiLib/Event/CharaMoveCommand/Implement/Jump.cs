// ========================================
// Project Name : WodiLib
// File Name    : Jump.cs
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
    public partial record JumpSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => new CharaMoveCommandValue[]
        {
            RightPoint.RawValue,
            DownPoint.RawValue,
        };
    }

    [Model(Description = "動作指定：ジャンプ")]
    public partial class Jump
    {
        #region Constants

        #region private

        private const int VALUE_LENGHT = 2;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>右</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new(0)")]
        public CharaMoveCommandValue RightPoint
        {
            [Pure] get => GetNumberValue(0);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(RightPoint));
                SetNumberValue(0, value);
            }
        }

        /// <summary>下</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new(0)")]
        public CharaMoveCommandValue DownPoint
        {
            [Pure] get => GetNumberValue(1);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(DownPoint));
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
        public Jump(IJumpSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightPoint is null,
                nameof(settings),
                nameof(settings.RightPoint)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.DownPoint is null,
                nameof(settings),
                nameof(settings.DownPoint)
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
        public Jump() : this(
            new JumpSettings
            {
                DownPoint = 0,
                RightPoint = 0,
            }
        )
        {
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="rightPoint">右</param>
        /// <param name="downPoint">下</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="rightPoint"/>, <paramref name="downPoint"/> が <see langword="null"/> の場合。
        /// </exception>
        public Jump(CharaMoveCommandValue rightPoint, CharaMoveCommandValue downPoint) : this(
            new Func<JumpSettings>(() =>
                {
                    ThrowHelper.ValidateArgumentNotNull(rightPoint is null, nameof(rightPoint));
                    ThrowHelper.ValidateArgumentNotNull(downPoint is null, nameof(downPoint));

                    var result = new JumpSettings
                    {
                        RightPoint = rightPoint,
                        DownPoint = downPoint,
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
                    NotifyPropertyChanged(nameof(RightPoint));
                    return;
                case 1:
                    NotifyPropertyChanged(nameof(DownPoint));
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : WaitMoveCommand.cs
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
    public partial record WaitMoveCommandSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => new CharaMoveCommandValue[]
        {
            Frame.RawValue,
        };
    }

    [Model(Description = "動作指定：ウェイト")]
    public partial class WaitMoveCommand
    {
        #region Constants

        #region private

        private const int VALUE_LENGHT = 1;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>待機時間</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new(0)")]
        public CharaMoveCommandValue Frame
        {
            [Pure] get => GetNumberValue(0);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Frame));
                SetNumberValue(0, value);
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
        public WaitMoveCommand(IWaitMoveCommandSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Frame is null,
                nameof(settings),
                nameof(settings.Frame)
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
        public WaitMoveCommand() : this(new WaitMoveCommandSettings())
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
                    NotifyPropertyChanged(nameof(Frame));
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        #endregion

        #endregion
    }
}

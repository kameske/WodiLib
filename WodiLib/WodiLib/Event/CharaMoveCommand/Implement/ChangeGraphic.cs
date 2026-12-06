// ========================================
// Project Name : WodiLib
// File Name    : ChangeGraphic.cs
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
    public partial record ChangeGraphicSettings
    {
        /// <inheritdoc/>
        public IReadOnlyList<CharaMoveCommandValue> ListCommandValues => new[]
        {
            GraphicId,
        };
    }

    [Model(Description = "動作指定：グラフィック変更")]
    public partial class ChangeGraphic
    {
        #region Constants

        #region private

        private const int VALUE_LENGHT = 1;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>画像ID</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "new(0)")]
        public CharaMoveCommandValue GraphicId
        {
            [Pure] get => GetNumberValue(0);
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(GraphicId));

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
        ///     1個以外の場合。
        /// </exception>
        public ChangeGraphic(IChangeGraphicSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.GraphicId is null,
                nameof(settings),
                nameof(settings.GraphicId)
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
        public ChangeGraphic() : this(
            new ChangeGraphicSettings
            {
                GraphicId = 0,
            }
        )
        {
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="graphicId">画像ID</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="graphicId"/> が <see langword="null"/> の場合。
        /// </exception>
        public ChangeGraphic(CharaMoveCommandValue graphicId) : this(
            new Func<ChangeGraphicSettings>(() =>
                {
                    ThrowHelper.ValidateArgumentNotNull(graphicId is null, nameof(graphicId));

                    var result = new ChangeGraphicSettings
                    {
                        GraphicId = graphicId,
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
                    NotifyPropertyChanged(nameof(GraphicId));
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        #endregion

        #endregion
    }
}

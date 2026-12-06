// ========================================
// Project Name : WodiLib
// File Name    : EventCommandExpansionStringArgList.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Collection.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Collections;

namespace WodiLib.Event
{
    public partial record EventCommandExpansionStringArgListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public EventCommandExpansionStringArgListSettings() : this(
            EventCommandExpansionStringArgList.MinCapacity
                .Iterate(_ => "")
                .ToList()
        )
        {
        }
    }

    [RestrictedCapacityListImplementTemplate(
        Description = "イベントコマンド文字列引数拡張リスト",
        ElementType = typeof(string),
        MaxCapacity = "WodiLib.Event.EventCommand.StringArgsLengthMax",
        MinCapacity = "WodiLib.Event.EventCommand.StringArgsLengthMin"
    )]
    [EditorBrowsable(EditorBrowsableState.Never)]
    public partial class EventCommandExpansionStringArgList
    {
        #region Constructor

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に不適切な <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public EventCommandExpansionStringArgList(IEventCommandExpansionStringArgListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                (_, v) => v
            )
        {
        }

        private static IEventCommandExpansionStringArgListSettings ValidateInitSettings(
            IEventCommandExpansionStringArgListSettings settings
        )
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Settings is null,
                nameof(settings),
                nameof(settings.Settings)
            );
            ThrowHelper.ValidateArgumentPropertyItemsHasNotNull(
                settings.Settings.HasNullItem(),
                nameof(settings),
                nameof(settings.Settings)
            );

            return settings;
        }

        private static SimpleList<string> BuildSimpleList(
            IEnumerable<string> settings
        )
        {
            return new SimpleList<string>(
                valueBuilder: new SimpleListValueBuilder<string>(_ => ""),
                initValues: settings
            );
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private protected IWodiLibListValidator<IEventCommandExpansionStringArgListSettings, string>
            BuildValidator(
                IEventCommandExpansionStringArgListSettings _
            )
        {
            return new RestrictedCapacityListValidator<IEventCommandExpansionStringArgListSettings, string>(
                countGetter: () => Count,
                minCapacityGetter: GetMinCapacity,
                maxCapacityGetter: GetMaxCapacity
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public EventCommandExpansionStringArgList() : this(new EventCommandExpansionStringArgListSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        public bool ItemEquals(IEventCommandExpansionStringArgListSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Settings.SequenceEqual(
                other.Settings
            );
        }

        #endregion

        #endregion
    }
}

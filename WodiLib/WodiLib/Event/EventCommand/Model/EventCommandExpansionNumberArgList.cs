// ========================================
// Project Name : WodiLib
// File Name    : EventCommandExpansionNumberArgList.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Collection.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Collections;

namespace WodiLib.Event
{
    public partial record EventCommandExpansionNumberArgListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public EventCommandExpansionNumberArgListSettings() : this(
            EventCommandExpansionNumberArgList.MinCapacity
                .Iterate(_ => 0)
                .ToList()
        )
        {
        }
    }

    /// <summary>
    ///     イベントコマンド数値引数拡張リスト
    /// </summary>
    /// <remarks>
    ///     ウディタの通常の動作で使用する引数はここには含まれない。
    /// </remarks>
    [RestrictedCapacityListImplementTemplate(
        Description = "イベントコマンド数値引数拡張リスト",
        ElementType = typeof(int),
        MaxCapacity = "WodiLib.Event.EventCommand.NumberArgsLengthMax",
        MinCapacity = "WodiLib.Event.EventCommand.NumberArgsLengthMin"
    )]
    public partial class EventCommandExpansionNumberArgList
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
        public EventCommandExpansionNumberArgList(IEventCommandExpansionNumberArgListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                (_, v) => v
            )
        {
        }

        private static IEventCommandExpansionNumberArgListSettings ValidateInitSettings(
            IEventCommandExpansionNumberArgListSettings settings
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

        private static SimpleList<int> BuildSimpleList(
            IEnumerable<int> settings
        )
        {
            return new SimpleList<int>(
                valueBuilder: new SimpleListValueBuilder<int>(_ => 0),
                initValues: settings
            );
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private protected IWodiLibListValidator<IEventCommandExpansionNumberArgListSettings, int>
            BuildValidator(
                IEventCommandExpansionNumberArgListSettings _
            )
        {
            return new RestrictedCapacityListValidator<IEventCommandExpansionNumberArgListSettings, int>(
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
        public EventCommandExpansionNumberArgList() : this(new EventCommandExpansionNumberArgListSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        public bool ItemEquals(IEventCommandExpansionNumberArgListSettings? other)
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

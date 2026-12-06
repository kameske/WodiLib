// ========================================
// Project Name : WodiLib
// File Name    : ConditionNumberList.cs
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
    public partial record ConditionNumberListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public ConditionNumberListSettings() : this(
            ConditionNumberList.MinCapacity
                .Iterate<IConditionNumberDescSettings>(_ => new ConditionNumberDescSettings())
                .ToList()
        )
        {
        }
    }

    [RestrictedCapacityListImplementTemplate(
        Description = "条件（変数）条件リスト",
        ElementType = typeof(ConditionNumberDesc),
        ReadOnlyElementType = typeof(ReadOnlyConditionNumberDesc),
        SettingsType = typeof(IConditionNumberDescSettings),
        MaxCapacity = 15,
        MinCapacity = 1
    )]
    public partial class ConditionNumberList
    {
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
        ///     <paramref name="settings"/> に不適切な <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public ConditionNumberList(IConditionNumberListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                BuildItemFromSettings
            )
        {
        }

        private static IConditionNumberListSettings ValidateInitSettings(IConditionNumberListSettings settings)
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

        private static SimpleList<ConditionNumberDesc> BuildSimpleList(
            IEnumerable<IConditionNumberDescSettings> settings
        )
        {
            return new SimpleList<ConditionNumberDesc>(
                valueBuilder: new SimpleListValueBuilder<ConditionNumberDesc>(_ => new ConditionNumberDesc()),
                initValues: settings.Select((setting, i) => BuildItemFromSettings(i, setting))
            );
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private static ConditionNumberDesc BuildItemFromSettings(int index, IConditionNumberDescSettings settings)
        {
            return new ConditionNumberDesc(settings);
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private IWodiLibListValidator<IConditionNumberListSettings, IConditionNumberDescSettings> BuildValidator(
            IConditionNumberListSettings _
        )
        {
            return new RestrictedCapacityListValidator<IConditionNumberListSettings, IConditionNumberDescSettings>(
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
        public ConditionNumberList() : this(new ConditionNumberListSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        public bool ItemEquals(IConditionNumberListSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Settings.SequenceEqual(
                other.Settings,
                EqualityComparerFactory.Create<IConditionNumberDescSettings>()
            );
        }

        #endregion

        #endregion
    }
}

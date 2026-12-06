// ========================================
// Project Name : WodiLib
// File Name    : ConditionStringList.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Collection.Attributes;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Collections;

namespace WodiLib.Event
{
    public partial record ConditionStringListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public ConditionStringListSettings() : this(
            ConditionStringList.MinCapacity
                .Iterate<IConditionStringDescSettings>(_ => new ConditionStringDescSettings())
                .ToList()
        )
        {
        }
    }

    /// <summary>
    ///     条件（文字列）条件リスト
    /// </summary>
    [RestrictedCapacityListImplementTemplate(
        Description = "条件（文字列）条件リスト",
        ElementType = typeof(ConditionStringDesc),
        ReadOnlyElementType = typeof(ReadOnlyConditionStringDesc),
        SettingsType = typeof(IConditionStringDescSettings),
        MaxCapacity = 15,
        MinCapacity = 1
    )]
    public partial class ConditionStringList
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
        public ConditionStringList(IConditionStringListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                BuildItemFromSettings
            )
        {
        }

        private static IConditionStringListSettings ValidateInitSettings(IConditionStringListSettings settings)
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

        private static SimpleList<ConditionStringDesc> BuildSimpleList(
            IEnumerable<IConditionStringDescSettings> settings
        )
        {
            return new SimpleList<ConditionStringDesc>(
                valueBuilder: new SimpleListValueBuilder<ConditionStringDesc>(_ => new ConditionStringDesc()),
                initValues: settings.Select((setting, i) => BuildItemFromSettings(i, setting))
            );
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private static ConditionStringDesc BuildItemFromSettings(
            int index,
            IConditionStringDescSettings settings
        )
        {
            return new ConditionStringDesc(settings);
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private protected IWodiLibListValidator<IConditionStringListSettings, IConditionStringDescSettings>
            BuildValidator(
                IConditionStringListSettings _
            )
        {
            return new RestrictedCapacityListValidator<IConditionStringListSettings, IConditionStringDescSettings>(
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
        public ConditionStringList() : this(new ConditionStringListSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     右辺に数値変数を設定している条件を探し、その最大のインデックスを返す。
        /// </summary>
        /// <returns>右辺に数値変数を設定している条件のインデックス最大値（1～16）</returns>
        [ImmutableMethod]
        [FixedLengthListMethod]
        public int SearchUseNumberVariableForRightSideMax()
        {
            for (var i = Math.Min(Count - 1, 3); i >= 0; i--)
            {
                if (this[i].IsUseNumberVariable) return i + 1;
            }

            return 0;
        }

        /// <inheritdoc/>
        public bool ItemEquals(IConditionStringListSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Settings.SequenceEqual(
                other.Settings,
                EqualityComparerFactory.Create<IConditionStringDescSettings>()
            );
        }

        #endregion

        #endregion
    }
}

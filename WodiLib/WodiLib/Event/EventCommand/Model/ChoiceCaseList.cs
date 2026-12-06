// ========================================
// Project Name : WodiLib
// File Name    : ChoiceCaseList.cs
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
    public partial record ChoiceCaseListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public ChoiceCaseListSettings() : this(
            ChoiceCaseList.MinCapacity.Iterate(_ => "").ToList()
        )
        {
        }
    }

    /// <summary>
    ///     選択肢リスト
    /// </summary>
    [RestrictedCapacityListImplementTemplate(
        Description = "選択肢リスト",
        MaxCapacity = "12",
        MinCapacity = "1",
        ElementType = typeof(string)
    )]
    public partial class ChoiceCaseList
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
        public ChoiceCaseList(IChoiceCaseListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                BuildItemFromSettings
            )
        {
        }

        private static IChoiceCaseListSettings ValidateInitSettings(IChoiceCaseListSettings settings)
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

        private static SimpleList<string> BuildSimpleList(IEnumerable<string> settings)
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
        private static string BuildItemFromSettings(int index, string settings)
        {
            return settings;
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private IWodiLibListValidator<IChoiceCaseListSettings, string> BuildValidator(
            IChoiceCaseListSettings _
        )
        {
            return new RestrictedCapacityListValidator<IChoiceCaseListSettings, string>(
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
        public ChoiceCaseList() : this(new ChoiceCaseListSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        public bool ItemEquals(IChoiceCaseListSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Settings.SequenceEqual(other.Settings);
        }

        #endregion

        #endregion
    }
}

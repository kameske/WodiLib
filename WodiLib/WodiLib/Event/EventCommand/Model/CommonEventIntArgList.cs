// ========================================
// Project Name : WodiLib
// File Name    : CommonEventIntArgList.cs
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
    public partial record CommonEventIntArgListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public CommonEventIntArgListSettings() : this(
            CommonEventIntArgList.Capacity.Iterate(_ => 0).ToList()
        )
        {
        }
    }

    [FixedLengthListImplementTemplate(
        Description = "コモンイベント・数値引数リストオブジェクト",
        ElementType = typeof(int),
        MaxCapacity = 5,
        MinCapacity = 5
    )]
    public partial class CommonEventIntArgList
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
        public CommonEventIntArgList(ICommonEventIntArgListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                BuildItemFromSettings
            )
        {
        }

        private static ICommonEventIntArgListSettings ValidateInitSettings(ICommonEventIntArgListSettings settings)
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

        private static SimpleList<int> BuildSimpleList(IEnumerable<int> settings)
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
        private static int BuildItemFromSettings(int index, int settings)
        {
            return settings;
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private IWodiLibListValidator<ICommonEventIntArgListSettings, int> BuildValidator(
            ICommonEventIntArgListSettings _
        )
        {
            return new FixedLengthListValidator<ICommonEventIntArgListSettings, int>(
                countGetter: () => Count,
                minCapacityGetter: GetCapacity,
                maxCapacityGetter: GetCapacity
            );
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public CommonEventIntArgList() : this(new CommonEventIntArgListSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        public bool ItemEquals(ICommonEventIntArgListSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Settings.SequenceEqual(other.Settings);
        }

        #endregion

        #endregion
    }
}

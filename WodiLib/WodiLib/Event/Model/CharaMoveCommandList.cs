// ========================================
// Project Name : WodiLib
// File Name    : CharaMoveCommandList.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics.Contracts;
using System.Linq;
using WodiLib.SourceGenerator.Domain.Collection.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Collections;

namespace WodiLib.Event
{
    public partial record CharaMoveCommandListSettings
    {
        /// <summary>
        ///     最小要素を持つコンストラクタ
        /// </summary>
        public CharaMoveCommandListSettings() : this(
            CharaMoveCommandList.MinCapacity
                .Iterate<ICharaMoveCommandSettings>(_ => new AddValueSettings())
                .ToList()
        )
        {
        }
    }

    [RestrictedCapacityListImplementTemplate(
        Description = "キャラ動作指定コマンドリスト",
        ElementType = typeof(ICharaMoveCommand),
        ReadOnlyElementType = typeof(IReadOnlyCharaMoveCommand),
        SettingsType = typeof(ICharaMoveCommandSettings),
        // MaxCapacity については 300k までは動作確認済み
        MaxCapacity = "int.MaxValue",
        MinCapacity = 0,
        UseConstructorExpansion = true
    )]
    public partial class CharaMoveCommandList
    {
        #region Events

        #region private

        #region CollectionChanged

        private void OnCollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            e.ExecuteByAction<CharaMoveCommand>(
                addAction: PostInsertItem
            );
        }

        #endregion

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region internal

        /// <summary>所有イベント種別</summary>
        internal TargetAddressOwner? Owner
        {
            [Pure] get => owner;
            set
            {
                owner = value;
                this.ForEach(item =>
                    {
                        // AddValue, AssignValueの値を保有イベントによって変化させるための設定
                        if (item.TryCastAddValue(out var addValue))
                        {
                            addValue.Owner = Owner;
                        }

                        if (item.TryCastAssignValue(out var assignValue))
                        {
                            assignValue.Owner = Owner;
                        }
                    }
                );
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private TargetAddressOwner? owner;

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
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public CharaMoveCommandList(ICharaMoveCommandListSettings settings)
            : this(
                ValidateInitSettings(settings),
                BuildSimpleList,
                BuildItemFromSettings
            )
        {
        }

        private static ICharaMoveCommandListSettings ValidateInitSettings(ICharaMoveCommandListSettings settings)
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

        private static SimpleList<ICharaMoveCommand> BuildSimpleList(
            IEnumerable<ICharaMoveCommandSettings> settings
        )
        {
            return new SimpleList<ICharaMoveCommand>(
                valueBuilder: new SimpleListValueBuilder<ICharaMoveCommand>(_ => new AddValue()),
                initValues: settings.Select((setting, i) => BuildItemFromSettings(i, setting))
            );
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private static ICharaMoveCommand BuildItemFromSettings(
            int index,
            ICharaMoveCommandSettings settings
        )
        {
            return CharaMoveCommandFactory.Create(settings);
        }

        /*
         * SourceGenerator が作成する RequiredConstructor で使用されるメソッド。
         * クラス内に保持する ExtendedList のコンストラクタ引数として指定する。
         */
        private protected IWodiLibListValidator<ICharaMoveCommandListSettings, ICharaMoveCommandSettings>
            BuildValidator(
                ICharaMoveCommandListSettings _
            )
        {
            return new RestrictedCapacityListValidator<ICharaMoveCommandListSettings, ICharaMoveCommandSettings>(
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
        public CharaMoveCommandList() : this(new CharaMoveCommandListSettings())
        {
        }

        #endregion

        #region InitializeMethods

        /// <summary>
        ///     コンストラクタ完了後の処理
        /// </summary>
        protected virtual partial void DoConstructorExpansion(ICharaMoveCommandListSettings settings)
        {
            StartObserveListEvent();
        }

        /// <summary>
        ///     独自リストのイベント購読を開始する。コンストラクタ用。
        /// </summary>
        private void StartObserveListEvent()
        {
            CollectionChanged += OnCollectionChanged;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        public bool ItemEquals(ICharaMoveCommandListSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Settings.SequenceEqual(
                other.Settings,
                EqualityComparerFactory.Create<ICharaMoveCommandSettings>()
            );
        }

        #endregion

        #region private

        /// <summary>
        ///     要素追加後に呼び出される処理
        /// </summary>
        /// <param name="index">追加するインデックス</param>
        /// <param name="items">追加要素</param>
        private void PostInsertItem(int index, IEnumerable<CharaMoveCommand> items)
        {
            items.ForEach(item =>
                {
                    // AddValue, AssignValueの値を保有イベントによって変化させるための設定
                    if (item.TryCastAddValue(out var addValue))
                    {
                        addValue.Owner = Owner;
                    }

                    if (item.TryCastAssignValue(out var assignValue))
                    {
                        assignValue.Owner = Owner;
                    }
                }
            );
        }

        #endregion

        #endregion
    }
}

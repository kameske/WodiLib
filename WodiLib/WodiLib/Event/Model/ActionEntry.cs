// ========================================
// Project Name : WodiLib
// File Name    : ActionEntry.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(
        Description = "動作指定"
    )]
    public partial class ActionEntry
    {
        #region Constants

        #region public

        /// <summary>動作完了までウェイトフラグ</summary>
        public static readonly byte FlgWaitForCompleteOn = 0x04;

        /// <summary>動作を繰り返すフラグ</summary>
        public static readonly byte FlgRepeatAction = 0x01;

        /// <summary>移動できない場合は飛ばすフラグ</summary>
        public static readonly byte FlgSkipIfCannotMove = 0x02;

        #endregion

        #endregion

        #region Properties

        #region public

        /// <summary>動作完了まで待機フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsWaitForComplete
        {
            [Pure] get => isWaitForComplete;
            set => SetField(ref isWaitForComplete, value);
        }

        /// <summary>動作繰り返しフラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRepeatAction
        {
            [Pure] get => isRepeatAction;
            set => SetField(ref isRepeatAction, value);
        }

        /// <summary>移動できないときは飛ばすフラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "true")]
        public bool IsSkipIfCannotMove
        {
            [Pure] get => isSkipIfCannotMove;
            set => SetField(ref isSkipIfCannotMove, value);
        }

        /// <summary>動作指定コマンドリスト</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットした場合。
        /// </exception>
        [ImmutableProperty(
            ReturnType = typeof(ReadOnlyCharaMoveCommandList)
        )]
        [SettingsProperty(
            ReturnType = typeof(ICharaMoveCommandListSettings),
            DefaultValue = "new CharaMoveCommandListSettings()"
        )]
        [Pure]
        public CharaMoveCommandList CommandList { get; }

        #endregion

        #region internal

        /// <summary>所有イベント種別</summary>
        [ImmutableProperty(Accessibility = "internal")]
        internal TargetAddressOwner? Owner
        {
            [Pure] get => owner;
            set
            {
                owner = value;
                CommandList.Owner = value;
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isWaitForComplete;
        private bool isRepeatAction;
        private bool isSkipIfCannotMove;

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
        ///     <paramref name="settings"/> に不適切な <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public ActionEntry(IActionEntrySettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.CommandList is null,
                nameof(settings),
                nameof(settings.CommandList)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.CommandList.Settings is null,
                nameof(settings),
                $"{nameof(settings.CommandList)}.{nameof(settings.CommandList.Settings)}"
            );
            ThrowHelper.ValidateArgumentPropertyItemsHasNotNull(
                settings.CommandList.Settings.HasNullItem(),
                nameof(settings),
                $"{nameof(settings.CommandList)}.{nameof(settings.CommandList.Settings)}"
            );

            isWaitForComplete = settings.IsWaitForComplete;
            isRepeatAction = settings.IsRepeatAction;
            isSkipIfCannotMove = settings.IsSkipIfCannotMove;

            CommandList = new CharaMoveCommandList(settings.CommandList);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ActionEntry() : this(new ActionEntrySettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     オプションフラグをセットする。
        /// </summary>
        /// <param name="flag">オプションフラグ</param>
        public void SetOptionFlag(byte flag)
        {
            // 動作完了までウェイト
            IsWaitForComplete = (flag & FlgWaitForCompleteOn) != 0;
            // 動作を繰り返す
            IsRepeatAction = (flag & FlgRepeatAction) != 0;
            // 移動できない場合は飛ばす
            IsSkipIfCannotMove = (flag & FlgSkipIfCannotMove) != 0;
        }

        /// <summary>
        ///     値を比較する。
        /// </summary>
        /// <param name="other">比較対象</param>
        /// <returns>一致する場合、<see langword="true"/></returns>
        public bool ItemEquals(IActionEntrySettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return IsWaitForComplete == other.IsWaitForComplete
                   && IsRepeatAction == other.IsRepeatAction
                   && IsSkipIfCannotMove == other.IsSkipIfCannotMove
                   && CommandList.ItemEquals(other.CommandList);
        }

        #endregion

        #endregion
    }
}

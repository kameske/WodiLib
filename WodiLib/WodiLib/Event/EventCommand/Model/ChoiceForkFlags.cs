// ========================================
// Project Name : WodiLib
// File Name    : ChoiceForkFlags.cs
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
    [Model(Description = "選択肢分岐フラグ")]
    public partial class ChoiceForkFlags
    {
        #region Properties

        #region public

        /// <summary>強制中断フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsStopForce
        {
            [Pure] get => isStopForce;
            set => SetField(ref isStopForce, value);
        }

        /// <summary>左キー分岐</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsForkLeftKey
        {
            [Pure] get => isForkLeftKey;
            set => SetField(ref isForkLeftKey, value);
        }

        /// <summary>右キー分岐</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsForkRightKey
        {
            [Pure] get => isForkRightKey;
            set => SetField(ref isForkRightKey, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isStopForce;
        private bool isForkLeftKey;
        private bool isForkRightKey;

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
        public ChoiceForkFlags(IChoiceForkFlagsSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            isStopForce = settings.IsStopForce;
            isForkLeftKey = settings.IsForkLeftKey;
            isForkRightKey = settings.IsForkRightKey;
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChoiceForkFlags() : this(new ChoiceForkFlagsSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     各種フラグを初期化する。
        /// </summary>
        /// <param name="settings">初期化設定</param>
        public void Reset(IChoiceForkFlagsSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            IsStopForce = settings.IsStopForce;
            IsForkLeftKey = settings.IsForkLeftKey;
            IsForkRightKey = settings.IsForkRightKey;
        }

        /// <summary>
        ///     値を比較する。
        /// </summary>
        /// <param name="other">比較対象</param>
        /// <returns>一致する場合、<see langword="true"/></returns>
        public bool ItemEquals(IChoiceForkFlagsSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return IsStopForce == other.IsStopForce
                   && IsForkLeftKey == other.IsForkLeftKey
                   && IsForkRightKey == other.IsForkRightKey;
        }

        #endregion

        #endregion
    }
}

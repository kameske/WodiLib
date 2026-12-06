// ========================================
// Project Name : WodiLib
// File Name    : KeyInputInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     イベントコマンド・キー入力共通処理委譲クラス
    /// </summary>
    internal class KeyInputInternal : ModelBase
    {
        #region Constants

        #region internal

        /// <summary>キー入力を待つフラグ値</summary>
        internal const byte FlgWaitForInput = 0x80;

        /// <summary>特定キーのみ受付フラグ値</summary>
        internal const byte FlgOnlySpecificKey = 0x10;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>左辺（代入先）</summary>
        public int LeftSide
        {
            [Pure] get => leftSide;
            set => SetField(ref leftSide, value);
        }

        /// <summary>キー入力を待つ</summary>
        public bool IsWaitForInput
        {
            [Pure] get => isWaitForInput;
            set => SetField(ref isWaitForInput, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int leftSide;
        private bool isWaitForInput;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public KeyInputInternal(int leftSide, bool isWaitForInput)
        {
            this.leftSide = leftSide;
            this.isWaitForInput = isWaitForInput;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     文字列変数をセットする。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        public string GetSafetyStringVariable(int index)
        {
            throw new ArgumentOutOfRangeException();
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(-, -)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">常に。</exception>
        public void SetSafetyStringVariable(int index, string value)
        {
            throw new ArgumentOutOfRangeException();
        }

        #endregion

        #endregion
    }
}

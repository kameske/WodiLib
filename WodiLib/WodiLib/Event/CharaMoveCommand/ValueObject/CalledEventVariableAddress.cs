// ========================================
// Project Name : WodiLib
// File Name    : CalledEventVariableAddress.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using WodiLib.Cmn;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     [Range(1100000, 1100009)]
    ///     [Range(1600000, 1600009)]
    ///     このマップイベントセルフ変数アドレス値
    /// </summary>
    [VariableAddress(MinValue = 1100000, MaxValue = 1600009)]
    [VariableAddressGapCalculatable(
        OtherTypes = new[] { typeof(CalledEventVariableAddress), typeof(VariableAddress) }
    )]
    public partial record CalledEventVariableAddress : VariableAddress
    {
        #region Constants

        /// <summary>変数種別</summary>
        public override VariableAddressValueType ValueType
            => VariableAddressValueType.Numeric;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        /// <summary>"このマップイベント変数"かどうか</summary>
        public bool IsThisMapEventVariableAddress { get; private set; }

        /// <summary>"このコモンイベント変数"かどうか</summary>
        public bool IsThisCommonEventVariableAddress { get; private set; }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public CalledEventVariableAddress() : this(MinValue)
        {
        }

        partial void DoConstructorExpansion(int value)
        {
            // このコモンイベントセルフ変数（限定範囲）なら許可
            if (value.IsBetween(ThisCommonEventVariableAddress.MinValue, MaxValue))
            {
                IsThisCommonEventVariableAddress = true;
                return;
            }

            // このマップイベントセルフ変数なら許可
            if (value.IsBetween(ThisMapEventVariableAddress.MinValue, ThisMapEventVariableAddress.MaxValue))
            {
                IsThisMapEventVariableAddress = true;
                return;
            }

            // それ以外なら許可しない
            throw new ArgumentOutOfRangeException(
                $"{nameof(value)}は"
                + $"{ThisMapEventVariableAddress.MinValue}～{ThisMapEventVariableAddress.MaxValue}または"
                + $"{ThisCommonEventVariableAddress.MinValue}～{MaxValue}のみ設定できます。"
                + $"(設定値：{value})"
            );
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/


        #region Static Methods

        #region public

        /// <summary>
        ///     値が <see cref="CalledEventVariableAddress"/> の値として適切かどうかを返す。
        /// </summary>
        /// <param name="src">判定対象値</param>
        /// <returns>判定結果</returns>
        public static bool CanCast(int src)
        {
            // このコモンイベントセルフ変数（限定範囲）なら許可
            if (src.IsBetween(ThisCommonEventVariableAddress.MinValue, MaxValue))
            {
                return true;
            }

            // このマップイベントセルフ変数なら許可
            if (src.IsBetween(ThisMapEventVariableAddress.MinValue, ThisMapEventVariableAddress.MaxValue))
            {
                return true;
            }

            return false;
        }

        #endregion

        #endregion
    }
}

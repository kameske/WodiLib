// ========================================
// Project Name : WodiLib
// File Name    : TargetAddressOwnerExtension.cs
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
    ///     TargetAddressOwner の拡張メソッド
    /// </summary>
    internal static class TargetAddressOwnerConvertVariableAddressHelper
    {
        /// <summary>
        ///     キャラ動作指定コマンド内のセルフ変数を適切な値に変換する。
        /// </summary>
        /// <param name="owner">対象のTargetAddressOwner</param>
        /// <param name="target">対象</param>
        /// <returns>変換後のアドレス値</returns>
        /// <exception cref="ArgumentNullException">owner または target が null の場合</exception>
        /// <exception cref="InvalidOperationException">サポート外の場合</exception>
        internal static VariableAddress ConvertVariableAddress(
            this TargetAddressOwner owner,
            CalledEventVariableAddress target
        )
        {
            ThrowHelper.ValidateArgumentNotNull(owner is null, nameof(owner));
            ThrowHelper.ValidateArgumentNotNull(target is null, nameof(target));


            var index = ((int)target).SubInt(0, 1);
            if (owner == TargetAddressOwner.MapEvent)
            {
                return new ThisMapEventVariableAddress(ThisMapEventVariableAddress.MinValue + index);
            }

            if (owner == TargetAddressOwner.CommonEvent)
            {
                return new ThisCommonEventVariableAddress(ThisCommonEventVariableAddress.MinValue + index);
            }

            // 通常ここには来ない
            throw new InvalidOperationException();
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : ThisEventVariableAddressMapper.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using WodiLib.Cmn;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal static class ThisEventVariableAddressMapper
    {
        /// <summary>
        ///     キャラ動作指定コマンド内のセルフ変数を適切な値に変換する。
        /// </summary>
        /// <param name="owner">キャラ動作指定コマンド保有クラス種別</param>
        /// <param name="target">対象</param>
        /// <returns>変換後のアドレス値</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="owner"/>, <paramref name="target"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="InvalidOperationException">
        ///     <paramref name="target"/> の値が
        ///     <see cref="ThisMapEventVariableAddress"/> でも
        ///     <see cref="ThisCommonEventVariableAddress"/> でもない場合。
        /// </exception>
        public static VariableAddress ConvertCalledEventVariableAddress(
            TargetAddressOwner owner,
            CalledEventVariableAddress target
        )
        {
            ThrowHelper.ValidateArgumentNotNull(owner is null, nameof(owner));
            ThrowHelper.ValidateArgumentNotNull(target is null, nameof(target));

            var index = target.RawValue.SubInt(0, 1);
            if (owner == TargetAddressOwner.MapEvent)
            {
                return new ThisMapEventVariableAddress(ThisMapEventVariableAddress.MinValue + index);
            }

            if (owner == TargetAddressOwner.CommonEvent)
            {
                return new ThisCommonEventVariableAddress(ThisCommonEventVariableAddress.MinValue + index);
            }

            // 通常ここには来ない(ここに来る場合呼び出し元のロジックエラー)
            throw new InvalidOperationException();
        }
    }
}

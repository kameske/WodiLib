// ========================================
// Project Name : WodiLib
// File Name    : CharaMoveCommandCodeMapper.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Linq;
using WodiLib.Event;
using WodiLib.Sys;

namespace WodiLib.IO
{
    /// <summary>
    ///     特定の設定値に基づいて <see cref="CharaMoveCommandCode"/> オブジェクトを取得するためのメソッド実装クラス
    /// </summary>
    internal static class CharaMoveCommandCodeMapper
    {
        /// <summary>
        ///     設定値から <see cref="CharaMoveCommandCode"/> オブジェクトを取得する。
        /// </summary>
        /// <param name="code">設定値</param>
        /// <returns>
        ///     <see cref="CharaMoveCommandCode"/>
        /// </returns>
        /// <exception cref="ArgumentOutOfRangeException">存在しない値の場合。</exception>
        public static CharaMoveCommandCode FromByte(byte code)
        {
            try
            {
                return CharaMoveCommandCode.AllItems.First(x => x.Code == code);
            }
            catch
            {
                throw new ArgumentOutOfRangeException(
                    nameof(code),
                    code,
                    ErrorMessage.InappropriateEnumSearchValue(nameof(CharaMoveCommandCode), "設定値")
                );
            }
        }
    }
}

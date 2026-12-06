// ========================================
// Project Name : WodiLib
// File Name    : IndentBinarySerializer.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using WodiLib.Event;
using WodiLib.Sys;

namespace WodiLib.IO
{
    /// <summary>
    ///     <see cref="Indent"/> をバイナリ配列に変換するための処理定義クラス
    /// </summary>
    internal static class IndentBinarySerializer
    {
        /// <summary>
        ///     バイナリ変換する。
        /// </summary>
        /// <param name="src">変換対象</param>
        /// <returns>変換したバイナリデータ</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="src"/> が <see langword="null"/> の場合。
        /// </exception>
        public static byte[] Serialize(this Indent src)
        {
            ThrowHelper.ValidateArgumentNotNull(src is null, nameof(src));

            return new byte[] { src.ToSByte().ToByte() };
        }
    }
}

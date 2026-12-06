// ========================================
// Project Name : WodiLib
// File Name    : Indent.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     [Range(-128, 127)] インデント
    /// </summary>
    [CommonIntValueObject(
        MinValue = -128, MaxValue = 127,
        AddAndSubtractTypes = new[] { typeof(int), typeof(byte), typeof(sbyte) },
        CompareOtherTypes = new[] { typeof(int), typeof(byte), typeof(sbyte) }
    )]
    public partial class Indent
    {
        /// <summary>デフォルト値</summary>
        public static readonly Indent Default = new();

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public Indent() : this((byte)0)
        {
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="value">[Range(-128, 127)] インデント</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="value"/> が不適切な値の場合。
        /// </exception>
        public Indent(sbyte value) : this((int)value)
        {
        }

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="value">[Range(0, 255)] インデント</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="value"/> が不適切な値の場合。
        /// </exception>
        public Indent(byte value) : this(value - 128)
        {
        }

        /// <summary>
        ///     sbyte に変換する。
        /// </summary>
        /// <returns>変換した値</returns>
        public sbyte ToSByte() => (sbyte)RawValue;

        /// <summary>
        ///     sbyte -> Indent への暗黙的な型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        public static implicit operator Indent(sbyte src)
        {
            var result = new Indent(src);
            return result;
        }

        /// <summary>
        ///     Indent -> sbyte への暗黙的な型変換
        /// </summary>
        /// <param name="src">変換元</param>
        /// <returns>変換したインスタンス</returns>
        public static implicit operator sbyte(Indent src)
        {
            return src.ToSByte();
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : ScrollSpeed.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================


using System;
using System.Collections.Generic;
using System.Linq;
using WodiLib.SourceGenerator.JsonConverter.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     画面スクロールスピード
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class ScrollSpeed : TypeSafeEnum<ScrollSpeed>
    {
        /// <summary>1/8倍速</summary>
        public static readonly ScrollSpeed Speed1of8;

        /// <summary>1/4倍速</summary>
        public static readonly ScrollSpeed Speed1of4x;

        /// <summary>1/2倍速</summary>
        public static readonly ScrollSpeed Speed1of2x;

        /// <summary>1倍速</summary>
        public static readonly ScrollSpeed Speed1x;

        /// <summary>2倍速</summary>
        public static readonly ScrollSpeed Speed2x;

        /// <summary>4倍速</summary>
        public static readonly ScrollSpeed Speed4x;

        /// <summary>8倍速</summary>
        public static readonly ScrollSpeed Speed8x;

        /// <summary>16倍速</summary>
        public static readonly ScrollSpeed Speed16;

        /// <summary>32倍速</summary>
        public static readonly ScrollSpeed Speed32;

        /// <summary>64倍速</summary>
        public static readonly ScrollSpeed Speed64;

        /// <summary>瞬間</summary>
        public static readonly ScrollSpeed Instant;

        /// <summary>全ての要素</summary>
        public static IEnumerable<ScrollSpeed> AllItems => EnumItems.AllEnums;

        static ScrollSpeed()
        {
            Speed1of8 = new ScrollSpeed(
                nameof(Speed1of8),
                0x00
            );
            Speed1of4x = new ScrollSpeed(
                nameof(Speed1of4x),
                0x10
            );
            Speed1of2x = new ScrollSpeed(
                nameof(Speed1of2x),
                0x20
            );
            Speed1x = new ScrollSpeed(
                nameof(Speed1x),
                0x30
            );
            Speed2x = new ScrollSpeed(
                nameof(Speed2x),
                0x40
            );
            Speed4x = new ScrollSpeed(
                nameof(Speed4x),
                0x50
            );
            Speed8x = new ScrollSpeed(
                nameof(Speed8x),
                0x60
            );
            Speed16 = new ScrollSpeed(
                nameof(Speed16),
                0x70
            );
            Speed32 = new ScrollSpeed(
                nameof(Speed32),
                0x90
            );
            Speed64 = new ScrollSpeed(
                nameof(Speed64),
                0xA0
            );
            Instant = new ScrollSpeed(
                nameof(Instant),
                0x80
            );
        }

        private ScrollSpeed(
            string id,
            byte code
        ) : base(id)
        {
            Code = code;
        }

        /// <summary>値</summary>
        public byte Code { get; }

        /// <summary>
        ///     バイト値からインスタンスを取得する。
        /// </summary>
        /// <param name="code">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="code"/> が <see cref="ScrollSpeed"/> の値として不適切な場合。
        /// </exception>
        public static ScrollSpeed FromByte(byte code)
        {
            try
            {
                return AllItems.First(x => x.Code == code);
            }
            catch
            {
                throw new ArgumentOutOfRangeException(
                    nameof(code),
                    code,
                    ErrorMessage.InappropriateEnumSearchValue(nameof(ScrollSpeed), "バイト値")
                );
            }
        }
    }
}

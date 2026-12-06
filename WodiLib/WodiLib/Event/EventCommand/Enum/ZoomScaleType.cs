// ========================================
// Project Name : WodiLib
// File Name    : ZoomScaleType.cs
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
    ///     拡大率種別
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class ZoomScaleType : TypeSafeEnum<ZoomScaleType>
    {
        /// <summary>通常</summary>
        public static readonly ZoomScaleType Normal;

        /// <summary>縦のみ</summary>
        public static readonly ZoomScaleType OnlyY;

        /// <summary>横のみ</summary>
        public static readonly ZoomScaleType OnlyX;

        /// <summary>縦横別々</summary>
        public static readonly ZoomScaleType Independent;

        /// <summary>同値</summary>
        public static readonly ZoomScaleType Same;

        /// <summary>全ての要素</summary>
        public static IEnumerable<ZoomScaleType> AllItems => EnumItems.AllEnums;

        static ZoomScaleType()
        {
            Normal = new ZoomScaleType(nameof(Normal), 0x00);
            OnlyY = new ZoomScaleType(nameof(OnlyY), 0x10);
            OnlyX = new ZoomScaleType(nameof(OnlyX), 0x20);
            Independent = new ZoomScaleType(nameof(Independent), 0x30);
            Same = new ZoomScaleType(nameof(Same), 0x40);
        }

        private ZoomScaleType(string id, byte code) : base(id)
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
        ///     指定された <paramref name="code"/> が <see cref="ZoomScaleType"/> の値として不適切な場合。
        /// </exception>
        public static ZoomScaleType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(ZoomScaleType), "バイト値")
                );
            }
        }

        /// <summary>
        ///     IDからインスタンスを取得する。
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="id"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="id"/> が <see cref="ZoomScaleType"/> の値として不適切な場合。
        /// </exception>
        public static ZoomScaleType FromId(string id)
        {
            ThrowHelper.ValidateArgumentNotNull(id is null, nameof(id));

            try
            {
                return AllItems.First(x => x.Id == id);
            }
            catch
            {
                throw new ArgumentOutOfRangeException(
                    nameof(id),
                    id,
                    ErrorMessage.InappropriateEnumSearchValue(nameof(ZoomScaleType), "ID")
                );
            }
        }

        /// <summary>
        ///     IDからインスタンスを取得する。
        /// </summary>
        /// <remarks>
        ///     指定されたIDの要素が存在しない場合 <see langword="null"/> を返す。
        /// </remarks>
        /// <param name="id">ID</param>
        /// <returns>インスタンス</returns>
        public static ZoomScaleType? FromIdOrDefault(string? id)
        {
            return AllItems.FirstOrDefault(x => x.Id == id);
        }
    }
}

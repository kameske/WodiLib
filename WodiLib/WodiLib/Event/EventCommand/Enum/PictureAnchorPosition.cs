// ========================================
// Project Name : WodiLib
// File Name    : PictureAnchorPosition.cs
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
    ///     ピクチャ表示位置
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class PictureAnchorPosition : TypeSafeEnum<PictureAnchorPosition>
    {
        /// <summary>左上</summary>
        public static readonly PictureAnchorPosition LeftUp;

        /// <summary>中心</summary>
        public static readonly PictureAnchorPosition Center;

        /// <summary>左下</summary>
        public static readonly PictureAnchorPosition LeftDown;

        /// <summary>右上</summary>
        public static readonly PictureAnchorPosition RightUp;

        /// <summary>右下</summary>
        public static readonly PictureAnchorPosition RightDown;

        /// <summary>全ての要素</summary>
        public static IEnumerable<PictureAnchorPosition> AllItems => EnumItems.AllEnums;

        static PictureAnchorPosition()
        {
            LeftUp = new PictureAnchorPosition(
                nameof(LeftUp),
                0x00
            );
            Center = new PictureAnchorPosition(
                nameof(Center),
                0x10
            );
            LeftDown = new PictureAnchorPosition(
                nameof(LeftDown),
                0x20
            );
            RightUp = new PictureAnchorPosition(
                nameof(RightUp),
                0x30
            );
            RightDown = new PictureAnchorPosition(
                nameof(RightDown),
                0x40
            );
        }

        private PictureAnchorPosition(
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
        ///     指定された <paramref name="code"/> が <see cref="PictureAnchorPosition"/> の値として不適切な場合。
        /// </exception>
        public static PictureAnchorPosition FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(PictureAnchorPosition), "バイト値")
                );
            }
        }
    }
}

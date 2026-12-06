// ========================================
// Project Name : WodiLib
// File Name    : MoveType.cs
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
    ///     移動タイプ
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class MoveType : TypeSafeEnum<MoveType>
    {
        /// <summary>動かない</summary>
        public static readonly MoveType Not;

        /// <summary>カスタム</summary>
        public static readonly MoveType Custom;

        /// <summary>ランダム</summary>
        public static readonly MoveType Random;

        /// <summary>プレイヤー接近</summary>
        public static readonly MoveType Nearer;

        /// <summary>全ての要素</summary>
        public static IEnumerable<MoveType> AllItems => EnumItems.AllEnums;

        /// <summary>値</summary>
        public byte Code { get; }

        static MoveType()
        {
            Not = new MoveType("Not", 0x00);
            Custom = new MoveType("Custom", 0x01);
            Random = new MoveType("Random", 0x02);
            Nearer = new MoveType("Nearer", 0x03);
        }

        private MoveType(string id, byte code) : base(id)
        {
            Code = code;
        }

        /// <summary>
        ///     バイト値からインスタンスを取得する。
        /// </summary>
        /// <param name="code">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="code"/> が <see cref="MoveType"/> の値として不適切な場合。
        /// </exception>
        public static MoveType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(MoveType), "バイト値")
                );
            }
        }
    }
}

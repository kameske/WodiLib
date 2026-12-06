// ========================================
// Project Name : WodiLib
// File Name    : MapEffectShakeType.cs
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
    ///     マップエフェクト・揺れ種別
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class MapEffectShakeType : TypeSafeEnum<MapEffectShakeType>
    {
        /// <summary>縦揺れ</summary>
        public static readonly MapEffectShakeType Vertical;

        /// <summary>横揺れ</summary>
        public static readonly MapEffectShakeType Horizontal;

        /// <summary>揺れ停止</summary>
        public static readonly MapEffectShakeType Stop;

        /// <summary>全ての要素</summary>
        public static IEnumerable<MapEffectShakeType> AllItems => EnumItems.AllEnums;

        static MapEffectShakeType()
        {
            Vertical = new MapEffectShakeType(
                nameof(Vertical),
                0x00
            );
            Horizontal = new MapEffectShakeType(
                nameof(Horizontal),
                0x01
            );
            Stop = new MapEffectShakeType(
                nameof(Stop),
                0x02
            );
        }

        private MapEffectShakeType(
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
        ///     指定された <paramref name="code"/> が <see cref="MapEffectShakeType"/> の値として不適切な場合。
        /// </exception>
        public static MapEffectShakeType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(MapEffectShakeType), "バイト値")
                );
            }
        }
    }
}

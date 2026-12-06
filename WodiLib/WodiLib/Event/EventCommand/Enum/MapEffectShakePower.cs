// ========================================
// Project Name : WodiLib
// File Name    : MapEffectShakePower.cs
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
    ///     マップエフェクト・揺れの強さ
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class MapEffectShakePower : TypeSafeEnum<MapEffectShakePower>
    {
        /// <summary>強さ1</summary>
        public static readonly MapEffectShakePower Power1;

        /// <summary>強さ2</summary>
        public static readonly MapEffectShakePower Power2;

        /// <summary>強さ3</summary>
        public static readonly MapEffectShakePower Power3;

        /// <summary>強さ4</summary>
        public static readonly MapEffectShakePower Power4;

        /// <summary>強さ5</summary>
        public static readonly MapEffectShakePower Power5;

        /// <summary>強さ6</summary>
        public static readonly MapEffectShakePower Power6;

        /// <summary>強さ7</summary>
        public static readonly MapEffectShakePower Power7;

        /// <summary>全ての要素</summary>
        public static IEnumerable<MapEffectShakePower> AllItems => EnumItems.AllEnums;

        static MapEffectShakePower()
        {
            Power1 = new MapEffectShakePower(
                nameof(Power1),
                0x00
            );
            Power2 = new MapEffectShakePower(
                nameof(Power2),
                0x01
            );
            Power3 = new MapEffectShakePower(
                nameof(Power3),
                0x02
            );
            Power4 = new MapEffectShakePower(
                nameof(Power4),
                0x03
            );
            Power5 = new MapEffectShakePower(
                nameof(Power5),
                0x04
            );
            Power6 = new MapEffectShakePower(
                nameof(Power6),
                0x05
            );
            Power7 = new MapEffectShakePower(
                nameof(Power7),
                0x06
            );
        }

        private MapEffectShakePower(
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
        ///     指定された <paramref name="code"/> が <see cref="MapEffectShakePower"/> の値として不適切な場合。
        /// </exception>
        public static MapEffectShakePower FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(MapEffectShakePower), "バイト値")
                );
            }
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : MapEffectShakeSpeed.cs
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
    ///     マップエフェクト・揺れの速さ
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class MapEffectShakeSpeed : TypeSafeEnum<MapEffectShakeSpeed>
    {
        /// <summary>速度1</summary>
        public static readonly MapEffectShakeSpeed Speed1;

        /// <summary>速度2</summary>
        public static readonly MapEffectShakeSpeed Speed2;

        /// <summary>速度3</summary>
        public static readonly MapEffectShakeSpeed Speed3;

        /// <summary>速度4</summary>
        public static readonly MapEffectShakeSpeed Speed4;

        /// <summary>速度5</summary>
        public static readonly MapEffectShakeSpeed Speed5;

        /// <summary>速度6</summary>
        public static readonly MapEffectShakeSpeed Speed6;

        /// <summary>速度7</summary>
        public static readonly MapEffectShakeSpeed Speed7;

        /// <summary>全ての要素</summary>
        public static IEnumerable<MapEffectShakeSpeed> AllItems => EnumItems.AllEnums;

        static MapEffectShakeSpeed()
        {
            Speed1 = new MapEffectShakeSpeed(
                nameof(Speed1),
                0x00
            );
            Speed2 = new MapEffectShakeSpeed(
                nameof(Speed2),
                0x10
            );
            Speed3 = new MapEffectShakeSpeed(
                nameof(Speed3),
                0x20
            );
            Speed4 = new MapEffectShakeSpeed(
                nameof(Speed4),
                0x30
            );
            Speed5 = new MapEffectShakeSpeed(
                nameof(Speed5),
                0x40
            );
            Speed6 = new MapEffectShakeSpeed(
                nameof(Speed6),
                0x50
            );
            Speed7 = new MapEffectShakeSpeed(
                nameof(Speed7),
                0x60
            );
        }

        private MapEffectShakeSpeed(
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
        ///     指定された <paramref name="code"/> が <see cref="MapEffectShakeSpeed"/> の値として不適切な場合。
        /// </exception>
        public static MapEffectShakeSpeed FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(MapEffectShakeSpeed), "バイト値")
                );
            }
        }
    }
}

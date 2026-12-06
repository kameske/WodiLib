// ========================================
// Project Name : WodiLib
// File Name    : CharaEffectType.cs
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
    ///     キャラエフェクト種別
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class CharaEffectType : TypeSafeEnum<CharaEffectType>
    {
        /// <summary>フラッシュ</summary>
        public static readonly CharaEffectType Flush;

        /// <summary>シェイク</summary>
        public static readonly CharaEffectType Shake;

        /// <summary>点滅（明滅）</summary>
        public static readonly CharaEffectType Flicker;

        /// <summary>点滅（自動フラッシュ）</summary>
        public static readonly CharaEffectType AutoFlush;

        /// <summary>全ての要素</summary>
        public static IEnumerable<CharaEffectType> AllItems => EnumItems.AllEnums;

        static CharaEffectType()
        {
            Flush = new CharaEffectType(
                nameof(Flush),
                0x00
            );
            Shake = new CharaEffectType(
                nameof(Shake),
                0x10
            );
            Flicker = new CharaEffectType(
                nameof(Flicker),
                0x20
            );
            AutoFlush = new CharaEffectType(
                nameof(AutoFlush),
                0x30
            );
        }

        private CharaEffectType(
            string id,
            byte code
        ) : base(id)
        {
            Code = code;
        }

        /// <summary>値</summary>
        public byte Code { get; }

        /// <summary>
        ///     バイト値から種別インスタンスを取得する。
        /// </summary>
        /// <param name="src">コード値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="src"/> が <see cref="CharaEffectType"/> の値として不適切な場合。
        /// </exception>
        public static CharaEffectType FromByte(byte src)
        {
            try
            {
                return AllItems.First(x => x.Code == src);
            }
            catch
            {
                throw new ArgumentOutOfRangeException(
                    nameof(src),
                    src,
                    ErrorMessage.InappropriateEnumSearchValue(nameof(CharaEffectType), "バイト値")
                );
            }
        }
    }
}

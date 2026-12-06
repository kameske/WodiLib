// ========================================
// Project Name : WodiLib
// File Name    : PictureEffectType.cs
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
    ///     ピクチャエフェクト種別
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class PictureEffectType : TypeSafeEnum<PictureEffectType>
    {
        /// <summary>フラッシュ</summary>
        public static readonly PictureEffectType Flush;

        /// <summary>色調整</summary>
        public static readonly PictureEffectType ColorCorrect;

        /// <summary>描画座標シフト</summary>
        public static readonly PictureEffectType DrawPositionShift;

        /// <summary>シェイク</summary>
        public static readonly PictureEffectType Shake;

        /// <summary>ズーム</summary>
        public static readonly PictureEffectType Zoom;

        /// <summary>点滅（明滅）</summary>
        public static readonly PictureEffectType SwitchFlicker;

        /// <summary>点滅（自動フラッシュ）</summary>
        public static readonly PictureEffectType SwitchAutoFlush;

        /// <summary>自動拡大縮小</summary>
        public static readonly PictureEffectType AutoEnlarge;

        /// <summary>パターン切り替え（1回）</summary>
        public static readonly PictureEffectType AutoPatternSwitchOnce;

        /// <summary>パターン切り替え（ループ）</summary>
        public static readonly PictureEffectType AutoPatternSwitchLoop;

        /// <summary>パターン切り替え（往復）</summary>
        public static readonly PictureEffectType AutoPatternSwitchRoundTrip;

        /// <summary>全ての要素</summary>
        public static IEnumerable<PictureEffectType> AllItems => EnumItems.AllEnums;

        static PictureEffectType()
        {
            Flush = new PictureEffectType(
                nameof(Flush),
                0x00
            );
            ColorCorrect = new PictureEffectType(
                nameof(ColorCorrect),
                0x10
            );
            DrawPositionShift = new PictureEffectType(
                nameof(DrawPositionShift),
                0x20
            );
            Shake = new PictureEffectType(
                nameof(Shake),
                0x30
            );
            Zoom = new PictureEffectType(
                nameof(Zoom),
                0x40
            );
            SwitchFlicker = new PictureEffectType(
                nameof(SwitchFlicker),
                0x50
            );
            SwitchAutoFlush = new PictureEffectType(
                nameof(SwitchAutoFlush),
                0x60
            );
            AutoEnlarge = new PictureEffectType(
                nameof(AutoEnlarge),
                0x70
            );
            AutoPatternSwitchOnce = new PictureEffectType(
                nameof(AutoPatternSwitchOnce),
                0x80
            );
            AutoPatternSwitchLoop = new PictureEffectType(
                nameof(AutoPatternSwitchLoop),
                0x90
            );
            AutoPatternSwitchRoundTrip = new PictureEffectType(
                nameof(AutoPatternSwitchRoundTrip),
                0xA0
            );
        }

        private PictureEffectType(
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
        ///     指定された <paramref name="code"/> が <see cref="PictureEffectType"/> の値として不適切な場合。
        /// </exception>
        public static PictureEffectType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(PictureEffectType), "バイト値")
                );
            }
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : KeyInputMouseTarget.cs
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
    ///     キー入力（マウス）取得対象
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class KeyInputMouseTarget : TypeSafeEnum<KeyInputMouseTarget>
    {
        /// <summary>クリック状態</summary>
        public static readonly KeyInputMouseTarget ClickState;

        /// <summary>マウスX座標</summary>
        public static readonly KeyInputMouseTarget MouseXPosition;

        /// <summary>マウスY座標</summary>
        public static readonly KeyInputMouseTarget MouseYPosition;

        /// <summary>ホイール回転量</summary>
        public static readonly KeyInputMouseTarget WheelDelta;

        /// <summary>全ての要素</summary>
        public static IEnumerable<KeyInputMouseTarget> AllItems => EnumItems.AllEnums;

        static KeyInputMouseTarget()
        {
            ClickState = new KeyInputMouseTarget(
                nameof(ClickState),
                0x00
            );
            MouseXPosition = new KeyInputMouseTarget(
                nameof(MouseXPosition),
                0x01
            );
            MouseYPosition = new KeyInputMouseTarget(
                nameof(MouseYPosition),
                0x02
            );
            WheelDelta = new KeyInputMouseTarget(
                nameof(WheelDelta),
                0x03
            );
        }

        private KeyInputMouseTarget(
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
        ///     指定された <paramref name="code"/> が <see cref="KeyInputMouseTarget"/> の値として不適切な場合。
        /// </exception>
        public static KeyInputMouseTarget FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(KeyInputMouseTarget), "バイト値")
                );
            }
        }
    }
}

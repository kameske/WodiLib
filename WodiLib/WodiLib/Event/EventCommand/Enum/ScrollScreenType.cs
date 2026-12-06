// ========================================
// Project Name : WodiLib
// File Name    : ScrollScreenType.cs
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
    ///     画面スクロール種別
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class ScrollScreenType : TypeSafeEnum<ScrollScreenType>
    {
        /// <summary>画面移動</summary>
        public static readonly ScrollScreenType MoveScreen;

        /// <summary>主人公に戻す</summary>
        public static readonly ScrollScreenType BackToHero;

        /// <summary>スクロールロック</summary>
        public static readonly ScrollScreenType LockScroll;

        /// <summary>スクロールロック解除</summary>
        public static readonly ScrollScreenType UnlockScroll;

        /// <summary>全ての要素</summary>
        public static IEnumerable<ScrollScreenType> AllItems => EnumItems.AllEnums;

        static ScrollScreenType()
        {
            MoveScreen = new ScrollScreenType(
                nameof(MoveScreen),
                0x00,
                false,
                true
            );
            BackToHero = new ScrollScreenType(
                nameof(BackToHero),
                0x01,
                false,
                false
            );
            LockScroll = new ScrollScreenType(
                nameof(LockScroll),
                0x02,
                true,
                false
            );
            UnlockScroll = new ScrollScreenType(
                nameof(UnlockScroll),
                0x03,
                true,
                false
            );
        }

        private ScrollScreenType(
            string id,
            byte code,
            bool isLockType,
            bool isMoveType
        ) : base(id)
        {
            Code = code;
            IsLockType = isLockType;
            IsMoveType = isMoveType;
        }

        /// <summary>値</summary>
        public byte Code { get; }

        /// <summary>スクロール固定タイプフラグ</summary>
        public bool IsLockType { get; }

        /// <summary>スクロール移動タイプフラグ</summary>
        public bool IsMoveType { get; }

        /// <summary>
        ///     バイト値からインスタンスを取得する。
        /// </summary>
        /// <param name="code">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="code"/> が <see cref="ScrollScreenType"/> の値として不適切な場合。
        /// </exception>
        public static ScrollScreenType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(ScrollScreenType), "バイト値")
                );
            }
        }
    }
}

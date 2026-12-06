// ========================================
// Project Name : WodiLib
// File Name    : AudioType.cs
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
    ///     音声タイプ
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class AudioType : TypeSafeEnum<AudioType>
    {
        /// <summary>BGM</summary>
        public static readonly AudioType Bgm;

        /// <summary>BGM</summary>
        public static readonly AudioType Bgs;

        /// <summary>BGM</summary>
        public static readonly AudioType Se;

        /// <summary>全ての要素</summary>
        public static IEnumerable<AudioType> AllItems => EnumItems.AllEnums;

        /// <summary>値</summary>
        public byte Code { get; }

        /// <summary>ループフラグ</summary>
        internal bool IsLoop { get; }

        static AudioType()
        {
            Bgm = new AudioType(
                nameof(Bgm),
                0x00,
                true
            );
            Bgs = new AudioType(
                nameof(Bgs),
                0x10,
                true
            );
            Se = new AudioType(
                nameof(Se),
                0x20,
                false
            );
        }

        private AudioType(
            string id,
            byte code,
            bool isLoop
        ) : base(id)
        {
            Code = code;
            IsLoop = isLoop;
        }

        /// <summary>
        ///     バイト値からインスタンスを取得する。
        /// </summary>
        /// <param name="code">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="code"/> が <see cref="AudioType"/> の値として不適切な場合。
        /// </exception>
        public static AudioType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(AudioType), "バイト値")
                );
            }
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : AudioSpecification.cs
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
    ///     サウンド・音声指定方法
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class AudioSpecification : TypeSafeEnum<AudioSpecification>
    {
        /// <summary>ファイル名指定</summary>
        public static readonly AudioSpecification FileName;

        /// <summary>SDB直接指定</summary>
        public static readonly AudioSpecification SdbDirect;

        /// <summary>SDB変数指定</summary>
        public static readonly AudioSpecification SdbRefer;

        /// <summary>値</summary>
        public byte Code { get; }

        /// <summary>全ての要素</summary>
        public static IEnumerable<AudioSpecification> AllItems => EnumItems.AllEnums;

        static AudioSpecification()
        {
            FileName = new AudioSpecification(nameof(FileName), 0x02);
            SdbDirect = new AudioSpecification(nameof(SdbDirect), 0x00);
            SdbRefer = new AudioSpecification(nameof(SdbRefer), 0x01);
        }

        private AudioSpecification(string id, byte code) : base(id)
        {
            Code = code;
        }

        /// <summary>
        ///     バイト値からインスタンスを取得する。
        /// </summary>
        /// <param name="code">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="code"/> が <see cref="AudioSpecification"/> の値として不適切な場合。
        /// </exception>
        public static AudioSpecification FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(AudioSpecification), "バイト値")
                );
            }
        }
    }
}

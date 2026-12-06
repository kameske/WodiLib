// ========================================
// Project Name : WodiLib
// File Name    : StringConditionalOperator.cs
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
    ///     条件（文字列）条件演算子
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class StringConditionalOperator : TypeSafeEnum<StringConditionalOperator>
    {
        /// <summary>同じ</summary>
        public static readonly StringConditionalOperator Equal;

        /// <summary>以外</summary>
        public static readonly StringConditionalOperator Not;

        /// <summary>を含む</summary>
        public static readonly StringConditionalOperator Exists;

        /// <summary>が先頭にある</summary>
        public static readonly StringConditionalOperator StartWith;

        /// <summary>全ての要素</summary>
        public static IEnumerable<StringConditionalOperator> AllItems => EnumItems.AllEnums;

        static StringConditionalOperator()
        {
            Equal = new StringConditionalOperator(
                nameof(Equal),
                0x00
            );
            Not = new StringConditionalOperator(
                nameof(Not),
                0x10
            );
            Exists = new StringConditionalOperator(
                nameof(Exists),
                0x20
            );
            StartWith = new StringConditionalOperator(
                nameof(StartWith),
                0x30
            );
        }

        private StringConditionalOperator(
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
        /// <param name="src">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="src"/> が <see cref="StringConditionalOperator"/> の値として不適切な場合。
        /// </exception>
        public static StringConditionalOperator FromByte(byte src)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(StringConditionalOperator), "バイト値")
                );
            }
        }
    }
}

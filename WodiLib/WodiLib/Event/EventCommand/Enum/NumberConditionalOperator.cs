// ========================================
// Project Name : WodiLib
// File Name    : NumberConditionalOperator.cs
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
    ///     条件（変数） 条件演算子
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class NumberConditionalOperator : TypeSafeEnum<NumberConditionalOperator>
    {
        /// <summary>より大きい</summary>
        public static readonly NumberConditionalOperator Above;

        /// <summary>以上</summary>
        public static readonly NumberConditionalOperator Greater;

        /// <summary>同じ</summary>
        public static readonly NumberConditionalOperator Equal;

        /// <summary>以下</summary>
        public static readonly NumberConditionalOperator Less;

        /// <summary>未満</summary>
        public static readonly NumberConditionalOperator Below;

        /// <summary>以外</summary>
        public static readonly NumberConditionalOperator Not;

        /// <summary>ビットを満たす</summary>
        public static readonly NumberConditionalOperator BitAnd;

        /// <summary>全ての要素</summary>
        public static IEnumerable<NumberConditionalOperator> AllItems => EnumItems.AllEnums;

        static NumberConditionalOperator()
        {
            Above = new NumberConditionalOperator(
                nameof(Above),
                0x00
            );
            Greater = new NumberConditionalOperator(
                nameof(Greater),
                0x01
            );
            Equal = new NumberConditionalOperator(
                nameof(Equal),
                0x02
            );
            Less = new NumberConditionalOperator(
                nameof(Less),
                0x03
            );
            Below = new NumberConditionalOperator(
                nameof(Below),
                0x04
            );
            Not = new NumberConditionalOperator(
                nameof(Not),
                0x05
            );
            BitAnd = new NumberConditionalOperator(
                nameof(BitAnd),
                0x06
            );
        }

        private NumberConditionalOperator(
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
        ///     指定された <paramref name="src"/> が <see cref="NumberConditionalOperator"/> の値として不適切な場合。
        /// </exception>
        public static NumberConditionalOperator FromByte(byte src)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(NumberConditionalOperator), "バイト値")
                );
            }
        }
    }
}

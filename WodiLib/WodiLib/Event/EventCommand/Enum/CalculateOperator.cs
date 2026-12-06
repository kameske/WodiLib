// ========================================
// Project Name : WodiLib
// File Name    : CalculateOperator.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================


using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using WodiLib.SourceGenerator.JsonConverter.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     計算演算子
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class CalculateOperator : TypeSafeEnum<CalculateOperator>
    {
        /// <summary>+</summary>
        public static readonly CalculateOperator Addition;

        /// <summary>-</summary>
        public static readonly CalculateOperator Subtraction;

        /// <summary>*</summary>
        public static readonly CalculateOperator Multiplication;

        /// <summary>/</summary>
        public static readonly CalculateOperator Division;

        /// <summary>%</summary>
        public static readonly CalculateOperator Modulo;

        /// <summary>ビット積</summary>
        public static readonly CalculateOperator BitAnd;

        /// <summary>～</summary>
        public static readonly CalculateOperator Between;

        /// <summary>角度</summary>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public static readonly CalculateOperator Angle;

        /// <summary>全ての要素</summary>
        public static IEnumerable<CalculateOperator> AllItems => EnumItems.AllEnums;

        /// <summary>値</summary>
        public byte Code { get; }

        static CalculateOperator()
        {
            Addition = new CalculateOperator(
                nameof(Addition),
                0x00
            );
            Subtraction = new CalculateOperator(
                nameof(Subtraction),
                0x10
            );
            Multiplication = new CalculateOperator(
                nameof(Multiplication),
                0x20
            );
            Division = new CalculateOperator(
                nameof(Division),
                0x30
            );
            Modulo = new CalculateOperator(
                nameof(Modulo),
                0x40
            );
            BitAnd = new CalculateOperator(
                nameof(BitAnd),
                0x50
            );
            Between = new CalculateOperator(
                nameof(Between),
                0x60
            );
            Angle = new CalculateOperator(
                nameof(Angle),
                0xF0
            );
        }

        private CalculateOperator(
            string id,
            byte code
        ) : base(id)
        {
            Code = code;
        }

        /// <summary>
        ///     バイト値からインスタンスを取得する。
        /// </summary>
        /// <param name="code">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="code"/> が <see cref="CalculateOperator"/> の値として不適切な場合。
        /// </exception>
        public static CalculateOperator FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(CalculateOperator), "バイト値")
                );
            }
        }
    }
}

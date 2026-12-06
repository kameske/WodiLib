// ========================================
// Project Name : WodiLib
// File Name    : CsvIOMode.cs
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
    ///     CSV読み書きモード
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class CsvIOMode : TypeSafeEnum<CsvIOMode>
    {
        /// <summary>読み込み</summary>
        public static readonly CsvIOMode Input;

        /// <summary>書き出し</summary>
        public static readonly CsvIOMode Output;

        /// <summary>全ての要素</summary>
        public static IEnumerable<CsvIOMode> AllItems => EnumItems.AllEnums;

        static CsvIOMode()
        {
            Input = new CsvIOMode(nameof(Input), 0x00);
            Output = new CsvIOMode(nameof(Output), 0x10);
        }

        private CsvIOMode(string id, byte code) : base(id)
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
        ///     指定された <paramref name="code"/> が <see cref="CsvIOMode"/> の値として不適切な場合。
        /// </exception>
        public static CsvIOMode FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(CsvIOMode), "バイト値")
                );
            }
        }
    }
}

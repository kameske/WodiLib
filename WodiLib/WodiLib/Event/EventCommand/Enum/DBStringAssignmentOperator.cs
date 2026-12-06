// ========================================
// Project Name : WodiLib
// File Name    : DBStringAssignmentOperator.cs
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
    ///     DB文字列代入演算子
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class DBStringAssignmentOperator : TypeSafeEnum<DBStringAssignmentOperator>
    {
        /// <summary>=</summary>
        public static readonly DBStringAssignmentOperator Assign;

        /// <summary>+=</summary>
        public static readonly DBStringAssignmentOperator Addition;

        /// <summary>全ての要素</summary>
        public static IEnumerable<DBStringAssignmentOperator> AllItems => EnumItems.AllEnums;

        static DBStringAssignmentOperator()
        {
            Assign = new DBStringAssignmentOperator(
                nameof(Assign),
                0x02
            );
            Addition = new DBStringAssignmentOperator(
                nameof(Addition),
                0x12
            );
        }

        private DBStringAssignmentOperator(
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
        ///     指定された <paramref name="code"/> が <see cref="DBStringAssignmentOperator"/> の値として不適切な場合。
        /// </exception>
        public static DBStringAssignmentOperator FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(DBStringAssignmentOperator), "バイト値")
                );
            }
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : StandardKeyInputControlType.cs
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
    ///     基本キー入力制御タイプ
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class StandardKeyInputControlType : TypeSafeEnum<StandardKeyInputControlType>
    {
        /// <summary>移動○ / キー入力○</summary>
        public static readonly StandardKeyInputControlType OkMoveOkInput;

        /// <summary>移動× / キー入力○</summary>
        public static readonly StandardKeyInputControlType NgMoveOkInput;

        /// <summary>移動× / キー入力×</summary>
        public static readonly StandardKeyInputControlType NgMoveNgInput;

        /// <summary>全ての要素</summary>
        public static IEnumerable<StandardKeyInputControlType> AllItems => EnumItems.AllEnums;

        static StandardKeyInputControlType()
        {
            OkMoveOkInput = new StandardKeyInputControlType(
                nameof(OkMoveOkInput),
                0x00
            );
            NgMoveOkInput = new StandardKeyInputControlType(
                nameof(NgMoveOkInput),
                0x01
            );
            NgMoveNgInput = new StandardKeyInputControlType(
                nameof(NgMoveNgInput),
                0x02
            );
        }

        private StandardKeyInputControlType(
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
        ///     指定された <paramref name="src"/> が <see cref="StandardKeyInputControlType"/> の値として不適切な場合。
        /// </exception>
        public static StandardKeyInputControlType FromByte(byte src)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(StandardKeyInputControlType), "バイト値")
                );
            }
        }
    }
}

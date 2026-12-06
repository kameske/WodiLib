// ========================================
// Project Name : WodiLib
// File Name    : DeviceKeyInputControlType.cs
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
    ///     キー入力コントロール
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class DeviceKeyInputControlType : TypeSafeEnum<DeviceKeyInputControlType>
    {
        /// <summary>許可する</summary>
        public static readonly DeviceKeyInputControlType Allow;

        /// <summary>禁止する</summary>
        public static readonly DeviceKeyInputControlType Deny;

        /// <summary>全ての要素</summary>
        public static IEnumerable<DeviceKeyInputControlType> AllItems => EnumItems.AllEnums;

        static DeviceKeyInputControlType()
        {
            Allow = new DeviceKeyInputControlType(
                nameof(Allow),
                0x00
            );
            Deny = new DeviceKeyInputControlType(
                nameof(Deny),
                0x01
            );
        }

        private DeviceKeyInputControlType(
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
        ///     指定された <paramref name="code"/> が <see cref="DeviceKeyInputControlType"/> の値として不適切な場合。
        /// </exception>
        public static DeviceKeyInputControlType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(DeviceKeyInputControlType), "バイト値")
                );
            }
        }
    }
}

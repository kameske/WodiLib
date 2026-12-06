// ========================================
// Project Name : WodiLib
// File Name    : DeviceInputControlType.cs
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
    ///     キー入力・入力制御タイプ
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class DeviceInputControlType : TypeSafeEnum<DeviceInputControlType>
    {
        /// <summary>キーボード指定キー</summary>
        public static readonly DeviceInputControlType KeyboardKey;

        /// <summary>マウス全部</summary>
        public static readonly DeviceInputControlType AllMouseInput;

        /// <summary>パッド全部</summary>
        public static readonly DeviceInputControlType AllPadInput;

        /// <summary>すべてのデバイス</summary>
        public static readonly DeviceInputControlType AllDevices;

        /// <summary>全ての要素</summary>
        public static IEnumerable<DeviceInputControlType> AllItems => EnumItems.AllEnums;

        static DeviceInputControlType()
        {
            KeyboardKey = new DeviceInputControlType(
                nameof(KeyboardKey),
                0x00
            );
            AllMouseInput = new DeviceInputControlType(
                nameof(AllMouseInput),
                0x01
            );
            AllPadInput = new DeviceInputControlType(
                nameof(AllPadInput),
                0x02
            );
            AllDevices = new DeviceInputControlType(
                nameof(AllDevices),
                0x03
            );
        }

        private DeviceInputControlType(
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
        ///     指定された <paramref name="code"/> が <see cref="DeviceInputControlType"/> の値として不適切な場合。
        /// </exception>
        public static DeviceInputControlType FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(DeviceInputControlType), "バイト値")
                );
            }
        }
    }
}

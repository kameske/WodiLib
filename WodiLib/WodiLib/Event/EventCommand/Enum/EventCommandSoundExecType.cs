// ========================================
// Project Name : WodiLib
// File Name    : EventCommandSoundExecType.cs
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
    public partial class EventCommandSoundExecType : TypeSafeEnum<EventCommandSoundExecType>
    {
        /// <summary>通常再生</summary>
        public static readonly EventCommandSoundExecType PlayBack;

        /// <summary>先読み</summary>
        public static readonly EventCommandSoundExecType Preload;

        /// <summary>手動開放</summary>
        public static readonly EventCommandSoundExecType ReleaseManual;

        /// <summary>全開放</summary>
        public static readonly EventCommandSoundExecType ReleaseAll;

        /// <summary>全ての要素</summary>
        public static IEnumerable<EventCommandSoundExecType> AllItems => EnumItems.AllEnums;

        /// <summary>値</summary>
        public int Code { get; }

        static EventCommandSoundExecType()
        {
            PlayBack = new EventCommandSoundExecType(
                nameof(PlayBack),
                0
            );
            Preload = new EventCommandSoundExecType(
                nameof(Preload),
                1
            );
            ReleaseManual = new EventCommandSoundExecType(
                nameof(ReleaseManual),
                2
            );
            ReleaseAll = new EventCommandSoundExecType(
                nameof(ReleaseAll),
                3
            );
        }

        private EventCommandSoundExecType(
            string id,
            byte code
        ) : base(id)
        {
            Code = code;
        }

        /// <summary>
        ///     コード値からインスタンスを取得する。
        /// </summary>
        /// <param name="code">バイト値</param>
        /// <returns>インスタンス</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     指定された <paramref name="code"/> が <see cref="EventCommandSoundExecType"/> の値として不適切な場合。
        /// </exception>
        public static EventCommandSoundExecType FromCode(int code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(EventCommandSoundExecType), "コード値")
                );
            }
        }
    }
}

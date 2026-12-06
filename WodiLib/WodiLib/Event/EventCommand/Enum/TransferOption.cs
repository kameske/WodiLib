// ========================================
// Project Name : WodiLib
// File Name    : TransferOption.cs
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
    ///     トランジションオプション
    /// </summary>
    [TypeSafeEnumJsonConvert]
    public partial class TransferOption : TypeSafeEnum<TransferOption>
    {
        /// <summary>トランジションなし</summary>
        public static readonly TransferOption NoTransition;

        /// <summary>トランジションを行う（暗転なし）</summary>
        public static readonly TransferOption TransitionNoFade;

        /// <summary>トランジションを行う（暗転あり）</summary>
        public static readonly TransferOption NoTransitionFade;

        /// <summary>全ての要素</summary>
        public static IEnumerable<TransferOption> AllItems => EnumItems.AllEnums;

        static TransferOption()
        {
            NoTransition = new TransferOption(
                nameof(NoTransition),
                0x00
            );
            TransitionNoFade = new TransferOption(
                nameof(TransitionNoFade),
                0x10
            );
            NoTransitionFade = new TransferOption(
                nameof(NoTransitionFade),
                0x20
            );
        }

        private TransferOption(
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
        ///     指定された <paramref name="code"/> が <see cref="TransferOption"/> の値として不適切な場合。
        /// </exception>
        public static TransferOption FromByte(byte code)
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
                    ErrorMessage.InappropriateEnumSearchValue(nameof(TransferOption), "バイト値")
                );
            }
        }
    }
}

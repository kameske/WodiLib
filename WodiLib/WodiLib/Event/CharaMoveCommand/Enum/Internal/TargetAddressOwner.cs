// ========================================
// Project Name : WodiLib
// File Name    : TargetAddressOwner.cs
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
    ///     キャラ動作指定コマンド保有クラス種別
    /// </summary>
    [TypeSafeEnumJsonConvert]
    internal partial class TargetAddressOwner : TypeSafeEnum<TargetAddressOwner>
    {
        /// <summary>マップイベント</summary>
        internal static readonly TargetAddressOwner MapEvent;

        /// <summary>コモンイベント</summary>
        internal static readonly TargetAddressOwner CommonEvent;

        /// <summary>全ての要素</summary>
        public static IEnumerable<TargetAddressOwner> AllItems => EnumItems.AllEnums;

        static TargetAddressOwner()
        {
            MapEvent = new TargetAddressOwner(nameof(MapEvent));
            CommonEvent = new TargetAddressOwner(nameof(CommonEvent));
        }

        private TargetAddressOwner(string id) : base(id)
        {
        }

        /// <exception cref="ArgumentNullException">
        ///     <paramref name="id"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="id"/> が不適切な場合。
        /// </exception>
        internal static TargetAddressOwner FromId(string id)
        {
            ThrowHelper.ValidateArgumentNotNull(id is null, nameof(id));

            try
            {
                return AllItems.First(x => x.Id.Equals(id));
            }
            catch
            {
                throw new ArgumentOutOfRangeException(
                    nameof(id),
                    id,
                    ErrorMessage.InappropriateEnumSearchValue(nameof(TargetAddressOwner), "ID")
                );
            }
        }
    }
}

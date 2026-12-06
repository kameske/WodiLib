// ========================================
// Project Name : WodiLib
// File Name    : EventCommandBinarySerializer.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using System.Linq;
using WodiLib.Event;
using WodiLib.Sys;

namespace WodiLib.IO
{
    /// <summary>
    ///     <see cref="EventCommand"/> をバイナリ配列に変換するための処理定義クラス
    /// </summary>
    internal static class EventCommandBinarySerializer
    {
        /// <summary>動作指定なしフラグ値</summary>
        private const byte FlgNotHasActionEntry = 0x00;

        /// <summary>動作指定ありフラグ値</summary>
        private const byte FlgHasActionEntry = 0x01;

        /// <summary>バイナリデータに変換する。</summary>
        /// <param name="src">変換対象</param>
        /// <returns>バイナリデータ</returns>
        public static byte[] Serialize(this IReadOnlyEventCommand src)
        {
            src.OutputVersionWarningLogIfNeed();

            var result = new List<byte>();

            // 数値変数
            result.AddRange(src.MakeNumberVariableBytes());
            // インデントの深さ
            result.AddRange(src.MakeIndentBytes());
            // 文字列変数
            result.AddRange(src.MakeStringVariableBytes());
            // 動作指定コマンド
            result.AddRange(src.MakeActionEntryBytes());

            return result.ToArray();
        }

        private static byte[] MakeNumberVariableBytes(this IReadOnlyEventCommand src)
        {
            var args = src.AllNumberArgs;

            var resultSeed = new List<byte>();

            var argsLengthByte = (byte)args.Count();
            resultSeed.Add(argsLengthByte);

            return args.Select(x => x.ToWoditorIntBytes())
                .Aggregate(
                    resultSeed,
                    (n, elem) =>
                    {
                        n.AddRange(elem);
                        return n;
                    }
                )
                .ToArray();
        }

        private static byte[] MakeIndentBytes(this IReadOnlyEventCommand src)
        {
            return new[] { src.Indent.ToSByte().ToByte() };
        }

        private static byte[] MakeStringVariableBytes(this IReadOnlyEventCommand src)
        {
            var args = src.AllStringArgs.ToList();

            var resultSeed = new List<byte>();

            var argsLengthByte = (byte)args.Count;
            resultSeed.Add(argsLengthByte);

            return args.Select(x => new WoditorString(x).StringByte)
                .Aggregate(
                    resultSeed,
                    (n, elem) =>
                    {
                        n.AddRange(elem);
                        return n;
                    }
                )
                .ToArray();
        }

        private static byte[] MakeActionEntryBytes(this IReadOnlyEventCommand src)
        {
            var result = new List<byte>();
            if (src.TryCastMoveRoute(out var moveRoute))
            {
                // 動作指定を持つコマンド
                result.Add(FlgHasActionEntry);
                result.AddRange(moveRoute.ActionEntry.Serialize());
                return result.ToArray();
            }

            // 動作指定を持たないコマンド
            result.Add(FlgNotHasActionEntry);
            return result.ToArray();
        }
    }
}

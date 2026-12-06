// ========================================
// Project Name : WodiLib
// File Name    : ActionEntryBinarySerializer.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Collections.Generic;
using WodiLib.Event;
using WodiLib.Sys;

namespace WodiLib.IO
{
    /// <summary>
    ///     <see cref="ActionEntry"/> をバイナリ配列に変換するための処理定義クラス
    /// </summary>
    internal static class ActionEntryBinarySerializer
    {
        /// <summary>ヘッダバイト</summary>
        public static readonly byte[] HeaderBytes = { 0x03, 0x03, 0x03, 0x00, 0x03 };

        public static byte[] Serialize(this ReadOnlyActionEntry src)
        {
            var result = new List<byte>();
            // ヘッダ
            result.AddRange(HeaderBytes);
            // イベントフラグ
            result.Add(MakeOptionByte(src));
            // 動作コマンド数
            {
                var length = src.CommandList.Count;
                var lengthBytes = length.ToBytes(Endian.Woditor);
                result.AddRange(lengthBytes);
            }
            // 動作コマンド
            foreach (var command in src.CommandList)
            {
                result.AddRange(command.Serialize());
            }

            return result.ToArray();
        }

        /// <summary>
        ///     オプション用byteを生成する。
        /// </summary>
        /// <returns>バイナリデータ</returns>
        public static byte MakeOptionByte(this ReadOnlyActionEntry src)
        {
            byte result = 0x00;
            // 動作完了までウェイト
            if (src.IsWaitForComplete) result += ActionEntry.FlgWaitForCompleteOn;
            // 動作を繰り返す
            if (src.IsRepeatAction) result += ActionEntry.FlgRepeatAction;
            // 移動できない場合は飛ばす
            if (src.IsSkipIfCannotMove) result += ActionEntry.FlgSkipIfCannotMove;
            return result;
        }

        /// <summary>
        ///     移動ルート用byte配列を生成する。
        /// </summary>
        /// <returns>バイナリデータ</returns>
        public static byte[] MakeMoveRouteByte(this ReadOnlyActionEntry src)
        {
            var result = new List<byte>();
            foreach (var command in src.CommandList)
            {
                result.AddRange(command.Serialize());
            }

            return result.ToArray();
        }
    }
}

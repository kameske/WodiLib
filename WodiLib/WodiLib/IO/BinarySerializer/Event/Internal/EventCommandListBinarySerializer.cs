// ========================================
// Project Name : WodiLib
// File Name    : EventCommandListBinarySerializer.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Collections.Generic;
using System.Linq;
using WodiLib.Event;
using WodiLib.Sys;

namespace WodiLib.IO
{
    /// <summary>
    ///     <see cref="EventCommandList"/> をバイナリ配列に変換するための処理定義クラス
    /// </summary>
    internal static class EventCommandListBinarySerializer
    {
        /// <summary>イベントコマンド終端</summary>
        private static readonly byte[] EndEventCommand = { 0x03, 0x00, 0x00, 0x00 };

        /// <summary>
        ///     バイナリ変換する。
        /// </summary>
        /// <returns>バイナリデータ</returns>
        public static byte[] Serialize(this EventCommandList src)
        {
            if (!ValidateLastCommand(src))
            {
                throw new InvalidOperationException(
                    "コマンド末尾は「空白行」で、インデントが 0 である必要があります。"
                );
            }

            var result = new List<byte>();

            // イベント行数
            result.AddRange(src.Count.ToWoditorIntBytes());

            // イベントコマンド
            foreach (var command in src)
            {
                result.AddRange(command.Serialize());
            }

            // イベントコマンド終端
            result.AddRange(EndEventCommand);

            return result.ToArray();
        }


        /// <summary>
        ///     コマンド末尾の適正チェック
        /// </summary>
        /// <param name="src">コマンドリスト</param>
        /// <returns>
        ///     コマンド末尾が「空白行（Blankクラス）」ではない場合、
        ///     またはインデントが 0 ではない場合、<see langword="false"/>
        /// </returns>
        private static bool ValidateLastCommand(EventCommandList src)
        {
            var lastCommand = src.Last();
            if (lastCommand.TryCastBlank(out _))
            {
                return false;
            }

            if (lastCommand.Indent != 0)
            {
                return false;
            }

            return true;
        }
    }
}

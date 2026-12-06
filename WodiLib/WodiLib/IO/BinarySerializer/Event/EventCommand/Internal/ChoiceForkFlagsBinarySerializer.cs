// ========================================
// Project Name : WodiLib
// File Name    : ChoiceForkFlagsBinarySerializer.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.Event;

namespace WodiLib.IO
{
    /// <summary>
    ///     <see cref="ChoiceForkFlags"/> をバイナリ配列に変換するための処理定義クラス
    /// </summary>
    internal static class ChoiceForkFlagsBinarySerializer
    {
        /// <summary>強制中断フラグ</summary>
        private const byte StopForceFlag = 0x04;

        /// <summary>左キー分岐フラグ</summary>
        private const byte ForkLeftKeyFlag = 0x01;

        /// <summary>右キー分岐フラグ</summary>
        private const byte ForkRightKeyFlag = 0x02;

        public static byte Serialize(this IChoiceForkFlagsSettings src)
        {
            byte result = 0x00;
            if (src.IsStopForce) result += StopForceFlag;
            if (src.IsForkLeftKey) result += ForkLeftKeyFlag;
            if (src.IsForkRightKey) result += ForkRightKeyFlag;
            return result;
        }

        public static IChoiceForkFlagsSettings Deserialize(this byte src)
        {
            return new ChoiceForkFlagsSettings
            {
                IsStopForce = (src & StopForceFlag) != 0,
                IsForkLeftKey = (src & ForkLeftKeyFlag) != 0,
                IsForkRightKey = (src & ForkRightKeyFlag) != 0,
            };
        }
    }
}

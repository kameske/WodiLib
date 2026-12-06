// ========================================
// Project Name : WodiLib
// File Name    : ControlStandardKeySetBinarySerializer.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.Event;

namespace WodiLib.IO
{
    /// <summary>
    ///     <see cref="ControlStandardKeySet"/> をバイナリ配列に変換するための処理定義クラス
    /// </summary>
    internal static class ControlStandardKeySetBinarySerializer
    {
        public static IControlStandardKeySetSettings Deserialize(byte src)
        {
            return new ControlStandardKeySet(src);
        }

        public static IControlStandardKeySetSettings Deserialize(byte? src)
        {
            return src is not null
                ? Deserialize(src.Value)
                : new ControlStandardKeySetSettings();
        }
    }
}

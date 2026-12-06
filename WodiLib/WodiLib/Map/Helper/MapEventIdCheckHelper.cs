// ========================================
// Project Name : WodiLib
// File Name    : MapEventIdCheckHelper.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

namespace WodiLib.Map
{
    /// <summary>
    ///     <see cref="MapEventId"/> クラスの判定ヘルパー
    /// </summary>
    internal static class MapEventIdCheckHelper
    {
        public static bool IsMapEventId(int src)
        {
            return MapEventId.MinValue <= src && src <= MapEventId.MaxValue;
        }
    }
}

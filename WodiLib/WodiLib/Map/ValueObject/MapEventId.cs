// ========================================
// Project Name : WodiLib
// File Name    : MapEventId.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.Sys;

namespace WodiLib.Map
{
    /// <summary>
    ///     [Range(-1, 9999)] マップイベントID
    /// </summary>
    [CommonIntValueObject(MinValue = -1, MaxValue = 9999)]
    public partial record MapEventId
    {
        /// <summary>デフォルト値</summary>
        public static readonly MapEventId Default = new();

        /// <summary>"このマップイベントID"を示すインスタンス</summary>
        public static MapEventId ThisMapEvent = new(-1);

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public MapEventId() : this(0)
        {
        }
    }
}

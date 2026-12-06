// ========================================
// Project Name : WodiLib
// File Name    : MapChipConfigIntConverter.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

namespace WodiLib.Event
{
    /// <summary>
    ///     <see cref="MapChipConfig"/> と int を変換するための処理定義クラス
    /// </summary>
    internal static class MapChipConfigIntConverter
    {
        private const int NoDownFlg = 1;
        private const int NoLeftFlg = 2;
        private const int NoRightFlg = 4;
        private const int NoUpFlg = 8;
        private const int AboveHeroFlg = 16;
        private const int HalfTransFlg = 64;
        private const int MatchLowerLayerFlg = 512;
        private const int CounterFlg = 128;

        public static int ToInt(this MapChipConfig src)
        {
            var result = 0;
            if (src.IsNoDown) result += NoDownFlg;
            if (src.IsNoLeft) result += NoLeftFlg;
            if (src.IsNoRight) result += NoRightFlg;
            if (src.IsNoUp) result += NoUpFlg;
            if (src.IsAboveHero) result += AboveHeroFlg;
            if (src.IsHalfTrans) result += HalfTransFlg;
            if (src.IsMatchLowerLayer) result += MatchLowerLayerFlg;
            if (src.IsCounter) result += CounterFlg;
            return result;
        }

        public static int ToInt(this ChangeMapChipConfigSettings src)
        {
            var result = 0;
            if (src.IsNoDown) result += NoDownFlg;
            if (src.IsNoLeft) result += NoLeftFlg;
            if (src.IsNoRight) result += NoRightFlg;
            if (src.IsNoUp) result += NoUpFlg;
            if (src.IsAboveHero) result += AboveHeroFlg;
            if (src.IsHalfTrans) result += HalfTransFlg;
            if (src.IsMatchLowerLayer) result += MatchLowerLayerFlg;
            if (src.IsCounter) result += CounterFlg;
            return result;
        }

        public static IMapChipConfigSettings ToMapChipConfigSettings(int? value)
            => ToMapChipConfigSettings(value ?? 0);

        public static IMapChipConfigSettings ToMapChipConfigSettings(int value)
        {
            return new MapChipConfigSettings
            {
                IsNoDown = (value & NoDownFlg) != 0,
                IsNoLeft = (value & NoLeftFlg) != 0,
                IsNoRight = (value & NoRightFlg) != 0,
                IsNoUp = (value & NoUpFlg) != 0,
                IsAboveHero = (value & AboveHeroFlg) != 0,
                IsHalfTrans = (value & HalfTransFlg) != 0,
                IsMatchLowerLayer = (value & MatchLowerLayerFlg) != 0,
                IsCounter = (value & CounterFlg) != 0,
            };
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : MapChipConfig.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal partial record MapChipConfigSettings
    {
        #region Constants

        #region private

        private const int NoDownFlg = 1;
        private const int NoLeftFlg = 2;
        private const int NoRightFlg = 4;
        private const int NoUpFlg = 8;
        private const int AboveHeroFlg = 16;
        private const int HalfTransFlg = 64;
        private const int MatchLowerLayerFlg = 512;
        private const int CounterFlg = 128;

        #endregion

        #endregion

        public MapChipConfigSettings(int? flags = null)
        {
            if (!flags.HasValue) return;
            var tmpFlags = flags;
            IsNoDown = (tmpFlags & NoDownFlg) != 0;
            IsNoLeft = (tmpFlags & NoLeftFlg) != 0;
            IsNoRight = (tmpFlags & NoRightFlg) != 0;
            IsNoUp = (tmpFlags & NoUpFlg) != 0;
            IsAboveHero = (tmpFlags & AboveHeroFlg) != 0;
            IsHalfTrans = (tmpFlags & HalfTransFlg) != 0;
            IsMatchLowerLayer = (tmpFlags & MatchLowerLayerFlg) != 0;
            IsCounter = (tmpFlags & CounterFlg) != 0;
        }
    }

    [Model(Description = "マップチップ通行設定")]
    internal partial class MapChipConfig
    {
        #region Properties

        #region public

        /// <summary>↑不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoUp
        {
            [Pure] get => isNoUp;
            set => SetField(ref isNoUp, value);
        }

        /// <summary>←不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoLeft
        {
            [Pure] get => isNoLeft;
            set => SetField(ref isNoLeft, value);
        }

        /// <summary>→不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoRight
        {
            [Pure] get => isNoRight;
            set => SetField(ref isNoRight, value);
        }

        /// <summary>↓不能</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNoDown
        {
            [Pure] get => isNoDown;
            set => SetField(ref isNoDown, value);
        }

        /// <summary>主人公の上</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsAboveHero
        {
            [Pure] get => isAboveHero;
            set => SetField(ref isAboveHero, value);
        }

        /// <summary>下半身透過</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsHalfTrans
        {
            [Pure] get => isHalfTrans;
            set => SetField(ref isHalfTrans, value);
        }

        /// <summary>下レイヤー依存</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsMatchLowerLayer
        {
            [Pure] get => isMatchLowerLayer;
            set => SetField(ref isMatchLowerLayer, value);
        }

        /// <summary>カウンター</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsCounter
        {
            [Pure] get => isCounter;
            set => SetField(ref isCounter, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private bool isNoUp;
        private bool isNoLeft;
        private bool isNoRight;
        private bool isNoDown;
        private bool isAboveHero;
        private bool isHalfTrans;
        private bool isMatchLowerLayer;
        private bool isCounter;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        public MapChipConfig(IMapChipConfigSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            IsNoDown = settings.IsNoDown;
            IsNoLeft = settings.IsNoLeft;
            IsNoRight = settings.IsNoRight;
            IsNoUp = settings.IsNoUp;
            IsAboveHero = settings.IsAboveHero;
            IsHalfTrans = settings.IsHalfTrans;
            IsMatchLowerLayer = settings.IsMatchLowerLayer;
            IsCounter = settings.IsCounter;
        }

        #endregion

        #region Convenience

        public MapChipConfig() : this(new MapChipConfigSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        public void Reset(IMapChipConfigSettings src)
        {
            IsNoUp = src.IsNoUp;
            IsNoLeft = src.IsNoLeft;
            IsNoRight = src.IsNoRight;
            IsNoDown = src.IsNoDown;
            IsAboveHero = src.IsAboveHero;
            IsHalfTrans = src.IsHalfTrans;
            IsMatchLowerLayer = src.IsMatchLowerLayer;
            IsCounter = src.IsCounter;
        }

        public bool ItemEquals(IMapChipConfigSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return IsNoUp == other.IsNoUp
                   && IsNoLeft == other.IsNoLeft
                   && IsNoRight == other.IsNoRight
                   && IsNoDown == other.IsNoDown
                   && IsAboveHero == other.IsAboveHero
                   && IsHalfTrans == other.IsHalfTrans
                   && IsMatchLowerLayer == other.IsMatchLowerLayer
                   && IsCounter == other.IsCounter;
        }

        #endregion

        #endregion
    }
}

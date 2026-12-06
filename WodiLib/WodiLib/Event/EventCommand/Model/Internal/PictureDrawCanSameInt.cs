// ========================================
// Project Name : WodiLib
// File Name    : PictureDrawCanSameInt.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     【PictureDrawXXX イベントコマンド専用】「同値」を設定可能な数値
    /// </summary>
    internal class PictureDrawCanSameInt : ModelBase,
        IDeepCloneable<PictureDrawCanSameInt>
    {
        #region Constants

        /// <summary>パターン同値フラグ値</summary>
        private const int SameValue = -1000000;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Proeperties

        #region public

        public int Value
        {
            [Pure] get => value;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsSame), () => IsSame),
                    },
                    () =>
                    {
                        SetField(ref this.value, value);
                        isSame = value == SameValue;
                    },
                    NotifyPropertyChanged
                );
            }
        }


        public bool IsSame
        {
            [Pure] get => isSame;
            set
            {
                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(Value), () => Value),
                    },
                    () =>
                    {
                        var before = isSame;
                        SetField(ref isSame, value);

                        if (value) this.value = SameValue;

                        if (before && !isSame) this.value = DefaultValue;
                    },
                    NotifyPropertyChanged
                );
            }
        }

        #endregion

        #region private

        private int DefaultValue { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int value;
        private bool isSame;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        public PictureDrawCanSameInt(int defaultValue)
        {
            DefaultValue = defaultValue;
            value = defaultValue;
            isSame = value == SameValue;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        public PictureDrawCanSameInt DeepClone()
        {
            return new PictureDrawCanSameInt(value);
        }

        #endregion

        #region interface implements

        object IDeepCloneable.DeepClone() => DeepClone();

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : ZoomScaleNormal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     拡大率・通常
    /// </summary>
    internal class ZoomScaleNormal : ModelBase,
        IZoomScaleInternal,
        IEqualityComparable<IZoomScaleInternal>
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        public ZoomScaleType ZoomScaleType => ZoomScaleType.Normal;

        /// <inheritdoc/>
        public bool IsSame => false;

        /// <inheritdoc/>
        public bool IsDifference => false;

        /// <inheritdoc/>
        public bool IsSetDefaultScale => scale == 100;

        /// <inheritdoc cref="IZoomScaleInternal.ScaleX"/>
        public int ScaleX
        {
            [Pure] get => scale;
            // 「通常」では拡大率横／縦は同一値のため、片方の編集で両方の変更を通知する。
            set
            {
                if (scale == value) return;

                scale = value;
                NotifyPropertyChanged(nameof(ScaleX));
                NotifyPropertyChanged(nameof(ScaleY));
            }
        }

        /// <inheritdoc cref="IZoomScaleInternal.ScaleY"/>
        public int ScaleY
        {
            [Pure] get => scale;
            set
            {
                if (scale == value) return;

                scale = value;
                NotifyPropertyChanged(nameof(ScaleY));
                NotifyPropertyChanged(nameof(ScaleX));
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int scale;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        public ZoomScaleNormal(int scale)
        {
            this.scale = scale;
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        public bool ItemEquals(IZoomScaleInternal? other) => ItemEquals((IZoomScaleSettings?)other);

        public bool ItemEquals(IZoomScaleSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other is not ZoomScaleNormal otherNormal) return false;

            return scale == otherNormal.scale;
        }

        public bool ItemEquals(object? other) => ItemEquals((IZoomScaleInternal?)other);

        #endregion

        #endregion
    }
}

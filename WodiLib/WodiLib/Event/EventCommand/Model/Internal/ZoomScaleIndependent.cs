// ========================================
// Project Name : WodiLib
// File Name    : ZoomScaleIndependent.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     拡大率・縦横別々
    /// </summary>
    internal class ZoomScaleIndependent : ModelBase,
        IZoomScaleInternal,
        IEqualityComparable<IZoomScaleInternal>
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        public ZoomScaleType ZoomScaleType => ZoomScaleType.Independent;

        /// <inheritdoc/>
        public bool IsSame => false;

        /// <inheritdoc/>
        public bool IsDifference => true;

        /// <inheritdoc/>
        public bool IsSetDefaultScale => scaleX == 100 && scaleY == 100;

        /// <inheritdoc cref="IZoomScaleInternal.ScaleX"/>
        public int ScaleX
        {
            [Pure] get => scaleX;
            set => SetField(ref scaleX, value);
        }

        /// <inheritdoc cref="IZoomScaleInternal.ScaleY"/>
        public int ScaleY
        {
            [Pure] get => scaleY;
            set => SetField(ref scaleY, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int scaleX;
        private int scaleY;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        public ZoomScaleIndependent(int scaleX, int scaleY)
        {
            this.scaleX = scaleX;
            this.scaleY = scaleY;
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

            if (other is not ZoomScaleIndependent otherIndependent) return false;

            return ScaleX == otherIndependent.ScaleX
                   && ScaleY == otherIndependent.ScaleY;
        }

        public bool ItemEquals(object? other) => ItemEquals((IZoomScaleSettings?)other);

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : ZoomScaleOnlyX.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     拡大率・横のみ
    /// </summary>
    internal class ZoomScaleOnlyX : ModelBase,
        IZoomScaleInternal,
        IEqualityComparable<IZoomScaleInternal>
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        public ZoomScaleType ZoomScaleType => ZoomScaleType.OnlyX;

        /// <inheritdoc/>
        public bool IsSame => false;

        /// <inheritdoc/>
        public bool IsDifference => true;

        /// <inheritdoc/>
        public bool IsSetDefaultScale => scaleX == 100;

        /// <inheritdoc cref="IZoomScaleInternal.ScaleX"/>
        public int ScaleX
        {
            [Pure] get => scaleX;
            set => SetField(ref scaleX, value);
        }

        /// <inheritdoc cref="IZoomScaleInternal.ScaleY"/>
        public int ScaleY
        {
            [Pure] get => 100;
            set => throw new PropertyAccessException(ErrorMessage.NotUpdate($"拡大率「横のみ」のため、{nameof(ScaleY)} は"));
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int scaleX;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        public ZoomScaleOnlyX(int scaleX)
        {
            this.scaleX = scaleX;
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

            if (other is not ZoomScaleOnlyX otherNormal) return false;

            return ScaleX == otherNormal.ScaleX;
        }

        public bool ItemEquals(object? other) => ItemEquals((IZoomScaleInternal?)other);

        #endregion

        #endregion
    }
}

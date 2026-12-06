// ========================================
// Project Name : WodiLib
// File Name    : ZoomScaleOnlyY.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     拡大率・縦のみ
    /// </summary>
    internal class ZoomScaleOnlyY : ModelBase,
        IZoomScaleInternal,
        IEqualityComparable<IZoomScaleInternal>
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        public ZoomScaleType ZoomScaleType => ZoomScaleType.OnlyY;

        /// <inheritdoc/>
        public bool IsSame => false;

        /// <inheritdoc/>
        public bool IsDifference => true;

        /// <inheritdoc/>
        public bool IsSetDefaultScale => scaleY == 100;

        /// <inheritdoc cref="IZoomScaleInternal.ScaleX"/>
        public int ScaleX
        {
            [Pure] get => 100;
            set => throw new PropertyAccessException(ErrorMessage.NotUpdate($"拡大率「縦のみ」のため、{nameof(ScaleX)} は"));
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

        private int scaleY;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        public ZoomScaleOnlyY(int scaleY)
        {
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

            if (other is not ZoomScaleOnlyY otherNormal) return false;

            return ScaleY == otherNormal.ScaleY;
        }

        public bool ItemEquals(object? other) => ItemEquals((IZoomScaleInternal?)other);

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : ZoomScaleSame.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    /// <summary>
    ///     拡大率・同値
    /// </summary>
    internal class ZoomScaleSame : ModelBase,
        IZoomScaleInternal,
        IEqualityComparable<IZoomScaleInternal>
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        public ZoomScaleType ZoomScaleType => ZoomScaleType.Same;

        /// <inheritdoc/>
        public bool IsSame => false;

        /// <inheritdoc/>
        public bool IsDifference => true;

        /// <inheritdoc/>
        public bool IsSetDefaultScale => true;

        /// <inheritdoc cref="IZoomScaleInternal.ScaleX"/>
        public int ScaleX
        {
            [Pure] get => throw new PropertyAccessException(ErrorMessage.NotAccess($"拡大率「同値」のため、{nameof(ScaleX)} には"));
            set => throw new PropertyAccessException(ErrorMessage.NotAccess($"拡大率「同値」のため、{nameof(ScaleX)} には"));
        }

        /// <inheritdoc cref="IZoomScaleInternal.ScaleY"/>
        public int ScaleY
        {
            [Pure] get => throw new PropertyAccessException(ErrorMessage.NotAccess($"拡大率「同値」のため、{nameof(ScaleY)} には"));
            set => throw new PropertyAccessException(ErrorMessage.NotAccess($"拡大率「同値」のため、{nameof(ScaleY)} には"));
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        public bool ItemEquals(IZoomScaleInternal? other) => ItemEquals((IZoomScaleSettings?)other);

        public bool ItemEquals(IZoomScaleSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (other is not ZoomScaleSame) return false;

            return true;
        }

        public bool ItemEquals(object? other) => ItemEquals((IZoomScaleInternal?)other);

        #endregion

        #endregion
    }
}

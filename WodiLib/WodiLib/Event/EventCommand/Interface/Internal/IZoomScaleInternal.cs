// ========================================
// Project Name : WodiLib
// File Name    : ZoomScaleInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System.Diagnostics.Contracts;

namespace WodiLib.Event
{
    internal interface IZoomScaleInternal : IZoomScaleSettings
    {
        /// <inheritdoc cref="ZoomScale.IsSame"/>
        public bool IsSame { [Pure] get; }

        /// <inheritdoc cref="ZoomScale.IsSetDefaultScale"/>
        public bool IsSetDefaultScale { [Pure] get; }

        /// <inheritdoc cref="ZoomScale.ScaleX"/>
        new int ScaleX { get; set; }

        /// <inheritdoc cref="ZoomScale.ScaleY"/>
        new int ScaleY { get; set; }
    }
}

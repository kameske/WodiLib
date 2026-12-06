// ========================================
// Project Name : WodiLib
// File Name    : ZoomRateInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal class ZoomScaleInternal : ModelBase,
        IZoomScaleInternal
    {
        #region Properties

        #region public

        /// <inheritdoc cref="ZoomScale.IsDifference"/>
        [Pure]
        public bool IsDifference => Impl.IsDifference;

        /// <inheritdoc cref="ZoomScale.IsSame"/>
        [Pure]
        public bool IsSame => Impl.IsSame;

        /// <inheritdoc cref="ZoomScale.IsSetDefaultScale"/>
        [Pure]
        public bool IsSetDefaultScale => Impl.IsSetDefaultScale;

        /// <inheritdoc cref="ZoomScale.ZoomScaleType"/>
        [Pure]
        public ZoomScaleType ZoomScaleType => Impl.ZoomScaleType;

        /// <inheritdoc cref="ZoomScale.ScaleX"/>
        public int ScaleX
        {
            [Pure] get => Impl.ScaleX;
            set => Impl.ScaleX = value;
        }

        /// <inheritdoc cref="ZoomScale.ScaleY"/>
        public int ScaleY
        {
            [Pure] get => Impl.ScaleY;
            set => Impl.ScaleY = value;
        }

        #endregion

        #region private

        private IZoomScaleInternal Impl { get; set; }

        #endregion

        #endregion

        #region Constructors

        #region Required

        public ZoomScaleInternal(IZoomScaleSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ZoomScaleType is null,
                nameof(settings),
                nameof(settings.ZoomScaleType)
            );

            Impl = CreateImpl(settings);
            PropagatePropertyChangeEvent((INotifyPropertyChanged)Impl);
        }

        private static IZoomScaleInternal CreateImpl(IZoomScaleSettings settings)
        {
            if (settings.ZoomScaleType == ZoomScaleType.Normal)
            {
                return new ZoomScaleNormal(settings.ScaleX);
            }

            if (settings.ZoomScaleType == ZoomScaleType.OnlyX)
            {
                return new ZoomScaleOnlyX(settings.ScaleX);
            }

            if (settings.ZoomScaleType == ZoomScaleType.OnlyY)
            {
                return new ZoomScaleOnlyY(settings.ScaleY);
            }

            if (settings.ZoomScaleType == ZoomScaleType.Independent)
            {
                return new ZoomScaleIndependent(settings.ScaleX, settings.ScaleY);
            }

            if (settings.ZoomScaleType == ZoomScaleType.Same)
            {
                return new ZoomScaleSame();
            }

            // 通常ここへは来ない
            throw new InvalidOperationException();
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     拡大率種別を更新する。
        /// </summary>
        /// <param name="zoomScaleType">拡大率種別</param>
        public void UpdateZoomScaleType(ZoomScaleType zoomScaleType)
        {
            if (ZoomScaleType == zoomScaleType) return;

            Impl = ResolveNewScale(zoomScaleType);
            PropagatePropertyChangeEvent((INotifyPropertyChanged)Impl);
            NotifyPropertyChanged(nameof(ZoomScaleType));
        }

        public bool ItemEquals(IZoomScaleSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            return Impl.ItemEquals(other);
        }

        public bool ItemEquals(object? other) => ItemEquals((IZoomScaleSettings?)other);

        #endregion

        #region private

        #region ResolveNewXXXScales

        private IZoomScaleInternal ResolveNewScale(ZoomScaleType zoomScaleType)
        {
            if (zoomScaleType == ZoomScaleType.Normal)
            {
                return new ZoomScaleNormal(ResolveNewNormalScales());
            }

            if (zoomScaleType == ZoomScaleType.OnlyX)
            {
                return new ZoomScaleOnlyX(ResolveNewOnlyXScales());
            }

            if (zoomScaleType == ZoomScaleType.OnlyY)
            {
                return new ZoomScaleOnlyY(ResolveNewOnlyYScales());
            }

            if (zoomScaleType == ZoomScaleType.Independent)
            {
                var newScales = ResolveNewIndependentScales();
                return new ZoomScaleIndependent(newScales.Item1, newScales.Item2);
            }

            if (zoomScaleType == ZoomScaleType.Same)
            {
                return new ZoomScaleSame();
            }

            // 通常ここへは来ない
            throw new InvalidOperationException();
        }

        // ResolveNewXXXScales : XXX のインスタンスを作成するための拡大率を、自身の状態から決定する
        // これらのメソッドは、自身の拡大率種別と決定したい拡大率種別が異なることが前提とする

        private int ResolveNewNormalScales()
        {
            if (ZoomScaleType == ZoomScaleType.Independent) return ScaleX;
            if (ZoomScaleType == ZoomScaleType.OnlyX) return ScaleX;
            if (ZoomScaleType == ZoomScaleType.OnlyY) return ScaleY;
            if (ZoomScaleType == ZoomScaleType.Same) return 100;

            // 通常ここには来ない
            return ScaleX;
        }

        private (int, int) ResolveNewIndependentScales()
        {
            if (ZoomScaleType == ZoomScaleType.Normal) return (ScaleX, ScaleX);
            if (ZoomScaleType == ZoomScaleType.OnlyX) return (ScaleX, ScaleX);
            if (ZoomScaleType == ZoomScaleType.OnlyY) return (ScaleY, ScaleY);
            if (ZoomScaleType == ZoomScaleType.Same) return (100, 100);

            // 通常ここには来ない
            return (ScaleX, ScaleY);
        }

        private int ResolveNewOnlyXScales()
        {
            if (ZoomScaleType == ZoomScaleType.Normal) return ScaleX;
            if (ZoomScaleType == ZoomScaleType.Independent) return ScaleX;
            if (ZoomScaleType == ZoomScaleType.OnlyY) return ScaleY;
            if (ZoomScaleType == ZoomScaleType.Same) return 100;

            // 通常ここには来ない
            return ScaleX;
        }

        private int ResolveNewOnlyYScales()
        {
            if (ZoomScaleType == ZoomScaleType.Normal) return ScaleX;
            if (ZoomScaleType == ZoomScaleType.Independent) return ScaleY;
            if (ZoomScaleType == ZoomScaleType.OnlyX) return ScaleX;
            if (ZoomScaleType == ZoomScaleType.Same) return 100;

            // 通常ここには来ない
            return ScaleX;
        }

        #endregion

        #endregion

        #endregion
    }
}

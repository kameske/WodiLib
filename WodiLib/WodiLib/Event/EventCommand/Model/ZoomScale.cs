// ========================================
// Project Name : WodiLib
// File Name    : ZoomRate.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial interface IZoomScaleSettings
    {
        /// <inheritdoc cref="ReadOnlyZoomScale.IsDifference"/>
        public bool IsDifference { get; }
    }

    public partial record ZoomScaleSettings
    {
        /// <inheritdoc cref="IZoomScaleSettings.ZoomScaleType" path="summary|remarks"/>
        public bool IsDifference => ZoomScaleType == ZoomScaleType.Independent
                                    || ZoomScaleType == ZoomScaleType.OnlyY
                                    || ZoomScaleType == ZoomScaleType.OnlyX;
    }

    [Model(Description = "拡大率")]
    public partial class ZoomScale
    {
        #region Constants

        #region private

        /// <summary>パターン同値フラグ値</summary>
        private const int SameValue = -1000000;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Computed

        #region public

        /// <summary>縦横別々フラグ</summary>
        [ImmutableProperty]
        [Pure]
        public bool IsDifference => Impl.IsDifference;

        /// <summary>
        ///     同値フラグ
        /// </summary>
        [ImmutableProperty]
        [Pure]
        public bool IsSame => Impl.IsSame;

        /// <summary>
        ///     拡大率にデフォルト値が設定されているか
        /// </summary>
        [ImmutableProperty]
        [Pure]
        public bool IsSetDefaultScale => Impl.IsSetDefaultScale;

        #endregion

        #region internal

        /// <summary>
        ///     拡大率種別に応じた「1つめの拡大率」
        /// </summary>
        /// <remarks>
        ///     拡大率種別 ごとに、以下の値を扱う。
        ///     <list type="bullet">
        ///         <item>同値：-1000000</item>
        ///         <item>縦のみ：<see cref="ScaleY"/></item>
        ///         <item>上記以外：<see cref="ScaleX"/></item>
        ///     </list>
        /// </remarks>
        [ImmutableProperty(Accessibility = "internal")]
        internal int Scale1
        {
            get
            {
                if (ZoomScaleType == ZoomScaleType.Same) return SameValue;
                if (ZoomScaleType == ZoomScaleType.OnlyY) return ScaleY;
                return ScaleX;
            }
            set
            {
                if (ZoomScaleType == ZoomScaleType.Same) return;

                if (ZoomScaleType == ZoomScaleType.OnlyY)
                {
                    ScaleY = value;
                    return;
                }

                ScaleX = value;
            }
        }

        /// <summary>
        ///     拡大率種別に応じた「2つめの拡大率」
        /// </summary>
        /// <remarks>
        ///     拡大率種別 ごとに、以下の値を扱う。
        ///     <list type="bullet">
        ///         <item>縦横別々：<see cref="ScaleY"/></item>
        ///         <item>上記以外：0</item>
        ///     </list>
        /// </remarks>
        [ImmutableProperty(Accessibility = "internal")]
        internal int Scale2
        {
            get
            {
                if (ZoomScaleType == ZoomScaleType.Independent) return ScaleY;
                return 0;
            }
            set
            {
                if (ZoomScaleType == ZoomScaleType.Independent)
                {
                    ScaleY = value;
                }
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>
        ///     拡大率種別
        /// </summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(
            DefaultValue = "WodiLib.Event.ZoomScaleType.Normal"
        )]
        public ZoomScaleType ZoomScaleType
        {
            [Pure] get => Impl.ZoomScaleType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(ZoomScaleType));

                Impl.UpdateZoomScaleType(value);
            }
        }

        /// <summary>拡大率横</summary>
        /// <exception cref="PropertyAccessException">
        ///     拡大率横を使用しない拡大率種別のときに値を編集しようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int ScaleX
        {
            [Pure] get => Impl.ScaleX;
            set => Impl.ScaleX = value;
        }

        /// <summary>拡大率縦</summary>
        /// <exception cref="PropertyAccessException">
        ///     拡大率縦を使用しない拡大率種別のときに値を編集しようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int ScaleY
        {
            [Pure] get => Impl.ScaleY;
            set => Impl.ScaleY = value;
        }

        #endregion

        #region private

        private ZoomScaleInternal Impl { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に不適切な <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public ZoomScale(IZoomScaleSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ZoomScaleType is null,
                nameof(settings),
                nameof(settings.ZoomScaleType)
            );

            Impl = new ZoomScaleInternal(settings);
            PropagatePropertyChangeEvent(Impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ZoomScale() : this(new ZoomScaleSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        public bool ItemEquals(IZoomScaleSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (ZoomScaleType != other.ZoomScaleType) return false;

            if (ZoomScaleType == ZoomScaleType.Same) return true;

            if (ZoomScaleType == ZoomScaleType.OnlyX || ZoomScaleType == ZoomScaleType.Normal)
            {
                return ScaleX == other.ScaleX;
            }

            if (ZoomScaleType == ZoomScaleType.OnlyY) return ScaleY == other.ScaleY;
            if (ZoomScaleType == ZoomScaleType.Independent)
            {
                return ScaleX == other.ScaleX && ScaleY == other.ScaleY;
            }

            // 通常ここには来ない
            throw new InvalidOperationException();
        }

        #endregion

        #endregion
    }
}

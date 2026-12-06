// ========================================
// Project Name : WodiLib
// File Name    : Color.cs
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
    public partial interface IColorSettings
    {
        /// <summary>
        ///     RGB いずれかが200超であるかを返す。
        /// </summary>
        /// <returns>RGB いずれかが200超の場合 <see langword="true"/></returns>
        public bool IsAnyOver200();
    }

    public partial record ColorSettings
    {
        /// <inheritdoc/>
        public bool IsAnyOver200()
        {
            return R > 200 || G > 200 || B > 200;
        }
    }

    [Model(Description = "色クラス")]
    public partial class Color
    {
        #region Properties

        #region public

        /// <summary>赤（int）</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int R
        {
            [Pure] get => r;
            set => SetField(ref r, value);
        }

        /// <summary>緑（int）</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int G
        {
            [Pure] get => g;
            set => SetField(ref g, value);
        }

        /// <summary>青（int）</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int B
        {
            [Pure] get => b;
            set => SetField(ref b, value);
        }

        /// <summary>赤（byte）</summary>
        [ImmutableProperty]
        public byte ByteR
        {
            [Pure] get => (byte)R;
            set => R = value;
        }

        /// <summary>緑（byte）</summary>
        [ImmutableProperty]
        public byte ByteG
        {
            [Pure] get => (byte)G;
            set => G = value;
        }

        /// <summary>青（byte）</summary>
        [ImmutableProperty]
        public byte ByteB
        {
            [Pure] get => (byte)B;
            set => B = value;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int r = 100;
        private int g = 100;
        private int b = 100;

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
        public Color(IColorSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            R = settings.R;
            G = settings.G;
            B = settings.B;
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public Color() : this(new ColorSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     RGB いずれかが200超であるかを返す。
        /// </summary>
        /// <returns>RGB いずれかが200超の場合 <see langword="true"/></returns>
        [ImmutableMethod]
        public bool IsAnyOver200()
        {
            return R > 200 || G > 200 || B > 200;
        }

        /// <summary>
        ///     値を比較する。
        /// </summary>
        /// <param name="other">比較対象</param>
        /// <returns>一致する場合、<see langword="true"/></returns>
        public bool ItemEquals(IColorSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return R == other.R
                   && G == other.G
                   && B == other.B;
        }

        #endregion

        #endregion
    }
}

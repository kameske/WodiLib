// ========================================
// Project Name : WodiLib
// File Name    : NormalOrFreePosition.cs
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
    public partial record NormalOrFreePositionSettings
    {
        /// <summary>
        ///     ピクチャ表示位置「通常」用のコンストラクタ
        /// </summary>
        /// <param name="x">通常座標X</param>
        /// <param name="y">通常座標Y</param>
        /// <returns></returns>
        public static NormalOrFreePositionSettings CreateNormalPosition(int x, int y)
        {
            return new NormalOrFreePositionSettings
            {
                IsNormalPosition = true,
                NormalPositionX = x,
                NormalPositionY = y,
            };
        }

        /// <summary>
        ///     ピクチャ表示位置「自由変形」用のコンストラクタ
        /// </summary>
        /// <param name="leftUp">左上座標</param>
        /// <param name="leftDown">左下座標</param>
        /// <param name="rightUp">右上座標</param>
        /// <param name="rightDown">右下座標</param>
        /// <returns></returns>
        public static NormalOrFreePositionSettings CreateFreePosition(
            (int x, int y) leftUp,
            (int x, int y) leftDown,
            (int x, int y) rightUp,
            (int x, int y) rightDown
        )
        {
            return new NormalOrFreePositionSettings
            {
                IsNormalPosition = false,
                FreePositionLeftUpX = leftUp.x,
                FreePositionLeftUpY = leftUp.y,
                FreePositionLeftDownX = leftDown.x,
                FreePositionLeftDownY = leftDown.y,
                FreePositionRightUpX = rightUp.x,
                FreePositionRightUpY = rightUp.y,
                FreePositionRightDownX = rightDown.x,
                FreePositionRightDownY = rightDown.y,
            };
        }
    }

    [Model(Description = "ピクチャ表示位置・通常または自由変形")]
    public partial class NormalOrFreePosition
    {
        #region Properties

        #region public

        /// <summary>
        ///     ピクチャ表示位置が「通常」か「自由変形」か
        /// </summary>
        /// <remarks>
        ///     <para>
        ///         <ul>
        ///             <li><see langword="true"/> の場合「通常」</li>
        ///             <li><see langword="false"/> の場合「自由変形」</li>
        ///         </ul>
        ///     </para>
        ///     <para>
        ///         この値によらず、座標値を管理する10プロパティは自由に編集可能。
        ///     </para>
        /// </remarks>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "true")]
        public bool IsNormalPosition
        {
            [Pure] get => type == MyType.Normal;
            set => SetField(
                ref type,
                value
                    ? MyType.Normal
                    : MyType.Free
            );
        }

        /// <summary>通常座標X</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int NormalPositionX
        {
            [Pure] get => normalPositionX;
            set => SetField(ref normalPositionX, value);
        }

        /// <summary>通常座標Y</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int NormalPositionY
        {
            [Pure] get => normalPositionY;
            set => SetField(ref normalPositionY, value);
        }

        /// <summary>自由変形座標左上X</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionLeftUpX
        {
            [Pure] get => freePositionLeftUpX;
            set => SetField(ref freePositionLeftUpX, value);
        }

        /// <summary>自由変形座標左上Y</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionLeftUpY
        {
            [Pure] get => freePositionLeftUpY;
            set => SetField(ref freePositionLeftUpY, value);
        }

        /// <summary>自由変形座標左下X</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionLeftDownX
        {
            [Pure] get => freePositionLeftDownX;
            set => SetField(ref freePositionLeftDownX, value);
        }

        /// <summary>自由変形座標左下Y</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionLeftDownY
        {
            [Pure] get => freePositionLeftDownY;
            set => SetField(ref freePositionLeftDownY, value);
        }

        /// <summary>自由変形座標右上X</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionRightUpX
        {
            [Pure] get => freePositionRightUpX;
            set => SetField(ref freePositionRightUpX, value);
        }

        /// <summary>自由変形座標右上Y</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionRightUpY
        {
            [Pure] get => freePositionRightUpY;
            set => SetField(ref freePositionRightUpY, value);
        }

        /// <summary>自由変形座標右下X</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionRightDownX
        {
            [Pure] get => freePositionRightDownX;
            set => SetField(ref freePositionRightDownX, value);
        }

        /// <summary>自由変形座標右下Y</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int FreePositionRightDownY
        {
            [Pure] get => freePositionRightDownY;
            set => SetField(ref freePositionRightDownY, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private MyType type;

        private int normalPositionX;
        private int normalPositionY;

        private int freePositionLeftUpX;
        private int freePositionLeftUpY;
        private int freePositionLeftDownX;
        private int freePositionLeftDownY;
        private int freePositionRightUpX;
        private int freePositionRightUpY;
        private int freePositionRightDownX;
        private int freePositionRightDownY;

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
        public NormalOrFreePosition(INormalOrFreePositionSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));

            type = settings.IsNormalPosition
                ? MyType.Normal
                : MyType.Free;
            normalPositionX = settings.NormalPositionX;
            normalPositionY = settings.NormalPositionY;
            freePositionLeftUpX = settings.FreePositionLeftUpX;
            freePositionLeftUpY = settings.FreePositionLeftUpY;
            freePositionLeftDownX = settings.FreePositionLeftDownX;
            freePositionLeftDownY = settings.FreePositionLeftDownY;
            freePositionRightUpX = settings.FreePositionRightUpX;
            freePositionRightUpY = settings.FreePositionRightUpY;
            freePositionRightDownX = settings.FreePositionRightDownX;
            freePositionRightDownY = settings.FreePositionRightDownY;
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public NormalOrFreePosition() : this(new NormalOrFreePositionSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     値を比較する。
        /// </summary>
        /// <param name="other">比較対象</param>
        /// <returns>一致する場合、<see langword="true"/></returns>
        public bool ItemEquals(INormalOrFreePositionSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;

            if (IsNormalPosition != other.IsNormalPosition)
            {
                return false;
            }

            if (IsNormalPosition)
            {
                return NormalPositionX == other.NormalPositionX
                       && NormalPositionY == other.NormalPositionY;
            }

            return FreePositionLeftUpX == other.FreePositionLeftUpX
                   && FreePositionLeftUpY == other.FreePositionLeftUpY
                   && FreePositionLeftDownX == other.FreePositionLeftDownX
                   && FreePositionLeftDownY == other.FreePositionLeftDownY
                   && FreePositionRightUpX == other.FreePositionRightUpX
                   && FreePositionRightUpY == other.FreePositionRightUpY
                   && FreePositionRightDownX == other.FreePositionRightDownX
                   && FreePositionRightDownY == other.FreePositionRightDownY;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Enums

        #region private

        private enum MyType
        {
            Normal,
            Free,
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/
    }
}

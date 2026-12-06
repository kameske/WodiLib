// ========================================
// Project Name : WodiLib
// File Name    : ConditionNumberDesc.cs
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
    [Model(Description = "条件（変数）条件オブジェクトクラス")]
    public partial class ConditionNumberDesc
    {
        #region Properties

        #region public

        /// <summary>左辺</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int LeftSide
        {
            [Pure] get => leftSide;
            set => SetField(ref leftSide, value);
        }

        /// <summary>右辺</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public int RightSide
        {
            [Pure] get => rightSide;
            set => SetField(ref rightSide, value);
        }

        /// <summary>条件演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langrowd="null"/> をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(
            DefaultValue = "WodiLib.Event.NumberConditionalOperator.Equal"
        )]
        public NumberConditionalOperator Condition
        {
            [Pure] get => condition;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Condition));
                SetField(ref condition, value);
            }
        }

        /// <summary>条件右辺）データを呼ばない</summary>
        [ImmutableProperty]
        [SettingsProperty]
        public bool IsNotReferX
        {
            [Pure] get => isNotReferX;
            set => SetField(ref isNotReferX, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int leftSide;

        private int rightSide;

        private NumberConditionalOperator condition = NumberConditionalOperator.Equal;

        private bool isNotReferX;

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
        public ConditionNumberDesc(IConditionNumberDescSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Condition is null,
                nameof(settings),
                nameof(settings.Condition)
            );

            LeftSide = settings.LeftSide;
            RightSide = settings.RightSide;
            Condition = settings.Condition;
            IsNotReferX = settings.IsNotReferX;
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ConditionNumberDesc() : this(new ConditionNumberDescSettings())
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
        public bool ItemEquals(IConditionNumberDescSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return LeftSide == other.LeftSide
                   && RightSide == other.RightSide
                   && IsNotReferX == other.IsNotReferX
                   && Condition == other.Condition;
        }

        /// <summary>
        ///     右辺データ呼ばないフラグ＆比較演算子のバイトを返す。
        /// </summary>
        /// <returns>バイナリデータ</returns>
        [ImmutableMethod]
        public byte SerializeConditionFlag()
        {
            var referXFlag = (byte)(IsNotReferX
                ? 0x10
                : 0x00);
            return (byte)(referXFlag + Condition.Code);
        }

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : ConditionStringDesc.cs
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
    [Model(Description = "条件（文字列）条件オブジェクトクラス")]
    public partial class ConditionStringDesc
    {
        #region Constants

        #region private

        /// <summary>右辺を変数指定に切り替えたときの既定値</summary>
        private const int DefaultRightSideVariableAddress = 3000000;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <summary>左辺</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "3000000")]
        public int LeftSide
        {
            [Pure] get => leftSide;
            set => SetField(ref leftSide, value);
        }

        /// <summary>右辺</summary>
        /// <remarks>
        ///     数値を設定すると変数指定、文字列を設定すると文字列指定になる。
        /// </remarks>
        /// <exception cref="PropertyNullException">
        ///     <see langrowd="null"/> をセットしようとした場合。
        /// </exception>
        /// <exception cref="PropertyException">
        ///     <see cref="IntOrStrType.None"/> または <see cref="IntOrStrType.IntAndStr"/> をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public IntOrStr RightSide
        {
            [Pure] get => rightSide;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(RightSide));
                if (value.InstanceIntOrStrType == IntOrStrType.None)
                    throw new PropertyException(
                        ErrorMessage.NotEmpty(nameof(RightSide))
                    );
                if (value.InstanceIntOrStrType == IntOrStrType.IntAndStr)
                    throw new PropertyException(
                        ErrorMessage.Unsuitable(nameof(RightSide), value)
                    );

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(RightSide), () => rightSide),
                        (nameof(IsUseNumberVariable), () => IsUseNumberVariable),
                    },
                    () => rightSide = value,
                    NotifyPropertyChanged
                );
            }
        }

        /// <summary>条件演算子</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langrowd="null"/> をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "WodiLib.Event.StringConditionalOperator.Equal")]
        public StringConditionalOperator Condition
        {
            [Pure] get => condition;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Condition));

                SetField(ref condition, value);
            }
        }

        /// <summary>数値変数使用フラグ</summary>
        /// <remarks>
        ///     <see cref="RightSide"/> が数値の場合 <see langword="true"/>。<br/>
        ///     値を切り替えると、<see cref="RightSide"/> を切り替え後の既定値
        ///     （変数指定: 3000000, 文字列指定: 空文字）に変更する。
        /// </remarks>
        [ImmutableProperty]
        public bool IsUseNumberVariable
        {
            [Pure] get => rightSide.HasInt;
            set
            {
                if (IsUseNumberVariable == value) return;

                PropertyChangeNotificationHelper.ProcessWithOtherPropertyChangeNotification(
                    new PropertyChangeNotificationHelper.WatchPropertyInfo[]
                    {
                        (nameof(IsUseNumberVariable), () => IsUseNumberVariable),
                        (nameof(RightSide), () => rightSide),
                    },
                    () => rightSide = value
                        ? new IntOrStr(DefaultRightSideVariableAddress)
                        : new IntOrStr(""),
                    NotifyPropertyChanged
                );
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int leftSide;

        private IntOrStr rightSide;

        private StringConditionalOperator condition;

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
        ///     <paramref name="settings"/> に不適切な <see langword="null"/> 要素が含まれる場合、
        ///     または <paramref name="settings"/> の右辺が数値と文字列のどちらか一方のみを持つ値でない場合。
        /// </exception>
        public ConditionStringDesc(IConditionStringDescSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSide is null,
                nameof(settings),
                nameof(settings.RightSide)
            );
            ThrowHelper.ValidateArgumentUnsuitable(
                settings.RightSide.InstanceIntOrStrType != IntOrStrType.Int
                && settings.RightSide.InstanceIntOrStrType != IntOrStrType.Str,
                $"{nameof(settings)}.{nameof(settings.RightSide)}",
                settings.RightSide
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Condition is null,
                nameof(settings),
                nameof(settings.Condition)
            );

            leftSide = settings.LeftSide;
            rightSide = settings.RightSide;
            condition = settings.Condition;
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ConditionStringDesc() : this(new ConditionStringDescSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     右辺の文字列を返す。
        /// </summary>
        /// <returns>
        ///     <para>右辺文字列。</para>
        ///     <para>
        ///         右辺が数値指定(<see cref="IsUseNumberVariable"/> が <see langword="true"/>)の場合、空文字。
        ///     </para>
        /// </returns>
        [ImmutableMethod]
        [Pure]
        public string GetRightSideString()
        {
            return IsUseNumberVariable
                ? ""
                : RightSide.ToStr();
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IConditionStringDescSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return RightSide.Equals(other.RightSide)
                   && Condition == other.Condition
                   && LeftSide == other.LeftSide;
        }

        #endregion

        #endregion
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : SetStringKeyboardInput.cs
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
    [Model(Description = "イベントコマンド・文字列操作（キーボード入力）")]
    public partial class SetStringKeyboardInput
    {
        #region Constants

        private const byte FlgCancel = 0x10;
        private const byte FlgReplaceLeftSide = 0x20;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => NumberVariableCount;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => StringVariableCount;

        /// <summary>文字数</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int Length
        {
            [Pure] get => length;
            set => SetField(ref length, value);
        }

        /// <summary>キャンセル有り</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool CanCancel
        {
            [Pure] get => canCancel;
            set => SetField(ref canCancel, value);
        }

        /// <summary>左辺を置換</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsReplaceLeftSide
        {
            [Pure] get => isReplaceLeftSide;
            set => SetField(ref isReplaceLeftSide, value);
        }

        #endregion

        #region private

        /// <summary>右辺特殊設定コード値</summary>
        private byte RightSideSpecialSettingsCode
        {
            get
            {
                byte result = 0x00;
                if (CanCancel) result += FlgCancel;
                if (IsReplaceLeftSide) result += FlgReplaceLeftSide;
                return result;
            }
            set
            {
                CanCancel = (value & FlgCancel) != 0;
                IsReplaceLeftSide = (value & FlgReplaceLeftSide) != 0;
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int length;
        private bool canCancel;
        private bool isReplaceLeftSide;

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
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public SetStringKeyboardInput(ISetStringKeyboardInputSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Indent is null,
                nameof(settings),
                nameof(settings.Indent)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ExpansionString is null,
                nameof(settings),
                nameof(settings.ExpansionString)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AssignmentOperator is null,
                nameof(settings),
                nameof(settings.AssignmentOperator)
            );

            SetStringImpl = new SetStringInternal(
                new SetStringInternalSettings
                {
                    LeftSide = settings.LeftSide,
                    IsIndicateNumberVariable = settings.IsIndicateNumberVariable,
                    AssignmentOperator = settings.AssignmentOperator,
                    RightSidePropertyCode = EventCommandConstant.SetString.RightSidePropertyCode.KeyboardInput,
                    RightSideSpecialSettingsCodeGetter = () => RightSideSpecialSettingsCode,
                    RightSideSpecialSettingsCodeSetter = v => RightSideSpecialSettingsCode = v,
                    RightSideOptionGetter = () => Length,
                    RightSideOptionSetter = v => Length = v,
                    // RightSideStringGetter = () => "",
                    // RightSideStringSetter = _ => { },
                    // RightSideReplaceStringGetter = () => "",
                    // RightSideReplaceStringSetter = _ => { },
                    NumberVariableCountGetter = () => 0x04,
                    StringVariableCountGetter = () => 0x00,
                }
            );

            impl = new EventCommandInternal(
                commandCode: SetStringImpl.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => SetStringImpl.NumberVariableCount,
                stringVariableCountGetter: () => SetStringImpl.StringVariableCount,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable
            );

            length = settings.Length;
            canCancel = settings.CanCancel;
            isReplaceLeftSide = settings.IsReplaceLeftSide;

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(SetStringImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SetStringKeyboardInput() : this(new SetStringKeyboardInputSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISetStringKeyboardInputSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && Length == other.Length
                   && CanCancel == other.CanCancel
                   && IsReplaceLeftSide == other.IsReplaceLeftSide
                   && LeftSide == other.LeftSide
                   && IsIndicateNumberVariable == other.IsIndicateNumberVariable
                   && AssignmentOperator == other.AssignmentOperator
                ;
        }

        #endregion

        #endregion
    }
}

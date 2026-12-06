// ========================================
// Project Name : WodiLib
// File Name    : SetStringReferVar.cs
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
    [Model(Description = "イベントコマンド・文字列操作（変数指定）")]
    public partial class SetStringReferVar
    {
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

        /// <summary>ロード位置</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int RightSide
        {
            [Pure] get => rightSide;
            set => SetField(ref rightSide, value);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int rightSide;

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
        public SetStringReferVar(ISetStringReferVarSettings settings)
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
                    RightSidePropertyCode = EventCommandConstant.SetString.RightSidePropertyCode.ReferVar,
                    // RightSideSpecialSettingsCodeGetter = () => 0,
                    // RightSideSpecialSettingsCodeSetter = _ => { },
                    RightSideOptionGetter = () => RightSide,
                    RightSideOptionSetter = v => RightSide = v,
                    // RightSideStringGetter = () => "",
                    // RightSideStringSetter = _ => {},
                    // RightSideReplaceStringGetter = () => "",
                    // RightSideReplaceStringSetter = _ => {},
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

            RightSide = settings.RightSide;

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
        public SetStringReferVar() : this(new SetStringReferVarSettings())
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
        public bool ItemEquals(ISetStringReferVarSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && RightSide == other.RightSide
                   && LeftSide == other.LeftSide
                   && IsIndicateNumberVariable == other.IsIndicateNumberVariable
                   && AssignmentOperator == other.AssignmentOperator
                ;
        }

        #endregion

        #endregion
    }
}

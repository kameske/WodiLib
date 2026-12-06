// ========================================
// Project Name : WodiLib
// File Name    : SetStringManual.cs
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
    [Model(Description = "イベントコマンド・文字列操作（手動入力）")]
    public partial class SetStringManual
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
        public byte StringVariableCountMin => 0x01;

        /// <summary>右辺（文字列）</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string RightSide
        {
            [Pure] get => rightSide;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(RightSide));

                SetField(ref rightSide, value);
            }
        }

        /// <summary>右辺置換先文字列</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string RightSideReplaceNewStr
        {
            get
            {
                if (AssignmentOperator == StringAssignmentOperator.Replace) return rightSideReplaceString;
                return "";
            }
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(RightSideReplaceNewStr));

                SetField(ref rightSideReplaceString, value);
            }
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private string rightSide = "";
        private string rightSideReplaceString = "";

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
        public SetStringManual(ISetStringManualSettings settings)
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
                settings.RightSide is null,
                nameof(settings),
                nameof(settings.RightSide)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.RightSideReplaceNewStr is null,
                nameof(settings),
                nameof(settings.RightSideReplaceNewStr)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AssignmentOperator is null,
                nameof(settings),
                nameof(settings.AssignmentOperator)
            );

            SetStringImpl = new SetStringInternal(
                new SetStringInternalSettings()
                {
                    LeftSide = settings.LeftSide,
                    IsIndicateNumberVariable = settings.IsIndicateNumberVariable,
                    AssignmentOperator = settings.AssignmentOperator,
                    RightSidePropertyCode = EventCommandConstant.SetString.RightSidePropertyCode.Manual,
                    // RightSideSpecialSettingsCodeGetter = () => 0,
                    // RightSideSpecialSettingsCodeSetter = _ => { },
                    // RightSideOptionGetter = () => 0,
                    // RightSideOptionSetter = _ => { },
                    RightSideStringGetter = () => RightSide,
                    RightSideStringSetter = v => RightSide = v,
                    RightSideReplaceStringGetter = () => rightSideReplaceString,
                    RightSideReplaceStringSetter = v => RightSideReplaceNewStr = v,
                    NumberVariableCountGetter = () => 0x03,
                    StringVariableCountGetter = GetStringVariableCount,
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
            RightSideReplaceNewStr = settings.RightSideReplaceNewStr;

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
        public SetStringManual() : this(new SetStringManualSettings())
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
        public bool ItemEquals(ISetStringManualSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && RightSide == other.RightSide
                   && RightSideReplaceNewStr == other.RightSideReplaceNewStr
                   && LeftSide == other.LeftSide
                   && IsIndicateNumberVariable == other.IsIndicateNumberVariable
                   && AssignmentOperator == other.AssignmentOperator
                ;
        }

        #endregion

        #region private

        private byte GetStringVariableCount()
        {
            return (byte)(AssignmentOperator == StringAssignmentOperator.Replace
                ? 0x02
                : 0x01);
        }

        #endregion

        #endregion
    }
}

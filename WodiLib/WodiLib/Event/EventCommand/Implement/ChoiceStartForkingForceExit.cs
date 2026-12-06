// ========================================
// Project Name : WodiLib
// File Name    : ChoiceStartForkingForceExit.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・強制中断分岐")]
    public partial class ChoiceStartForkingForceExit
    {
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
        public ChoiceStartForkingForceExit(IChoiceStartForkingForceExitSettings settings)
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

            ChoiceStartForkingSpecialImpl = new ChoiceStartForkingSpecialInternal(
                settings.EventCommandCode,
                EventCommandConstant.ChoiceStartForkingEtc.ChoiceCode.ForceExit
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => ChoiceStartForkingSpecialImpl.NumberVariableCount,
                stringVariableCountGetter: () => ChoiceStartForkingSpecialImpl.StringVariableCount,
                safetyNumberVariableGetter: ChoiceStartForkingSpecialImpl.GetSafetyNumberVariable,
                safetyStringVariableGetter: ChoiceStartForkingSpecialImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: ChoiceStartForkingSpecialImpl.SetSafetyNumberVariable,
                safetyStringVariableSetter: ChoiceStartForkingSpecialImpl.SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(ChoiceStartForkingSpecialImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public ChoiceStartForkingForceExit() : this(new ChoiceStartForkingForceExitSettings())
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

        #endregion

        #endregion
    }
}

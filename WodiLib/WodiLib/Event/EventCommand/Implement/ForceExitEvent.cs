// ========================================
// Project Name : WodiLib
// File Name    : ForceExitEvent.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・イベント処理中断")]
    public partial class ForceExitEvent
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

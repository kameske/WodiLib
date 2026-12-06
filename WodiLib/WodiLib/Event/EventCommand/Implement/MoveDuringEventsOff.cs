// ========================================
// Project Name : WodiLib
// File Name    : MoveDuringEventsOff.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・イベント処理中のEv移動OFF")]
    public partial class MoveDuringEventsOff
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

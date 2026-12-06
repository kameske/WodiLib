// ========================================
// Project Name : WodiLib
// File Name    : StopForceMessage.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・文章強制中断")]
    public partial class StopForceMessage
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

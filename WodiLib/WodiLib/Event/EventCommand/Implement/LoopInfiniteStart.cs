// ========================================
// Project Name : WodiLib
// File Name    : LoopInfiniteStart.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・無限ループ始端")]
    public partial class LoopInfiniteStart
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

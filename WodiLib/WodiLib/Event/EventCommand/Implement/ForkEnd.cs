// ========================================
// Project Name : WodiLib
// File Name    : ForkEnd.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・分岐終端")]
    public partial class ForkEnd
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

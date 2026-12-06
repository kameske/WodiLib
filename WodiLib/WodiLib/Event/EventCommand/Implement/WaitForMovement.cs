// ========================================
// Project Name : WodiLib
// File Name    : WaitForMovement.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・動作完了までウェイト")]
    public partial class WaitForMovement
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

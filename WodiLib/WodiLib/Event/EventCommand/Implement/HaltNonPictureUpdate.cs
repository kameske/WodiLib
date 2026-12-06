// ========================================
// Project Name : WodiLib
// File Name    : HaltNonPictureUpdate.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・ピクチャ以外の画像更新[停止]")]
    public partial class HaltNonPictureUpdate
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

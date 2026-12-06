// ========================================
// Project Name : WodiLib
// File Name    : ResumeNonPictureUpdate.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・ピクチャ以外の画像更新[再開]")]
    public partial class ResumeNonPictureUpdate
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }
    }
}

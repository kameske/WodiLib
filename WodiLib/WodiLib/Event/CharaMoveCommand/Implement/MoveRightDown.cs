// ========================================
// Project Name : WodiLib
// File Name    : MoveRightDown.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using WodiLib.SourceGenerator.Domain.Model.Attributes;

namespace WodiLib.Event
{
    [Model(Description = "動作指定：右下に移動")]
    public partial class MoveRightDown
    {
        #region Methods

        #region public

        /// <inheritdoc/>
        [ImmutableMethod]
        [Obsolete("バージョンチェック処理・警告表示は処理を見直す")]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        #endregion

        #endregion
    }
}

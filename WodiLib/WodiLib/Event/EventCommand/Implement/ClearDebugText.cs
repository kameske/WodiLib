// ========================================
// Project Name : WodiLib
// File Name    : ClearDebugText.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・デバッグ文全消去")]
    public partial class ClearDebugText
    {
        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }
        }

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(ClearDebugText)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_00
                    )
                );
        }
    }
}

// ========================================
// Project Name : WodiLib
// File Name    : SoundReleaseAll.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    public partial interface ISoundReleaseAllSettings
    {
        /// <summary>処理内容コード値</summary>
        public EventCommandSoundExecType ExecType { get; }
    }

    public partial record SoundReleaseAllSettings
    {
        /// <summary>処理内容コード値</summary>
        public EventCommandSoundExecType ExecType => EventCommandSoundExecType.ReleaseAll;
    }

    [Model(Description = "イベントコマンド・サウンド（メモリ全解放）")]
    public partial class SoundReleaseAll
    {
        #region Constructors

        #region Required

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        /// <param name="settings">設定DTO</param>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="settings"/> が <see langword="null"/> の場合。
        /// </exception>
        /// <exception cref="ArgumentException">
        ///     <paramref name="settings"/> に <see langword="null"/> 要素が含まれる場合。
        /// </exception>
        public SoundReleaseAll(ISoundReleaseAllSettings settings)
        {
            ThrowHelper.ValidateArgumentNotNull(settings is null, nameof(settings));
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.EventCommandCode is null,
                nameof(settings),
                nameof(settings.EventCommandCode)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.Indent is null,
                nameof(settings),
                nameof(settings.Indent)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ExpansionString is null,
                nameof(settings),
                nameof(settings.ExpansionString)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AudioType is null,
                nameof(settings),
                nameof(settings.AudioType)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.AudioFileName is null,
                nameof(settings),
                nameof(settings.AudioFileName)
            );

            SoundImpl = new SoundInternal(
                new SoundInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    ExecType = settings.ExecType,
                    AudioType = settings.AudioType,
                    SoundId = settings.SoundId,
                    Specification = settings.Specification,
                    FadeTime = settings.FadeTime,
                    NumberVariable = settings.NumberVariable,
                    StartTime = settings.StartTime,
                    Volume = settings.Volume,
                    Frequency = settings.Frequency,
                    LoopPoint = settings.LoopPoint,
                    AudioFileName = settings.AudioFileName,
                    UseDetailStringByEventCommandSentence = false,
                    UseDurationStrIfStop = true,
                }
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => SoundImpl.NumberVariableCount,
                stringVariableCountGetter: () => SoundImpl.StringVariableCount,
                safetyNumberVariableGetter: SoundImpl.GetSafetyNumberVariable,
                safetyStringVariableGetter: SoundImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: SoundImpl.SetSafetyNumberVariable,
                safetyStringVariableSetter: SoundImpl.SetSafetyStringVariable
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(SoundImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public SoundReleaseAll() : this(new SoundReleaseAllSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_20))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_20();
            }
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(ISoundReleaseAllSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && AudioType == other.AudioType
                   && SoundId == other.SoundId
                   && Specification == other.Specification
                   && FadeTime == other.FadeTime
                   && NumberVariable == other.NumberVariable
                   && StartTime == other.StartTime
                   && Volume == other.Volume
                   && Frequency == other.Frequency
                   && LoopPoint == other.LoopPoint
                   && AudioFileName == other.AudioFileName
                ;
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.20未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_20()
        {
            WodiLibLogger.GetInstance()
                .Warning(
                    VersionWarningMessage.NotUnderInCommand(
                        $"{nameof(SoundReleaseAll)}",
                        VersionConfig.GetConfigWoditorVersion(),
                        WoditorVersion.Ver2_20
                    )
                );
        }

        #endregion

        #endregion
    }
}

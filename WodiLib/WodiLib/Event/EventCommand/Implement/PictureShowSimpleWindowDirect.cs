// ========================================
// Project Name : WodiLib
// File Name    : PictureShowSeWindowDirect.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    [Model(Description = "イベントコマンド・ピクチャ（表示） お手軽ウィンドウ（直接指定）")]
    public partial class PictureShowSimpleWindowDirect
    {
        #region Properties

        #region public

        /// <summary>読み込みファイル名</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "\"\"")]
        public string LoadFileName
        {
            [Pure] get => PictureDrawImpl.LoadFileNameOrDrawString;
            set => PictureDrawImpl.LoadFileNameOrDrawString = value;
        }

        /// <summary>生成サイズ横</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int GenerateSizeWidth
        {
            [Pure] get => PictureDrawImpl.DivisionWidth;
            set => PictureDrawImpl.DivisionWidth = value;
        }

        /// <summary>生成サイズ縦</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int GenerateSizeHeight
        {
            [Pure] get => PictureDrawImpl.DivisionHeight;
            set => PictureDrawImpl.DivisionHeight = value;
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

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
        public PictureShowSimpleWindowDirect(IPictureShowSimpleWindowDirectSettings settings)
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
                settings.Position is null,
                nameof(settings),
                nameof(settings.Position)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.ZoomScale is null,
                nameof(settings),
                nameof(settings.ZoomScale)
            );
            ThrowHelper.ValidateArgumentPropertyNotNull(
                settings.LoadFileName is null,
                nameof(settings),
                nameof(settings.LoadFileName)
            );

            PictureShowImpl = new PictureShowInternal(
                new PictureShowInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    ExecCode = EventCommandConstant.PictureShow.ExecCode.Show,
                    DisplayTypeCode = EventCommandConstant.PictureShow.ShowTypeCode.SimpleWindowDirect,
                    PictureNumberStart = settings.PictureNumberStart,
                    IsMultiTarget = settings.IsMultiTarget,
                    PictureNumberEnd = settings.PictureNumberEnd,
                    Position = settings.Position,
                    IsRelativeCoordinate = settings.IsRelativeCoordinate,
                    Pattern = new PictureDrawCanSameInt(1)
                    {
                        Value = settings.Pattern,
                        IsSame = settings.IsSamePattern,
                    },
                    Opacity = new PictureDrawCanSameInt(255)
                    {
                        Value = settings.Opacity,
                        IsSame = settings.IsSameOpacity,
                    },
                    PrintType = settings.PrintType,
                    IsSamePrintType = settings.IsSamePrintType,
                    ProcessTime = settings.ProcessTime,
                    Delay = settings.Delay,
                    Angle = new PictureDrawCanSameInt(0)
                    {
                        Value = settings.Angle,
                        IsSame = settings.IsSameAngle,
                    },
                    ZoomScale = settings.ZoomScale,
                    Color = new ColorSettings
                    {
                        R = settings.ColorR,
                        G = settings.ColorG,
                        B = settings.ColorB,
                    },
                    IsSameColor = settings.IsSameColor,
                    DivisionWidth = settings.GenerateSizeWidth,
                    DivisionHeight = settings.GenerateSizeHeight,
                    IsLinkScroll = settings.IsLinkScroll,
                    IsUseString = true,
                    IsLoadForVariableAddress = false,
                    LoadFileNameOrDrawString = settings.LoadFileName,
                    LoadFileStringVarGetter = () => 0,
                    LoadFileStringVarSetter = _ => { },
                    AnchorPosition = settings.AnchorPosition,
                }
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => PictureDrawImpl.NumberVariableCount,
                stringVariableCountGetter: () => PictureDrawImpl.StringVariableCount,
                safetyNumberVariableGetter: GetSafetyNumberVariable,
                safetyStringVariableGetter: GetSafetyStringVariable,
                safetyNumberVariableSetter: SetSafetyNumberVariable,
                safetyStringVariableSetter: SetSafetyStringVariable,
                isNormalNumberArgIndex: PictureDrawImpl.IsNormalNumberArgIndex
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(
                PictureDrawImpl,
                (_, name) => name switch
                {
                    nameof(PictureDrawImpl.LoadFileNameOrDrawString) => new[] { nameof(LoadFileName) },
                    nameof(PictureDrawImpl.DivisionWidth) => new[] { nameof(GenerateSizeWidth) },
                    nameof(PictureDrawImpl.DivisionHeight) => new[] { nameof(GenerateSizeHeight) },
                    _ => new[] { name },
                }
            );
            PropagatePropertyChangeEvent(PictureShowImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public PictureShowSimpleWindowDirect() : this(new PictureShowSimpleWindowDirectSettings())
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
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IPictureShowSimpleWindowDirectSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && LoadFileName == other.LoadFileName
                   && GenerateSizeWidth == other.GenerateSizeWidth
                   && GenerateSizeHeight == other.GenerateSizeHeight
                   && PictureNumberStart == other.PictureNumberStart
                   && IsMultiTarget == other.IsMultiTarget
                   && PictureNumberEnd == other.PictureNumberEnd
                   && IsLinkScroll == other.IsLinkScroll
                   // 自由変形の場合、表示位置は書き出さないため比較しない
                   && (!Position.IsNormalPosition || AnchorPosition == other.AnchorPosition)
                   && Position.ItemEquals(other.Position)
                   && IsRelativeCoordinate == other.IsRelativeCoordinate
                   && Pattern == other.Pattern
                   && IsSamePattern == other.IsSamePattern
                   && Opacity == other.Opacity
                   && IsSameOpacity == other.IsSameOpacity
                   && PrintType == other.PrintType
                   && IsSamePrintType == other.IsSamePrintType
                   && ProcessTime == other.ProcessTime
                   && Delay == other.Delay
                   && Angle == other.Angle
                   && IsSameAngle == other.IsSameAngle
                   && ZoomScale.ItemEquals(other.ZoomScale)
                   && ColorR == other.ColorR
                   && ColorG == other.ColorG
                   && ColorB == other.ColorB
                   && IsSameColor == other.IsSameColor
                ;
        }

        #endregion

        #endregion
    }
}

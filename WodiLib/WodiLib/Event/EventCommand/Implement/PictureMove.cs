// ========================================
// Project Name : WodiLib
// File Name    : PictureMove.cs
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
    [Model(Description = "イベントコマンド・ピクチャ（移動）")]
    public partial class PictureMove
    {
        #region Properties

        #region public

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte NumberVariableCountMin => PictureDrawImpl.NumberVariableCountMin;

        /// <inheritdoc/>
        [ImmutableProperty]
        [Pure]
        public byte StringVariableCountMin => PictureDrawImpl.StringVariableCountMin;

        /// <summary>ピクチャ番号（開始）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumberStart
        {
            [Pure] get => PictureDrawImpl.PictureNumberStart;
            set => PictureDrawImpl.PictureNumberStart = value;
        }

        /// <summary>連続ピクチャ操作フラグ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsMultiTarget
        {
            [Pure] get => PictureDrawImpl.IsMultiTarget;
            set => PictureDrawImpl.IsMultiTarget = value;
        }

        /// <summary>ピクチャ番号（終了）</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int PictureNumberEnd
        {
            [Pure] get => PictureDrawImpl.PictureNumberEnd;
            set => PictureDrawImpl.PictureNumberEnd = value;
        }

        /// <summary>座標</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(
            ReturnType = typeof(INormalOrFreePositionSettings),
            DefaultValue = "new NormalOrFreePositionSettings()"
        )]
        public NormalOrFreePosition Position
        {
            [Pure] get => PictureDrawImpl.Position;
            set => PictureDrawImpl.Position = value;
        }

        /// <summary>座標相対モード</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsRelativeCoordinate
        {
            [Pure] get => PictureDrawImpl.IsRelativeCoordinate;
            set => PictureDrawImpl.IsRelativeCoordinate = value;
        }

        /// <summary>パターン</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int Pattern
        {
            [Pure] get => PictureDrawImpl.Pattern;
            set => PictureDrawImpl.Pattern = value;
        }

        /// <summary>パターン同値</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsSamePattern
        {
            [Pure] get => PictureDrawImpl.IsSamePattern;
            set => PictureDrawImpl.IsSamePattern = value;
        }

        /// <summary>不透明度</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "255")]
        public int Opacity
        {
            [Pure] get => PictureDrawImpl.Opacity;
            set => PictureDrawImpl.Opacity = value;
        }

        /// <summary>不透明度同値</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsSameOpacity
        {
            [Pure] get => PictureDrawImpl.IsSameOpacity;
            set => PictureDrawImpl.IsSameOpacity = value;
        }

        /// <summary>表示形式</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "PictureDrawType.Normal")]
        public PictureDrawType PrintType
        {
            [Pure] get => PictureDrawImpl.PrintType;
            set => PictureDrawImpl.PrintType = value;
        }

        /// <summary>表示形式同値</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsSamePrintType
        {
            [Pure] get => PictureDrawImpl.IsSamePrintType;
            set => PictureDrawImpl.IsSamePrintType = value;
        }

        /// <summary>処理時間</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int ProcessTime
        {
            [Pure] get => PictureDrawImpl.ProcessTime;
            set => PictureDrawImpl.ProcessTime = value;
        }

        /// <summary>発動ディレイ</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int Delay
        {
            [Pure] get => PictureDrawImpl.Delay;
            set => PictureDrawImpl.Delay = value;
        }

        /// <summary>角度</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "0")]
        public int Angle
        {
            [Pure] get => PictureDrawImpl.Angle;
            set => PictureDrawImpl.Angle = value;
        }

        /// <summary>角度同値</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsSameAngle
        {
            [Pure] get => PictureDrawImpl.IsSameAngle;
            set => PictureDrawImpl.IsSameAngle = value;
        }

        /// <summary>拡大率</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        [ImmutableProperty]
        [SettingsProperty(
            ReturnType = typeof(IZoomScaleSettings),
            DefaultValue = "new ZoomScaleSettings()"
        )]
        public ZoomScale ZoomScale
        {
            [Pure] get => PictureDrawImpl.ZoomScale;
            set => PictureDrawImpl.ZoomScale = value;
        }

        /// <summary>カラーR</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int ColorR
        {
            [Pure] get => PictureDrawImpl.ColorR;
            set => PictureDrawImpl.ColorR = value;
        }

        /// <summary>カラーG</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int ColorG
        {
            [Pure] get => PictureDrawImpl.ColorG;
            set => PictureDrawImpl.ColorG = value;
        }

        /// <summary>カラーB</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "100")]
        public int ColorB
        {
            [Pure] get => PictureDrawImpl.ColorB;
            set => PictureDrawImpl.ColorB = value;
        }

        /// <summary>カラー同値</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsSameColor
        {
            [Pure] get => PictureDrawImpl.IsSameColor;
            set => PictureDrawImpl.IsSameColor = value;
        }

        /// <summary>分割数横</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int DivisionWidth
        {
            [Pure] get => PictureDrawImpl.DivisionWidth;
            set => PictureDrawImpl.DivisionWidth = value;
        }

        /// <summary>分割数縦</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "1")]
        public int DivisionHeight
        {
            [Pure] get => PictureDrawImpl.DivisionHeight;
            set => PictureDrawImpl.DivisionHeight = value;
        }

        #endregion

        #region private

        /// <summary>
        ///     表示形式コード。
        /// </summary>
        /// <remarks>
        ///     バイナリ入出力用に <see cref="PictureDrawInternal"/> の表示形式コードを橋渡しする内部アクセサ。
        ///     公開プロパティは <see cref="PrintType"/> / <see cref="IsSamePrintType"/> であり、
        ///     本アクセサは設定DTO・<see cref="ItemEquals(IPictureMoveSettings?)"/> の対象外（Show 系の
        ///     <see cref="PictureShowInternal.DrawTypeCode"/> と同じ内部ブリッジ）。
        /// </remarks>
        private byte DrawTypeCode
        {
            [Pure]
            get => PictureDrawImpl.IsSamePrintType
                ? PictureDrawInternal.FlgSameDrawType
                : PictureDrawImpl.PrintType.Code;
            set
            {
                if (value == PictureDrawInternal.FlgSameDrawType)
                {
                    PictureDrawImpl.IsSamePrintType = true;
                    PictureDrawImpl.PrintType = PictureDrawType.Normal;
                    return;
                }

                PictureDrawImpl.PrintType = PictureDrawType.FromByte(value);
            }
        }

        #endregion

        #region internal

        [ImmutableProperty(Accessibility = "internal")]
        internal PictureDrawInternal PictureDrawImpl { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region fields

        private byte anchorPositionCode;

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
        public PictureMove(IPictureMoveSettings settings)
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

            PictureDrawImpl = new PictureDrawInternal(
                new PictureDrawInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    ExecCode = EventCommandConstant.PictureShow.ExecCode.Move,
                    DisplayTypeCode = 0, // PictureMove の場合使用しない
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
                    Color = new ColorSettings()
                    {
                        R = settings.ColorR,
                        G = settings.ColorG,
                        B = settings.ColorB,
                    },
                    IsSameColor = settings.IsSameColor,
                    DivisionWidth = settings.DivisionWidth,
                    DivisionHeight = settings.DivisionHeight,
                    IsUseString = false,
                    IsLoadForVariableAddress = false,
                    LoadFileNameOrDrawString = "",
                    LoadFileStringVarGetter = () => 0,
                    LoadFileStringVarSetter = _ => { },
                    AnchorPositionCodeGetter = () => anchorPositionCode,
                    AnchorPositionCodeSetter = v => anchorPositionCode = v,
                    DrawTypeCodeGetter = () => DrawTypeCode,
                    DrawTypeCodeSetter = v => DrawTypeCode = v,
                }
            );

            impl = new EventCommandInternal(
                commandCode: settings.EventCommandCode,
                indent: settings.Indent,
                expansionString: settings.ExpansionString,
                numberVariableCountGetter: () => PictureDrawImpl.NumberVariableCount,
                stringVariableCountGetter: () => PictureDrawImpl.StringVariableCount,
                safetyNumberVariableGetter: PictureDrawImpl.GetSafetyNumberVariable,
                safetyStringVariableGetter: PictureDrawImpl.GetSafetyStringVariable,
                safetyNumberVariableSetter: PictureDrawImpl.SetSafetyNumberVariable,
                safetyStringVariableSetter: PictureDrawImpl.SetSafetyStringVariable,
                isNormalNumberArgIndex: PictureDrawImpl.IsNormalNumberArgIndex
            );

            PropagatePropertyChangeEvent();
        }

        /// <summary>
        ///     各プロパティのプロパティ変更通知を自身に伝播させる。
        /// </summary>
        private void PropagatePropertyChangeEvent()
        {
            PropagatePropertyChangeEvent(PictureDrawImpl);
            PropagatePropertyChangeEvent(impl);
        }

        #endregion

        #region Convenience

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public PictureMove() : this(new PictureMoveSettings())
        {
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public int GetSafetyNumberVariable(int index)
            => PictureDrawImpl.GetSafetyNumberVariable(index);

        /// <inheritdoc/>
        [Pure]
        [ImmutableMethod]
        public string GetSafetyStringVariable(int index)
            => PictureDrawImpl.GetSafetyStringVariable(index);

        /// <inheritdoc/>
        public void SetSafetyNumberVariable(int index, int value)
            => PictureDrawImpl.SetSafetyNumberVariable(index, value);

        /// <inheritdoc/>
        public void SetSafetyStringVariable(int index, string value)
            => PictureDrawImpl.SetSafetyStringVariable(index, value);

        /// <inheritdoc/>
        [ImmutableMethod]
        public void OutputVersionWarningLogIfNeed()
        {
        }

        /// <inheritdoc/>
        [Pure]
        public bool ItemEquals(IPictureMoveSettings? other)
        {
            if (ReferenceEquals(null, other)) return false;
            return RawEventCommandCode == other.RawEventCommandCode
                   && Indent == other.Indent
                   && ExpansionString.Equals(other.ExpansionString)
                   && ExpansionNumberArgList.ItemEquals(other.ExpansionNumberArgList)
                   && ExpansionStringArgList.ItemEquals(other.ExpansionStringArgList)
                   && PictureNumberStart == other.PictureNumberStart
                   && IsMultiTarget == other.IsMultiTarget
                   && PictureNumberEnd == other.PictureNumberEnd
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
                   && DivisionWidth == other.DivisionWidth
                   && DivisionHeight == other.DivisionHeight
                ;
        }

        #endregion

        #endregion
    }
}

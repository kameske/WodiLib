// ========================================
// Project Name : WodiLib
// File Name    : PictureShowInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.Diagnostics.Contracts;
using WodiLib.Sys;

namespace WodiLib.Event
{
    internal record PictureShowInternalSettings
    {
        /// <summary>イベントコマンドコード</summary>
        public EventCommandCode EventCommandCode { get; init; } = null!;

        /// <summary>処理内容コード</summary>
        public byte ExecCode { get; init; }

        /// <summary>表示タイプコード</summary>
        public byte DisplayTypeCode { get; init; }

        /// <summary>ピクチャ番号（開始）</summary>
        public int PictureNumberStart { get; init; }

        /// <summary>連続ピクチャ操作フラグ</summary>
        public bool IsMultiTarget { get; init; }

        /// <summary>ピクチャ番号（終了）</summary>
        public int PictureNumberEnd { get; init; }

        /// <summary>座標</summary>
        public INormalOrFreePositionSettings Position { get; init; } = new NormalOrFreePositionSettings();

        /// <summary>座標相対モード</summary>
        public bool IsRelativeCoordinate { get; init; }

        /// <summary>パターン</summary>
        public PictureDrawCanSameInt Pattern { get; init; } = new(1);

        /// <summary>不透明度</summary>
        public PictureDrawCanSameInt Opacity { get; init; } = new(255);

        /// <summary>表示形式</summary>
        public PictureDrawType PrintType { get; init; } = PictureDrawType.Normal;

        /// <summary>表示形式同値</summary>
        public bool IsSamePrintType { get; init; }

        /// <summary>処理時間</summary>
        public int ProcessTime { get; init; }

        /// <summary>発動ディレイ</summary>
        public int Delay { get; init; }

        /// <summary>角度</summary>
        public PictureDrawCanSameInt Angle { get; init; } = new(0);

        /// <summary>拡大率</summary>
        public IZoomScaleSettings ZoomScale { get; init; } = new ZoomScaleSettings();

        /// <summary>カラーRGB</summary>
        public IColorSettings Color { get; init; } = new Color();

        /// <summary>カラー同値</summary>
        public bool IsSameColor { get; init; }

        /// <summary>分割数横</summary>
        public int DivisionWidth { get; init; }

        /// <summary>分割数縦</summary>
        public int DivisionHeight { get; init; }

        /// <summary>スクロールとリンク</summary>
        public bool IsLinkScroll { get; init; }

        /// <summary>文字列使用フラグ</summary>
        public bool IsUseString { get; init; }

        /// <summary>文字列変数指定フラグフラグ</summary>
        public bool IsLoadForVariableAddress { get; init; }

        /// <summary>読み込みファイル名または表示文字列</summary>
        public string LoadFileNameOrDrawString = "";

        public PictureAnchorPosition AnchorPosition { get; init; } = PictureAnchorPosition.LeftUp;

        /// <summary>読み込みファイル指定文字列変数</summary>
        public Func<int> LoadFileStringVarGetter { get; init; } = DelegateCache.DefaultGetter<int>();

        /// <summary>読み込みファイル指定文字列変数</summary>
        public Action<int> LoadFileStringVarSetter { get; init; } = DelegateCache.EmptySetter<int>();
    }

    /// <summary>
    ///     イベントコマンド・ピクチャ（表示）共通処理委譲クラス
    /// </summary>
    internal class PictureShowInternal : ModelBase
    {
        #region Properties

        #region public

        /// <summary>ピクチャ表示位置</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public PictureAnchorPosition AnchorPosition
        {
            [Pure] get => anchorPosition;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(AnchorPosition));

                SetField(ref anchorPosition, value);
            }
        }

        /// <summary>自由変形フラグ</summary>
        [Pure]
        public bool IsFreePosition => PictureDrawImpl.IsFreePosition;

        /// <summary>スクロールとリンク</summary>
        public bool IsLinkScroll
        {
            [Pure] get => PictureDrawImpl.IsLinkScroll;
            set => PictureDrawImpl.IsLinkScroll = value;
        }

        /// <summary>表示形式コード</summary>
        public byte DrawTypeCode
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

        internal PictureDrawInternal PictureDrawImpl { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private PictureAnchorPosition anchorPosition;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public PictureShowInternal(PictureShowInternalSettings settings)
        {
            anchorPosition = settings.AnchorPosition;

            PictureDrawImpl = new PictureDrawInternal(
                new PictureDrawInternalSettings
                {
                    EventCommandCode = settings.EventCommandCode,
                    ExecCode = EventCommandConstant.PictureShow.ExecCode.Show,
                    DisplayTypeCode = settings.DisplayTypeCode,
                    PictureNumberStart = settings.PictureNumberStart,
                    IsMultiTarget = settings.IsMultiTarget,
                    PictureNumberEnd = settings.PictureNumberEnd,
                    Position = settings.Position,
                    IsRelativeCoordinate = settings.IsRelativeCoordinate,
                    Pattern = settings.Pattern,
                    Opacity = settings.Opacity,
                    PrintType = settings.PrintType,
                    IsSamePrintType = settings.IsSamePrintType,
                    ProcessTime = settings.ProcessTime,
                    Delay = settings.Delay,
                    Angle = settings.Angle,
                    ZoomScale = settings.ZoomScale,
                    Color = settings.Color,
                    IsSameColor = settings.IsSameColor,
                    DivisionWidth = settings.DivisionWidth,
                    DivisionHeight = settings.DivisionHeight,
                    IsLinkScroll = settings.IsLinkScroll,
                    IsUseString = settings.IsUseString,
                    IsLoadForVariableAddress = settings.IsLoadForVariableAddress,
                    LoadFileNameOrDrawString = settings.LoadFileNameOrDrawString,
                    LoadFileStringVarGetter = settings.LoadFileStringVarGetter,
                    LoadFileStringVarSetter = settings.LoadFileStringVarSetter,
                    AnchorPositionCodeGetter = () => AnchorPosition.Code,
                    AnchorPositionCodeSetter = v => AnchorPosition = PictureAnchorPosition.FromByte(v),
                    DrawTypeCodeGetter = () => DrawTypeCode,
                    DrawTypeCodeSetter = v => DrawTypeCode = v,
                }
            );
        }

        #endregion
    }
}

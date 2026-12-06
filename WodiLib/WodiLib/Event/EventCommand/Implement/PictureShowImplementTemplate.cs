using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;

namespace WodiLib.Event
{
    public partial class PictureShowLoadFileDirect
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal PictureShowInternal PictureShowImpl { get; }

        [ImmutableProperty(Accessibility = "internal")]
        internal PictureDrawInternal PictureDrawImpl => PictureShowImpl.PictureDrawImpl;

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

        /// <summary>ピクチャ表示位置</summary>
        /// <exception cref="PropertyNullException">nullをセットした場合</exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "PictureAnchorPosition.LeftUp")]
        public PictureAnchorPosition AnchorPosition
        {
            [Pure] get => PictureShowImpl.AnchorPosition;
            set => PictureShowImpl.AnchorPosition = value;
        }

        /// <summary>スクロールとリンク</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLinkScroll
        {
            [Pure] get => PictureShowImpl.IsLinkScroll;
            set => PictureShowImpl.IsLinkScroll = value;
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
    }

    public partial class PictureShowLoadFileVariable
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal PictureShowInternal PictureShowImpl { get; }

        [ImmutableProperty(Accessibility = "internal")]
        internal PictureDrawInternal PictureDrawImpl => PictureShowImpl.PictureDrawImpl;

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

        /// <summary>ピクチャ表示位置</summary>
        /// <exception cref="PropertyNullException">nullをセットした場合</exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "PictureAnchorPosition.LeftUp")]
        public PictureAnchorPosition AnchorPosition
        {
            [Pure] get => PictureShowImpl.AnchorPosition;
            set => PictureShowImpl.AnchorPosition = value;
        }

        /// <summary>スクロールとリンク</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLinkScroll
        {
            [Pure] get => PictureShowImpl.IsLinkScroll;
            set => PictureShowImpl.IsLinkScroll = value;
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
    }

    public partial class PictureShowSimpleWindowDirect
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal PictureShowInternal PictureShowImpl { get; }

        [ImmutableProperty(Accessibility = "internal")]
        internal PictureDrawInternal PictureDrawImpl => PictureShowImpl.PictureDrawImpl;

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

        /// <summary>ピクチャ表示位置</summary>
        /// <exception cref="PropertyNullException">nullをセットした場合</exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "PictureAnchorPosition.LeftUp")]
        public PictureAnchorPosition AnchorPosition
        {
            [Pure] get => PictureShowImpl.AnchorPosition;
            set => PictureShowImpl.AnchorPosition = value;
        }

        /// <summary>スクロールとリンク</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLinkScroll
        {
            [Pure] get => PictureShowImpl.IsLinkScroll;
            set => PictureShowImpl.IsLinkScroll = value;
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
    }

    public partial class PictureShowSimpleWindowVariable
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal PictureShowInternal PictureShowImpl { get; }

        [ImmutableProperty(Accessibility = "internal")]
        internal PictureDrawInternal PictureDrawImpl => PictureShowImpl.PictureDrawImpl;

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

        /// <summary>ピクチャ表示位置</summary>
        /// <exception cref="PropertyNullException">nullをセットした場合</exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "PictureAnchorPosition.LeftUp")]
        public PictureAnchorPosition AnchorPosition
        {
            [Pure] get => PictureShowImpl.AnchorPosition;
            set => PictureShowImpl.AnchorPosition = value;
        }

        /// <summary>スクロールとリンク</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLinkScroll
        {
            [Pure] get => PictureShowImpl.IsLinkScroll;
            set => PictureShowImpl.IsLinkScroll = value;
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
    }

    public partial class PictureShowString
    {
        [ImmutableProperty(Accessibility = "internal")]
        internal PictureShowInternal PictureShowImpl { get; }

        [ImmutableProperty(Accessibility = "internal")]
        internal PictureDrawInternal PictureDrawImpl => PictureShowImpl.PictureDrawImpl;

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

        /// <summary>ピクチャ表示位置</summary>
        /// <exception cref="PropertyNullException">nullをセットした場合</exception>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "PictureAnchorPosition.LeftUp")]
        public PictureAnchorPosition AnchorPosition
        {
            [Pure] get => PictureShowImpl.AnchorPosition;
            set => PictureShowImpl.AnchorPosition = value;
        }

        /// <summary>スクロールとリンク</summary>
        [ImmutableProperty]
        [SettingsProperty(DefaultValue = "false")]
        public bool IsLinkScroll
        {
            [Pure] get => PictureShowImpl.IsLinkScroll;
            set => PictureShowImpl.IsLinkScroll = value;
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
    }
}

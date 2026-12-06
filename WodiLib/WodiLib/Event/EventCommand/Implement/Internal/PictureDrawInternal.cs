// ========================================
// Project Name : WodiLib
// File Name    : PictureDrawInternal.cs
//
// MIT License Copyright(c) 2019 kameske
// see LICENSE file
// ========================================

using System;
using System.ComponentModel;
using System.Diagnostics.Contracts;
using WodiLib.SourceGenerator.Domain.Model.Attributes;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;

namespace WodiLib.Event
{
    internal record PictureDrawInternalSettings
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

        /// <summary>文字列変数指定フラグ</summary>
        public bool IsLoadForVariableAddress { get; init; }

        /// <summary>読み込みファイル名または表示文字列</summary>
        public string LoadFileNameOrDrawString = "";

        /// <summary>読み込みファイル指定文字列変数</summary>
        public Func<int> LoadFileStringVarGetter { get; init; } = DelegateCache.DefaultGetter<int>();

        /// <summary>読み込みファイル指定文字列変数</summary>
        public Action<int> LoadFileStringVarSetter { get; init; } = DelegateCache.EmptySetter<int>();

        /// <summary>表示位置コード</summary>
        public Func<byte> AnchorPositionCodeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>表示位置コード</summary>
        public Action<byte> AnchorPositionCodeSetter { get; init; } = DelegateCache.EmptySetter<byte>();

        /// <summary>表示形式コード</summary>
        public Func<byte> DrawTypeCodeGetter { get; init; } = DelegateCache.DefaultGetter<byte>();

        /// <summary>表示形式コード</summary>
        public Action<byte> DrawTypeCodeSetter { get; init; } = DelegateCache.EmptySetter<byte>();
    }

    /// <summary>
    ///     イベントコマンド・ピクチャ（表示・移動）共通処理委譲クラス
    /// </summary>
    internal class PictureDrawInternal : ModelBase
    {
        #region Constants

        #region public

        /// <summary>数値変数最大数</summary>
        public static readonly int NumberVariableMax = 26;

        /// <summary>表示形式同値コード</summary>
        public static readonly byte FlgSameDrawType = 0x0F;

        #endregion

        #region private

        /// <summary>自由変形フラグ表示位置コード値</summary>
        private static readonly byte FreePositionPositionCode = PictureAnchorPosition.Center.Code;

        /// <summary>同値（パターン/透過度/角度）</summary>
        private const int SameValue = -1000000;

        /// <summary>座標相対指定フラグ値</summary>
        private const byte FlgRelativeCoordinate = 0x01;

        /// <summary>ピクチャ連続フラグ値</summary>
        private const byte FlgMultiTarget = 0x01;

        /// <summary>スクロールとリンクフラグ値</summary>
        private const byte FlgLinkScroll = 0x02;

        /// <summary>自由変形フラグ値</summary>
        private const byte FlgFreePosition = 0x04;

        /// <summary>カラー同値フラグ値</summary>
        private const byte FlgSameColor = 1;

        /// <summary>カラー指定フラグ値</summary>
        private const byte FlgDifferColor = 2;

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Events

        #region private

        /// <summary>
        ///     拡大率プロパティ変更通知
        /// </summary>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        /// <remarks>
        ///     拡大率の各プロパティの変更は <see cref="ZoomScale"/> 自身が通知する。
        ///     ここでは、拡大率に応じて変わる数値変数の数だけを再計算する
        ///     （値が変わった場合だけ通知される）。
        /// </remarks>
        private void OnZoomScalePropertyChanged(object sender, PropertyChangedEventArgs args)
            => PublishNumberVariableCount();


        /// <summary>
        ///     座標プロパティ変更通知
        /// </summary>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        private void OnPositionPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            // 自由変形かどうかで数値変数の数が変わる（座標の変更は Position 自身が通知する）
            if (args.PropertyName == nameof(NormalOrFreePosition.IsNormalPosition))
            {
                PublishNumberVariableCount();
            }
        }

        /// <summary>
        ///     色プロパティ変更通知
        /// </summary>
        /// <param name="sender">送信元</param>
        /// <param name="args">情報</param>
        private void OnColorPropertyChanged(object sender, PropertyChangedEventArgs args)
        {
            switch (args.PropertyName)
            {
                case nameof(Color.R):
                    NotifyPropertyChanged(nameof(ColorR));
                    PublishNumberVariableCount();
                    break;

                case nameof(Color.G):
                    NotifyPropertyChanged(nameof(ColorG));
                    PublishNumberVariableCount();
                    break;

                case nameof(Color.B):
                    NotifyPropertyChanged(nameof(ColorB));
                    PublishNumberVariableCount();
                    break;
            }
        }

        /// <summary>
        ///     <see cref="NumberVariableCount"/> 変化通知
        /// </summary>
        /// <param name="newValue">変化後の値</param>
        private void SubscribeChangeNumberVariableCount(int newValue)
        {
            NotifyPropertyChanged(nameof(NumberVariableCount));
        }

        /// <summary>
        ///     <see cref="NumberVariableCount"/> が変化した場合、その変更を通知する。
        /// </summary>
        /// <remarks>
        ///     通知の保留中は通知せず、保留の解除後にまとめて通知する。
        ///     <see cref="numberVariableCountPublisher"/> は最後に通知した値を保持しているため、
        ///     保留中に変化して元に戻った場合は通知しない。
        /// </remarks>
        private void PublishNumberVariableCount()
        {
            if (isSuspendNumberVariableCountNotification) return;
            numberVariableCountPublisher.Publish(NumberVariableCount);
        }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Computed

        #region public

        [Pure]
        public byte NumberVariableCount
        {
            get
            {
                // 自由変形あり
                if (IsFreePosition) return 0x1A;
                // 拡大率別々
                if (ZoomScale.ZoomScaleType == ZoomScaleType.Independent && !ZoomScale.IsSetDefaultScale) return 0x14;
                // カラー指定ありかついずれかが100以外
                if (!IsSameColor)
                {
                    if (ColorR != 100) return 0x13;
                    if (ColorG != 100) return 0x13;
                    if (ColorB != 100) return 0x13;
                }

                // 連続ピクチャ指定あり
                if (IsMultiTarget)
                {
                    return IsSameColor
                        ? (byte)0x10
                        : (byte)0x13;
                }

                // 発動ディレイ指定
                if (Delay != 0)
                {
                    return IsSameColor
                        ? (byte)0x0F
                        : (byte)0x13;
                }

                // カラー同値ON
                if (IsSameColor) return 0x0E;
                // 読み込みファイル変数指定
                if (IsLoadForVariableAddress) return 0x0D;
                // 拡大率「縦のみ」「横のみ」
                if ((ZoomScale.ZoomScaleType == ZoomScaleType.OnlyY || ZoomScale.ZoomScaleType == ZoomScaleType.OnlyX)
                    && !ZoomScale.IsSetDefaultScale) return 0x0D;

                return 0x0C;
            }
        }


        public byte StringVariableCount => (byte)(IsUseString
            ? 0x01
            : 0x00);

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region properties

        #region public

        public EventCommandCode EventCommandCode { get; }

        public byte NumberVariableCountMin => 0x0C;

        public byte StringVariableCountMin => 0x00;

        /// <summary>ピクチャ番号</summary>
        public int PictureNumberStart
        {
            [Pure] get => pictureNumberStart;
            set => SetField(ref pictureNumberStart, value);
        }

        /// <summary>連続ピクチャ操作フラグ</summary>
        public bool IsMultiTarget
        {
            [Pure] get => isMultiTarget;
            set
            {
                if (isMultiTarget == value) return;

                isMultiTarget = value;
                NotifyPropertyChanged();
                PublishNumberVariableCount();
            }
        }

        /// <summary>連続ピクチャ数</summary>
        public int PictureNumberEnd
        {
            [Pure] get => pictureNumberEnd;
            set => SetField(ref pictureNumberEnd, value);
        }

        /// <summary>座標</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public NormalOrFreePosition Position
        {
            [Pure] get => position;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(Position));

                // 値が等しくても別インスタンスであれば差し替える（差し替えたインスタンスの編集を反映させるため）
                // 差し替えた場合は、変更を通知する前に購読先を新しいインスタンスに付け替える
                var isReplaced = SetField(
                    ref position,
                    value,
                    ReferenceEquals,
                    (oldValue, newValue) =>
                    {
                        oldValue.PropertyChanged -= OnPositionPropertyChanged;
                        newValue.PropertyChanged += OnPositionPropertyChanged;
                    }
                );
                if (isReplaced) PublishNumberVariableCount();
            }
        }

        /// <summary>座標相対モード</summary>
        public bool IsRelativeCoordinate
        {
            [Pure] get => isRelativeCoordinate;
            set => SetField(ref isRelativeCoordinate, value);
        }

        /// <summary>パターン</summary>
        public int Pattern
        {
            [Pure] get => pattern.Value;
            set
            {
                SetField(value, () => pattern.Value, v => pattern.Value = v);
                IsSamePattern = value == SameValue;
                PublishNumberVariableCount();
            }
        }

        /// <summary>パターン同値</summary>
        public bool IsSamePattern
        {
            [Pure] get => pattern.IsSame;
            set => SetField(value, () => pattern.IsSame, v => pattern.IsSame = v);
        }

        /// <summary>不透明度</summary>
        public int Opacity
        {
            [Pure] get => opacity.Value;
            set => SetField(value, () => opacity.Value, v => opacity.Value = v);
        }

        /// <summary>不透明度同値</summary>
        public bool IsSameOpacity
        {
            [Pure] get => opacity.IsSame;
            set => SetField(value, () => opacity.IsSame, v => opacity.IsSame = v);
        }

        /// <summary>表示形式</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/>をセットしようとした場合。
        /// </exception>
        public PictureDrawType PrintType
        {
            [Pure] get => printType;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(PrintType));

                SetField(ref printType, value);
            }
        }

        /// <summary>表示形式同値</summary>
        public bool IsSamePrintType
        {
            [Pure] get => isSamePrintType;
            set => SetField(ref isSamePrintType, value);
        }

        /// <summary>処理時間</summary>
        public int ProcessTime
        {
            [Pure] get => processTime;
            set => SetField(ref processTime, value);
        }

        /// <summary>発動ディレイ</summary>
        public int Delay
        {
            [Pure] get => delay;
            set
            {
                SetField(ref delay, value);
                PublishNumberVariableCount();
            }
        }

        /// <summary>角度</summary>
        public int Angle
        {
            [Pure] get => angle.Value;
            set => SetField(value, () => angle.Value, v => angle.Value = v);
        }

        /// <summary>角度同値</summary>
        public bool IsSameAngle
        {
            [Pure] get => angle.IsSame;
            set => SetField(value, () => angle.IsSame, v => angle.IsSame = v);
        }

        /// <summary>拡大率</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットしようとした場合。
        /// </exception>
        public ZoomScale ZoomScale
        {
            [Pure] get => zoomScale;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(ZoomScale));

                // 値が等しくても別インスタンスであれば差し替える（差し替えたインスタンスの編集を反映させるため）
                // 差し替えた場合は、変更を通知する前に購読先を新しいインスタンスに付け替える
                var isReplaced = SetField(
                    ref zoomScale,
                    value,
                    ReferenceEquals,
                    (oldValue, newValue) =>
                    {
                        oldValue.PropertyChanged -= OnZoomScalePropertyChanged;
                        newValue.PropertyChanged += OnZoomScalePropertyChanged;
                    }
                );
                if (isReplaced) PublishNumberVariableCount();
            }
        }

        /* フィールド color には コンストラクタで OnColorPropertyChanged をセットする */

        public Color Color { get; }

        /// <summary>カラーR</summary>
        public int ColorR
        {
            [Pure] get => Color.R;
            set
            {
                Color.R = value;
                PublishNumberVariableCount();
            }
        }

        /// <summary>カラーG</summary>
        public int ColorG
        {
            [Pure] get => Color.G;
            set
            {
                Color.G = value;
                PublishNumberVariableCount();
            }
        }

        /// <summary>カラーB</summary>
        public int ColorB
        {
            [Pure] get => Color.B;
            set
            {
                Color.B = value;
                PublishNumberVariableCount();
            }
        }

        /// <summary>カラー同値</summary>
        public bool IsSameColor
        {
            [Pure] get => isSameColor;
            set
            {
                SetField(ref isSameColor, value);
                PublishNumberVariableCount();
            }
        }

        /// <summary>自由変形フラグ</summary>
        /// <remarks>
        ///     <see cref="Position"/> の <see cref="NormalOrFreePosition.IsNormalPosition"/> から求める。
        /// </remarks>
        public bool IsFreePosition
        {
            [Pure] get => !Position.IsNormalPosition;
            set => Position.IsNormalPosition = !value;
        }

        /// <summary>読み込みファイル指定文字列変数</summary>
        public int LoadFileStringVar
        {
            [Pure] get => loadFileStringVarGetter.Invoke();
            set => loadFileStringVarSetter.Invoke(value);
        }

        /// <summary>分割数横</summary>
        public int DivisionWidth
        {
            [Pure] get => divisionWidth;
            set => SetField(ref divisionWidth, value);
        }

        /// <summary>分割数縦</summary>
        public int DivisionHeight
        {
            [Pure] get => divisionHeight;
            set => SetField(ref divisionHeight, value);
        }

        /// <summary>スクロールとリンク</summary>
        public bool IsLinkScroll
        {
            [Pure] get => isLinkScroll;
            set => SetField(ref isLinkScroll, value);
        }

        /// <summary>読み込みファイル名または表示文字列</summary>
        /// <exception cref="PropertyNullException">
        ///     <see langword="null"/> をセットしようとした場合。
        /// </exception>
        public string LoadFileNameOrDrawString
        {
            [Pure] get => loadFileNameOrDrawString;
            set
            {
                ThrowHelper.ValidatePropertyNotNull(value is null, nameof(LoadFileNameOrDrawString));
                SetField(ref loadFileNameOrDrawString, value);
            }
        }

        /// <summary>表示タイプコード</summary>
        public byte DisplayTypeCode { get; }

        /// <summary>処理内容コード</summary>
        public byte ExecCode { get; }

        /// <summary>表示位置コード</summary>
        public byte AnchorPositionCode
        {
            [Pure] get => anchorPositionCodeGetter.Invoke();
            set => anchorPositionCodeSetter.Invoke(value);
        }

        /// <summary>表示形式コード</summary>
        public byte DrawTypeCode
        {
            [Pure] get => drawTypeCodeGetter.Invoke();
            set => drawTypeCodeSetter.Invoke(value);
        }

        /// <summary>文字列使用フラグ</summary>
        [Pure]
        public bool IsUseString { get; }

        /// <summary>文字列変数指定フラグフラグ</summary>
        [Pure]
        public bool IsLoadForVariableAddress { get; }

        #endregion

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Fields

        private int pictureNumberStart;
        private bool isMultiTarget;
        private int pictureNumberEnd;
        private NormalOrFreePosition position;
        private ZoomScale zoomScale;
        private bool isRelativeCoordinate;
        private readonly PictureDrawCanSameInt pattern;
        private readonly PictureDrawCanSameInt opacity;
        private int divisionWidth;
        private int divisionHeight;
        private bool isLinkScroll;

        private PictureDrawType printType;
        private bool isSamePrintType;

        private int processTime;
        private int delay;

        private readonly PictureDrawCanSameInt angle;

        private bool isSameColor;

        private string loadFileNameOrDrawString;

        private readonly Func<int> loadFileStringVarGetter;
        private readonly Action<int> loadFileStringVarSetter;
        private readonly Func<byte> anchorPositionCodeGetter;
        private readonly Action<byte> anchorPositionCodeSetter;
        private readonly Func<byte> drawTypeCodeGetter;
        private readonly Action<byte> drawTypeCodeSetter;

        // --------------------

        private readonly Publisher<int> numberVariableCountPublisher;

        /// <summary>数値変数の数の変更通知を保留しているかどうか</summary>
        private bool isSuspendNumberVariableCountNotification;

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Constructors

        /// <summary>
        ///     コンストラクタ
        /// </summary>
        public PictureDrawInternal(PictureDrawInternalSettings settings)
        {
            EventCommandCode = settings.EventCommandCode;
            ExecCode = settings.ExecCode;
            DisplayTypeCode = settings.DisplayTypeCode;
            PictureNumberStart = settings.PictureNumberStart;
            isMultiTarget = settings.IsMultiTarget;
            pictureNumberEnd = settings.PictureNumberEnd;
            position = new NormalOrFreePosition(settings.Position);
            isRelativeCoordinate = settings.IsRelativeCoordinate;
            pattern = settings.Pattern.DeepClone();
            opacity = settings.Opacity.DeepClone();
            printType = settings.PrintType;
            isSamePrintType = settings.IsSamePrintType;
            processTime = settings.ProcessTime;
            delay = settings.Delay;
            angle = settings.Angle.DeepClone();
            zoomScale = new ZoomScale(settings.ZoomScale);
            Color = new Color(settings.Color);
            isSameColor = settings.IsSameColor;

            IsUseString = settings.IsUseString;

            loadFileStringVarGetter = settings.LoadFileStringVarGetter;
            loadFileStringVarSetter = settings.LoadFileStringVarSetter;
            divisionWidth = settings.DivisionWidth;
            divisionHeight = settings.DivisionHeight;
            isLinkScroll = settings.IsLinkScroll;

            loadFileNameOrDrawString = settings.LoadFileNameOrDrawString;

            anchorPositionCodeGetter = settings.AnchorPositionCodeGetter;
            anchorPositionCodeSetter = settings.AnchorPositionCodeSetter;
            drawTypeCodeGetter = settings.DrawTypeCodeGetter;
            drawTypeCodeSetter = settings.DrawTypeCodeSetter;
            IsLoadForVariableAddress = settings.IsLoadForVariableAddress;

            position.PropertyChanged += OnPositionPropertyChanged;
            zoomScale.PropertyChanged += OnZoomScalePropertyChanged;
            Color.PropertyChanged += OnColorPropertyChanged;

            numberVariableCountPublisher = new Publisher<int>(NumberVariableCount)
                .Subscribe(SubscribeChangeNumberVariableCount);
        }

        #endregion

        // _/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/_/

        #region Methods

        #region public

        /// <summary>
        ///     インデックスを指定して数値変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, <see cref="NumberVariableCount"/> - 1)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public int GetSafetyNumberVariable(int index)
        {
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(0, NumberVariableCount - 1),
                nameof(index),
                index,
                0,
                NumberVariableCount - 1
            );
            switch (index)
            {
                case 0:
                    return EventCommandCode.Code;

                case 1:
                {
                    var byte0 = (byte)(DisplayTypeCode + ExecCode);
                    // 自由変形の場合、表示位置は固定値
                    var anchorPositionCode = IsFreePosition
                        ? FreePositionPositionCode
                        : AnchorPositionCode;
                    var byte1 = (byte)(anchorPositionCode + DrawTypeCode);
                    var byte2 = ZoomScale.ZoomScaleType.Code;
                    byte2 += (byte)(IsRelativeCoordinate
                        ? FlgRelativeCoordinate
                        : 0x00);
                    byte byte3 = 0x00;
                    {
                        // byte3
                        byte3 += (byte)(IsMultiTarget
                            ? FlgMultiTarget
                            : 0x00);
                        byte3 += (byte)(IsLinkScroll
                            ? FlgLinkScroll
                            : 0x00);
                        byte3 += (byte)(IsFreePosition
                            ? FlgFreePosition
                            : 0x00);
                    }
                    return new[] { byte0, byte1, byte2, byte3 }.ToInt32(Endian.Little);
                }

                case 2:
                    return PictureNumberStart;

                case 3:
                    return ProcessTime;

                case 4:
                    return DivisionWidth;

                case 5:
                    return DivisionHeight;

                case 6:
                    return Pattern;

                case 7:
                    return Opacity;

                case 8:
                    return IsFreePosition
                        ? Position.FreePositionLeftUpX
                        : Position.NormalPositionX;

                case 9:
                    return IsFreePosition
                        ? Position.FreePositionLeftUpY
                        : Position.NormalPositionY;

                case 10:
                    return ZoomScale.Scale1;

                case 11:
                    return Angle;

                case 12:
                    return LoadFileStringVar;

                case 13:
                {
                    var byte3 = IsSameColor
                        ? FlgSameColor
                        : FlgDifferColor;
                    return new byte[] { 0x00, 0x00, 0x00, byte3 }.ToInt32(Endian.Little);
                }

                case 14:
                    return Delay;

                case 15:
                    return PictureNumberEnd;

                case 16:
                    return ColorR;

                case 17:
                    return ColorG;

                case 18:
                    return ColorB;

                case 19:
                    return ZoomScale.Scale2;

                case 20:
                    return Position.FreePositionRightUpX;

                case 21:
                    return Position.FreePositionRightUpY;

                case 22:
                    return Position.FreePositionLeftDownX;

                case 23:
                    return Position.FreePositionLeftDownY;

                case 24:
                    return Position.FreePositionRightDownX;

                case 25:
                    return Position.FreePositionRightDownY;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, NumberVariableCount, index)
                    );
            }
        }

        /// <summary>
        ///     インデックスを指定して文字列変数を取得する。
        ///     ウディタ標準仕様でサポートしているインデックスのみ取得可能。
        /// </summary>
        /// <param name="index">[Range(0, -1～0)] インデックス</param>
        /// <returns>インデックスに対応した値</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        [ImmutableMethod]
        [Pure]
        public string GetSafetyStringVariable(int index)
        {
            if (index < 0 || StringVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 0, StringVariableCount - 1, index)
                );
            switch (index)
            {
                case 0:
                    return LoadFileNameOrDrawString;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(nameof(index), 0, StringVariableCount - 1, index)
                    );
            }
        }

        /// <summary>
        ///     数値変数を設定する。
        /// </summary>
        /// <param name="index">[Range(1, 25)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyNumberVariable(int index, int value)
        {
            // 数値引数の数は数値引数自身の値（発動ディレイ・カラー等）によって決まるため、
            // 設定は現在の数値引数の数によらず最大範囲で受け付ける
            ThrowHelper.ValidateArgumentValueRange(
                !index.IsBetween(1, NumberVariableMax - 1),
                nameof(index),
                index,
                1,
                NumberVariableMax - 1
            );
            switch (index)
            {
                case 1:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    // DisplayTypeCode = (byte)(bytes[0] & 0xF0);
                    // ExecCode = (byte)(bytes[0] & 0x0F);

                    var isFreePosition = (bytes[3] & FlgFreePosition) != 0;

                    // 複数のフラグを反映する途中で数値変数の数が段階的に変化するため、
                    // 反映が終わるまで数値変数の数の変更通知を保留し、最後に1回だけ通知する
                    isSuspendNumberVariableCountNotification = true;
                    try
                    {
                        // 自由変形の場合、表示位置は固定値のため設定しない
                        if (!isFreePosition) AnchorPositionCode = (byte)(bytes[1] & 0xF0);
                        DrawTypeCode = (byte)(bytes[1] & 0x0F);

                        ZoomScale.ZoomScaleType = ZoomScaleType.FromByte((byte)(bytes[2] & 0xF0));
                        IsRelativeCoordinate = (bytes[2] & 0x0F) == FlgRelativeCoordinate;

                        IsMultiTarget = (bytes[3] & FlgMultiTarget) != 0;
                        IsLinkScroll = (bytes[3] & FlgLinkScroll) != 0;
                        IsFreePosition = isFreePosition;
                    }
                    finally
                    {
                        isSuspendNumberVariableCountNotification = false;
                        PublishNumberVariableCount();
                    }

                    return;
                }

                case 2:
                    PictureNumberStart = value;
                    return;

                case 3:
                    ProcessTime = value;
                    return;

                case 4:
                    DivisionWidth = value;
                    return;

                case 5:
                    DivisionHeight = value;
                    return;

                case 6:
                    Pattern = value;
                    return;

                case 7:
                    Opacity = value;
                    return;

                case 8:
                    if (IsFreePosition) Position.FreePositionLeftUpX = value;
                    else Position.NormalPositionX = value;
                    return;

                case 9:
                    if (IsFreePosition) Position.FreePositionLeftUpY = value;
                    else Position.NormalPositionY = value;
                    return;

                case 10:
                    ZoomScale.Scale1 = value;
                    return;

                case 11:
                    Angle = value;
                    return;

                case 12:
                    LoadFileStringVar = value;
                    return;

                case 13:
                {
                    var bytes = value.ToBytes(Endian.Little);
                    IsSameColor = bytes[3] == FlgSameColor;
                    return;
                }

                case 14:
                    Delay = value;
                    return;

                case 15:
                    PictureNumberEnd = value;
                    return;

                case 16:
                    ColorR = value;
                    return;

                case 17:
                    ColorG = value;
                    return;

                case 18:
                    ColorB = value;
                    return;

                case 19:
                    ZoomScale.Scale2 = value;
                    return;

                case 20:
                    Position.FreePositionRightUpX = value;
                    return;

                case 21:
                    Position.FreePositionRightUpY = value;
                    return;

                case 22:
                    Position.FreePositionLeftDownX = value;
                    return;

                case 23:
                    Position.FreePositionLeftDownY = value;
                    return;

                case 24:
                    Position.FreePositionRightDownX = value;
                    return;

                case 25:
                    Position.FreePositionRightDownY = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(
                            nameof(index),
                            1,
                            NumberVariableCount,
                            index
                        )
                    );
            }
        }

        /// <summary>
        ///     文字列変数を設定する。
        /// </summary>
        /// <param name="index">[Range(0, -1～0)] インデックス</param>
        /// <param name="value">設定値</param>
        /// <exception cref="ArgumentOutOfRangeException">
        ///     <paramref name="index"/> が指定範囲外の場合。
        /// </exception>
        /// <exception cref="ArgumentNullException">
        ///     <paramref name="value"/> が <see langword="null"/> の場合。
        /// </exception>
        [EditorBrowsable(EditorBrowsableState.Advanced)]
        public void SetSafetyStringVariable(int index, string value)
        {
            ThrowHelper.ValidateArgumentNotNull(value is null, nameof(value));

            if (index < 0 || StringVariableCount <= index)
                throw new ArgumentOutOfRangeException(
                    ErrorMessage.OutOfRange(nameof(index), 0, StringVariableCount - 1, index)
                );
            switch (index)
            {
                case 0:
                    LoadFileNameOrDrawString = value;
                    return;

                default:
                    throw new ArgumentOutOfRangeException(
                        ErrorMessage.OutOfRange(
                            nameof(index),
                            0,
                            StringVariableCount - 1,
                            index
                        )
                    );
            }
        }

        /// <summary>
        ///     指定した数値引数インデックスが通常使用の範囲であるか（拡張引数でないか）を返す。
        /// </summary>
        /// <remarks>
        ///     数値引数の数は数値引数自身の値（発動ディレイ・カラー等）によって決まるため、
        ///     現在の数値引数の数によらず最大範囲を通常使用の範囲とする。
        /// </remarks>
        /// <param name="index">インデックス</param>
        /// <returns>通常使用範囲の引数インデックスの場合true</returns>
        public bool IsNormalNumberArgIndex(int index) => index < NumberVariableMax;

        public void OutputVersionWarningLogIfNeed()
        {
            if (VersionConfig.IsUnderVersion(WoditorVersion.Ver2_00))
            {
                OutputVersionWarningLogIfNeed_UnderVer2_00();
            }
        }

        #endregion

        #region private

        /// <summary>
        ///     設定バージョン = 2.00未満 の場合の警告
        /// </summary>
        private void OutputVersionWarningLogIfNeed_UnderVer2_00()
        {
            if (IsFreePosition)
            {
                WodiLibLogger.GetInstance()
                    .Warning(
                        VersionWarningMessage.NotUnderInCommandSetting(
                            $"{nameof(PictureDrawInternal)}.{nameof(IsFreePosition)}",
                            $"{true}",
                            VersionConfig.GetConfigWoditorVersion(),
                            WoditorVersion.Ver2_00
                        )
                    );
            }
        }

        #endregion

        #endregion
    }
}

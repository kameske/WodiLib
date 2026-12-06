using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class PictureShowLoadFileDirectTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region PictureNumberStart

        [Test]
        public static void PictureNumberStartGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 7;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.PictureNumberStart),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PictureNumberStart = v,
                getter: x => x.PictureNumberStart,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsMultiTarget

        [Test]
        public static void IsMultiTargetGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsMultiTarget),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsMultiTarget = v,
                getter: x => x.IsMultiTarget,
                expectedNotifyProperties: new[] { nameof(PictureShowLoadFileDirect.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region PictureNumberEnd

        [Test]
        public static void PictureNumberEndGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 9;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.PictureNumberEnd),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PictureNumberEnd = v,
                getter: x => x.PictureNumberEnd,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region AnchorPosition

        [Test]
        public static void AnchorPositionGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = PictureAnchorPosition.RightUp;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.AnchorPosition),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.AnchorPosition = v,
                getter: x => x.AnchorPosition,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        [Test]
        public static void AnchorPositionSetTest_Failure_PropertyNullException()
        {
            var instance = new PictureShowLoadFileDirect();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (PictureAnchorPosition)null!,
                setter: (x, v) => x.AnchorPosition = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(PictureShowLoadFileDirect.AnchorPosition))
                )
            );
        }

        #endregion

        #region IsLinkScroll

        [Test]
        public static void IsLinkScrollGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsLinkScroll),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsLinkScroll = v,
                getter: x => x.IsLinkScroll,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Position

        [Test]
        public static void PositionGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = new NormalOrFreePosition(
                NormalOrFreePositionSettings.CreateNormalPosition(11, 13)
            );

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.Position),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Position = v,
                getter: x => x.Position,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        [Test]
        public static void PositionSetTest_Failure_PropertyNullException()
        {
            var instance = new PictureShowLoadFileDirect();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (NormalOrFreePosition)null!,
                setter: (x, v) => x.Position = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(PictureShowLoadFileDirect.Position))
                )
            );
        }

        #endregion

        #region IsRelativeCoordinate

        [Test]
        public static void IsRelativeCoordinateGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsRelativeCoordinate),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsRelativeCoordinate = v,
                getter: x => x.IsRelativeCoordinate,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Pattern

        [Test]
        public static void PatternGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 6;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.Pattern),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Pattern = v,
                getter: x => x.Pattern,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsSamePattern

        [Test]
        public static void IsSamePatternGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsSamePattern),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsSamePattern = v,
                getter: x => x.IsSamePattern,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Opacity

        [Test]
        public static void OpacityGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 200;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.Opacity),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Opacity = v,
                getter: x => x.Opacity,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsSameOpacity

        [Test]
        public static void IsSameOpacityGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsSameOpacity),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsSameOpacity = v,
                getter: x => x.IsSameOpacity,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region PrintType

        [Test]
        public static void PrintTypeGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = PictureDrawType.Sub;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.PrintType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PrintType = v,
                getter: x => x.PrintType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        [Test]
        public static void PrintTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new PictureShowLoadFileDirect();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (PictureDrawType)null!,
                setter: (x, v) => x.PrintType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(PictureShowLoadFileDirect.PrintType))
                )
            );
        }

        #endregion

        #region IsSamePrintType

        [Test]
        public static void IsSamePrintTypeGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsSamePrintType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsSamePrintType = v,
                getter: x => x.IsSamePrintType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ProcessTime

        [Test]
        public static void ProcessTimeGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 33;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.ProcessTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ProcessTime = v,
                getter: x => x.ProcessTime,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Delay

        [Test]
        public static void DelayGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 44;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.Delay),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Delay = v,
                getter: x => x.Delay,
                expectedNotifyProperties: new[] { nameof(PictureShowLoadFileDirect.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Angle

        [Test]
        public static void AngleGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 55;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.Angle),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Angle = v,
                getter: x => x.Angle,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsSameAngle

        [Test]
        public static void IsSameAngleGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsSameAngle),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsSameAngle = v,
                getter: x => x.IsSameAngle,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ZoomScale

        [Test]
        public static void ZoomScaleGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = new ZoomScale(
                new ZoomScaleSettings { ZoomScaleType = ZoomScaleType.Normal, ScaleX = 150 }
            );

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.ZoomScale),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ZoomScale = v,
                getter: x => x.ZoomScale,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     値が等しい別のインスタンスをセットした場合も差し替えられ、変更が通知されること。
        /// </summary>
        [Test]
        public static void ZoomScaleSetTest_Success_EqualValueOtherInstance()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = new ZoomScale(new ZoomScaleSettings());

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ZoomScale = setItem,
                expectedNotifyProperties: new[] { nameof(PictureShowLoadFileDirect.ZoomScale) },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    Assert.IsTrue(ReferenceEquals(setItem, target.ZoomScale))
                )
            );
        }

        [Test]
        public static void ZoomScaleSetTest_Failure_PropertyNullException()
        {
            var instance = new PictureShowLoadFileDirect();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (ZoomScale)null!,
                setter: (x, v) => x.ZoomScale = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(PictureShowLoadFileDirect.ZoomScale))
                )
            );
        }

        #endregion

        #region ZoomScale.ZoomScaleType

        /// <summary>
        ///     拡大率の ZoomScale.ZoomScaleType を切り替えると、数値変数の数の変更だけが通知されること
        /// </summary>
        [Test]
        public static void ZoomScaleZoomScaleTypeChangedTest_Success()
        {
            var instance = new PictureShowLoadFileDirect(
                new PictureShowLoadFileDirectSettings
                {
                    ZoomScale = new ZoomScaleSettings { ZoomScaleType = ZoomScaleType.Normal, ScaleX = 150 },
                }
            );

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ZoomScale.ZoomScaleType = ZoomScaleType.Independent,
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(20, target.NumberVariableCount);
                        Assert.AreEqual(ZoomScaleType.Independent, target.ZoomScale.ZoomScaleType);
                    }
                )
            );
        }

        #endregion

        #region ColorR

        [Test]
        public static void ColorRGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 140;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.ColorR),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ColorR = v,
                getter: x => x.ColorR,
                expectedNotifyProperties: new[] { nameof(PictureShowLoadFileDirect.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ColorG

        [Test]
        public static void ColorGGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 150;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.ColorG),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ColorG = v,
                getter: x => x.ColorG,
                expectedNotifyProperties: new[] { nameof(PictureShowLoadFileDirect.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ColorB

        [Test]
        public static void ColorBGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 160;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.ColorB),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ColorB = v,
                getter: x => x.ColorB,
                expectedNotifyProperties: new[] { nameof(PictureShowLoadFileDirect.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsSameColor

        [Test]
        public static void IsSameColorGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.IsSameColor),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsSameColor = v,
                getter: x => x.IsSameColor,
                expectedNotifyProperties: new[] { nameof(PictureShowLoadFileDirect.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Position.IsNormalPosition

        /// <summary>
        ///     座標の Position.IsNormalPosition を切り替えると、数値変数の数の変更が通知されること
        /// </summary>
        [Test]
        public static void PositionIsNormalPositionChangedTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Position.IsNormalPosition = false,
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(26, target.NumberVariableCount);
                        Assert.AreEqual(false, target.Position.IsNormalPosition);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                    }
                )
            );
        }

        #endregion

        #region DivisionWidth

        [Test]
        public static void DivisionWidthGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.DivisionWidth),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DivisionWidth = v,
                getter: x => x.DivisionWidth,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region DivisionHeight

        [Test]
        public static void DivisionHeightGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.DivisionHeight),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DivisionHeight = v,
                getter: x => x.DivisionHeight,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region LoadFileName

        [Test]
        public static void LoadFileNameGetAndSetTest_Success()
        {
            var instance = new PictureShowLoadFileDirect();
            var setItem = "画像ファイル.png";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureShowLoadFileDirect.LoadFileName),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LoadFileName = v,
                getter: x => x.LoadFileName,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #endregion

        #endregion

        #region SettingsInterface

        /// <summary>
        ///     設定DTOインタフェースに意図したプロパティがすべて定義されていること。
        /// </summary>
        [Test]
        public static void SettingInterfacePropertyTest()
        {
            IPictureShowLoadFileDirectSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.PictureNumberStart;
            _ = settings.IsMultiTarget;
            _ = settings.PictureNumberEnd;
            _ = settings.AnchorPosition;
            _ = settings.IsLinkScroll;
            _ = settings.Position;
            _ = settings.IsRelativeCoordinate;
            _ = settings.Pattern;
            _ = settings.IsSamePattern;
            _ = settings.Opacity;
            _ = settings.IsSameOpacity;
            _ = settings.PrintType;
            _ = settings.IsSamePrintType;
            _ = settings.ProcessTime;
            _ = settings.Delay;
            _ = settings.Angle;
            _ = settings.IsSameAngle;
            _ = settings.ZoomScale;
            _ = settings.ColorR;
            _ = settings.ColorG;
            _ = settings.ColorB;
            _ = settings.IsSameColor;
            _ = settings.LoadFileName;
            _ = settings.DivisionWidth;
            _ = settings.DivisionHeight;
            Assert.Pass();
        }

        #endregion

        #region SettingsDto

        /// <summary>
        ///     設定DTOに意図したプロパティがすべて実装されていること。
        /// </summary>
        [Test]
        public static void SettingsDtoPropertyTest()
        {
            var dto = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = dto.PictureNumberStart;
            _ = dto.IsMultiTarget;
            _ = dto.PictureNumberEnd;
            _ = dto.AnchorPosition;
            _ = dto.IsLinkScroll;
            _ = dto.Position;
            _ = dto.IsRelativeCoordinate;
            _ = dto.Pattern;
            _ = dto.IsSamePattern;
            _ = dto.Opacity;
            _ = dto.IsSameOpacity;
            _ = dto.PrintType;
            _ = dto.IsSamePrintType;
            _ = dto.ProcessTime;
            _ = dto.Delay;
            _ = dto.Angle;
            _ = dto.IsSameAngle;
            _ = dto.ZoomScale;
            _ = dto.ColorR;
            _ = dto.ColorG;
            _ = dto.ColorB;
            _ = dto.IsSameColor;
            _ = dto.LoadFileName;
            _ = dto.DivisionWidth;
            _ = dto.DivisionHeight;
            Assert.Pass();
        }

        #endregion

        #endregion

        #region Constructors

        #region NoParam

        /// <summary>
        ///     引数なしコンストラクタが正常に終了すること
        /// </summary>
        [Test]
        public static void ConstructorTest_NoParam_Success()
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new PictureShowLoadFileDirect(),
                instanceVerifier: ValueVerifier<PictureShowLoadFileDirect>.AreItemEquals(
                    new PictureShowLoadFileDirectSettings()
                )
            );
        }

        #endregion

        #region SettingsDto

        /// <summary>
        ///     コンストラクタが正常に終了すること
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Success()
        {
            var settings = CreateSettingsDto();
            constructorTestHelper.ConstructorSuccess(
                factory: () => new PictureShowLoadFileDirect(settings),
                instanceVerifier: ValueVerifier<PictureShowLoadFileDirect>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IPictureShowLoadFileDirectSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureShowLoadFileDirect(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nameof(settings))
                )
            );
        }

        /// <summary>
        ///     設定DTOのプロパティに不適切な null 要素が指定されている場合、
        ///     ArgumentException が発生すること
        /// </summary>
        [TestCase(nameof(PictureShowLoadFileDirect.LoadFileName))]
        [TestCase(nameof(PictureShowLoadFileDirect.ExpansionString))]
        [TestCase(nameof(PictureShowLoadFileDirect.Position))]
        [TestCase(nameof(PictureShowLoadFileDirect.ZoomScale))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureShowLoadFileDirect(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region GetSafetyNumberVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(150 /* EventCommandCode.Picture.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が 意図した値を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(
                    12288
                    + 512
                    + 3145728
                    + 65536
                    + 16777216
                    + 33554432
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が ピクチャ番号（開始） を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(7)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が 処理時間 を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(33)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     GetSafetyNumberVariable(4) が 分割数（横） を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(2)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が 分割数（縦） を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(4)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     GetSafetyNumberVariable(6) が パターン を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(6)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     GetSafetyNumberVariable(7) が 不透明度 を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(200)
            );
        }

        #endregion

        #region index = 8

        /// <summary>
        ///     自由変形OFFのとき、GetSafetyNumberVariable(8) が 座標X を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index8_NormalPosition_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(8),
                resultValueVerifier: ValueVerifier.AreEquals(11)
            );
        }

        /// <summary>
        ///     自由変形ONのとき、GetSafetyNumberVariable(8) が 自由変形・左上座標X を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index8_FreePosition_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(8),
                resultValueVerifier: ValueVerifier.AreEquals(71)
            );
        }

        #endregion

        #region index = 9

        /// <summary>
        ///     自由変形OFFのとき、GetSafetyNumberVariable(9) が 座標Y を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index9_NormalPosition_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(9),
                resultValueVerifier: ValueVerifier.AreEquals(13)
            );
        }

        /// <summary>
        ///     自由変形ONのとき、GetSafetyNumberVariable(9) が 自由変形・左上座標Y を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index9_FreePosition_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(9),
                resultValueVerifier: ValueVerifier.AreEquals(73)
            );
        }

        #endregion

        #region index = 10

        /// <summary>
        ///     GetSafetyNumberVariable(10) が 拡大率（Scale1／拡大率種別Independent時は横） を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index10_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(10),
                resultValueVerifier: ValueVerifier.AreEquals(120)
            );
        }

        #endregion

        #region index = 11

        /// <summary>
        ///     GetSafetyNumberVariable(11) が 角度 を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index11_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(11),
                resultValueVerifier: ValueVerifier.AreEquals(55)
            );
        }

        #endregion

        #region index = 12

        /// <summary>
        ///     GetSafetyNumberVariable(12) が 常に 0（読込ファイルを数値変数で指定しないため未使用） を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index12_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(12),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 13

        /// <summary>
        ///     GetSafetyNumberVariable(13) が 色同値フラグ を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index13_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(13),
                resultValueVerifier: ValueVerifier.AreEquals(33554432)
            );
        }

        #endregion

        #region index = 14

        /// <summary>
        ///     GetSafetyNumberVariable(14) が ディレイ を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index14_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(14),
                resultValueVerifier: ValueVerifier.AreEquals(44)
            );
        }

        #endregion

        #region index = 15

        /// <summary>
        ///     GetSafetyNumberVariable(15) が ピクチャ番号（終了） を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index15_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(15),
                resultValueVerifier: ValueVerifier.AreEquals(9)
            );
        }

        #endregion

        #region index = 16

        /// <summary>
        ///     GetSafetyNumberVariable(16) が 色 R を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index16_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(16),
                resultValueVerifier: ValueVerifier.AreEquals(140)
            );
        }

        #endregion

        #region index = 17

        /// <summary>
        ///     GetSafetyNumberVariable(17) が 色 G を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index17_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(17),
                resultValueVerifier: ValueVerifier.AreEquals(150)
            );
        }

        #endregion

        #region index = 18

        /// <summary>
        ///     GetSafetyNumberVariable(18) が 色 B を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index18_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(18),
                resultValueVerifier: ValueVerifier.AreEquals(160)
            );
        }

        #endregion

        #region index = 19

        /// <summary>
        ///     GetSafetyNumberVariable(19) が 拡大率（Scale2／拡大率種別Independent時は縦） を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index19_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(19),
                resultValueVerifier: ValueVerifier.AreEquals(130)
            );
        }

        #endregion

        #region index = 20

        /// <summary>
        ///     GetSafetyNumberVariable(20) が 自由変形・右上座標X を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index20_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(20),
                resultValueVerifier: ValueVerifier.AreEquals(19)
            );
        }

        #endregion

        #region index = 21

        /// <summary>
        ///     GetSafetyNumberVariable(21) が 自由変形・右上座標Y を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index21_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(21),
                resultValueVerifier: ValueVerifier.AreEquals(21)
            );
        }

        #endregion

        #region index = 22

        /// <summary>
        ///     GetSafetyNumberVariable(22) が 自由変形・左下座標X を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index22_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(22),
                resultValueVerifier: ValueVerifier.AreEquals(23)
            );
        }

        #endregion

        #region index = 23

        /// <summary>
        ///     GetSafetyNumberVariable(23) が 自由変形・左下座標Y を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index23_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(23),
                resultValueVerifier: ValueVerifier.AreEquals(25)
            );
        }

        #endregion

        #region index = 24

        /// <summary>
        ///     GetSafetyNumberVariable(24) が 自由変形・右下座標X を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index24_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(24),
                resultValueVerifier: ValueVerifier.AreEquals(27)
            );
        }

        #endregion

        #region index = 25

        /// <summary>
        ///     GetSafetyNumberVariable(25) が 自由変形・右下座標Y を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index25_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberFreePositionTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(25),
                resultValueVerifier: ValueVerifier.AreEquals(29)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(12)]
        public static void GetSafetyNumberVariableTest_Failure_Default_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     連続ピクチャなし・ディレイなし・カラー同値ONの状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(14)]
        public static void GetSafetyNumberVariableTest_Failure_SameColor_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        IsSameColor = true,
                        IsMultiTarget = false,
                        Delay = 0,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     ディレイありかつカラー同値ONの状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(15)]
        public static void GetSafetyNumberVariableTest_Failure_HasDelayAndSameColor_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        Delay = 1,
                        IsSameColor = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     ディレイありかつカラー同値OFFの状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(19)]
        public static void GetSafetyNumberVariableTest_Failure_HasDelayAndNotSameColor_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        Delay = 1,
                        IsSameColor = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     連続ピクチャありかつカラー同値ONの状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(16)]
        public static void GetSafetyNumberVariableTest_Failure_MultiTargetAndSameColor_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        IsMultiTarget = true,
                        PictureNumberStart = 1,
                        PictureNumberEnd = 15,
                        IsSameColor = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     連続ピクチャありかつカラー同値OFFの状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(19)]
        public static void GetSafetyNumberVariableTest_Failure_MultiTargetAndNotSameColor_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        IsMultiTarget = true,
                        PictureNumberStart = 1,
                        PictureNumberEnd = 15,
                        IsSameColor = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     カラー指定ありかついずれかが100以外の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(19)]
        public static void GetSafetyNumberVariableTest_Failure_NotSameColor_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        IsSameColor = false,
                        ColorR = 110,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     拡大率別々の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(20)]
        public static void GetSafetyNumberVariableTest_Failure_ZoomScaleIndependent_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        ZoomScale = new ZoomScaleSettings
                            { ZoomScaleType = ZoomScaleType.Independent, ScaleX = 150, ScaleY = 120 },
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     自由変形ONの状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(26)]
        public static void GetSafetyNumberVariableTest_Failure_FreePosition_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(
                    new PictureShowLoadFileDirectSettings
                    {
                        Position = NormalOrFreePositionSettings.CreateFreePosition((1, 2), (3, 4), (5, 6), (7, 8)),
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が 読込ファイル名 を返すこと。
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("画像ファイル.png")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureShowLoadFileDirect(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        /// <summary>
        ///     SetSafetyNumberVariable の検証で用いる既定状態のインスタンスを生成する。
        /// </summary>
        private static PictureShowLoadFileDirect CreateSetNumberTestInstance()
            => new();

        /// <summary>
        ///     拡大率を個別指定（Independent）したインスタンスを生成する。
        ///     拡大率（縦）（index 19）は拡大率種別が Independent のときのみ使用されるため、拡大率 X/Y（index 10・19）の検証に用いる。
        /// </summary>
        private static PictureShowLoadFileDirect CreateSetNumberZoomInstance()
            => new(
                new PictureShowLoadFileDirectSettings
                {
                    ZoomScale = new ZoomScaleSettings { ZoomScaleType = ZoomScaleType.Independent },
                }
            );

        /// <summary>
        ///     自由変形ONのインスタンスを生成する。
        ///     自由変形時の座標編集（index 8/9 が自由変形・左上座標を編集すること）の検証に用いる。
        /// </summary>
        private static PictureShowLoadFileDirect CreateSetNumberFreePositionInstance()
            => new(
                new PictureShowLoadFileDirectSettings
                {
                    Position = new NormalOrFreePositionSettings { IsNormalPosition = false },
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) は アンカー位置・描画形式・拡大率種別・相対座標・一括対象・リンクスクロール の各フラグを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(
                    1,
                    12288 + 512 + 3145728 + 65536 + 16777216 + 33554432
                ),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.AnchorPosition),
                    nameof(PictureShowLoadFileDirect.PrintType),
                    nameof(PictureShowLoadFileDirect.IsRelativeCoordinate),
                    nameof(PictureShowLoadFileDirect.IsMultiTarget),
                    nameof(PictureShowLoadFileDirect.IsLinkScroll),
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(19, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(true, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.RightUp, target.AnchorPosition);
                        Assert.AreEqual(true, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Sub, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Independent, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(1) は 自由変形フラグ を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_FreePosition_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 16777216 + 33554432 + 67108864),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.IsMultiTarget),
                    nameof(PictureShowLoadFileDirect.IsLinkScroll),
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(26, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(true, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(false, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        private static readonly object[]
            SetSafetyNumberVariableTest_Index1_NumberVariableCountNotifiedOnce_TestCaseSource =
            {
                new object[]
                    { "通常 → 連続ピクチャ＋自由変形", new PictureShowLoadFileDirectSettings(), 16777216 + 67108864, 26, true },
                new object[]
                {
                    "自由変形 → 連続ピクチャのみ",
                    new PictureShowLoadFileDirectSettings
                        { Position = new NormalOrFreePositionSettings { IsNormalPosition = false } },
                    16777216, 19, true,
                },
                new object[]
                {
                    "連続ピクチャ → 自由変形のみ", new PictureShowLoadFileDirectSettings { IsMultiTarget = true }, 67108864, 26,
                    true,
                },
                new object[]
                {
                    "連続ピクチャ＋自由変形 → どちらもなし",
                    new PictureShowLoadFileDirectSettings
                    {
                        IsMultiTarget = true, Position = new NormalOrFreePositionSettings { IsNormalPosition = false },
                    },
                    0, 12, true,
                },
                new object[]
                {
                    "連続ピクチャ＋自由変形 → 自由変形のみ（個数は変わらない）",
                    new PictureShowLoadFileDirectSettings
                    {
                        IsMultiTarget = true, Position = new NormalOrFreePositionSettings { IsNormalPosition = false },
                    },
                    67108864, 26, false,
                },
            };

        /// <summary>
        ///     SetSafetyNumberVariable(1) で複数のフラグを同時に変更しても、数値変数の数の変更は最後に1回だけ通知されること
        ///     （個数が最終的に変わらない場合は通知されないこと）
        /// </summary>
        [TestCaseSource(nameof(SetSafetyNumberVariableTest_Index1_NumberVariableCountNotifiedOnce_TestCaseSource))]
        public static void SetSafetyNumberVariableTest_Index1_NumberVariableCountNotifiedOnce(
            string description,
            PictureShowLoadFileDirectSettings settings,
            int value,
            int expectedNumberVariableCount,
            bool isNumberVariableCountChanged
        )
        {
            var instance = new PictureShowLoadFileDirect(settings);
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, value),
                expectedNotifyProperties: isNumberVariableCountChanged
                    ? new[]
                    {
                        nameof(PictureShowLoadFileDirect.IsMultiTarget),
                        nameof(PictureShowLoadFileDirect.NumberVariableCount),
                    }
                    : new[]
                    {
                        nameof(PictureShowLoadFileDirect.IsMultiTarget),
                    },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(expectedNumberVariableCount, target.NumberVariableCount, description);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(1) は 各フラグ を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_AllOff_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) は ピクチャ開始番号 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 7),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.PictureNumberStart),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(7, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は 処理時間 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 33),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.ProcessTime),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(33, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) は 分割数横 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 2),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.DivisionWidth),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(2, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は 分割数縦 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 4),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.DivisionHeight),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(4, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     SetSafetyNumberVariable(6) は パターン を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 6),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.Pattern),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(6, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     SetSafetyNumberVariable(7) は 不透明度 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index7_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(7, 200),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.Opacity),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(200, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 8

        /// <summary>
        ///     自由変更OFFの状態で、SetSafetyNumberVariable(8) は 座標X を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index8_NormalPosition_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(8, 11),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(11, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     自由変形ONの状態で、SetSafetyNumberVariable(8) は 左上座標X を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index8_FreePosition_Success()
        {
            var instance = CreateSetNumberFreePositionInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(8, 71),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(26, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(false, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(71, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 9

        /// <summary>
        ///     自由変形OFFの状態で、SetSafetyNumberVariable(9) は 座標Y を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index9_NormalPosition_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(9, 13),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(13, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     自由変形ONの状態で、SetSafetyNumberVariable(9) は 左上座標Y を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index9_FreePosition_Success()
        {
            var instance = CreateSetNumberFreePositionInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(9, 73),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(26, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(false, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(73, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 10

        /// <summary>
        ///     SetSafetyNumberVariable(10) は 拡大率X を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index10_Success()
        {
            var instance = CreateSetNumberZoomInstance();
            // 前提：拡大率が既定値（100）のため、実行前の数値変数の数は 12
            Assert.AreEqual(12, instance.NumberVariableCount);
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(10, 120),
                expectedNotifyProperties: new[]
                {
                    // 拡大率が既定値でなくなり、数値変数の数が変わる（12 → 20）
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(20, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(120, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Independent, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(10) は 拡大率X を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index10_SameValue_Success()
        {
            var instance = CreateSetNumberZoomInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(10, 100),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Independent, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 11

        /// <summary>
        ///     SetSafetyNumberVariable(11) は 角度 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index11_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(11, 55),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.Angle),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(55, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 12

        /// <summary>
        ///     SetSafetyNumberVariable(12) は 無効（読込ファイルを数値変数で指定しないため）であり、状態が変化しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index12_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(12, 3000012),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 13

        /// <summary>
        ///     SetSafetyNumberVariable(13) は カラー同値フラグ を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index13_SameColor_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(13, 16777216),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.IsSameColor),
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(14, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(true, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(13) は カラー同値フラグ を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index13_NotSameColor_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(13, 33554432),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 14

        /// <summary>
        ///     SetSafetyNumberVariable(14) は ディレイ を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index14_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(14, 44),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.Delay),
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(19, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(44, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(14) は ディレイ を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index14_Zero_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(14, 0),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 15

        /// <summary>
        ///     SetSafetyNumberVariable(15) は ピクチャ番号（終了） を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index15_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(15, 9),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.PictureNumberEnd),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(9, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 16

        /// <summary>
        ///     SetSafetyNumberVariable(16) は ColorR を更新すること
        ///     色が既定（100）以外に指定されることで NumberVariableCount が 13 → 19 に変化する。
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index16_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(16, 140),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.ColorR),
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(19, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(140, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(16) は カラーR を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index16_Default_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(16, 100),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 17

        /// <summary>
        ///     SetSafetyNumberVariable(17) は カラーG を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index17_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(17, 150),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.ColorG),
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(19, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(150, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(17) は カラーG を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index17_Default_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(17, 100),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 18

        /// <summary>
        ///     SetSafetyNumberVariable(18) は カラーB を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index18_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(18, 160),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.ColorB),
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(19, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(160, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(18) は カラーB を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index18_Default_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(18, 100),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 19

        /// <summary>
        ///     SetSafetyNumberVariable(19) は 拡大率Y を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index19_Success()
        {
            var instance = CreateSetNumberZoomInstance();
            // 前提：拡大率が既定値（100）のため、実行前の数値変数の数は 12
            Assert.AreEqual(12, instance.NumberVariableCount);
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(19, 130),
                expectedNotifyProperties: new[]
                {
                    // 拡大率が既定値でなくなり、数値変数の数が変わる（12 → 20）
                    nameof(PictureShowLoadFileDirect.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(20, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(130, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Independent, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(19) は 拡大率Y を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index19_SameValue_Success()
        {
            var instance = CreateSetNumberZoomInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(19, 100),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Independent, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 20

        /// <summary>
        ///     SetSafetyNumberVariable(20) は 右上座標Xを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index20_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(20, 19),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(19, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 21

        /// <summary>
        ///     SetSafetyNumberVariable(21) は 右上座標Y を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index21_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(21, 21),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(21, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 22

        /// <summary>
        ///     SetSafetyNumberVariable(22) は 左下座標X を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index22_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(22, 23),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(23, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 23

        /// <summary>
        ///     SetSafetyNumberVariable(23) は 左下座標Y を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index23_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(23, 25),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(25, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 24

        /// <summary>
        ///     SetSafetyNumberVariable(24) は 右下座標X を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index24_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(24, 27),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(27, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 25

        /// <summary>
        ///     SetSafetyNumberVariable(25) は 右下座標Y を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index25_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(25, 29),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual(12, target.NumberVariableCount);
                        Assert.AreEqual("", target.LoadFileName);
                        Assert.AreEqual(0, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(false, target.IsLinkScroll);
                        Assert.AreEqual(PictureAnchorPosition.LeftUp, target.AnchorPosition);
                        Assert.AreEqual(false, target.IsRelativeCoordinate);
                        Assert.AreEqual(true, target.Position.IsNormalPosition);
                        Assert.AreEqual(0, target.Position.NormalPositionX);
                        Assert.AreEqual(0, target.Position.NormalPositionY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftUpY);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpX);
                        Assert.AreEqual(0, target.Position.FreePositionRightUpY);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownX);
                        Assert.AreEqual(0, target.Position.FreePositionLeftDownY);
                        Assert.AreEqual(0, target.Position.FreePositionRightDownX);
                        Assert.AreEqual(29, target.Position.FreePositionRightDownY);
                        Assert.AreEqual(1, target.Pattern);
                        Assert.AreEqual(false, target.IsSamePattern);
                        Assert.AreEqual(255, target.Opacity);
                        Assert.AreEqual(false, target.IsSameOpacity);
                        Assert.AreEqual(PictureDrawType.Normal, target.PrintType);
                        Assert.AreEqual(false, target.IsSamePrintType);
                        Assert.AreEqual(0, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                        Assert.AreEqual(0, target.Angle);
                        Assert.AreEqual(false, target.IsSameAngle);
                        Assert.AreEqual(100, target.ZoomScale.ScaleX);
                        Assert.AreEqual(100, target.ZoomScale.ScaleY);
                        Assert.AreEqual(ZoomScaleType.Normal, target.ZoomScale.ZoomScaleType);
                        Assert.AreEqual(100, target.ColorR);
                        Assert.AreEqual(100, target.ColorG);
                        Assert.AreEqual(100, target.ColorB);
                        Assert.AreEqual(false, target.IsSameColor);
                        Assert.AreEqual(1, target.DivisionWidth);
                        Assert.AreEqual(1, target.DivisionHeight);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(26)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new PictureShowLoadFileDirect(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     SetSafetyStringVariable(0) は 読込ファイル名 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "設定ファイル.png"),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureShowLoadFileDirect.LoadFileName),
                },
                instanceVerifier: new ValueVerifier<PictureShowLoadFileDirect>(target =>
                    {
                        Assert.AreEqual("設定ファイル.png", target.LoadFileName);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyStringVariable(0) に null を指定したとき、ArgumentNullException が発生すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Failure_Null()
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new PictureShowLoadFileDirect(),
                execAction: target => target.SetSafetyStringVariable(0, null!),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull("value")
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new PictureShowLoadFileDirect(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region OutputVersionWarningLogIfNeed

        // TODO: OutputVersionWarningLogIfNeed のテスト

        #endregion

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new PictureShowLoadFileDirect(CreateSettingsDto());
            IPictureShowLoadFileDirectSettings right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと同じ値を持つ設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_EqualityObject()
        {
            var left = new PictureShowLoadFileDirect(CreateSettingsDto());
            IPictureShowLoadFileDirectSettings right = CreateSettingsDto();
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     null と比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_False_NullObject()
        {
            var left = new PictureShowLoadFileDirect(CreateSettingsDto());
            IPictureShowLoadFileDirectSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(PictureShowLoadFileDirectSettings.PictureNumberStart))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsMultiTarget))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.PictureNumberEnd))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.AnchorPosition))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsLinkScroll))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.Position))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsRelativeCoordinate))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.Pattern))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsSamePattern))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.Opacity))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsSameOpacity))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.PrintType))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsSamePrintType))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.ProcessTime))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.Delay))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.Angle))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsSameAngle))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.ZoomScale))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.ColorR))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.ColorG))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.ColorB))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.IsSameColor))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.LoadFileName))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.DivisionWidth))]
        [TestCase(nameof(PictureShowLoadFileDirectSettings.DivisionHeight))]
        [TestCase(nameof(PictureShowLoadFileDirect.Indent))]
        [TestCase(nameof(PictureShowLoadFileDirect.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new PictureShowLoadFileDirect(CreateSettingsDto());
            IPictureShowLoadFileDirectSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        private static readonly object[] ItemEqualsTest_Settings_True_DifferUnusedValue_TestCaseSource =
        {
            new object[]
            {
                "自由変形の場合、表示位置は比べない",
                new PictureShowLoadFileDirectSettings
                {
                    Position = new NormalOrFreePositionSettings { IsNormalPosition = false },
                    AnchorPosition = PictureAnchorPosition.LeftUp,
                },
                new PictureShowLoadFileDirectSettings
                {
                    Position = new NormalOrFreePositionSettings { IsNormalPosition = false },
                    AnchorPosition = PictureAnchorPosition.RightDown,
                },
            },
            new object[]
            {
                "拡大率「横のみ」の場合、拡大率（縦）は比べない",
                new PictureShowLoadFileDirectSettings
                {
                    ZoomScale = new ZoomScaleSettings
                        { ZoomScaleType = ZoomScaleType.OnlyX, ScaleX = 120, ScaleY = 100 },
                },
                new PictureShowLoadFileDirectSettings
                {
                    ZoomScale = new ZoomScaleSettings
                        { ZoomScaleType = ZoomScaleType.OnlyX, ScaleX = 120, ScaleY = 130 },
                },
            },
            new object[]
            {
                "拡大率「同値」の場合、拡大率は比べない",
                new PictureShowLoadFileDirectSettings
                {
                    ZoomScale = new ZoomScaleSettings { ZoomScaleType = ZoomScaleType.Same, ScaleX = 120, ScaleY = 100 },
                },
                new PictureShowLoadFileDirectSettings
                {
                    ZoomScale = new ZoomScaleSettings { ZoomScaleType = ZoomScaleType.Same, ScaleX = 140, ScaleY = 130 },
                },
            },
        };

        /// <summary>
        ///     書き出さない値だけが異なる設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [TestCaseSource(nameof(ItemEqualsTest_Settings_True_DifferUnusedValue_TestCaseSource))]
        public static void ItemEqualsTest_Settings_True_DifferUnusedValue(
            string description,
            PictureShowLoadFileDirectSettings leftSettings,
            PictureShowLoadFileDirectSettings rightSettings
        )
        {
            var left = new PictureShowLoadFileDirect(leftSettings);
            itemEqualsTestHelper.ItemEquals(
                left,
                (IPictureShowLoadFileDirectSettings)rightSettings,
                expected: true
            );
        }

        #endregion

        #region IEventCommand

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_True_SameObject()
        {
            var left = new PictureShowLoadFileDirect(CreateSettingsDto());
            IEventCommand right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるコードのイベントコマンドと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffObject()
        {
            var left = new PictureShowLoadFileDirect(CreateSettingsDto());
            IEventCommand right = new Blank();
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     null と比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_NullObject()
        {
            var left = new PictureShowLoadFileDirect(CreateSettingsDto());
            IEventCommand? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        #endregion

        #endregion

        #region DeepClone

        /// <summary>
        ///     ディープコピーがコピー元と同一値であること。
        /// </summary>
        [Test]
        public static void DeepCloneTest()
        {
            var instance = new PictureShowLoadFileDirect(CreateSettingsDto());

            deepCloneTestHelper.DeepClone(
                instance,
                resultValueVerifier: null
            );
        }

        #endregion

        #endregion

        #endregion

        #endregion

        #region テスト用Settings作成

        private static PictureShowLoadFileDirect CreateGetNumberTestInstance()
            => new(CreateSettingsDto());

        /// <summary>
        ///     自由変形ONのインスタンスを生成する。
        ///     自由変形時の座標取得（index 8/9 が自由変形・左上座標を返すこと）の検証に用いる。
        /// </summary>
        private static PictureShowLoadFileDirect CreateGetNumberFreePositionTestInstance()
            => new(
                new PictureShowLoadFileDirectSettings
                {
                    Position = new NormalOrFreePositionSettings
                    {
                        IsNormalPosition = false,
                        FreePositionLeftUpX = 71,
                        FreePositionLeftUpY = 73,
                        FreePositionRightUpX = 19,
                        FreePositionRightUpY = 21,
                        FreePositionLeftDownX = 23,
                        FreePositionLeftDownY = 25,
                        FreePositionRightDownX = 27,
                        FreePositionRightDownY = 29,
                    },
                }
            );

        private static INormalOrFreePositionSettings CreatePosition(bool isReplace)
            => new NormalOrFreePositionSettings
            {
                IsNormalPosition = true,
                NormalPositionX = !isReplace
                    ? 11
                    : 12,
                NormalPositionY = 13,
                FreePositionLeftUpX = 15,
                FreePositionLeftUpY = 17,
                FreePositionRightUpX = 19,
                FreePositionRightUpY = 21,
                FreePositionLeftDownX = 23,
                FreePositionLeftDownY = 25,
                FreePositionRightDownX = 27,
                FreePositionRightDownY = 29,
            };

        /// <summary>
        ///     設定DTO作成
        /// </summary>
        /// <param name="nullProperty">
        ///     null を設定するプロパティ名。<br/>
        ///     null の場合いずれのプロパティにも null を設定しない。
        /// </param>
        /// <param name="replaceProperty">
        ///     この引数で指定したプロパティは、指定しなかった場合とは違う値を設定する。
        /// </param>
        private static PictureShowLoadFileDirectSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
 // ReSharper disable SimplifyConditionalTernaryExpression
            return new PictureShowLoadFileDirectSettings
            {
                PictureNumberStart = replaceProperty != nameof(PictureShowLoadFileDirectSettings.PictureNumberStart)
                    ? 7
                    : 8,
                IsMultiTarget = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsMultiTarget)
                    ? true
                    : false,
                PictureNumberEnd = replaceProperty != nameof(PictureShowLoadFileDirectSettings.PictureNumberEnd)
                    ? 9
                    : 10,
                AnchorPosition = replaceProperty != nameof(PictureShowLoadFileDirectSettings.AnchorPosition)
                    ? PictureAnchorPosition.RightUp
                    : PictureAnchorPosition.RightDown,
                IsLinkScroll = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsLinkScroll)
                    ? true
                    : false,
                Position = nullProperty == nameof(PictureShowLoadFileDirectSettings.Position)
                    ? null!
                    : CreatePosition(replaceProperty == nameof(PictureShowLoadFileDirectSettings.Position)),
                IsRelativeCoordinate = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsRelativeCoordinate)
                    ? true
                    : false,
                Pattern = replaceProperty != nameof(PictureShowLoadFileDirectSettings.Pattern)
                    ? 6
                    : 7,
                IsSamePattern = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsSamePattern)
                    ? false
                    : true,
                Opacity = replaceProperty != nameof(PictureShowLoadFileDirectSettings.Opacity)
                    ? 200
                    : 201,
                IsSameOpacity = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsSameOpacity)
                    ? false
                    : true,
                PrintType = replaceProperty != nameof(PictureShowLoadFileDirectSettings.PrintType)
                    ? PictureDrawType.Sub
                    : PictureDrawType.Multi,
                IsSamePrintType = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsSamePrintType)
                    ? false
                    : true,
                ProcessTime = replaceProperty != nameof(PictureShowLoadFileDirectSettings.ProcessTime)
                    ? 33
                    : 34,
                Delay = replaceProperty != nameof(PictureShowLoadFileDirectSettings.Delay)
                    ? 44
                    : 45,
                Angle = replaceProperty != nameof(PictureShowLoadFileDirectSettings.Angle)
                    ? 55
                    : 56,
                IsSameAngle = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsSameAngle)
                    ? false
                    : true,
                ZoomScale = (nullProperty == nameof(PictureShowLoadFileDirectSettings.ZoomScale), replaceProperty == nameof(PictureShowLoadFileDirectSettings.ZoomScale)) switch
                {
                    (true, _) => null!,
                    (false, false) => new ZoomScaleSettings { ZoomScaleType = ZoomScaleType.Independent, ScaleX = 120, ScaleY = 130 },
                    (false, true) => new ZoomScaleSettings { ZoomScaleType = ZoomScaleType.OnlyX, ScaleX = 121, ScaleY = 131 },
                },
                ColorR = replaceProperty != nameof(PictureShowLoadFileDirectSettings.ColorR)
                    ? 140
                    : 141,
                ColorG = replaceProperty != nameof(PictureShowLoadFileDirectSettings.ColorG)
                    ? 150
                    : 151,
                ColorB = replaceProperty != nameof(PictureShowLoadFileDirectSettings.ColorB)
                    ? 160
                    : 161,
                IsSameColor = replaceProperty != nameof(PictureShowLoadFileDirectSettings.IsSameColor)
                    ? false
                    : true,
                LoadFileName = (nullProperty == nameof(PictureShowLoadFileDirectSettings.LoadFileName), replaceProperty == nameof(PictureShowLoadFileDirectSettings.LoadFileName)) switch
                {
                    (true, _) => null!,
                    (false, false) => "画像ファイル.png",
                    (false, true) => "別画像ファイル.png",
                },
                DivisionWidth = replaceProperty != nameof(PictureShowLoadFileDirectSettings.DivisionWidth)
                    ? 2
                    : 3,
                DivisionHeight = replaceProperty != nameof(PictureShowLoadFileDirectSettings.DivisionHeight)
                    ? 4
                    : 5,
                Indent = replaceProperty != nameof(PictureShowLoadFileDirectSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(PictureShowLoadFileDirectSettings.ExpansionString), replaceProperty == nameof(PictureShowLoadFileDirectSettings.ExpansionString)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "拡張文字列",
                    (  false, true ) => "ExpansionString",
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore SimplifyConditionalTernaryExpression
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ZoomScaleTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region ZoomScaleType

        /// <summary>
        ///     プロパティ ZoomScaleType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ZoomScaleTypeGetAndSetTest_Success()
        {
            var instance = new ZoomScale();
            var setItem = ZoomScaleType.OnlyY;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ZoomScale.ZoomScaleType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ZoomScaleType = v,
                getter: x => x.ZoomScaleType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ ZoomScaleType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ZoomScaleTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new ZoomScale();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (ZoomScaleType)null!,
                setter: (x, v) => x.ZoomScaleType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ZoomScale.ZoomScaleType))
                )
            );
        }

        #endregion

        #region ScaleX

        /// <summary>
        ///     プロパティ ScaleX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ScaleXGetAndSetTest_Success()
        {
            var instance = new ZoomScale();
            var setItem = 120;

            // 拡大率「通常」では拡大率横／縦は同一値のため、ScaleX 編集で ScaleY も変更通知される。
            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ZoomScale.ScaleX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ScaleX = v,
                getter: x => x.ScaleX,
                expectedNotifyProperties: new[] { nameof(ZoomScale.ScaleY) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ScaleY

        /// <summary>
        ///     プロパティ ScaleY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ScaleYGetAndSetTest_Success()
        {
            var instance = new ZoomScale();
            var setItem = 90;

            // 拡大率「通常」では拡大率横／縦は同一値のため、ScaleY 編集で ScaleX も変更通知される。
            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ZoomScale.ScaleY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ScaleY = v,
                getter: x => x.ScaleY,
                expectedNotifyProperties: new[] { nameof(ZoomScale.ScaleX) },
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
            IZoomScaleSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.ZoomScaleType;
            _ = settings.ScaleX;
            _ = settings.ScaleY;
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
            _ = dto.ZoomScaleType;
            _ = dto.ScaleX;
            _ = dto.ScaleY;
            Assert.Pass();
        }

        #endregion

        #endregion

        #region Constructors

        #region NoParam

        /// <summary>
        ///     引数なしコンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_NoParam_Success()
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new ZoomScale(),
                instanceVerifier: ValueVerifier<ZoomScale>.AreItemEquals(new ZoomScaleSettings())
            );
        }

        #endregion

        #region SettingsDto

        /// <summary>
        ///     コンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Success()
        {
            var settings = CreateSettingsDto();
            constructorTestHelper.ConstructorSuccess(
                factory: () => new ZoomScale(settings),
                instanceVerifier: ValueVerifier<ZoomScale>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IZoomScaleSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ZoomScale(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nameof(settings))
                )
            );
        }

        /// <summary>
        ///     設定DTOのプロパティに不適切な null 要素が指定されている場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase(nameof(ZoomScaleSettings.ZoomScaleType))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ZoomScale(CreateSettingsDto(nullProperty: nullProperty)),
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

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new ZoomScale(CreateSettingsDto());
            IZoomScaleSettings right = left;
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
            var left = new ZoomScale(CreateSettingsDto());
            IZoomScaleSettings right = CreateSettingsDto();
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
            var left = new ZoomScale(CreateSettingsDto());
            IZoomScaleSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ZoomScaleSettings.ZoomScaleType))]
        [TestCase(nameof(ZoomScaleSettings.ScaleX))]
        [TestCase(nameof(ZoomScaleSettings.ScaleY))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            // 拡大率横・縦の両方を使用する種別で比較する
            var left = new ZoomScale(CreateSettingsDto(baseZoomScaleType: ZoomScaleType.Independent));
            IZoomScaleSettings right = CreateSettingsDto(
                replaceProperty: replaceProperty,
                baseZoomScaleType: ZoomScaleType.Independent
            );
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     使わない拡大率（拡大率種別に応じて書き出さない値）だけが異なる設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_DifferUnusedValue()
        {
            // 縦のみの種別では拡大率横を使用しない
            var left = new ZoomScale(CreateSettingsDto(baseZoomScaleType: ZoomScaleType.OnlyY));
            IZoomScaleSettings right = CreateSettingsDto(
                replaceProperty: nameof(ZoomScaleSettings.ScaleX),
                baseZoomScaleType: ZoomScaleType.OnlyY
            );
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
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
            var instance = new ZoomScale(CreateSettingsDto());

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
        /// <param name="baseZoomScaleType">
        ///     拡大率種別の基準値。<see langword="null"/> の場合 <see cref="ZoomScaleType.OnlyY"/>。
        /// </param>
        /// <returns></returns>
        private static ZoomScaleSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null,
            ZoomScaleType? baseZoomScaleType = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ZoomScaleSettings
            {
                ZoomScaleType = (nullProperty == nameof(ZoomScaleSettings.ZoomScaleType), replaceProperty == nameof(ZoomScaleSettings.ZoomScaleType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => baseZoomScaleType ?? ZoomScaleType.OnlyY,
                    (  false, true ) => (baseZoomScaleType ?? ZoomScaleType.OnlyY) == ZoomScaleType.Independent
                        ? ZoomScaleType.OnlyY
                        : ZoomScaleType.Independent,
                    (  true,  _    ) => null!,
                },
                ScaleX = replaceProperty != nameof(ZoomScaleSettings.ScaleX)
                    ? 120
                    : 140,
                ScaleY = replaceProperty != nameof(ZoomScaleSettings.ScaleY)
                    ? 90
                    : 80,
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

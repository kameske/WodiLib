using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class MapChipConfigTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsNoUp

        /// <summary>
        ///     プロパティ IsNoUp の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNoUpGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsNoUp),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNoUp = v,
                getter: x => x.IsNoUp,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNoLeft

        /// <summary>
        ///     プロパティ IsNoLeft の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNoLeftGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsNoLeft),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNoLeft = v,
                getter: x => x.IsNoLeft,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNoRight

        /// <summary>
        ///     プロパティ IsNoRight の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNoRightGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsNoRight),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNoRight = v,
                getter: x => x.IsNoRight,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNoDown

        /// <summary>
        ///     プロパティ IsNoDown の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNoDownGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsNoDown),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNoDown = v,
                getter: x => x.IsNoDown,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsAboveHero

        /// <summary>
        ///     プロパティ IsAboveHero の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsAboveHeroGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsAboveHero),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsAboveHero = v,
                getter: x => x.IsAboveHero,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsHalfTrans

        /// <summary>
        ///     プロパティ IsHalfTrans の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsHalfTransGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsHalfTrans),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsHalfTrans = v,
                getter: x => x.IsHalfTrans,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsMatchLowerLayer

        /// <summary>
        ///     プロパティ IsMatchLowerLayer の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsMatchLowerLayerGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsMatchLowerLayer),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsMatchLowerLayer = v,
                getter: x => x.IsMatchLowerLayer,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsCounter

        /// <summary>
        ///     プロパティ IsCounter の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsCounterGetAndSetTest_Success()
        {
            var instance = new MapChipConfig();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapChipConfig.IsCounter),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsCounter = v,
                getter: x => x.IsCounter,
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
            IMapChipConfigSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsNoUp;
            _ = settings.IsNoLeft;
            _ = settings.IsNoRight;
            _ = settings.IsNoDown;
            _ = settings.IsAboveHero;
            _ = settings.IsHalfTrans;
            _ = settings.IsMatchLowerLayer;
            _ = settings.IsCounter;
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
            _ = dto.IsNoUp;
            _ = dto.IsNoLeft;
            _ = dto.IsNoRight;
            _ = dto.IsNoDown;
            _ = dto.IsAboveHero;
            _ = dto.IsHalfTrans;
            _ = dto.IsMatchLowerLayer;
            _ = dto.IsCounter;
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
                factory: () => new MapChipConfig(),
                instanceVerifier: ValueVerifier<MapChipConfig>.AreItemEquals(new MapChipConfigSettings())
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
                factory: () => new MapChipConfig(settings),
                instanceVerifier: ValueVerifier<MapChipConfig>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IMapChipConfigSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new MapChipConfig(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region Reset

        /// <summary>
        ///     処理が正常に終了すること
        /// </summary>
        [Test]
        public static void ResetTest_Success()
        {
            var settings = new MapChipConfigSettings
            {
                IsNoUp = false,
                IsNoLeft = true,
                IsNoRight = false,
                IsNoDown = true,
                IsAboveHero = false,
                IsHalfTrans = true,
                IsMatchLowerLayer = false,
                IsCounter = true,
            };

            impureActionTestHelper.ImpureActionSuccess(
                instance: new MapChipConfig(),
                execAction: target => target.Reset(settings),
                expectedNotifyProperties: new[]
                {
                    nameof(MapChipConfig.IsNoLeft),
                    nameof(MapChipConfig.IsNoDown),
                    nameof(MapChipConfig.IsHalfTrans),
                    nameof(MapChipConfig.IsCounter),
                },
                instanceVerifier: new ValueVerifier<MapChipConfig>(instance =>
                    {
                        Assert.AreEqual(settings.IsNoUp, instance.IsNoUp);
                        Assert.AreEqual(settings.IsNoLeft, instance.IsNoLeft);
                        Assert.AreEqual(settings.IsNoRight, instance.IsNoRight);
                        Assert.AreEqual(settings.IsNoDown, instance.IsNoDown);
                        Assert.AreEqual(settings.IsAboveHero, instance.IsAboveHero);
                        Assert.AreEqual(settings.IsHalfTrans, instance.IsHalfTrans);
                        Assert.AreEqual(settings.IsMatchLowerLayer, instance.IsMatchLowerLayer);
                        Assert.AreEqual(settings.IsCounter, instance.IsCounter);
                    }
                )
            );
        }

        #endregion

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new MapChipConfig(CreateSettingsDto());
            IMapChipConfigSettings right = left;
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
            var left = new MapChipConfig(CreateSettingsDto());
            IMapChipConfigSettings right = CreateSettingsDto();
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
            var left = new MapChipConfig(CreateSettingsDto());
            IMapChipConfigSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(MapChipConfigSettings.IsNoUp))]
        [TestCase(nameof(MapChipConfigSettings.IsNoLeft))]
        [TestCase(nameof(MapChipConfigSettings.IsNoRight))]
        [TestCase(nameof(MapChipConfigSettings.IsNoDown))]
        [TestCase(nameof(MapChipConfigSettings.IsAboveHero))]
        [TestCase(nameof(MapChipConfigSettings.IsHalfTrans))]
        [TestCase(nameof(MapChipConfigSettings.IsMatchLowerLayer))]
        [TestCase(nameof(MapChipConfigSettings.IsCounter))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new MapChipConfig(CreateSettingsDto());
            IMapChipConfigSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var instance = new MapChipConfig(CreateSettingsDto());

            deepCloneTestHelper.DeepClone(
                instance,
                resultValueVerifier: null
            );
        }

        #endregion

        #endregion

        #endregion

        #endregion

        #region SettingsDto

        #region Constructor

        #region Flags

        /// <summary>
        ///     設定DTOのコンストラクタが正常に終了すること
        /// </summary>
        [TestCase(0, false, false, false, false, false, false, false, false)]
        [TestCase(1, false, false, false, true, false, false, false, false)]
        [TestCase(2, false, true, false, false, false, false, false, false)]
        [TestCase(4, false, false, true, false, false, false, false, false)]
        [TestCase(8, true, false, false, false, false, false, false, false)]
        [TestCase(16, false, false, false, false, true, false, false, false)]
        [TestCase(64, false, false, false, false, false, true, false, false)]
        [TestCase(512, false, false, false, false, false, false, true, false)]
        [TestCase(128, false, false, false, false, false, false, false, true)]
        public static void SettingsConstructorTest_Flags_Success_NonNullArgs(
            int flags,
            bool expectedIsNoUp,
            bool expectedIsNoLeft,
            bool expectedIsNoRight,
            bool expectedIsNoDown,
            bool expectedIsAboveHero,
            bool expectedIsHalfTrans,
            bool expectedIsMatchLowerLayer,
            bool expectedIsCounter
        )
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new MapChipConfigSettings(flags),
                instanceVerifier: new ValueVerifier<MapChipConfigSettings>(instance =>
                    {
                        Assert.AreEqual(expectedIsNoUp, instance.IsNoUp);
                        Assert.AreEqual(expectedIsNoLeft, instance.IsNoLeft);
                        Assert.AreEqual(expectedIsNoRight, instance.IsNoRight);
                        Assert.AreEqual(expectedIsNoDown, instance.IsNoDown);
                        Assert.AreEqual(expectedIsAboveHero, instance.IsAboveHero);
                        Assert.AreEqual(expectedIsHalfTrans, instance.IsHalfTrans);
                        Assert.AreEqual(expectedIsMatchLowerLayer, instance.IsMatchLowerLayer);
                        Assert.AreEqual(expectedIsCounter, instance.IsCounter);
                    }
                )
            );
        }

        #endregion

        #endregion

        #endregion

        #region テスト用Settings作成

        /// <summary>
        ///     設定DTO作成
        /// </summary>
        /// <param name="replaceProperty">
        ///     この引数で指定したプロパティは、指定しなかった場合とは違う値を設定する。
        /// </param>
        /// <returns></returns>
        private static MapChipConfigSettings CreateSettingsDto(
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new MapChipConfigSettings
            {
                IsNoUp = replaceProperty != nameof(MapChipConfigSettings.IsNoUp),
                IsNoLeft = replaceProperty != nameof(MapChipConfigSettings.IsNoLeft),
                IsNoRight = replaceProperty != nameof(MapChipConfigSettings.IsNoRight),
                IsNoDown = replaceProperty != nameof(MapChipConfigSettings.IsNoDown),
                IsAboveHero = replaceProperty != nameof(MapChipConfigSettings.IsAboveHero),
                IsHalfTrans = replaceProperty != nameof(MapChipConfigSettings.IsHalfTrans),
                IsMatchLowerLayer = replaceProperty != nameof(MapChipConfigSettings.IsMatchLowerLayer),
                IsCounter = replaceProperty != nameof(MapChipConfigSettings.IsCounter),
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

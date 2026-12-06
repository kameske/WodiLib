using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class NormalOrFreePositionTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsNormalPosition

        /// <summary>
        ///     プロパティ IsNormalPosition の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNormalPositionGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = false;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.IsNormalPosition),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNormalPosition = v,
                getter: x => x.IsNormalPosition,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region NormalPositionX

        /// <summary>
        ///     プロパティ NormalPositionX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NormalPositionXGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 100;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.NormalPositionX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NormalPositionX = v,
                getter: x => x.NormalPositionX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region NormalPositionY

        /// <summary>
        ///     プロパティ NormalPositionY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NormalPositionYGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 50;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.NormalPositionY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NormalPositionY = v,
                getter: x => x.NormalPositionY,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionLeftUpX

        /// <summary>
        ///     プロパティ FreePositionLeftUpX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionLeftUpXGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 32;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionLeftUpX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionLeftUpX = v,
                getter: x => x.FreePositionLeftUpX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionLeftUpY

        /// <summary>
        ///     プロパティ FreePositionLeftUpY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionLeftUpYGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 48;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionLeftUpY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionLeftUpY = v,
                getter: x => x.FreePositionLeftUpY,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionLeftDownX

        /// <summary>
        ///     プロパティ FreePositionLeftDownX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionLeftDownXGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 128;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionLeftDownX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionLeftDownX = v,
                getter: x => x.FreePositionLeftDownX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionLeftDownY

        /// <summary>
        ///     プロパティ FreePositionLeftDownY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionLeftDownYGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 8;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionLeftDownY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionLeftDownY = v,
                getter: x => x.FreePositionLeftDownY,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionRightUpX

        /// <summary>
        ///     プロパティ FreePositionRightUpX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionRightUpXGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionRightUpX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionRightUpX = v,
                getter: x => x.FreePositionRightUpX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionRightUpY

        /// <summary>
        ///     プロパティ FreePositionRightUpY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionRightUpYGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionRightUpY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionRightUpY = v,
                getter: x => x.FreePositionRightUpY,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionRightDownX

        /// <summary>
        ///     プロパティ FreePositionRightDownX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionRightDownXGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 30;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionRightDownX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionRightDownX = v,
                getter: x => x.FreePositionRightDownX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FreePositionRightDownY

        /// <summary>
        ///     プロパティ FreePositionRightDownY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FreePositionRightDownYGetAndSetTest_Success()
        {
            var instance = new NormalOrFreePosition();
            var setItem = 250;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(NormalOrFreePosition.FreePositionRightDownY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FreePositionRightDownY = v,
                getter: x => x.FreePositionRightDownY,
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
            INormalOrFreePositionSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsNormalPosition;
            _ = settings.NormalPositionX;
            _ = settings.NormalPositionY;
            _ = settings.FreePositionLeftUpX;
            _ = settings.FreePositionLeftUpY;
            _ = settings.FreePositionLeftDownX;
            _ = settings.FreePositionLeftDownY;
            _ = settings.FreePositionRightUpX;
            _ = settings.FreePositionRightUpY;
            _ = settings.FreePositionRightDownX;
            _ = settings.FreePositionRightDownY;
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
            _ = dto.IsNormalPosition;
            _ = dto.NormalPositionX;
            _ = dto.NormalPositionY;
            _ = dto.FreePositionLeftUpX;
            _ = dto.FreePositionLeftUpY;
            _ = dto.FreePositionLeftDownX;
            _ = dto.FreePositionLeftDownY;
            _ = dto.FreePositionRightUpX;
            _ = dto.FreePositionRightUpY;
            _ = dto.FreePositionRightDownX;
            _ = dto.FreePositionRightDownY;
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
                factory: () => new NormalOrFreePosition(),
                instanceVerifier: ValueVerifier<NormalOrFreePosition>.AreItemEquals(new NormalOrFreePositionSettings())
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
                factory: () => new NormalOrFreePosition(settings),
                instanceVerifier: ValueVerifier<NormalOrFreePosition>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            INormalOrFreePositionSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new NormalOrFreePosition(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nameof(settings))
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
            var left = new NormalOrFreePosition(CreateSettingsDto());
            INormalOrFreePositionSettings right = left;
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
            var left = new NormalOrFreePosition(CreateSettingsDto());
            INormalOrFreePositionSettings right = CreateSettingsDto();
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
            var left = new NormalOrFreePosition(CreateSettingsDto());
            INormalOrFreePositionSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(true, nameof(NormalOrFreePositionSettings.IsNormalPosition))]
        [TestCase(true, nameof(NormalOrFreePositionSettings.NormalPositionX))]
        [TestCase(true, nameof(NormalOrFreePositionSettings.NormalPositionY))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.IsNormalPosition))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionLeftUpX))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionLeftUpY))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionLeftDownX))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionLeftDownY))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionRightUpX))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionRightUpY))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionRightDownX))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.FreePositionRightDownY))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(bool isNormalPosition, string replaceProperty)
        {
            var left = new NormalOrFreePosition(CreateSettingsDto(isNormalPosition));
            INormalOrFreePositionSettings right = CreateSettingsDto(isNormalPosition, replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     使わない座標（表示方法に応じて書き出さない座標）だけが異なる設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [TestCase(true, nameof(NormalOrFreePositionSettings.FreePositionLeftUpX))]
        [TestCase(true, nameof(NormalOrFreePositionSettings.FreePositionRightDownY))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.NormalPositionX))]
        [TestCase(false, nameof(NormalOrFreePositionSettings.NormalPositionY))]
        public static void ItemEqualsTest_Settings_True_DifferUnusedValue(bool isNormalPosition, string replaceProperty)
        {
            var left = new NormalOrFreePosition(CreateSettingsDto(isNormalPosition));
            INormalOrFreePositionSettings right = CreateSettingsDto(isNormalPosition, replaceProperty);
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
            var instance = new NormalOrFreePosition(CreateSettingsDto());

            deepCloneTestHelper.DeepClone(
                instance,
                resultValueVerifier: null
            );
        }

        #endregion

        #endregion

        #endregion

        #endregion

        #region Settings

        #region Methods

        #region public

        #region MyRegion

        /// <summary>
        ///     処理に成功すること。
        /// </summary>
        [Test]
        public static void CreateNormalPositionTest_Success()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => NormalOrFreePositionSettings.CreateNormalPosition(25, 52),
                resultValueVerifier: new ValueVerifier<NormalOrFreePositionSettings>(actual =>
                    {
                        Assert.AreEqual(true, actual.IsNormalPosition);
                        Assert.AreEqual(25, actual.NormalPositionX);
                        Assert.AreEqual(52, actual.NormalPositionY);
                        Assert.AreEqual(0, actual.FreePositionLeftUpX);
                        Assert.AreEqual(0, actual.FreePositionLeftUpY);
                        Assert.AreEqual(0, actual.FreePositionLeftDownX);
                        Assert.AreEqual(0, actual.FreePositionLeftDownY);
                        Assert.AreEqual(0, actual.FreePositionRightUpX);
                        Assert.AreEqual(0, actual.FreePositionRightUpY);
                        Assert.AreEqual(0, actual.FreePositionRightDownX);
                        Assert.AreEqual(0, actual.FreePositionRightDownY);
                    }
                )
            );
        }

        /// <summary>
        ///     処理に成功すること。
        /// </summary>
        [Test]
        public static void CreateFreePositionTest_Success()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: ()
                    => NormalOrFreePositionSettings.CreateFreePosition((111, 112), (121, 122), (211, 212), (221, 222)),
                resultValueVerifier: new ValueVerifier<NormalOrFreePositionSettings>(actual =>
                    {
                        Assert.AreEqual(false, actual.IsNormalPosition);
                        Assert.AreEqual(0, actual.NormalPositionX);
                        Assert.AreEqual(0, actual.NormalPositionY);
                        Assert.AreEqual(111, actual.FreePositionLeftUpX);
                        Assert.AreEqual(112, actual.FreePositionLeftUpY);
                        Assert.AreEqual(121, actual.FreePositionLeftDownX);
                        Assert.AreEqual(122, actual.FreePositionLeftDownY);
                        Assert.AreEqual(211, actual.FreePositionRightUpX);
                        Assert.AreEqual(212, actual.FreePositionRightUpY);
                        Assert.AreEqual(221, actual.FreePositionRightDownX);
                        Assert.AreEqual(222, actual.FreePositionRightDownY);
                    }
                )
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
        /// <param name="isNormalPosition">通常の表示位置とする場合 true</param>
        /// <param name="replaceProperty">
        ///     この引数で指定したプロパティは、指定しなかった場合とは違う値を設定する。
        /// </param>
        /// <returns></returns>
        private static NormalOrFreePositionSettings CreateSettingsDto(
            bool isNormalPosition = true,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new NormalOrFreePositionSettings
            {
                IsNormalPosition = replaceProperty != nameof(NormalOrFreePositionSettings.IsNormalPosition)
                    ? isNormalPosition
                    : !isNormalPosition,
                NormalPositionX = replaceProperty != nameof(NormalOrFreePositionSettings.NormalPositionX)
                    ? 100
                    : 200,
                NormalPositionY = replaceProperty != nameof(NormalOrFreePositionSettings.NormalPositionY)
                    ? 50
                    : 150,
                FreePositionLeftUpX = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionLeftUpX)
                    ? 32
                    : 64,
                FreePositionLeftUpY = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionLeftUpY)
                    ? 48
                    : 96,
                FreePositionLeftDownX = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionLeftDownX)
                    ? 128
                    : 256,
                FreePositionLeftDownY = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionLeftDownY)
                    ? 8
                    : 16,
                FreePositionRightUpX = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionRightUpX)
                    ? 4
                    : 8,
                FreePositionRightUpY = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionRightUpY)
                    ? 20
                    : 40,
                FreePositionRightDownX = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionRightDownX)
                    ? 30
                    : 60,
                FreePositionRightDownY = replaceProperty != nameof(NormalOrFreePositionSettings.FreePositionRightDownY)
                    ? 250
                    : 500,
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

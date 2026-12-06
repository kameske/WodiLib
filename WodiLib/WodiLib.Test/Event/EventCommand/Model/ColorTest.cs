using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ColorTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region R

        /// <summary>
        ///     プロパティ R の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RGetAndSetTest_Success()
        {
            var instance = new Color();
            var setItem = 200;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Color.R),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.R = v,
                getter: x => x.R,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region G

        /// <summary>
        ///     プロパティ G の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void GGetAndSetTest_Success()
        {
            var instance = new Color();
            var setItem = 190;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Color.G),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.G = v,
                getter: x => x.G,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region B

        /// <summary>
        ///     プロパティ B の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void BGetAndSetTest_Success()
        {
            var instance = new Color();
            var setItem = 180;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(Color.B),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.B = v,
                getter: x => x.B,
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
            IColorSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.R;
            _ = settings.G;
            _ = settings.B;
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
            _ = dto.R;
            _ = dto.G;
            _ = dto.B;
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
                factory: () => new Color(),
                instanceVerifier: ValueVerifier<Color>.AreItemEquals(new ColorSettings())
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
                factory: () => new Color(settings),
                instanceVerifier: ValueVerifier<Color>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IColorSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new Color(settings),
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

        #region IsAnyOver200

        /// <summary>
        ///     メソッド IsAnyOver200 が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCase(200, 200, 200, false)]
        [TestCase(2000001, 200, 200, true)]
        [TestCase(200, 2000001, 200, true)]
        [TestCase(200, 200, 2000001, true)]
        public static void IsAnyOver200Test_Success(int r, int g, int b, bool expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new Color(new ColorSettings { R = r, G = g, B = b }),
                execFunc: target => target.IsAnyOver200(),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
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
            var left = new Color(CreateSettingsDto());
            IColorSettings right = left;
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
            var left = new Color(CreateSettingsDto());
            IColorSettings right = CreateSettingsDto();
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
            var left = new Color(CreateSettingsDto());
            IColorSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ColorSettings.R))]
        [TestCase(nameof(ColorSettings.G))]
        [TestCase(nameof(ColorSettings.B))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new Color(CreateSettingsDto());
            IColorSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var instance = new Color(CreateSettingsDto());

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

        #region Methods

        #region IsAnyOver200

        /// <summary>
        ///     メソッド IsAnyOver200 が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCase(200, 200, 200, false)]
        [TestCase(2000001, 200, 200, true)]
        [TestCase(200, 2000001, 200, true)]
        [TestCase(200, 200, 2000001, true)]
        public static void IsAnyOver200Test_Dto_Success(int r, int g, int b, bool expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ColorSettings { R = r, G = g, B = b },
                execFunc: target => target.IsAnyOver200(),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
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
        private static ColorSettings CreateSettingsDto(
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ColorSettings
            {
                R = replaceProperty != nameof(ColorSettings.R)
                    ? 200
                    : 20,
                G = replaceProperty != nameof(ColorSettings.G)
                    ? 190
                    : 98,
                B = replaceProperty != nameof(ColorSettings.B)
                    ? 180
                    : 8,
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

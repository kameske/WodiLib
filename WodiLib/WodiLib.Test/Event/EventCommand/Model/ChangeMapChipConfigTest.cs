using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ChangeMapChipConfigTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region ChangeChipId

        /// <summary>
        ///     プロパティ ChangeChipId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ChangeChipIdGetAndSetTest_Success()
        {
            var instance = new ChangeMapChipConfig();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.ChangeChipId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ChangeChipId = v,
                getter: x => x.ChangeChipId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNoUp

        /// <summary>
        ///     プロパティ IsNoUp の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNoUpGetAndSetTest_Success()
        {
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsNoUp),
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
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsNoLeft),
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
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsNoRight),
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
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsNoDown),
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
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsAboveHero),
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
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsHalfTrans),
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
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsMatchLowerLayer),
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
            var instance = new ChangeMapChipConfig();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeMapChipConfig.IsCounter),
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
            IChangeMapChipConfigSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.ChangeChipId;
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
            _ = dto.ChangeChipId;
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
                factory: () => new ChangeMapChipConfig(),
                instanceVerifier: ValueVerifier<ChangeMapChipConfig>.AreItemEquals(new ChangeMapChipConfigSettings())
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
                factory: () => new ChangeMapChipConfig(settings),
                instanceVerifier: ValueVerifier<ChangeMapChipConfig>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IChangeMapChipConfigSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeMapChipConfig(settings),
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
        [TestCase(nameof(ChangeMapChipConfig.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeMapChipConfig(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChangeMapChipConfig(
                    new ChangeMapChipConfigSettings
                    {
                        ChangeChipId = 3,
                        IsNoUp = true,
                        IsNoLeft = true,
                        IsNoRight = true,
                        IsNoDown = true,
                        IsAboveHero = false,
                        IsHalfTrans = false,
                        IsMatchLowerLayer = false,
                        IsCounter = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(240 /* EventCommandCode.ChangeMapChipConfig.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChangeMapChipConfig(
                    new ChangeMapChipConfigSettings
                    {
                        ChangeChipId = 3,
                        IsNoUp = true,
                        IsNoLeft = true,
                        IsNoRight = true,
                        IsNoDown = true,
                        IsAboveHero = false,
                        IsHalfTrans = false,
                        IsMatchLowerLayer = false,
                        IsCounter = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChangeMapChipConfig(
                    new ChangeMapChipConfigSettings
                    {
                        ChangeChipId = 3,
                        IsNoUp = true,
                        IsNoLeft = true,
                        IsNoRight = true,
                        IsNoDown = true,
                        IsAboveHero = false,
                        IsHalfTrans = false,
                        IsMatchLowerLayer = false,
                        IsCounter = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(1 + 2 + 4 + 8 + 128)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new ChangeMapChipConfig(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new ChangeMapChipConfig(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        private static ChangeMapChipConfig CreateSetNumberTestInstance()
            => new(
                new ChangeMapChipConfigSettings
                {
                    ChangeChipId = 3,
                    IsNoUp = true,
                    IsNoLeft = true,
                    IsNoRight = true,
                    IsNoDown = true,
                    IsAboveHero = false,
                    IsHalfTrans = false,
                    IsMatchLowerLayer = false,
                    IsCounter = true,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 5),
                expectedNotifyProperties: new[] { nameof(ChangeMapChipConfig.ChangeChipId) },
                instanceVerifier: new ValueVerifier<ChangeMapChipConfig>(target =>
                    {
                        Assert.AreEqual(5, target.ChangeChipId);
                        Assert.AreEqual(true, target.IsNoUp);
                        Assert.AreEqual(true, target.IsNoLeft);
                        Assert.AreEqual(true, target.IsNoRight);
                        Assert.AreEqual(true, target.IsNoDown);
                        Assert.AreEqual(false, target.IsAboveHero);
                        Assert.AreEqual(false, target.IsHalfTrans);
                        Assert.AreEqual(false, target.IsMatchLowerLayer);
                        Assert.AreEqual(true, target.IsCounter);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 2 + 16 + 512),
                expectedNotifyProperties: new[]
                {
                    nameof(ChangeMapChipConfig.IsNoUp),
                    nameof(ChangeMapChipConfig.IsNoRight),
                    nameof(ChangeMapChipConfig.IsNoDown),
                    nameof(ChangeMapChipConfig.IsAboveHero),
                    nameof(ChangeMapChipConfig.IsMatchLowerLayer),
                    nameof(ChangeMapChipConfig.IsCounter),
                },
                instanceVerifier: new ValueVerifier<ChangeMapChipConfig>(target =>
                    {
                        Assert.AreEqual(3, target.ChangeChipId);
                        Assert.AreEqual(false, target.IsNoUp);
                        Assert.AreEqual(true, target.IsNoLeft);
                        Assert.AreEqual(false, target.IsNoRight);
                        Assert.AreEqual(false, target.IsNoDown);
                        Assert.AreEqual(true, target.IsAboveHero);
                        Assert.AreEqual(false, target.IsHalfTrans);
                        Assert.AreEqual(true, target.IsMatchLowerLayer);
                        Assert.AreEqual(false, target.IsCounter);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ChangeMapChipConfig(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ChangeMapChipConfig(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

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
            var left = new ChangeMapChipConfig(CreateSettingsDto());
            IChangeMapChipConfigSettings right = left;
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
            var left = new ChangeMapChipConfig(CreateSettingsDto());
            IChangeMapChipConfigSettings right = CreateSettingsDto();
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
            var left = new ChangeMapChipConfig(CreateSettingsDto());
            IChangeMapChipConfigSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ChangeMapChipConfigSettings.ChangeChipId))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsNoUp))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsNoLeft))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsNoRight))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsNoDown))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsAboveHero))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsHalfTrans))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsMatchLowerLayer))]
        [TestCase(nameof(ChangeMapChipConfigSettings.IsCounter))]
        [TestCase(nameof(ChangeMapChipConfig.Indent))]
        [TestCase(nameof(ChangeMapChipConfig.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ChangeMapChipConfig(CreateSettingsDto());
            IChangeMapChipConfigSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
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
            var left = new ChangeMapChipConfig(CreateSettingsDto());
            IEventCommand right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるコードのイベントコマンドと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffObject()
        {
            var left = new ChangeMapChipConfig(CreateSettingsDto());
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
            var left = new ChangeMapChipConfig(CreateSettingsDto());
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
            var instance = new ChangeMapChipConfig(CreateSettingsDto());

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
        /// <returns></returns>
        private static ChangeMapChipConfigSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ChangeMapChipConfigSettings
            {
                ChangeChipId = replaceProperty != nameof(ChangeMapChipConfigSettings.ChangeChipId)
                    ? 3
                    : 31,
                IsNoUp = replaceProperty != nameof(ChangeMapChipConfigSettings.IsNoUp)
                    ? true
                    : false,
                IsNoLeft = replaceProperty != nameof(ChangeMapChipConfigSettings.IsNoLeft)
                    ? true
                    : false,
                IsNoRight = replaceProperty != nameof(ChangeMapChipConfigSettings.IsNoRight)
                    ? true
                    : false,
                IsNoDown = replaceProperty != nameof(ChangeMapChipConfigSettings.IsNoDown)
                    ? true
                    : false,
                IsAboveHero = replaceProperty != nameof(ChangeMapChipConfigSettings.IsAboveHero)
                    ? true
                    : false,
                IsHalfTrans = replaceProperty != nameof(ChangeMapChipConfigSettings.IsHalfTrans)
                    ? true
                    : false,
                IsMatchLowerLayer = replaceProperty != nameof(ChangeMapChipConfigSettings.IsMatchLowerLayer)
                    ? true
                    : false,
                IsCounter = replaceProperty != nameof(ChangeMapChipConfigSettings.IsCounter)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(ChangeMapChipConfigSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(ChangeMapChipConfigSettings.ExpansionString), replaceProperty == nameof(ChangeMapChipConfigSettings.ExpansionString)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "拡張文字列",
                    (  false, true ) => "ExpansionString",
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

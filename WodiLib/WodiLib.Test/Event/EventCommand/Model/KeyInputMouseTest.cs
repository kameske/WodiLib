using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class KeyInputMouseTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region Target

        /// <summary>
        ///     プロパティ Target の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TargetGetAndSetTest_Success()
        {
            var instance = new KeyInputMouse();
            var setItem = KeyInputMouseTarget.WheelDelta;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputMouse.Target),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Target = v,
                getter: x => x.Target,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Target に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void TargetSetTest_Failure_PropertyNullException()
        {
            var instance = new KeyInputMouse();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (KeyInputMouseTarget)null!,
                setter: (x, v) => x.Target = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(KeyInputMouse.Target))
                )
            );
        }

        #endregion

        #region IsAcceptLeftClick

        /// <summary>
        ///     プロパティ IsAcceptLeftClick の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsAcceptLeftClickGetAndSetTest_Success()
        {
            var instance = new KeyInputMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputMouse.IsAcceptLeftClick),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsAcceptLeftClick = v,
                getter: x => x.IsAcceptLeftClick,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsAcceptRightClick

        /// <summary>
        ///     プロパティ IsAcceptRightClick の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsAcceptRightClickGetAndSetTest_Success()
        {
            var instance = new KeyInputMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputMouse.IsAcceptRightClick),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsAcceptRightClick = v,
                getter: x => x.IsAcceptRightClick,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsAcceptCenterClick

        /// <summary>
        ///     プロパティ IsAcceptCenterClick の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsAcceptCenterClickGetAndSetTest_Success()
        {
            var instance = new KeyInputMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputMouse.IsAcceptCenterClick),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsAcceptCenterClick = v,
                getter: x => x.IsAcceptCenterClick,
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
            IKeyInputMouseSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.Target;
            _ = settings.IsAcceptLeftClick;
            _ = settings.IsAcceptRightClick;
            _ = settings.IsAcceptCenterClick;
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
            _ = dto.Target;
            _ = dto.IsAcceptLeftClick;
            _ = dto.IsAcceptRightClick;
            _ = dto.IsAcceptCenterClick;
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
                factory: () => new KeyInputMouse(),
                instanceVerifier: ValueVerifier<KeyInputMouse>.AreItemEquals(new KeyInputMouseSettings())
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
                factory: () => new KeyInputMouse(settings),
                instanceVerifier: ValueVerifier<KeyInputMouse>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IKeyInputMouseSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputMouse(settings),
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
        [TestCase(nameof(KeyInputMouseSettings.Target))]
        [TestCase(nameof(KeyInputMouse.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputMouse(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new KeyInputMouse(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(123 /* EventCommandCode.KeyInput.Code */)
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
                instance: new KeyInputMouse(
                    new KeyInputMouseSettings
                    {
                        LeftSide = 2300456,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2300456)
            );
        }

        #endregion

        #region index = 2

        private static readonly object[] GetSafetyNumberVariableTest_Index2_Success_TestCases =
        {
            new object[]
            {
                new KeyInputMouseSettings
                {
                    Target = KeyInputMouseTarget.MouseXPosition,
                },
                768 + 1,
            },
            new object[]
            {
                new KeyInputMouseSettings
                {
                    Target = KeyInputMouseTarget.WheelDelta,
                    IsAcceptLeftClick = true,
                    IsAcceptRightClick = true,
                    IsAcceptCenterClick = true,
                    IsWaitForInput = true,
                },
                768 + 3 + 16 + 32 + 64 + 128,
            },
        };

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index2_Success_TestCases))]
        public static void GetSafetyNumberVariableTest_Index2_Success(KeyInputMouseSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputMouse(settings),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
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
                instance: new KeyInputMouse(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new KeyInputMouse(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static KeyInputMouse CreateSetNumberTestInstance()
            => new(
                new KeyInputMouseSettings
                {
                    LeftSide = 2100012,
                    IsWaitForInput = false,
                    Target = KeyInputMouseTarget.MouseXPosition,
                    IsAcceptLeftClick = false,
                    IsAcceptRightClick = false,
                    IsAcceptCenterClick = false,
                }
            );

        #region index = 1

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1600098),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<KeyInputMouse>(target =>
                    {
                        Assert.AreEqual(1600098, target.LeftSide);
                        Assert.AreEqual(false, target.IsWaitForInput);
                        Assert.AreEqual(KeyInputMouseTarget.MouseXPosition, target.Target);
                        Assert.AreEqual(false, target.IsAcceptLeftClick);
                        Assert.AreEqual(false, target.IsAcceptRightClick);
                        Assert.AreEqual(false, target.IsAcceptCenterClick);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 3 + 16 + 32 + 64 + 128),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Target),
                    nameof(instance.IsAcceptLeftClick),
                    nameof(instance.IsAcceptRightClick),
                    nameof(instance.IsAcceptCenterClick),
                    nameof(instance.IsWaitForInput),
                },
                instanceVerifier: new ValueVerifier<KeyInputMouse>(target =>
                    {
                        Assert.AreEqual(2100012, target.LeftSide);
                        Assert.AreEqual(true, target.IsWaitForInput);
                        Assert.AreEqual(KeyInputMouseTarget.WheelDelta, target.Target);
                        Assert.AreEqual(true, target.IsAcceptLeftClick);
                        Assert.AreEqual(true, target.IsAcceptRightClick);
                        Assert.AreEqual(true, target.IsAcceptCenterClick);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(2) は「特定キーのみ判定」フラグ（+4096）を無視すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_IgnoreOnlySpecificKey_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 768 + 2 + 4096),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Target),
                },
                instanceVerifier: new ValueVerifier<KeyInputMouse>(target =>
                    {
                        Assert.AreEqual(KeyInputMouseTarget.MouseYPosition, target.Target);
                        Assert.AreEqual(768 + 2, target.GetSafetyNumberVariable(2));
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new KeyInputMouse(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new KeyInputMouse(),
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
            var left = new KeyInputMouse(CreateSettingsDto());
            IKeyInputMouseSettings right = left;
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
            var left = new KeyInputMouse(CreateSettingsDto());
            IKeyInputMouseSettings right = CreateSettingsDto();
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
            var left = new KeyInputMouse(CreateSettingsDto());
            IKeyInputMouseSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(KeyInputMouseSettings.Target))]
        [TestCase(nameof(KeyInputMouseSettings.IsAcceptLeftClick))]
        [TestCase(nameof(KeyInputMouseSettings.IsAcceptRightClick))]
        [TestCase(nameof(KeyInputMouseSettings.IsAcceptCenterClick))]
        [TestCase(nameof(KeyInputMouse.Indent))]
        [TestCase(nameof(KeyInputMouse.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new KeyInputMouse(CreateSettingsDto());
            IKeyInputMouseSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new KeyInputMouse(CreateSettingsDto());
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
            var left = new KeyInputMouse(CreateSettingsDto());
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
            var left = new KeyInputMouse(CreateSettingsDto());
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
            var instance = new KeyInputMouse(CreateSettingsDto());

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
        private static KeyInputMouseSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new KeyInputMouseSettings
            {
                Target = (nullProperty == nameof(KeyInputMouseSettings.Target), replaceProperty == nameof(KeyInputMouseSettings.Target)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => KeyInputMouseTarget.WheelDelta,
                    (  false, true ) => KeyInputMouseTarget.MouseXPosition,
                    (  true,  _    ) => null!,
                },
                IsAcceptLeftClick = replaceProperty != nameof(KeyInputMouseSettings.IsAcceptLeftClick)
                    ? true
                    : false,
                IsAcceptRightClick = replaceProperty != nameof(KeyInputMouseSettings.IsAcceptRightClick)
                    ? true
                    : false,
                IsAcceptCenterClick = replaceProperty != nameof(KeyInputMouseSettings.IsAcceptCenterClick)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(KeyInputMouseSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(KeyInputMouseSettings.ExpansionString), replaceProperty == nameof(KeyInputMouseSettings.ExpansionString)) switch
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

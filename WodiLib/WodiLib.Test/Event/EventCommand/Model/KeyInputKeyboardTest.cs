using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Sys.Cmn;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class KeyInputKeyboardTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();

            // ウディタバージョンに依存したテストがあるため、テスト前にバージョンを初期化する
            VersionConfig.SetConfigWoditorVersion(WoditorVersion.Latest);
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsOnlySpecificKey

        /// <summary>
        ///     プロパティ IsOnlySpecificKey の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsOnlySpecificKeyGetAndSetTest_Success()
        {
            var instance = new KeyInputKeyboard();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputKeyboard.IsOnlySpecificKey),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsOnlySpecificKey = v,
                getter: x => x.IsOnlySpecificKey,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region SpecificKeyCode

        /// <summary>
        ///     プロパティ SpecificKeyCode の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SpecificKeyCodeGetAndSetTest_Success()
        {
            var instance = new KeyInputKeyboard();
            var setItem = 201;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputKeyboard.SpecificKeyCode),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SpecificKeyCode = v,
                getter: x => x.SpecificKeyCode,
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
            IKeyInputKeyboardSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsOnlySpecificKey;
            _ = settings.SpecificKeyCode;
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
            _ = dto.IsOnlySpecificKey;
            _ = dto.SpecificKeyCode;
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
                factory: () => new KeyInputKeyboard(),
                instanceVerifier: ValueVerifier<KeyInputKeyboard>.AreItemEquals(new KeyInputKeyboardSettings())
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
                factory: () => new KeyInputKeyboard(settings),
                instanceVerifier: ValueVerifier<KeyInputKeyboard>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IKeyInputKeyboardSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputKeyboard(settings),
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
        [TestCase(nameof(KeyInputKeyboard.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputKeyboard(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputKeyboard(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(123 /* EventCommandCode.KeyInput.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputKeyboard(
                    new KeyInputKeyboardSettings
                    {
                        LeftSide = 2000012,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2000012)
            );
        }

        #endregion

        #region index = 2

        private static readonly object[] GetSafetyNumberVariableTest_Index2_Success_TestCases =
        {
            new object[]
            {
                new KeyInputKeyboardSettings
                {
                    IsWaitForInput = false,
                    IsOnlySpecificKey = false,
                },
                256,
            },
            new object[]
            {
                new KeyInputKeyboardSettings
                {
                    IsWaitForInput = true,
                    IsOnlySpecificKey = true,
                },
                256 + 128 + 4096,
            },
        };

        /// <summary>
        ///     GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index2_Success_TestCases))]
        public static void GetSafetyNumberVariableTest_Index2_Success(KeyInputKeyboardSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputKeyboard(settings),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以降のとき、
        ///     GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_GreaterOrEqualVersion2_00_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputKeyboard(
                    new KeyInputKeyboardSettings
                    {
                        SpecificKeyCode = 201,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(201)
            );
        }

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以前のとき、
        ///     GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_LessVersion2_00_WithSpecialKeyCode_Success()
        {
            VersionConfig.SetConfigWoditorVersion(WoditorVersion.Ver1_31);
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputKeyboard(
                    new KeyInputKeyboardSettings
                    {
                        IsOnlySpecificKey = true,
                        SpecificKeyCode = 201,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(201)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以降のとき、
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_Failure_GreaterOrEqualVersion2_00_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new KeyInputKeyboard(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以前 かつ 特定キーのみ判定するとき、
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_Failure_LessVersion2_00_WithSpecialKeyCode_ArgumentOutOfRange(
            int index
        )
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new KeyInputKeyboard(
                    new KeyInputKeyboardSettings
                    {
                        IsOnlySpecificKey = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以前 かつ 全キー判定するとき、
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_Failure_LessVersion2_00_NoSpecialKeyCode_ArgumentOutOfRange(
            int index
        )
        {
            VersionConfig.SetConfigWoditorVersion(WoditorVersion.Ver1_31);
            pureFunctionTestHelper.PureFuncFailure(
                instance: new KeyInputKeyboard(
                    new KeyInputKeyboardSettings
                    {
                        IsOnlySpecificKey = false,
                    }
                ),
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
                instance: new KeyInputKeyboard(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static KeyInputKeyboard CreateSetNumberTestInstance()
            => new(
                new KeyInputKeyboardSettings
                {
                    LeftSide = 2100032,
                    IsWaitForInput = false,
                    IsOnlySpecificKey = false,
                    SpecificKeyCode = 0,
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
                execAction: target => target.SetSafetyNumberVariable(1, 1600045),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<KeyInputKeyboard>(target =>
                    {
                        Assert.AreEqual(1600045, target.LeftSide);
                        Assert.AreEqual(false, target.IsWaitForInput);
                        Assert.AreEqual(false, target.IsOnlySpecificKey);
                        Assert.AreEqual(0, target.SpecificKeyCode);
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
                execAction: target => target.SetSafetyNumberVariable(2, 128 + 4096),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsWaitForInput),
                    nameof(instance.IsOnlySpecificKey),
                },
                instanceVerifier: new ValueVerifier<KeyInputKeyboard>(target =>
                    {
                        Assert.AreEqual(2100032, target.LeftSide);
                        Assert.AreEqual(true, target.IsWaitForInput);
                        Assert.AreEqual(true, target.IsOnlySpecificKey);
                        Assert.AreEqual(0, target.SpecificKeyCode);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     ウディタのバージョンが 2.00 以降のとき、
        ///     SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_GreaterOrEqualVersion2_00_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 123),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.SpecificKeyCode),
                },
                instanceVerifier: new ValueVerifier<KeyInputKeyboard>(target =>
                    {
                        Assert.AreEqual(2100032, target.LeftSide);
                        Assert.AreEqual(false, target.IsWaitForInput);
                        Assert.AreEqual(false, target.IsOnlySpecificKey);
                        Assert.AreEqual(123, target.SpecificKeyCode);
                    }
                )
            );
        }

        /// <summary>
        ///     ウディタのバージョンが 2.00 以前 かつ IsOnlySpecificKey = true のとき、
        ///     SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            VersionConfig.SetConfigWoditorVersion(WoditorVersion.Ver1_31);

            var instance = CreateSetNumberTestInstance();
            instance.IsOnlySpecificKey = true;

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 123),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.SpecificKeyCode),
                },
                instanceVerifier: new ValueVerifier<KeyInputKeyboard>(target =>
                    {
                        Assert.AreEqual(2100032, target.LeftSide);
                        Assert.AreEqual(false, target.IsWaitForInput);
                        Assert.AreEqual(true, target.IsOnlySpecificKey);
                        Assert.AreEqual(123, target.SpecificKeyCode);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以降のとき、
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new KeyInputKeyboard(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以前 かつ 特定キーのみ判定するとき、
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_Failure_LessVersion2_00_WithSpecialKeyCode_ArgumentOutOfRange(
            int index
        )
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new KeyInputKeyboard(
                    new KeyInputKeyboardSettings
                    {
                        IsOnlySpecificKey = true,
                    }
                ),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     コンフィグのウディタバージョンが 2.00 以前 かつ 全キー判定するとき、
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_LessVersion2_00_NoSpecialKeyCode_ArgumentOutOfRange(
            int index
        )
        {
            VersionConfig.SetConfigWoditorVersion(WoditorVersion.Ver1_31);
            impureActionTestHelper.ImpureActionFailure(
                instance: new KeyInputKeyboard(
                    new KeyInputKeyboardSettings
                    {
                        IsOnlySpecificKey = false,
                    }
                ),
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
                instance: new KeyInputKeyboard(),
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
            var left = new KeyInputKeyboard(CreateSettingsDto());
            IKeyInputKeyboardSettings right = left;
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
            var left = new KeyInputKeyboard(CreateSettingsDto());
            IKeyInputKeyboardSettings right = CreateSettingsDto();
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
            var left = new KeyInputKeyboard(CreateSettingsDto());
            IKeyInputKeyboardSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(KeyInputKeyboardSettings.IsOnlySpecificKey))]
        [TestCase(nameof(KeyInputKeyboardSettings.SpecificKeyCode))]
        [TestCase(nameof(KeyInputKeyboard.Indent))]
        [TestCase(nameof(KeyInputKeyboard.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new KeyInputKeyboard(CreateSettingsDto());
            IKeyInputKeyboardSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new KeyInputKeyboard(CreateSettingsDto());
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
            var left = new KeyInputKeyboard(CreateSettingsDto());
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
            var left = new KeyInputKeyboard(CreateSettingsDto());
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
            var instance = new KeyInputKeyboard(CreateSettingsDto());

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
        private static KeyInputKeyboardSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new KeyInputKeyboardSettings
            {
                IsOnlySpecificKey = replaceProperty != nameof(KeyInputKeyboardSettings.IsOnlySpecificKey)
                    ? true
                    : false,
                SpecificKeyCode = replaceProperty != nameof(KeyInputKeyboardSettings.SpecificKeyCode)
                    ? 201
                    : 304,
                Indent = replaceProperty != nameof(KeyInputKeyboardSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(KeyInputKeyboardSettings.ExpansionString), replaceProperty == nameof(KeyInputKeyboardSettings.ExpansionString)) switch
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

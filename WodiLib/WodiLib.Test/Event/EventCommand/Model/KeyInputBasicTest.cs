using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class KeyInputBasicTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region DirectionKeyType

        /// <summary>
        ///     プロパティ DirectionKeyType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DirectionKeyTypeGetAndSetTest_Success()
        {
            var instance = new KeyInputBasic();
            var setItem = DirectionKeyType.UpDown;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputBasic.DirectionKeyType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DirectionKeyType = v,
                getter: x => x.DirectionKeyType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ DirectionKeyType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void DirectionKeyTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new KeyInputBasic();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (DirectionKeyType)null!,
                setter: (x, v) => x.DirectionKeyType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(KeyInputBasic.DirectionKeyType))
                )
            );
        }

        #endregion

        #region IsAcceptOk

        /// <summary>
        ///     プロパティ IsAcceptOk の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsAcceptOkGetAndSetTest_Success()
        {
            var instance = new KeyInputBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputBasic.IsAcceptOk),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsAcceptOk = v,
                getter: x => x.IsAcceptOk,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsAcceptCancel

        /// <summary>
        ///     プロパティ IsAcceptCancel の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsAcceptCancelGetAndSetTest_Success()
        {
            var instance = new KeyInputBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputBasic.IsAcceptCancel),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsAcceptCancel = v,
                getter: x => x.IsAcceptCancel,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsAcceptSub

        /// <summary>
        ///     プロパティ IsAcceptSub の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsAcceptSubGetAndSetTest_Success()
        {
            var instance = new KeyInputBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputBasic.IsAcceptSub),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsAcceptSub = v,
                getter: x => x.IsAcceptSub,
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
            IKeyInputBasicSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.DirectionKeyType;
            _ = settings.IsAcceptOk;
            _ = settings.IsAcceptCancel;
            _ = settings.IsAcceptSub;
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
            _ = dto.DirectionKeyType;
            _ = dto.IsAcceptOk;
            _ = dto.IsAcceptCancel;
            _ = dto.IsAcceptSub;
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
                factory: () => new KeyInputBasic(),
                instanceVerifier: ValueVerifier<KeyInputBasic>.AreItemEquals(new KeyInputBasicSettings())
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
                factory: () => new KeyInputBasic(settings),
                instanceVerifier: ValueVerifier<KeyInputBasic>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IKeyInputBasicSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputBasic(settings),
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
        [TestCase(nameof(KeyInputBasicSettings.DirectionKeyType))]
        [TestCase(nameof(KeyInputBasic.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputBasic(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new KeyInputBasic(),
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
                instance: new KeyInputBasic(
                    new KeyInputBasicSettings
                    {
                        LeftSide = 2000032,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2000032)
            );
        }

        #endregion

        #region index = 2

        private static readonly object[] GetSafetyNumberVariableTest_Index2_Success_TestCases =
        {
            new object[]
            {
                new KeyInputBasicSettings
                {
                    DirectionKeyType = DirectionKeyType.UpDown,
                    IsAcceptOk = false,
                    IsAcceptCancel = false,
                    IsAcceptSub = false,
                    IsWaitForInput = false,
                },
                7,
            },
            new object[]
            {
                new KeyInputBasicSettings
                {
                    DirectionKeyType = DirectionKeyType.Left,
                    IsAcceptOk = true,
                    IsAcceptCancel = true,
                    IsAcceptSub = true,
                    IsWaitForInput = true,
                },
                5 + 16 + 32 + 64 + 128,
            },
        };

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index2_Success_TestCases))]
        public static void GetSafetyNumberVariableTest_Index2_Success(KeyInputBasicSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputBasic(settings),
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
                instance: new KeyInputBasic(),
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
                instance: new KeyInputAutoMouse(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static KeyInputBasic CreateSetNumberTestInstance()
            => new(
                new KeyInputBasicSettings
                {
                    DirectionKeyType = DirectionKeyType.FourDirections,
                    IsAcceptOk = false,
                    IsAcceptCancel = false,
                    IsAcceptSub = false,
                    LeftSide = 2100123,
                    IsWaitForInput = false,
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
                execAction: target => target.SetSafetyNumberVariable(1, 1600032),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<KeyInputBasic>(target =>
                    {
                        Assert.AreEqual(DirectionKeyType.FourDirections, target.DirectionKeyType);
                        Assert.AreEqual(false, target.IsAcceptOk);
                        Assert.AreEqual(false, target.IsAcceptCancel);
                        Assert.AreEqual(false, target.IsAcceptSub);
                        Assert.AreEqual(1600032, target.LeftSide);
                        Assert.AreEqual(false, target.IsWaitForInput);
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
                execAction: target => target.SetSafetyNumberVariable(2, 5 + 16 + 32 + 64 + 128),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.DirectionKeyType),
                    nameof(instance.IsAcceptOk),
                    nameof(instance.IsAcceptCancel),
                    nameof(instance.IsAcceptSub),
                    nameof(instance.IsWaitForInput),
                },
                instanceVerifier: new ValueVerifier<KeyInputBasic>(target =>
                    {
                        Assert.AreEqual(DirectionKeyType.Left, target.DirectionKeyType);
                        Assert.AreEqual(true, target.IsAcceptOk);
                        Assert.AreEqual(true, target.IsAcceptCancel);
                        Assert.AreEqual(true, target.IsAcceptSub);
                        Assert.AreEqual(2100123, target.LeftSide);
                        Assert.AreEqual(true, target.IsWaitForInput);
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
                instance: new KeyInputBasic(),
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
                instance: new KeyInputBasic(),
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
            var left = new KeyInputBasic(CreateSettingsDto());
            IKeyInputBasicSettings right = left;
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
            var left = new KeyInputBasic(CreateSettingsDto());
            IKeyInputBasicSettings right = CreateSettingsDto();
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
            var left = new KeyInputBasic(CreateSettingsDto());
            IKeyInputBasicSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(KeyInputBasicSettings.DirectionKeyType))]
        [TestCase(nameof(KeyInputBasicSettings.IsAcceptOk))]
        [TestCase(nameof(KeyInputBasicSettings.IsAcceptCancel))]
        [TestCase(nameof(KeyInputBasicSettings.IsAcceptSub))]
        [TestCase(nameof(KeyInputBasic.Indent))]
        [TestCase(nameof(KeyInputBasic.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new KeyInputBasic(CreateSettingsDto());
            IKeyInputBasicSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new KeyInputBasic(CreateSettingsDto());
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
            var left = new KeyInputBasic(CreateSettingsDto());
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
            var left = new KeyInputBasic(CreateSettingsDto());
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
            var instance = new KeyInputBasic(CreateSettingsDto());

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
        private static KeyInputBasicSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new KeyInputBasicSettings
            {
                DirectionKeyType = (nullProperty == nameof(KeyInputBasicSettings.DirectionKeyType), replaceProperty == nameof(KeyInputBasicSettings.DirectionKeyType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => DirectionKeyType.UpDown,
                    (  false, true ) => DirectionKeyType.EightDirections,
                    (  true,  _    ) => null!,
                },
                IsAcceptOk = replaceProperty != nameof(KeyInputBasicSettings.IsAcceptOk)
                    ? true
                    : false,
                IsAcceptCancel = replaceProperty != nameof(KeyInputBasicSettings.IsAcceptCancel)
                    ? true
                    : false,
                IsAcceptSub = replaceProperty != nameof(KeyInputBasicSettings.IsAcceptSub)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(KeyInputBasicSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(KeyInputBasicSettings.ExpansionString), replaceProperty == nameof(KeyInputBasicSettings.ExpansionString)) switch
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

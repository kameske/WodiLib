using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class KeyInputAutoBasicTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsInputOk

        /// <summary>
        ///     プロパティ IsInputOk の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputOkGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoBasic.IsInputOk),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputOk = v,
                getter: x => x.IsInputOk,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputCancel

        /// <summary>
        ///     プロパティ IsInputCancel の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputCancelGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoBasic.IsInputCancel),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputCancel = v,
                getter: x => x.IsInputCancel,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputSub

        /// <summary>
        ///     プロパティ IsInputSub の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputSubGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoBasic.IsInputSub),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputSub = v,
                getter: x => x.IsInputSub,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputUp

        /// <summary>
        ///     プロパティ IsInputUp の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputUpGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoBasic.IsInputUp),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputUp = v,
                getter: x => x.IsInputUp,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputLeft

        /// <summary>
        ///     プロパティ IsInputLeft の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputLeftGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoBasic.IsInputLeft),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputLeft = v,
                getter: x => x.IsInputLeft,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputRight

        /// <summary>
        ///     プロパティ IsInputRight の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputRightGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoBasic.IsInputRight),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputRight = v,
                getter: x => x.IsInputRight,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputDown

        /// <summary>
        ///     プロパティ IsInputDown の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputDownGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoBasic();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoBasic.IsInputDown),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputDown = v,
                getter: x => x.IsInputDown,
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
            IKeyInputAutoBasicSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsInputOk;
            _ = settings.IsInputCancel;
            _ = settings.IsInputSub;
            _ = settings.IsInputUp;
            _ = settings.IsInputLeft;
            _ = settings.IsInputRight;
            _ = settings.IsInputDown;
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
            _ = dto.IsInputOk;
            _ = dto.IsInputCancel;
            _ = dto.IsInputSub;
            _ = dto.IsInputUp;
            _ = dto.IsInputLeft;
            _ = dto.IsInputRight;
            _ = dto.IsInputDown;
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
                factory: () => new KeyInputAutoBasic(),
                instanceVerifier: ValueVerifier<KeyInputAutoBasic>.AreItemEquals(new KeyInputAutoBasicSettings())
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
                factory: () => new KeyInputAutoBasic(settings),
                instanceVerifier: ValueVerifier<KeyInputAutoBasic>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IKeyInputAutoBasicSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputAutoBasic(settings),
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
        [TestCase(nameof(KeyInputAutoBasic.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputAutoBasic(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new KeyInputAutoBasic(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(125 /* EventCommandCode.KeyInputAuto.Code */)
            );
        }

        #endregion

        #region index = 1

        private static readonly object[] GetSafetyNumberVariableTest_Index1_Success_TestCaseSource =
        {
            new object[]
            {
                new KeyInputAutoBasicSettings
                {
                    IsInputOk = true,
                    IsInputUp = true,
                    IsInputRight = true,
                },
                0x01 + 0x40 + 0x80,
            },
            new object[]
            {
                new KeyInputAutoBasicSettings
                {
                    IsInputCancel = true,
                    IsInputSub = true,
                    IsInputDown = true,
                    IsInputLeft = true,
                    IsInputRight = true,
                },
                0x02 + 0x04 + 0x10 + 0x20 + 0x40,
            },
        };

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index1_Success_TestCaseSource))]
        public static void GetSafetyNumberVariableTest_Index1_Success(KeyInputAutoBasicSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoBasic(settings),
                execFunc: target => target.GetSafetyNumberVariable(1),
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
        [TestCase(2)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new KeyInputAutoBasic(),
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
                instance: new KeyInputAutoBasic(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        #region index = 1

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = new KeyInputAutoBasic(
                new KeyInputAutoBasicSettings
                {
                    IsInputOk = true,
                    IsInputCancel = true,
                    IsInputUp = true,
                    IsInputDown = true,
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0x01 + 0x04 + 0x40 + 0x80),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsInputCancel),
                    nameof(instance.IsInputSub),
                    nameof(instance.IsInputRight),
                    nameof(instance.IsInputDown),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoBasic>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputOk);
                        Assert.AreEqual(false, target.IsInputCancel);
                        Assert.AreEqual(true, target.IsInputSub);
                        Assert.AreEqual(true, target.IsInputUp);
                        Assert.AreEqual(false, target.IsInputLeft);
                        Assert.AreEqual(true, target.IsInputRight);
                        Assert.AreEqual(false, target.IsInputDown);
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
        [TestCase(2)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new KeyInputAutoBasic(),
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
                instance: new KeyInputAutoBasic(),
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
            var left = new KeyInputAutoBasic(CreateSettingsDto());
            IKeyInputAutoBasicSettings right = left;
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
            var left = new KeyInputAutoBasic(CreateSettingsDto());
            IKeyInputAutoBasicSettings right = CreateSettingsDto();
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
            var left = new KeyInputAutoBasic(CreateSettingsDto());
            IKeyInputAutoBasicSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(KeyInputAutoBasicSettings.IsInputOk))]
        [TestCase(nameof(KeyInputAutoBasicSettings.IsInputCancel))]
        [TestCase(nameof(KeyInputAutoBasicSettings.IsInputSub))]
        [TestCase(nameof(KeyInputAutoBasicSettings.IsInputUp))]
        [TestCase(nameof(KeyInputAutoBasicSettings.IsInputLeft))]
        [TestCase(nameof(KeyInputAutoBasicSettings.IsInputRight))]
        [TestCase(nameof(KeyInputAutoBasicSettings.IsInputDown))]
        [TestCase(nameof(KeyInputAutoBasic.Indent))]
        [TestCase(nameof(KeyInputAutoBasic.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new KeyInputAutoBasic(CreateSettingsDto());
            IKeyInputAutoBasicSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new KeyInputAutoBasic(CreateSettingsDto());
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
            var left = new KeyInputAutoBasic(CreateSettingsDto());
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
            var left = new KeyInputAutoBasic(CreateSettingsDto());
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
            var instance = new KeyInputAutoBasic(CreateSettingsDto());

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
        private static KeyInputAutoBasicSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new KeyInputAutoBasicSettings
            {
                IsInputOk = replaceProperty != nameof(KeyInputAutoBasicSettings.IsInputOk)
                    ? true
                    : false,
                IsInputCancel = replaceProperty != nameof(KeyInputAutoBasicSettings.IsInputCancel)
                    ? true
                    : false,
                IsInputSub = replaceProperty != nameof(KeyInputAutoBasicSettings.IsInputSub)
                    ? true
                    : false,
                IsInputUp = replaceProperty != nameof(KeyInputAutoBasicSettings.IsInputUp)
                    ? true
                    : false,
                IsInputLeft = replaceProperty != nameof(KeyInputAutoBasicSettings.IsInputLeft)
                    ? true
                    : false,
                IsInputRight = replaceProperty != nameof(KeyInputAutoBasicSettings.IsInputRight)
                    ? true
                    : false,
                IsInputDown = replaceProperty != nameof(KeyInputAutoBasicSettings.IsInputDown)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(KeyInputAutoBasicSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(KeyInputAutoBasicSettings.ExpansionString), replaceProperty == nameof(KeyInputAutoBasicSettings.ExpansionString)) switch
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

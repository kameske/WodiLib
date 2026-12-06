using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DeviceInputControlTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region KeyType

        /// <summary>
        ///     プロパティ KeyType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void KeyTypeGetAndSetTest_Success()
        {
            var instance = new DeviceInputControl();
            var setItem = DeviceInputControlType.AllPadInput;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DeviceInputControl.KeyType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.KeyType = v,
                getter: x => x.KeyType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ KeyType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void KeyTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new DeviceInputControl();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (DeviceInputControlType)null!,
                setter: (x, v) => x.KeyType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DeviceInputControl.KeyType))
                )
            );
        }

        #endregion

        #region KeyCode

        /// <summary>
        ///     プロパティ KeyCode の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void KeyCodeGetAndSetTest_Success()
        {
            var instance = new DeviceInputControl();
            var setItem = 300;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DeviceInputControl.KeyCode),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.KeyCode = v,
                getter: x => x.KeyCode,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ControlType

        /// <summary>
        ///     プロパティ ControlType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ControlTypeGetAndSetTest_Success()
        {
            var instance = new DeviceInputControl();
            var setItem = DeviceKeyInputControlType.Deny;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DeviceInputControl.ControlType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ControlType = v,
                getter: x => x.ControlType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ ControlType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ControlTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new DeviceInputControl();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (DeviceKeyInputControlType)null!,
                setter: (x, v) => x.ControlType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DeviceInputControl.ControlType))
                )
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
            IDeviceInputControlSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.KeyType;
            _ = settings.KeyCode;
            _ = settings.ControlType;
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
            _ = dto.KeyType;
            _ = dto.KeyCode;
            _ = dto.ControlType;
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
                factory: () => new DeviceInputControl(),
                instanceVerifier: ValueVerifier<DeviceInputControl>.AreItemEquals(new DeviceInputControlSettings())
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
                factory: () => new DeviceInputControl(settings),
                instanceVerifier: ValueVerifier<DeviceInputControl>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDeviceInputControlSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new DeviceInputControl(settings),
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
        [TestCase(nameof(DeviceInputControlSettings.KeyType))]
        [TestCase(nameof(DeviceInputControlSettings.ControlType))]
        [TestCase(nameof(DeviceInputControl.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new DeviceInputControl(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static DeviceInputControl CreateGetNumberDefaultTestInstance()
            => new(
                new DeviceInputControlSettings
                {
                    KeyType = DeviceInputControlType.AllMouseInput,
                    KeyCode = 121,
                    ControlType = DeviceKeyInputControlType.Deny,
                }
            );

        private static DeviceInputControl CreateGetNumberWithKeyboardKeyTestInstance()
            => new(
                new DeviceInputControlSettings
                {
                    KeyType = DeviceInputControlType.KeyboardKey,
                    KeyCode = 121,
                    ControlType = DeviceKeyInputControlType.Deny,
                }
            );

        #region index = 0

        /// <summary>
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(126 /* EventCommandCode.DeviceInputControl.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1 + 256 + 268435456)
            );
        }

        /// <summary>
        ///     KeyType=KeyboardKey の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_WithKeyboardKey_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberWithKeyboardKeyTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(256 + 268435456)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     KeyType=KeyboardKey の状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_WithKeyboardKey_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberWithKeyboardKeyTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(121)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithKeyboardKey_ArgumentOutOfRange

        /// <summary>
        ///     KeyType=KeyboardKey の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_WithKeyboardKey_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberWithKeyboardKeyTestInstance(),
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
                instance: new DeviceInputControl(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static DeviceInputControl CreateSetNumberDefaultTestInstance()
            => new(
                new DeviceInputControlSettings
                {
                    KeyType = DeviceInputControlType.AllMouseInput,
                    KeyCode = 121,
                    ControlType = DeviceKeyInputControlType.Deny,
                }
            );

        private static DeviceInputControl CreateSetNumberWithKeyboardKeyTestInstance()
            => new(
                new DeviceInputControlSettings
                {
                    KeyType = DeviceInputControlType.KeyboardKey,
                    KeyCode = 121,
                    ControlType = DeviceKeyInputControlType.Deny,
                }
            );

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(1) は KeyType・ControlType を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Default_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 2),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.KeyType),
                    nameof(instance.ControlType),
                },
                instanceVerifier: new ValueVerifier<DeviceInputControl>(target =>
                    {
                        Assert.AreEqual(DeviceInputControlType.AllPadInput, target.KeyType);
                        Assert.AreEqual(121, target.KeyCode);
                        Assert.AreEqual(DeviceKeyInputControlType.Allow, target.ControlType);
                    }
                )
            );
        }

        /// <summary>
        ///     KeyType=KeyboardKey の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_WithKeyboardKey_Success()
        {
            var instance = CreateSetNumberWithKeyboardKeyTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 2),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.KeyType),
                    nameof(instance.NumberVariableCount),
                    nameof(instance.ControlType),
                },
                instanceVerifier: new ValueVerifier<DeviceInputControl>(target =>
                    {
                        Assert.AreEqual(DeviceInputControlType.AllPadInput, target.KeyType);
                        Assert.AreEqual(121, target.KeyCode);
                        Assert.AreEqual(DeviceKeyInputControlType.Allow, target.ControlType);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     KeyType=KeyboardKey の状態で、SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_WithKeyboardKey_Success()
        {
            var instance = CreateSetNumberWithKeyboardKeyTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 123),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.KeyCode),
                },
                instanceVerifier: new ValueVerifier<DeviceInputControl>(target =>
                    {
                        Assert.AreEqual(DeviceInputControlType.KeyboardKey, target.KeyType);
                        Assert.AreEqual(123, target.KeyCode);
                        Assert.AreEqual(DeviceKeyInputControlType.Deny, target.ControlType);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(2)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberDefaultTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithKeyboardKey_ArgumentOutOfRange

        /// <summary>
        ///     KeyType=KeyboardKey の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_WithKeyboardKey_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithKeyboardKeyTestInstance(),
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
                instance: new DeviceInputControl(),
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
            var left = new DeviceInputControl(CreateSettingsDto());
            IDeviceInputControlSettings right = left;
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
            var left = new DeviceInputControl(CreateSettingsDto());
            IDeviceInputControlSettings right = CreateSettingsDto();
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
            var left = new DeviceInputControl(CreateSettingsDto());
            IDeviceInputControlSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DeviceInputControlSettings.KeyType))]
        [TestCase(nameof(DeviceInputControlSettings.KeyCode))]
        [TestCase(nameof(DeviceInputControlSettings.ControlType))]
        [TestCase(nameof(DeviceInputControl.Indent))]
        [TestCase(nameof(DeviceInputControl.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new DeviceInputControl(CreateSettingsDto());
            IDeviceInputControlSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new DeviceInputControl(CreateSettingsDto());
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
            var left = new DeviceInputControl(CreateSettingsDto());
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
            var left = new DeviceInputControl(CreateSettingsDto());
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
            var instance = new DeviceInputControl(CreateSettingsDto());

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
        private static DeviceInputControlSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DeviceInputControlSettings
            {
                KeyType = (nullProperty == nameof(DeviceInputControlSettings.KeyType), replaceProperty == nameof(DeviceInputControlSettings.KeyType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => DeviceInputControlType.AllPadInput,
                    (  false, true ) => DeviceInputControlType.AllMouseInput,
                    (  true,  _    ) => null!,
                },
                KeyCode = replaceProperty != nameof(DeviceInputControlSettings.KeyCode)
                    ? 300
                    : 302,
                ControlType = (nullProperty == nameof(DeviceInputControlSettings.ControlType), replaceProperty == nameof(DeviceInputControlSettings.ControlType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => DeviceKeyInputControlType.Deny,
                    (  false, true ) => DeviceKeyInputControlType.Allow,
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(DeviceInputControlSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DeviceInputControlSettings.ExpansionString), replaceProperty == nameof(DeviceInputControlSettings.ExpansionString)) switch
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

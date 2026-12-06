using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class KeyInputAutoMouseTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsInputLeftClick

        /// <summary>
        ///     プロパティ IsInputLeftClick の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputLeftClickGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.IsInputLeftClick),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputLeftClick = v,
                getter: x => x.IsInputLeftClick,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputRightClick

        /// <summary>
        ///     プロパティ IsInputRightClick の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputRightClickGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.IsInputRightClick),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputRightClick = v,
                getter: x => x.IsInputRightClick,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputCenterClick

        /// <summary>
        ///     プロパティ IsInputCenterClick の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputCenterClickGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.IsInputCenterClick),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputCenterClick = v,
                getter: x => x.IsInputCenterClick,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputWheel

        /// <summary>
        ///     プロパティ IsInputWheel の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputWheelGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.IsInputWheel),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputWheel = v,
                getter: x => x.IsInputWheel,
                expectedNotifyProperties: new[] { nameof(KeyInputAutoMouse.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で IsInputWheel を true にすると、IsInputPosition が false になること
        /// </summary>
        [Test]
        public static void IsInputWheelTest()
        {
            var instance = new KeyInputAutoMouse(new KeyInputAutoMouseSettings { IsInputPosition = true });
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.IsInputWheel = true,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsInputWheel),
                    nameof(instance.IsInputPosition),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputWheel);
                        Assert.AreEqual(false, target.IsInputPosition);
                    }
                )
            );
        }

        #endregion

        #region MouseWheel

        /// <summary>
        ///     プロパティ MouseWheel の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void MouseWheelGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = -1;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.MouseWheel),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.MouseWheel = v,
                getter: x => x.MouseWheel,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsInputPosition

        /// <summary>
        ///     プロパティ IsInputPosition の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsInputPositionGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.IsInputPosition),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsInputPosition = v,
                getter: x => x.IsInputPosition,
                expectedNotifyProperties: new[] { nameof(KeyInputAutoMouse.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     IsInputWheel = true の状態で IsInputPosition を true にすると、IsInputWheel が false になること
        /// </summary>
        [Test]
        public static void IsInputPositionTest()
        {
            var instance = new KeyInputAutoMouse(new KeyInputAutoMouseSettings { IsInputWheel = true });
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.IsInputPosition = true,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsInputPosition),
                    nameof(instance.IsInputWheel),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputPosition);
                        Assert.AreEqual(false, target.IsInputWheel);
                    }
                )
            );
        }

        #endregion

        #region PositionX

        /// <summary>
        ///     プロパティ PositionX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PositionXGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = 230;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.PositionX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PositionX = v,
                getter: x => x.PositionX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region PositionY

        /// <summary>
        ///     プロパティ PositionY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PositionYGetAndSetTest_Success()
        {
            var instance = new KeyInputAutoMouse();
            var setItem = 18;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(KeyInputAutoMouse.PositionY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PositionY = v,
                getter: x => x.PositionY,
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
            IKeyInputAutoMouseSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsInputLeftClick;
            _ = settings.IsInputRightClick;
            _ = settings.IsInputCenterClick;
            _ = settings.IsInputWheel;
            _ = settings.MouseWheel;
            _ = settings.IsInputPosition;
            _ = settings.PositionX;
            _ = settings.PositionY;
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
            _ = dto.IsInputLeftClick;
            _ = dto.IsInputRightClick;
            _ = dto.IsInputCenterClick;
            _ = dto.IsInputWheel;
            _ = dto.MouseWheel;
            _ = dto.IsInputPosition;
            _ = dto.PositionX;
            _ = dto.PositionY;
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
                factory: () => new KeyInputAutoMouse(),
                instanceVerifier: ValueVerifier<KeyInputAutoMouse>.AreItemEquals(new KeyInputAutoMouseSettings())
            );
        }

        #endregion

        #region SettingsDto

        /// <summary>
        ///     ホイール入力と位置指定の両方が true の設定DTOを受け入れ、コンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Success_BothInputWheelAndPosition()
        {
            var settings = new KeyInputAutoMouseSettings
            {
                IsInputWheel = true,
                IsInputPosition = true,
                MouseWheel = 3,
                PositionX = 100,
                PositionY = 200,
            };
            constructorTestHelper.ConstructorSuccess(
                factory: () => new KeyInputAutoMouse(settings),
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputPosition);
                        Assert.IsTrue(target.ItemEquals(settings));
                    }
                )
            );
        }

        /// <summary>
        ///     コンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Success()
        {
            var settings = CreateSettingsDto();
            constructorTestHelper.ConstructorSuccess(
                factory: () => new KeyInputAutoMouse(settings),
                instanceVerifier: ValueVerifier<KeyInputAutoMouse>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IKeyInputAutoMouseSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputAutoMouse(settings),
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
        [TestCase(nameof(KeyInputAutoMouse.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new KeyInputAutoMouse(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new KeyInputAutoMouse(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(125 /* EventCommandCode.KeyInputAuto.Code */)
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
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputLeftClick = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(536870912 + 1)
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_InputWheel_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputWheel = true,
                        IsInputLeftClick = true,
                        IsInputRightClick = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(536870928 + 1 + 2)
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_InputPosition_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputPosition = true,
                        IsInputLeftClick = true,
                        IsInputRightClick = true,
                        IsInputCenterClick = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(536870920 + 1 + 2 + 4)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     IsInputWheel = true の状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_InputWheel_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputWheel = true,
                        MouseWheel = 3,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_InputPosition_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputPosition = true,
                        PositionX = 100,
                        PositionY = 200,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(100)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     IsInputWheel = true の状態で、GetSafetyNumberVariable(3) が 固定値(0) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_InputWheel_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputWheel = true,
                        MouseWheel = 3,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_InputPosition_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputPosition = true,
                        PositionX = 100,
                        PositionY = 200,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(200)
            );
        }

        #endregion

        #region BothInputWheelAndPosition

        /// <summary>
        ///     IsInputWheel = true かつ IsInputPosition = true の状態で、GetSafetyNumberVariable が
        ///     両方のフラグと位置指定の値を返すこと
        /// </summary>
        [TestCase(1, 536870912 + 8 + 16)]
        [TestCase(2, 100)]
        [TestCase(3, 200)]
        public static void GetSafetyNumberVariableTest_BothInputWheelAndPosition_Success(int index, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputWheel = true,
                        IsInputPosition = true,
                        MouseWheel = 3,
                        PositionX = 100,
                        PositionY = 200,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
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
                instance: new KeyInputAutoMouse(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     IsInputWheel = true の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_InputWheel_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputWheel = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_InputPosition_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new KeyInputAutoMouse(
                    new KeyInputAutoMouseSettings
                    {
                        IsInputPosition = true,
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
                instance: new KeyInputAutoMouse(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static KeyInputAutoMouse CreateSetNumberTestInstance()
            => new(
                new KeyInputAutoMouseSettings
                {
                    IsInputLeftClick = true,
                }
            );

        private static KeyInputAutoMouse CreateSetNumberWithInputPositionTestInstance()
            => new(
                new KeyInputAutoMouseSettings
                {
                    IsInputPosition = true,
                    PositionX = 100,
                    PositionY = 200,
                    IsInputLeftClick = true,
                }
            );

        private static KeyInputAutoMouse CreateSetNumberWithInputWheelTestInstance()
            => new(
                new KeyInputAutoMouseSettings
                {
                    IsInputWheel = true,
                    MouseWheel = 3,
                    IsInputLeftClick = true,
                }
            );

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Default_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 2),
                expectedNotifyProperties: new[]
                {
                    nameof(KeyInputAutoMouse.IsInputLeftClick),
                    nameof(KeyInputAutoMouse.IsInputRightClick),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(false, target.IsInputPosition);
                        Assert.AreEqual(false, target.IsInputWheel);
                        Assert.AreEqual(false, target.IsInputLeftClick);
                        Assert.AreEqual(true, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                    }
                )
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_InputPosition_Success()
        {
            var instance = CreateSetNumberWithInputPositionTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 2 + 8),
                expectedNotifyProperties: new[]
                {
                    nameof(KeyInputAutoMouse.IsInputLeftClick),
                    nameof(KeyInputAutoMouse.IsInputRightClick),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputPosition);
                        Assert.AreEqual(false, target.IsInputWheel);
                        Assert.AreEqual(false, target.IsInputLeftClick);
                        Assert.AreEqual(true, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                        Assert.AreEqual(100, target.PositionX);
                        Assert.AreEqual(200, target.PositionY);
                    }
                )
            );
        }

        /// <summary>
        ///     IsInputWheel = true の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_InputWheel_Success()
        {
            var instance = CreateSetNumberWithInputWheelTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 4 + 16),
                expectedNotifyProperties: new[]
                {
                    nameof(KeyInputAutoMouse.IsInputLeftClick),
                    nameof(KeyInputAutoMouse.IsInputCenterClick),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(false, target.IsInputPosition);
                        Assert.AreEqual(true, target.IsInputWheel);
                        Assert.AreEqual(false, target.IsInputLeftClick);
                        Assert.AreEqual(false, target.IsInputRightClick);
                        Assert.AreEqual(true, target.IsInputCenterClick);
                        Assert.AreEqual(3, target.MouseWheel);
                    }
                )
            );
        }

        /// <summary>
        ///     IsInputWheel = true の状態で、SetSafetyNumberVariable(1) で位置指定に切り替えられること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_InputWheelToPosition_Success()
        {
            var instance = CreateSetNumberWithInputWheelTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1 + 8),
                expectedNotifyProperties: new[]
                {
                    nameof(KeyInputAutoMouse.IsInputWheel),
                    nameof(KeyInputAutoMouse.IsInputPosition),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputPosition);
                        Assert.AreEqual(false, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputLeftClick);
                        Assert.AreEqual(false, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(1) で、ホイール入力と位置指定の両方のフラグが立った値を受け入れること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_BothInputWheelAndPosition_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 536870912 + 1 + 8 + 16),
                expectedNotifyProperties: new[]
                {
                    nameof(KeyInputAutoMouse.IsInputWheel),
                    nameof(KeyInputAutoMouse.IsInputPosition),
                    nameof(KeyInputAutoMouse.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputPosition);
                        Assert.AreEqual(true, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputLeftClick);
                        Assert.AreEqual(536870912 + 1 + 8 + 16, target.GetSafetyNumberVariable(1));
                    }
                )
            );
        }

        /// <summary>
        ///     IsInputPosition = true の状態で、SetSafetyNumberVariable(1) でクリックのみに切り替えられること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_InputPositionToClickOnly_Success()
        {
            var instance = CreateSetNumberWithInputPositionTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1),
                expectedNotifyProperties: new[]
                {
                    nameof(KeyInputAutoMouse.IsInputPosition),
                    nameof(KeyInputAutoMouse.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(false, target.IsInputPosition);
                        Assert.AreEqual(false, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputLeftClick);
                        Assert.AreEqual(false, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     IsInputPosition = true の状態で、SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_InputPosition_Success()
        {
            var instance = CreateSetNumberWithInputPositionTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 555),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PositionX),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputPosition);
                        Assert.AreEqual(false, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputLeftClick);
                        Assert.AreEqual(false, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                        Assert.AreEqual(555, target.PositionX);
                        Assert.AreEqual(200, target.PositionY);
                    }
                )
            );
        }

        /// <summary>
        ///     IsInputWheel = true の状態で、SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_InputWheel_Success()
        {
            var instance = CreateSetNumberWithInputWheelTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 5),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.MouseWheel),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(false, target.IsInputPosition);
                        Assert.AreEqual(true, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputLeftClick);
                        Assert.AreEqual(false, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                        Assert.AreEqual(5, target.MouseWheel);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     IsInputPosition = true の状態で、SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_InputPosition_Success()
        {
            var instance = CreateSetNumberWithInputPositionTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 777),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PositionY),
                },
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(true, target.IsInputPosition);
                        Assert.AreEqual(false, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputLeftClick);
                        Assert.AreEqual(false, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                        Assert.AreEqual(100, target.PositionX);
                        Assert.AreEqual(777, target.PositionY);
                    }
                )
            );
        }

        /// <summary>
        ///     IsInputWheel = true の状態で、SetSafetyNumberVariable(3) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_InputWheel_Success()
        {
            var instance = CreateSetNumberWithInputWheelTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 7),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<KeyInputAutoMouse>(target =>
                    {
                        Assert.AreEqual(false, target.IsInputPosition);
                        Assert.AreEqual(true, target.IsInputWheel);
                        Assert.AreEqual(true, target.IsInputLeftClick);
                        Assert.AreEqual(false, target.IsInputRightClick);
                        Assert.AreEqual(false, target.IsInputCenterClick);
                        Assert.AreEqual(3, target.MouseWheel);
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
                instance: new KeyInputAutoMouse(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_InputPosition_ArgumentOutOfRange

        /// <summary>
        ///     IsInputPosition = true の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_InputPosition_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithInputPositionTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_InputWheel_ArgumentOutOfRange

        /// <summary>
        ///     IsInputWheel = true の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_InputWheel_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithInputWheelTestInstance(),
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
                instance: new KeyInputAutoMouse(),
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
            var left = new KeyInputAutoMouse(CreateSettingsDto());
            IKeyInputAutoMouseSettings right = left;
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
            var left = new KeyInputAutoMouse(CreateSettingsDto());
            IKeyInputAutoMouseSettings right = CreateSettingsDto();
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
            var left = new KeyInputAutoMouse(CreateSettingsDto());
            IKeyInputAutoMouseSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(KeyInputAutoMouseSettings.IsInputLeftClick))]
        [TestCase(nameof(KeyInputAutoMouseSettings.IsInputRightClick))]
        [TestCase(nameof(KeyInputAutoMouseSettings.IsInputCenterClick))]
        [TestCase(nameof(KeyInputAutoMouseSettings.IsInputWheel))]
        [TestCase(nameof(KeyInputAutoMouseSettings.IsInputPosition))]
        [TestCase(nameof(KeyInputAutoMouseSettings.PositionX))]
        [TestCase(nameof(KeyInputAutoMouseSettings.PositionY))]
        [TestCase(nameof(KeyInputAutoMouse.Indent))]
        [TestCase(nameof(KeyInputAutoMouse.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new KeyInputAutoMouse(CreateSettingsDto());
            IKeyInputAutoMouseSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     ホイール入力のとき、ホイール回転量が異なる設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_False_DifferMouseWheel_InputWheel()
        {
            var left = new KeyInputAutoMouse(new KeyInputAutoMouseSettings { IsInputWheel = true, MouseWheel = -1 });
            IKeyInputAutoMouseSettings right = new KeyInputAutoMouseSettings { IsInputWheel = true, MouseWheel = 4 };
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     使わない値（入力方法に応じて書き出さない値）だけが異なる設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [TestCase(false, false)]
        [TestCase(true, false)]
        [TestCase(false, true)]
        public static void ItemEqualsTest_Settings_True_DifferUnusedValue(bool isInputWheel, bool isInputPosition)
        {
            var left = new KeyInputAutoMouse(
                new KeyInputAutoMouseSettings
                {
                    IsInputWheel = isInputWheel,
                    IsInputPosition = isInputPosition,
                    MouseWheel = isInputWheel
                        ? 3
                        : -1,
                    PositionX = isInputPosition
                        ? 100
                        : 230,
                    PositionY = isInputPosition
                        ? 200
                        : 18,
                }
            );
            IKeyInputAutoMouseSettings right = new KeyInputAutoMouseSettings
            {
                IsInputWheel = isInputWheel,
                IsInputPosition = isInputPosition,
                MouseWheel = 3,
                PositionX = 100,
                PositionY = 200,
            };
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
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
            var left = new KeyInputAutoMouse(CreateSettingsDto());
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
            var left = new KeyInputAutoMouse(CreateSettingsDto());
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
            var left = new KeyInputAutoMouse(CreateSettingsDto());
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
            var instance = new KeyInputAutoMouse(CreateSettingsDto());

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
        private static KeyInputAutoMouseSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new KeyInputAutoMouseSettings
            {
                IsInputLeftClick = replaceProperty != nameof(KeyInputAutoMouseSettings.IsInputLeftClick)
                    ? true
                    : false,
                IsInputRightClick = replaceProperty != nameof(KeyInputAutoMouseSettings.IsInputRightClick)
                    ? true
                    : false,
                IsInputCenterClick = replaceProperty != nameof(KeyInputAutoMouseSettings.IsInputCenterClick)
                    ? true
                    : false,
                IsInputWheel = replaceProperty != nameof(KeyInputAutoMouseSettings.IsInputWheel)
                    ? false
                    : true,
                MouseWheel = replaceProperty != nameof(KeyInputAutoMouseSettings.MouseWheel)
                    ? -1
                    : 4,
                IsInputPosition = replaceProperty != nameof(KeyInputAutoMouseSettings.IsInputPosition)
                                  && replaceProperty != nameof(KeyInputAutoMouseSettings.IsInputWheel)
                    ? true
                    : false,
                PositionX = replaceProperty != nameof(KeyInputAutoMouseSettings.PositionX)
                    ? 230
                    : 310,
                PositionY = replaceProperty != nameof(KeyInputAutoMouseSettings.PositionY)
                    ? 18
                    : 300,
                Indent = replaceProperty != nameof(KeyInputAutoMouseSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(KeyInputAutoMouseSettings.ExpansionString), replaceProperty == nameof(KeyInputAutoMouseSettings.ExpansionString)) switch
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

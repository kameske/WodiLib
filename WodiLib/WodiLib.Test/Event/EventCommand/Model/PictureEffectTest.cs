using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class PictureEffectTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region FirstPictureNumber

        /// <summary>
        ///     プロパティ FirstPictureNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FirstPictureNumberGetAndSetTest_Success()
        {
            var instance = new PictureEffect();
            var setItem = 200;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureEffect.PictureNumberStart),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PictureNumberStart = v,
                getter: x => x.PictureNumberStart,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsMultiTarget

        /// <summary>
        ///     プロパティ IsMultiTarget の取得・編集に成功すること。
        /// </summary>
        [TestCase(1000, 1000, false)]
        [TestCase(1000, 1500, true)]
        public static void IsMultiTargetGetTest_Success(int firstPictureNumber, int lastPictureNumber, bool expected)
        {
            var instance = new PictureEffect(
                new PictureEffectSettings
                {
                    PictureNumberStart = firstPictureNumber,
                    PictureNumberEnd = lastPictureNumber,
                }
            );

            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: x => x.IsMultiTarget,
                getValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region LastPictureNumber

        /// <summary>
        ///     プロパティ LastPictureNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LastPictureNumberGetAndSetTest_Success()
        {
            var instance = new PictureEffect();
            var setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureEffect.PictureNumberEnd),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PictureNumberEnd = v,
                getter: x => x.PictureNumberEnd,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region EffectType

        /// <summary>
        ///     プロパティ EffectType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void EffectTypeGetAndSetTest_Success()
        {
            var instance = new PictureEffect();
            var setItem = PictureEffectType.SwitchFlicker;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureEffect.EffectType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.EffectType = v,
                getter: x => x.EffectType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ EffectType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void EffectTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new PictureEffect();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (PictureEffectType)null!,
                setter: (x, v) => x.EffectType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(PictureEffect.EffectType))
                )
            );
        }

        #endregion

        #region NumberArg1

        /// <summary>
        ///     プロパティ NumberArg1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NumberArg1GetAndSetTest_Success()
        {
            var instance = new PictureEffect();
            var setItem = 200;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureEffect.NumberArg1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NumberArg1 = v,
                getter: x => x.NumberArg1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region NumberArg2

        /// <summary>
        ///     プロパティ NumberArg2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NumberArg2GetAndSetTest_Success()
        {
            var instance = new PictureEffect();
            var setItem = 190;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureEffect.NumberArg2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NumberArg2 = v,
                getter: x => x.NumberArg2,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region NumberArg3

        /// <summary>
        ///     プロパティ NumberArg3 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NumberArg3GetAndSetTest_Success()
        {
            var instance = new PictureEffect();
            var setItem = 180;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureEffect.NumberArg3),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NumberArg3 = v,
                getter: x => x.NumberArg3,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ProcessTime

        /// <summary>
        ///     プロパティ ProcessTime の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ProcessTimeGetAndSetTest_Success()
        {
            var instance = new PictureEffect();
            var setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureEffect.ProcessTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ProcessTime = v,
                getter: x => x.ProcessTime,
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
            IPictureEffectSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.PictureNumberStart;
            _ = settings.PictureNumberEnd;
            _ = settings.EffectType;
            _ = settings.NumberArg1;
            _ = settings.NumberArg2;
            _ = settings.NumberArg3;
            _ = settings.ProcessTime;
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
            _ = dto.PictureNumberStart;
            _ = dto.PictureNumberEnd;
            _ = dto.EffectType;
            _ = dto.NumberArg1;
            _ = dto.NumberArg2;
            _ = dto.NumberArg3;
            _ = dto.ProcessTime;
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
                factory: () => new PictureEffect(),
                instanceVerifier: ValueVerifier<PictureEffect>.AreItemEquals(new PictureEffectSettings())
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
                factory: () => new PictureEffect(settings),
                instanceVerifier: ValueVerifier<PictureEffect>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IPictureEffectSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureEffect(settings),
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
        [TestCase(nameof(PictureEffectSettings.EffectType))]
        [TestCase(nameof(PictureEffect.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureEffect(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new PictureEffect(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(290 /* EventCommandCode.Effect.Code */)
            );
        }

        #endregion

        #region index = 1

        private static object[] GetSafetyNumberVariableTest_Index1_Success_TestCases =
        {
            new object[]
            {
                new PictureEffectSettings
                {
                    EffectType = PictureEffectType.SwitchAutoFlush,
                },
                96,
            },
            new object[]
            {
                new PictureEffectSettings
                {
                    EffectType = PictureEffectType.Shake,
                },
                48,
            },
        };

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index1_Success_TestCases))]
        public static void GetSafetyNumberVariableTest_Index1_Success(PictureEffectSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureEffect(settings),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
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
                instance: new PictureEffect(
                    new PictureEffectSettings
                    {
                        ProcessTime = 30,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(30)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureEffect(
                    new PictureEffectSettings
                    {
                        PictureNumberStart = 1000,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(1000)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureEffect(
                    new PictureEffectSettings
                    {
                        PictureNumberEnd = 1500,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(1500)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureEffect(
                    new PictureEffectSettings
                    {
                        NumberArg1 = 100,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(100)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureEffect(
                    new PictureEffectSettings
                    {
                        NumberArg2 = 300,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(300)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureEffect(
                    new PictureEffectSettings
                    {
                        NumberArg3 = 500,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(500)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(8)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureEffect(),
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
                instance: new PictureEffect(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        private static PictureEffect CreateSetNumberTestInstance()
            => new(
                new PictureEffectSettings
                {
                    EffectType = PictureEffectType.Shake,
                    ProcessTime = 30,
                    PictureNumberStart = 1000,
                    PictureNumberEnd = 1100,
                    NumberArg1 = 3,
                    NumberArg2 = 5,
                    NumberArg3 = 7,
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
                execAction: target => target.SetSafetyNumberVariable(1, 64),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.EffectType),
                },
                instanceVerifier: new ValueVerifier<PictureEffect>(target =>
                    {
                        Assert.AreEqual(PictureEffectType.Zoom, target.EffectType);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(1000, target.PictureNumberStart);
                        Assert.AreEqual(1100, target.PictureNumberEnd);
                        Assert.AreEqual(3, target.NumberArg1);
                        Assert.AreEqual(5, target.NumberArg2);
                        Assert.AreEqual(7, target.NumberArg3);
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
                execAction: target => target.SetSafetyNumberVariable(2, 45),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.ProcessTime),
                },
                instanceVerifier: new ValueVerifier<PictureEffect>(target =>
                    {
                        Assert.AreEqual(PictureEffectType.Shake, target.EffectType);
                        Assert.AreEqual(45, target.ProcessTime);
                        Assert.AreEqual(1000, target.PictureNumberStart);
                        Assert.AreEqual(1100, target.PictureNumberEnd);
                        Assert.AreEqual(3, target.NumberArg1);
                        Assert.AreEqual(5, target.NumberArg2);
                        Assert.AreEqual(7, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 800),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PictureNumberStart),
                },
                instanceVerifier: new ValueVerifier<PictureEffect>(target =>
                    {
                        Assert.AreEqual(PictureEffectType.Shake, target.EffectType);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(800, target.PictureNumberStart);
                        Assert.AreEqual(1100, target.PictureNumberEnd);
                        Assert.AreEqual(3, target.NumberArg1);
                        Assert.AreEqual(5, target.NumberArg2);
                        Assert.AreEqual(7, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 2500),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PictureNumberEnd),
                },
                instanceVerifier: new ValueVerifier<PictureEffect>(target =>
                    {
                        Assert.AreEqual(PictureEffectType.Shake, target.EffectType);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(1000, target.PictureNumberStart);
                        Assert.AreEqual(2500, target.PictureNumberEnd);
                        Assert.AreEqual(3, target.NumberArg1);
                        Assert.AreEqual(5, target.NumberArg2);
                        Assert.AreEqual(7, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 11),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberArg1),
                },
                instanceVerifier: new ValueVerifier<PictureEffect>(target =>
                    {
                        Assert.AreEqual(PictureEffectType.Shake, target.EffectType);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(1000, target.PictureNumberStart);
                        Assert.AreEqual(1100, target.PictureNumberEnd);
                        Assert.AreEqual(11, target.NumberArg1);
                        Assert.AreEqual(5, target.NumberArg2);
                        Assert.AreEqual(7, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 13),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberArg2),
                },
                instanceVerifier: new ValueVerifier<PictureEffect>(target =>
                    {
                        Assert.AreEqual(PictureEffectType.Shake, target.EffectType);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(1000, target.PictureNumberStart);
                        Assert.AreEqual(1100, target.PictureNumberEnd);
                        Assert.AreEqual(3, target.NumberArg1);
                        Assert.AreEqual(13, target.NumberArg2);
                        Assert.AreEqual(7, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index7_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(7, 17),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberArg3),
                },
                instanceVerifier: new ValueVerifier<PictureEffect>(target =>
                    {
                        Assert.AreEqual(PictureEffectType.Shake, target.EffectType);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(1000, target.PictureNumberStart);
                        Assert.AreEqual(1100, target.PictureNumberEnd);
                        Assert.AreEqual(3, target.NumberArg1);
                        Assert.AreEqual(5, target.NumberArg2);
                        Assert.AreEqual(17, target.NumberArg3);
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
        [TestCase(8)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new PictureEffect(),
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
                instance: new PictureEffect(),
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
            var left = new PictureEffect(CreateSettingsDto());
            IPictureEffectSettings right = left;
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
            var left = new PictureEffect(CreateSettingsDto());
            IPictureEffectSettings right = CreateSettingsDto();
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
            var left = new PictureEffect(CreateSettingsDto());
            IPictureEffectSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(PictureEffectSettings.PictureNumberStart))]
        [TestCase(nameof(PictureEffectSettings.PictureNumberEnd))]
        [TestCase(nameof(PictureEffectSettings.EffectType))]
        [TestCase(nameof(PictureEffectSettings.NumberArg1))]
        [TestCase(nameof(PictureEffectSettings.NumberArg2))]
        [TestCase(nameof(PictureEffectSettings.NumberArg3))]
        [TestCase(nameof(PictureEffectSettings.ProcessTime))]
        [TestCase(nameof(PictureEffect.Indent))]
        [TestCase(nameof(PictureEffect.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new PictureEffect(CreateSettingsDto());
            IPictureEffectSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new PictureEffect(CreateSettingsDto());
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
            var left = new PictureEffect(CreateSettingsDto());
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
            var left = new PictureEffect(CreateSettingsDto());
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
            var instance = new PictureEffect(CreateSettingsDto());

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
        private static PictureEffectSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new PictureEffectSettings
            {
                PictureNumberStart = replaceProperty != nameof(PictureEffectSettings.PictureNumberStart)
                    ? 200
                    : 1200,
                PictureNumberEnd = replaceProperty != nameof(PictureEffectSettings.PictureNumberEnd)
                    ? 4
                    : 5,
                EffectType = (nullProperty == nameof(PictureEffectSettings.EffectType), replaceProperty == nameof(PictureEffectSettings.EffectType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => PictureEffectType.SwitchFlicker,
                    (  false, true ) => PictureEffectType.ColorCorrect,
                    (  true,  _    ) => null!,
                },
                NumberArg1 = replaceProperty != nameof(PictureEffectSettings.NumberArg1)
                    ? 200
                    : 20,
                NumberArg2 = replaceProperty != nameof(PictureEffectSettings.NumberArg2)
                    ? 190
                    : 19,
                NumberArg3 = replaceProperty != nameof(PictureEffectSettings.NumberArg3)
                    ? 180
                    : 18,
                ProcessTime = replaceProperty != nameof(PictureEffectSettings.ProcessTime)
                    ? 4
                    : 30,
                Indent = replaceProperty != nameof(PictureEffectSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(PictureEffectSettings.ExpansionString), replaceProperty == nameof(PictureEffectSettings.ExpansionString)) switch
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

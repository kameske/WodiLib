using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class PictureEraseTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region PictureNumber

        /// <summary>
        ///     プロパティ PictureNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PictureNumberGetAndSetTest_Success()
        {
            var instance = new PictureErase();
            var setItem = -2000;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureErase.PictureNumberStart),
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
        [Test]
        public static void IsMultiTargetGetAndSetTest_Success()
        {
            var instance = new PictureErase();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureErase.IsMultiTarget),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsMultiTarget = v,
                getter: x => x.IsMultiTarget,
                expectedNotifyProperties: new[] { nameof(PictureErase.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region PictureNumberEnd

        /// <summary>
        ///     プロパティ PictureNumberEnd の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PictureNumberEndGetAndSetTest_Success()
        {
            var instance = new PictureErase();
            var setItem = 1;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureErase.PictureNumberEnd),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PictureNumberEnd = v,
                getter: x => x.PictureNumberEnd,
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
            var instance = new PictureErase();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureErase.ProcessTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ProcessTime = v,
                getter: x => x.ProcessTime,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Delay

        /// <summary>
        ///     プロパティ Delay の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DelayGetAndSetTest_Success()
        {
            var instance = new PictureErase();
            var setItem = 8;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureErase.Delay),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Delay = v,
                getter: x => x.Delay,
                expectedNotifyProperties: new[] { nameof(PictureErase.NumberVariableCount) },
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
            IPictureEraseSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.PictureNumberStart;
            _ = settings.IsMultiTarget;
            _ = settings.PictureNumberEnd;
            _ = settings.ProcessTime;
            _ = settings.Delay;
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
            _ = dto.IsMultiTarget;
            _ = dto.PictureNumberEnd;
            _ = dto.ProcessTime;
            _ = dto.Delay;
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
                factory: () => new PictureErase(),
                instanceVerifier: ValueVerifier<PictureErase>.AreItemEquals(new PictureEraseSettings())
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
                factory: () => new PictureErase(settings),
                instanceVerifier: ValueVerifier<PictureErase>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IPictureEraseSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureErase(settings),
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
        [TestCase(nameof(PictureErase.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureErase(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new PictureErase(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(150 /* EventCommandCode.Picture.Code */)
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
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        IsMultiTarget = false,
                        Delay = 0,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2)
            );
        }

        /// <summary>
        ///     IsMultiTarget=true の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        IsMultiTarget = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(16777216 + 2)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        PictureNumberStart = 300,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(300)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        ProcessTime = 16,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(16)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     Delay が設定されている状態で、GetSafetyNumberVariable(4) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_WithDelay_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        Delay = 45,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(45)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     IsMultiTarget=true の状態で、GetSafetyNumberVariable(5) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        IsMultiTarget = true,
                        PictureNumberEnd = 3,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     IsMultiTarget=true の状態で、GetSafetyNumberVariable(6) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        IsMultiTarget = true,
                        PictureNumberEnd = 3,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        #endregion

        #region Failure_Default_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_Failure_Default_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        Delay = 0,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithDelay_ArgumentOutOfRange

        /// <summary>
        ///     Delay が設定されている状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(5)]
        public static void GetSafetyNumberVariableTest_Failure_WithDelay_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        Delay = 45,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithMultiTarget_ArgumentOutOfRange

        /// <summary>
        ///     IsMultiTarget=true の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(7)]
        public static void GetSafetyNumberVariableTest_WithMultiTarget_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureErase(
                    new PictureEraseSettings
                    {
                        IsMultiTarget = true,
                        PictureNumberStart = 2,
                        PictureNumberEnd = 5,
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
                instance: new PictureErase(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static PictureErase CreateSetNumberDefaultTestInstance()
            => new(
                new PictureEraseSettings
                {
                    PictureNumberStart = 100,
                    IsMultiTarget = false,
                    ProcessTime = 30,
                }
            );

        private static PictureErase CreateSetNumberWithDelayTestInstance()
            => new(
                new PictureEraseSettings
                {
                    PictureNumberStart = 100,
                    IsMultiTarget = false,
                    ProcessTime = 30,
                    Delay = 4,
                }
            );

        private static PictureErase CreateSetNumberWithMultiTargetTestInstance()
            => new(
                new PictureEraseSettings
                {
                    PictureNumberStart = 100,
                    PictureNumberEnd = 300,
                    IsMultiTarget = true,
                    ProcessTime = 30,
                    Delay = 4,
                }
            );

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Default_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 16777216),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureErase.IsMultiTarget),
                    nameof(PictureErase.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureErase>(target =>
                    {
                        Assert.AreEqual(100, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                    }
                )
            );
        }

        /// <summary>
        ///     IsMultiTarget=true の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0),
                expectedNotifyProperties: new[]
                {
                    nameof(PictureErase.IsMultiTarget),
                    nameof(PictureErase.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureErase>(target =>
                    {
                        Assert.AreEqual(100, target.PictureNumberStart);
                        Assert.AreEqual(300, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(4, target.Delay);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 60),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PictureNumberStart),
                },
                instanceVerifier: new ValueVerifier<PictureErase>(target =>
                    {
                        Assert.AreEqual(60, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 12),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.ProcessTime),
                },
                instanceVerifier: new ValueVerifier<PictureErase>(target =>
                    {
                        Assert.AreEqual(100, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(12, target.ProcessTime);
                        Assert.AreEqual(0, target.Delay);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     Delay が設定されている状態で、SetSafetyNumberVariable(4) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_WithDelay_Success()
        {
            var instance = CreateSetNumberWithDelayTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 15),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Delay),
                },
                instanceVerifier: new ValueVerifier<PictureErase>(target =>
                    {
                        Assert.AreEqual(100, target.PictureNumberStart);
                        Assert.AreEqual(0, target.PictureNumberEnd);
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(15, target.Delay);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 11),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<PictureErase>(target =>
                    {
                        Assert.AreEqual(100, target.PictureNumberStart);
                        Assert.AreEqual(300, target.PictureNumberEnd);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(4, target.Delay);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     SetSafetyNumberVariable(6) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 350),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PictureNumberEnd),
                },
                instanceVerifier: new ValueVerifier<PictureErase>(target =>
                    {
                        Assert.AreEqual(100, target.PictureNumberStart);
                        Assert.AreEqual(350, target.PictureNumberEnd);
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(30, target.ProcessTime);
                        Assert.AreEqual(4, target.Delay);
                    }
                )
            );
        }

        #endregion

        #region Failure_Default_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(7)]
        public static void SetSafetyNumberVariableTest_Failure_Default_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new PictureErase(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithDelay_ArgumentOutOfRange

        /// <summary>
        ///     Delay が設定されている状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(7)]
        public static void SetSafetyNumberVariableTest_WithDelay_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithDelayTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithMultiTarget_ArgumentOutOfRange

        /// <summary>
        ///     IsMultiTarget=true の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(7)]
        public static void SetSafetyNumberVariableTest_WithMultiTarget_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithMultiTargetTestInstance(),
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
                instance: new PictureErase(),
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
            var left = new PictureErase(CreateSettingsDto());
            IPictureEraseSettings right = left;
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
            var left = new PictureErase(CreateSettingsDto());
            IPictureEraseSettings right = CreateSettingsDto();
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
            var left = new PictureErase(CreateSettingsDto());
            IPictureEraseSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(PictureEraseSettings.PictureNumberStart))]
        [TestCase(nameof(PictureEraseSettings.IsMultiTarget))]
        [TestCase(nameof(PictureEraseSettings.PictureNumberEnd))]
        [TestCase(nameof(PictureEraseSettings.ProcessTime))]
        [TestCase(nameof(PictureEraseSettings.Delay))]
        [TestCase(nameof(PictureErase.Indent))]
        [TestCase(nameof(PictureErase.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new PictureErase(CreateSettingsDto());
            IPictureEraseSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new PictureErase(CreateSettingsDto());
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
            var left = new PictureErase(CreateSettingsDto());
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
            var left = new PictureErase(CreateSettingsDto());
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
            var instance = new PictureErase(CreateSettingsDto());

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
        private static PictureEraseSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new PictureEraseSettings
            {
                PictureNumberStart = replaceProperty != nameof(PictureEraseSettings.PictureNumberStart)
                    ? -2000
                    : -1000,
                IsMultiTarget = replaceProperty != nameof(PictureEraseSettings.IsMultiTarget)
                    ? true
                    : false,
                PictureNumberEnd = replaceProperty != nameof(PictureEraseSettings.PictureNumberEnd)
                    ? 1
                    : 3,
                ProcessTime = replaceProperty != nameof(PictureEraseSettings.ProcessTime)
                    ? 20
                    : 120,
                Delay = replaceProperty != nameof(PictureEraseSettings.Delay)
                    ? 8
                    : 24,
                Indent = replaceProperty != nameof(PictureEraseSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(PictureEraseSettings.ExpansionString), replaceProperty == nameof(PictureEraseSettings.ExpansionString)) switch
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

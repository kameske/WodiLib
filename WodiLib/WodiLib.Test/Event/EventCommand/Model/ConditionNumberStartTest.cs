using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ConditionNumberStartTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsElseCase

        /// <summary>
        ///     プロパティ IsElseCase の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsElseCaseGetAndSetTest_Success()
        {
            var instance = new ConditionNumberStart();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionNumberStart.IsElseCase),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsElseCase = v,
                getter: x => x.IsElseCase,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ConditionList

        #region ConditionList

        /// <summary>
        ///     プロパティ ConditionList の取得に成功すること。
        /// </summary>
        [Test]
        public static void ConditionListGetTest_Success()
        {
            var conditionNumberListSettings = new ConditionNumberListSettings(
                new IConditionNumberDescSettings[]
                {
                    new ConditionNumberDescSettings
                    {
                        LeftSide = 2000012,
                        RightSide = 211,
                        Condition = NumberConditionalOperator.Equal,
                        IsNotReferX = true,
                    },
                    new ConditionNumberDescSettings
                    {
                        LeftSide = 2000023,
                    },
                }
            );
            var instance = new ConditionNumberStart(
                new ConditionNumberStartSettings
                {
                    ConditionList = conditionNumberListSettings,
                }
            );

            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: x => x.ConditionList,
                getValueVerifier: ValueVerifier<ConditionNumberList>.AreItemEquals(conditionNumberListSettings)
            );
        }

        /// <summary>
        ///     ConditionList の要素を直接編集しても、変更が通知されないこと。
        ///     （数値変数の数は分岐数のみで決まり、リスト自体の変更は通知しないため）
        /// </summary>
        [Test]
        public static void ConditionListItemChangedTest_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ConditionList[0].LeftSide = 2000099,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(2000099, target.ConditionList[0].LeftSide);
                    }
                )
            );
        }

        /// <summary>
        ///     ConditionList の要素数を直接変更したとき、数値変数の数の変更だけが通知されること。
        /// </summary>
        [Test]
        public static void ConditionListCountChangedTest_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ConditionList.AdjustLength(2),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(8, target.NumberVariableCount);
                    }
                )
            );
        }

        #endregion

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
            IConditionNumberStartSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsElseCase;
            _ = settings.ConditionList;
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
            _ = dto.IsElseCase;
            _ = dto.ConditionList;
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
                factory: () => new ConditionNumberStart(),
                instanceVerifier: ValueVerifier<ConditionNumberStart>.AreItemEquals(new ConditionNumberStartSettings())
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
                factory: () => new ConditionNumberStart(settings),
                instanceVerifier: ValueVerifier<ConditionNumberStart>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IConditionNumberStartSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionNumberStart(settings),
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
        [TestCase(nameof(ConditionNumberStart.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionNumberStart(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static ConditionNumberStart CreateMultipleConditionsTestInstance()
            => new(
                new ConditionNumberStartSettings
                {
                    ConditionList = new ConditionNumberListSettings(
                        new IConditionNumberDescSettings[]
                        {
                            new ConditionNumberDescSettings
                            {
                                LeftSide = 2000012,
                                RightSide = 211,
                                Condition = NumberConditionalOperator.Equal,
                                IsNotReferX = true,
                            },
                            new ConditionNumberDescSettings
                            {
                                LeftSide = 2000023,
                                RightSide = 321,
                                Condition = NumberConditionalOperator.Equal,
                                IsNotReferX = false,
                            },
                            new ConditionNumberDescSettings
                            {
                                LeftSide = 2000034,
                                RightSide = 177,
                                Condition = NumberConditionalOperator.Greater,
                                IsNotReferX = true,
                            },
                            new ConditionNumberDescSettings
                            {
                                LeftSide = 2000045,
                                RightSide = 31,
                                Condition = NumberConditionalOperator.Greater,
                                IsNotReferX = false,
                            },
                        }
                    ),
                }
            );

        #region index = 0

        /// <summary>
        ///     GetSafetyNumberVariable(0) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ConditionNumberStart(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(111 /* EventCommandCode.ConditionNumberStart.Code */)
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
                instance: new ConditionNumberStart(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ConditionNumberStart(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(2000012)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ConditionNumberStart(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(211)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(4) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ConditionNumberStart(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(2)
            );
        }

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(4) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(18)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(5) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(2000023)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(6) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(321)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(7) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(2)
            );
        }

        #endregion

        #region index = 8

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(8) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index8_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(8),
                resultValueVerifier: ValueVerifier.AreEquals(2000034)
            );
        }

        #endregion

        #region index = 9

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(9) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index9_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(9),
                resultValueVerifier: ValueVerifier.AreEquals(177)
            );
        }

        #endregion

        #region index = 10

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(10) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index10_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(10),
                resultValueVerifier: ValueVerifier.AreEquals(17)
            );
        }

        #endregion

        #region index = 11

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(11) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index11_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(11),
                resultValueVerifier: ValueVerifier.AreEquals(2000045)
            );
        }

        #endregion

        #region index = 12

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(12) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index12_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(12),
                resultValueVerifier: ValueVerifier.AreEquals(31)
            );
        }

        #endregion

        #region index = 13

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(13) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index13_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateMultipleConditionsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(13),
                resultValueVerifier: ValueVerifier.AreEquals(1)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(5)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new ConditionNumberStart(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithMultipleConditions_ArgumentOutOfRange

        /// <summary>
        ///     ConditionList.Count=4 の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(14)]
        public static void GetSafetyNumberVariableTest_WithMultipleConditions_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateMultipleConditionsTestInstance(),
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
                instance: new ConditionNumberStart(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static ConditionNumberStart CreateSetNumberTestInstance()
            => new(
                new ConditionNumberStartSettings
                {
                    ConditionList = new ConditionNumberListSettings(
                        new IConditionNumberDescSettings[]
                        {
                            new ConditionNumberDescSettings
                            {
                                LeftSide = 2000012,
                                RightSide = 211,
                                Condition = NumberConditionalOperator.Equal,
                                IsNotReferX = false,
                            },
                        }
                    ),
                    IsElseCase = false,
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
                execAction: target => target.SetSafetyNumberVariable(1, 19),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsElseCase),
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(true, target.IsElseCase);
                        Assert.AreEqual(3, target.ConditionList.Count);
                        Assert.AreEqual(2000012, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(211, target.ConditionList[0].RightSide);
                        Assert.AreEqual(false, target.ConditionList[0].IsNotReferX);
                        Assert.AreEqual(NumberConditionalOperator.Equal.Code, target.ConditionList[0].Condition.Code);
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
        public static void SetSafetyNumberVariableTest_Index2_Default_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 2900123),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(false, target.IsElseCase);
                        Assert.AreEqual(1, target.ConditionList.Count);
                        Assert.AreEqual(2900123, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(211, target.ConditionList[0].RightSide);
                        Assert.AreEqual(false, target.ConditionList[0].IsNotReferX);
                        Assert.AreEqual(NumberConditionalOperator.Equal.Code, target.ConditionList[0].Condition.Code);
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
        public static void SetSafetyNumberVariableTest_Index3_Default_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 322),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(false, target.IsElseCase);
                        Assert.AreEqual(1, target.ConditionList.Count);
                        Assert.AreEqual(2000012, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(322, target.ConditionList[0].RightSide);
                        Assert.AreEqual(false, target.ConditionList[0].IsNotReferX);
                        Assert.AreEqual(NumberConditionalOperator.Equal.Code, target.ConditionList[0].Condition.Code);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(4) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Default_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 22),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(false, target.IsElseCase);
                        Assert.AreEqual(1, target.ConditionList.Count);
                        Assert.AreEqual(2000012, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(211, target.ConditionList[0].RightSide);
                        Assert.AreEqual(true, target.ConditionList[0].IsNotReferX);
                        Assert.AreEqual((byte)(22 & 0x0F), target.ConditionList[0].Condition.Code);
                    }
                )
            );
        }

        #endregion

        #region index = 11

        /// <summary>
        ///     ConditionList.Count=4 の状態で、SetSafetyNumberVariable(11) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index11_WithMultipleConditions_Success()
        {
            var instance = CreateMultipleConditionsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(11, 2009876),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(2009876, target.ConditionList[3].LeftSide);
                        Assert.AreEqual(31, target.ConditionList[3].RightSide);
                        Assert.AreEqual(false, target.ConditionList[3].IsNotReferX);
                        Assert.AreEqual(NumberConditionalOperator.Greater.Code, target.ConditionList[3].Condition.Code);
                    }
                )
            );
        }

        #endregion

        #region index = 12

        /// <summary>
        ///     ConditionList.Count=4 の状態で、SetSafetyNumberVariable(12) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index12_WithMultipleConditions_Success()
        {
            var instance = CreateMultipleConditionsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(12, 919),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(2000045, target.ConditionList[3].LeftSide);
                        Assert.AreEqual(919, target.ConditionList[3].RightSide);
                        Assert.AreEqual(false, target.ConditionList[3].IsNotReferX);
                        Assert.AreEqual(NumberConditionalOperator.Greater.Code, target.ConditionList[3].Condition.Code);
                    }
                )
            );
        }

        #endregion

        #region index = 13

        /// <summary>
        ///     ConditionList.Count=4 の状態で、SetSafetyNumberVariable(13) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index13_WithMultipleConditions_Success()
        {
            var instance = CreateMultipleConditionsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(13, 19),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionNumberStart>(target =>
                    {
                        Assert.AreEqual(2000045, target.ConditionList[3].LeftSide);
                        Assert.AreEqual(31, target.ConditionList[3].RightSide);
                        Assert.AreEqual(true, target.ConditionList[3].IsNotReferX);
                        Assert.AreEqual(3, target.ConditionList[3].Condition.Code);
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
        [TestCase(5)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ConditionNumberStart(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithMultipleConditions_ArgumentOutOfRange

        /// <summary>
        ///     ConditionList.Count=4 の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(14)]
        public static void SetSafetyNumberVariableTest_WithMultipleConditions_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateMultipleConditionsTestInstance(),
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
                instance: new ConditionNumberStart(),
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
            var left = new ConditionNumberStart(CreateSettingsDto());
            IConditionNumberStartSettings right = left;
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
            var left = new ConditionNumberStart(CreateSettingsDto());
            IConditionNumberStartSettings right = CreateSettingsDto();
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
            var left = new ConditionNumberStart(CreateSettingsDto());
            IConditionNumberStartSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ConditionNumberStartSettings.IsElseCase))]
        [TestCase(nameof(ConditionNumberStart.Indent))]
        [TestCase(nameof(ConditionNumberStart.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ConditionNumberStart(CreateSettingsDto());
            IConditionNumberStartSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new ConditionNumberStart(CreateSettingsDto());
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
            var left = new ConditionNumberStart(CreateSettingsDto());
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
            var left = new ConditionNumberStart(CreateSettingsDto());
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
            var instance = new ConditionNumberStart(CreateSettingsDto());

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
        private static ConditionNumberStartSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ConditionNumberStartSettings
            {
                IsElseCase = replaceProperty != nameof(ConditionNumberStartSettings.IsElseCase)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(ConditionNumberStartSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(ConditionNumberStartSettings.ExpansionString), replaceProperty == nameof(ConditionNumberStartSettings.ExpansionString)) switch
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

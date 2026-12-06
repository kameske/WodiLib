using System;
using System.Collections.Generic;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ConditionStringStartTest : TestFixtureBase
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
            var instance = new ConditionStringStart();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringStart.IsElseCase),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsElseCase = v,
                getter: x => x.IsElseCase,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region CaseValue

        /// <summary>
        ///     プロパティ CaseValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CaseValueGetAndSetTest_Success()
        {
            var instance = new ConditionStringStart();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringStart.CaseValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CaseValue = v,
                getter: x => x.CaseValue,
                expectedNotifyProperties: new[]
                {
                    nameof(ConditionStringStart.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(3, target.ConditionList.Count);
                    }
                ),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ConditionList

        /// <summary>
        ///     ConditionList の要素を直接編集しても、数値変数の数が変わらなければ変更が通知されないこと。
        /// </summary>
        [Test]
        public static void ConditionListItemChangedTest_Success()
        {
            var instance = CreateSetNumberMultipleTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ConditionList[1].LeftSide = 1600099,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(1600099, target.ConditionList[1].LeftSide);
                    }
                )
            );
        }

        /// <summary>
        ///     ConditionList の要素の右辺を変数指定に切り替えたとき、数値変数の数の変更が通知されること。
        /// </summary>
        [Test]
        public static void ConditionListItemChangedTest_Success_ChangeToNumberVariable()
        {
            var instance = CreateSetNumberMultipleTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ConditionList[1].RightSide = 1600040,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(true, target.ConditionList[1].IsUseNumberVariable);
                        Assert.AreEqual(6, target.NumberVariableCount);
                    }
                )
            );
        }

        /// <summary>
        ///     ConditionList から取り除かれた要素を編集しても、変更が通知されないこと。
        /// </summary>
        [Test]
        public static void ConditionListRemovedItemChangedTest_Success()
        {
            var instance = CreateSetNumberMultipleTestInstance();
            var removed = instance.ConditionList[1];
            instance.ConditionList.AdjustLength(1);
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: _ => removed.RightSide = 1600040,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(4, target.NumberVariableCount);
                    }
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
            IConditionStringStartSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsElseCase;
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
                factory: () => new ConditionStringStart(),
                instanceVerifier: ValueVerifier<ConditionStringStart>.AreItemEquals(new ConditionStringStartSettings())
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
                factory: () => new ConditionStringStart(settings),
                instanceVerifier: ValueVerifier<ConditionStringStart>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IConditionStringStartSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringStart(settings),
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
        [TestCase(nameof(ConditionStringStart.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringStart(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static ConditionStringStart CreateGetNumberMultipleTestInstance()
            => new(
                new ConditionStringStartSettings
                {
                    ConditionList = new ConditionStringListSettings(
                        new List<IConditionStringDescSettings>
                        {
                            new ConditionStringDescSettings
                            {
                                Condition = StringConditionalOperator.Equal,
                                LeftSide = 1600029, RightSide = 1600030,
                            },
                            new ConditionStringDescSettings
                                { Condition = StringConditionalOperator.Exists, LeftSide = 1600007, RightSide = "" },
                            new ConditionStringDescSettings
                            {
                                Condition = StringConditionalOperator.Not,
                                LeftSide = 1600001, RightSide = 1600099,
                            },
                            new ConditionStringDescSettings
                            {
                                Condition = StringConditionalOperator.StartWith, LeftSide = 1600008, RightSide = "ABC",
                            },
                        }
                    ),
                    IsElseCase = true,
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
                instance: new ConditionStringStart(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(112 /* EventCommandCode.ConditionStringStart.Code */)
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
                instance: new ConditionStringStart(),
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
                instance: new ConditionStringStart(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(3000000)
            );
        }

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(1600029 + 0 + 16777216)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(1600007 + 536870912 + 0)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     ConditionList.Count=4 の状態で、GetSafetyNumberVariable(4) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_WithMultipleConditions_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(1600001 + 268435456 + 16777216)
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
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(1600008 + 805306368 + 0)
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
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(1600030)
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
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(0)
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
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(8),
                resultValueVerifier: ValueVerifier.AreEquals(1600099)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new ConditionStringStart(),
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
        [TestCase(9)]
        public static void GetSafetyNumberVariableTest_WithMultipleConditions_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberMultipleTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        private static ConditionStringStart CreateFourConditionsTestInstance()
            => new(
                new ConditionStringStartSettings
                {
                    ConditionList = new ConditionStringListSettings(
                        new List<IConditionStringDescSettings>
                        {
                            new ConditionStringDescSettings
                            {
                                Condition = StringConditionalOperator.Equal,
                                LeftSide = 1600029, RightSide = 1600030,
                            },
                            new ConditionStringDescSettings
                                { Condition = StringConditionalOperator.Exists, LeftSide = 1600007, RightSide = "xyz" },
                            new ConditionStringDescSettings
                                { Condition = StringConditionalOperator.Not, LeftSide = 1600001, RightSide = "ABC" },
                            new ConditionStringDescSettings
                            {
                                Condition = StringConditionalOperator.StartWith,
                                LeftSide = 1600008, RightSide = 1600099,
                            },
                        }
                    ),
                    IsElseCase = true,
                }
            );

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateFourConditionsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyStringVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateFourConditionsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("xyz")
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyStringVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateFourConditionsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("ABC")
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyStringVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateFourConditionsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateFourConditionsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static ConditionStringStart CreateSetNumberMultipleTestInstance()
            => new(
                new ConditionStringStartSettings
                {
                    ConditionList = new ConditionStringListSettings(
                        new List<IConditionStringDescSettings>
                        {
                            new ConditionStringDescSettings
                            {
                                Condition = StringConditionalOperator.Equal,
                                LeftSide = 1600029, RightSide = 1600030,
                            },
                            new ConditionStringDescSettings
                                { Condition = StringConditionalOperator.Exists, LeftSide = 1600007, RightSide = "xyz" },
                        }
                    ),
                    IsElseCase = true,
                }
            );

        private static ConditionStringStart CreateSetNumberStringAndVariableTestInstance()
            => new(
                new ConditionStringStartSettings
                {
                    ConditionList = new ConditionStringListSettings(
                        new List<IConditionStringDescSettings>
                        {
                            new ConditionStringDescSettings
                                { Condition = StringConditionalOperator.Exists, LeftSide = 1600007, RightSide = "xyz" },
                            new ConditionStringDescSettings
                            {
                                Condition = StringConditionalOperator.Equal,
                                LeftSide = 1600029, RightSide = 1600030,
                            },
                        }
                    ),
                }
            );

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(1) は条件・分岐数を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Default_Success()
        {
            var instance = CreateFourConditionsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 2),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsElseCase),
                    nameof(instance.CaseValue),
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(2, target.CaseValue);
                        Assert.AreEqual(1600029, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(new IntOrStr(1600030), target.ConditionList[0].RightSide);
                        Assert.AreEqual(StringConditionalOperator.Equal.Code, target.ConditionList[0].Condition.Code);
                        Assert.AreEqual(true, target.ConditionList[0].IsUseNumberVariable);
                        Assert.AreEqual(false, target.IsElseCase);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     ConditionList.Count=4(WithMultipleConditions) の状態で、SetSafetyNumberVariable(2) が条件を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_WithMultipleConditions_Success()
        {
            var instance = CreateSetNumberMultipleTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 2000012 + 536870912),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(2000012, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(new IntOrStr(""), target.ConditionList[0].RightSide);
                        Assert.AreEqual(false, target.ConditionList[0].IsUseNumberVariable);
                        Assert.AreEqual(StringConditionalOperator.Exists.Code, target.ConditionList[0].Condition.Code);
                        Assert.AreEqual(1600007, target.ConditionList[1].LeftSide);
                        Assert.AreEqual(new IntOrStr("xyz"), target.ConditionList[1].RightSide);
                        Assert.AreEqual(false, target.ConditionList[1].IsUseNumberVariable);
                        Assert.AreEqual(StringConditionalOperator.Exists.Code, target.ConditionList[1].Condition.Code);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     ConditionList.Count=4(WithMultipleConditions) の状態で、SetSafetyNumberVariable(3) が条件を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_WithMultipleConditions_Success()
        {
            var instance = CreateSetNumberMultipleTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 2200154 + 805306368 + 16777216),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(1600029, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(new IntOrStr(1600030), target.ConditionList[0].RightSide);
                        Assert.AreEqual(true, target.ConditionList[0].IsUseNumberVariable);
                        Assert.AreEqual(StringConditionalOperator.Equal.Code, target.ConditionList[0].Condition.Code);
                        Assert.AreEqual(2200154, target.ConditionList[1].LeftSide);
                        Assert.AreEqual(new IntOrStr(3000000), target.ConditionList[1].RightSide);
                        Assert.AreEqual(true, target.ConditionList[1].IsUseNumberVariable);
                        Assert.AreEqual(
                            StringConditionalOperator.StartWith.Code,
                            target.ConditionList[1].Condition.Code
                        );
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     ConditionList.Count=4(WithMultipleConditions) の状態で、SetSafetyNumberVariable(4) が条件を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_WithMultipleConditions_Success()
        {
            var instance = CreateSetNumberMultipleTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 1600004),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(1600029, target.ConditionList[0].LeftSide);
                        Assert.AreEqual(new IntOrStr(1600004), target.ConditionList[0].RightSide);
                        Assert.AreEqual(true, target.ConditionList[0].IsUseNumberVariable);
                        Assert.AreEqual(StringConditionalOperator.Equal.Code, target.ConditionList[0].Condition.Code);
                        Assert.AreEqual(1600007, target.ConditionList[1].LeftSide);
                        Assert.AreEqual(new IntOrStr("xyz"), target.ConditionList[1].RightSide);
                        Assert.AreEqual(false, target.ConditionList[1].IsUseNumberVariable);
                        Assert.AreEqual(StringConditionalOperator.Exists.Code, target.ConditionList[1].Condition.Code);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     条件1が文字列指定・条件2が変数指定の状態で、SetSafetyNumberVariable(4) は条件1の右辺（固定値）を更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_StringRightSide_Success()
        {
            var instance = CreateSetNumberStringAndVariableTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 0),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(new IntOrStr("xyz"), target.ConditionList[0].RightSide);
                        Assert.AreEqual(new IntOrStr(1600030), target.ConditionList[1].RightSide);
                    }
                )
            );
        }

        /// <summary>
        ///     条件1が文字列指定・条件2が変数指定の状態で、SetSafetyNumberVariable(5) が条件2の右辺を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_StringRightSide_Success()
        {
            var instance = CreateSetNumberStringAndVariableTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 1600081),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(new IntOrStr("xyz"), target.ConditionList[0].RightSide);
                        Assert.AreEqual(new IntOrStr(1600081), target.ConditionList[1].RightSide);
                        Assert.AreEqual(true, target.ConditionList[1].IsUseNumberVariable);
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
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ConditionStringStart(),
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
        [TestCase(5)]
        public static void SetSafetyNumberVariableTest_WithMultipleConditions_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberMultipleTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static ConditionStringStart CreateSetStringTestInstance()
            => new(
                new ConditionStringStartSettings
                {
                    ConditionList = new ConditionStringListSettings(
                        new List<IConditionStringDescSettings>
                        {
                            new ConditionStringDescSettings { RightSide = "ABC" },
                            new ConditionStringDescSettings { RightSide = 1600032 },
                            new ConditionStringDescSettings { RightSide = "abc" },
                            new ConditionStringDescSettings { RightSide = 2700021 },
                        }
                    ),
                }
            );

        #region index = 0

        /// <summary>
        ///     SetSafetyStringVariable(0) が条件の右辺を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "Zero"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(new IntOrStr("Zero"), target.ConditionList[0].RightSide);
                        Assert.AreEqual(new IntOrStr(1600032), target.ConditionList[1].RightSide);
                        Assert.AreEqual(new IntOrStr("abc"), target.ConditionList[2].RightSide);
                        Assert.AreEqual(new IntOrStr(2700021), target.ConditionList[3].RightSide);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     右辺が変数指定の条件に対して、SetSafetyStringVariable(1) は右辺を更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "One"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(new IntOrStr("ABC"), target.ConditionList[0].RightSide);
                        Assert.AreEqual(new IntOrStr(1600032), target.ConditionList[1].RightSide);
                        Assert.AreEqual(new IntOrStr("abc"), target.ConditionList[2].RightSide);
                        Assert.AreEqual(new IntOrStr(2700021), target.ConditionList[3].RightSide);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyStringVariable(2) が条件の右辺を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index2_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(2, "Two"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(new IntOrStr("ABC"), target.ConditionList[0].RightSide);
                        Assert.AreEqual(new IntOrStr(1600032), target.ConditionList[1].RightSide);
                        Assert.AreEqual(new IntOrStr("Two"), target.ConditionList[2].RightSide);
                        Assert.AreEqual(new IntOrStr(2700021), target.ConditionList[3].RightSide);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     右辺が変数指定の条件に対して、SetSafetyStringVariable(3) は右辺を更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index3_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(3, "Three"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ConditionStringStart>(target =>
                    {
                        Assert.AreEqual(new IntOrStr("ABC"), target.ConditionList[0].RightSide);
                        Assert.AreEqual(new IntOrStr(1600032), target.ConditionList[1].RightSide);
                        Assert.AreEqual(new IntOrStr("abc"), target.ConditionList[2].RightSide);
                        Assert.AreEqual(new IntOrStr(2700021), target.ConditionList[3].RightSide);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetStringTestInstance(),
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
            var left = new ConditionStringStart(CreateSettingsDto());
            IConditionStringStartSettings right = left;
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
            var left = new ConditionStringStart(CreateSettingsDto());
            IConditionStringStartSettings right = CreateSettingsDto();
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
            var left = new ConditionStringStart(CreateSettingsDto());
            IConditionStringStartSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ConditionStringStartSettings.IsElseCase))]
        [TestCase(nameof(ConditionStringStart.Indent))]
        [TestCase(nameof(ConditionStringStart.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ConditionStringStart(CreateSettingsDto());
            IConditionStringStartSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new ConditionStringStart(CreateSettingsDto());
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
            var left = new ConditionStringStart(CreateSettingsDto());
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
            var left = new ConditionStringStart(CreateSettingsDto());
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
            var instance = new ConditionStringStart(CreateSettingsDto());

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
        private static ConditionStringStartSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ConditionStringStartSettings
            {
                IsElseCase = replaceProperty != nameof(ConditionStringStartSettings.IsElseCase)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(ConditionStringStartSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(ConditionStringStartSettings.ExpansionString), replaceProperty == nameof(ConditionStringStartSettings.ExpansionString)) switch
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

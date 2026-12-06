using System;
using System.Collections.Generic;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ChoiceStartTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region CancelForkIndex

        /// <summary>
        ///     プロパティ CancelForkIndex の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CancelForkIndexGetAndSetTest_Success()
        {
            var instance = new ChoiceStart();
            var setItem = ChoiceCancelForkType.Case5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceStart.CancelForkIndex),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CancelForkIndex = v,
                getter: x => x.CancelForkIndex,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ CancelForkIndex に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void CancelForkIndexSetTest_Failure_PropertyNullException()
        {
            var instance = new ChoiceStart();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (ChoiceCancelForkType)null!,
                setter: (x, v) => x.CancelForkIndex = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ChoiceStart.CancelForkIndex))
                )
            );
        }

        #endregion

        #region IsStopForce

        /// <summary>
        ///     プロパティ IsStopForce の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsStopForceGetAndSetTest_Success()
        {
            var instance = new ChoiceStart();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceStart.IsStopForce),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsStopForce = v,
                getter: x => x.IsStopForce,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsForkLeftKey

        /// <summary>
        ///     プロパティ IsForkLeftKey の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsForkLeftKeyGetAndSetTest_Success()
        {
            var instance = new ChoiceStart();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceStart.IsForkLeftKey),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsForkLeftKey = v,
                getter: x => x.IsForkLeftKey,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsForkRightKey

        /// <summary>
        ///     プロパティ IsForkRightKey の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsForkRightKeyGetAndSetTest_Success()
        {
            var instance = new ChoiceStart();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceStart.IsForkRightKey),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsForkRightKey = v,
                getter: x => x.IsForkRightKey,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ChoiceCaseList

        /// <summary>
        ///     プロパティ ChoiceCaseList の取得に成功すること。
        /// </summary>
        [Test]
        public static void ChoiceCaseListGetTest_Success()
        {
            IChoiceCaseListSettings expected = new ChoiceCaseListSettings(new List<string>(new[] { "case1", "case2" }));
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = expected,
                }
            );
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.ChoiceCaseList,
                getValueVerifier: ValueVerifier<ChoiceCaseList>.AreItemEquals(expected)
            );
        }

        #endregion

        #region CaseValue

        /// <summary>
        ///     プロパティ CaseValue の取得・編集に成功すること。
        /// </summary>
        [TestCase(1)]
        [TestCase(12)]
        public static void CaseValueGetAndSetTest_Success(int caseValue)
        {
            var instance = new ChoiceStart();

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceStart.CaseValue),
                caseValue,
                isValueEqualsBefore: caseValue == 1,
                expectedNotifyProperties: caseValue == 1
                    ? Array.Empty<string>()
                    : new[]
                    {
                        nameof(ChoiceStart.StringVariableCount),
                        nameof(ChoiceStart.Case2),
                        nameof(ChoiceStart.Case3),
                        nameof(ChoiceStart.Case4),
                        nameof(ChoiceStart.Case5),
                        nameof(ChoiceStart.Case6),
                        nameof(ChoiceStart.Case7),
                        nameof(ChoiceStart.Case8),
                        nameof(ChoiceStart.Case9),
                        nameof(ChoiceStart.Case10),
                        nameof(ChoiceStart.Case11),
                        nameof(ChoiceStart.Case12),
                    },
                setter: (x, v) => x.CaseValue = v,
                getter: x => x.CaseValue,
                getValueVerifier: ValueVerifier.AreEquals(caseValue),
                instanceVerifier: new ValueVerifier<ChoiceStart>(target =>
                    {
                        Assert.AreEqual(caseValue, target.ChoiceCaseList.Count);
                    }
                )
            );
        }

        /// <summary>
        ///     指定範囲外の値を設定したとき、
        ///     PropertyOutOfRangeException が発生すること。
        /// </summary>
        [TestCase(0)]
        [TestCase(13)]
        public static void CaseValueSetTest_Normal_Failure_OutOfRange(int caseValue)
        {
            var instance = new ChoiceStart();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: caseValue,
                setter: (x, v) => x.CaseValue = v,
                exceptionVerifier: ExceptionVerifier.IsType(typeof(PropertyOutOfRangeException))
            );
        }

        #endregion

        #region Case1～Case12

        /// <summary>
        ///     選択肢数を減らしたとき、取得できなくなった選択肢の変更は通知されないこと。
        /// </summary>
        [Test]
        public static void CaseValueSetTest_Success_Decrease()
        {
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "A", "B", "C" }),
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.CaseValue = 2,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CaseValue),
                    nameof(instance.StringVariableCount),
                },
                instanceVerifier: new ValueVerifier<ChoiceStart>(target =>
                    {
                        Assert.AreEqual("A", target.Case1);
                        Assert.AreEqual("B", target.Case2);
                    }
                )
            );
        }

        /// <summary>
        ///     選択肢を挿入したとき、取得できる範囲で値が変わった選択肢だけが通知されること。
        /// </summary>
        [Test]
        public static void ChoiceCaseListInsertTest_Success()
        {
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "A", "B", "B" }),
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ChoiceCaseList.Insert(1, "X"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CaseValue),
                    nameof(instance.StringVariableCount),
                    nameof(instance.Case2),
                    nameof(instance.Case4),
                },
                instanceVerifier: new ValueVerifier<ChoiceStart>(target =>
                    {
                        Assert.AreEqual("X", target.Case2);
                        Assert.AreEqual("B", target.Case3);
                        Assert.AreEqual("B", target.Case4);
                    }
                )
            );
        }

        /// <summary>
        ///     プロパティ Case2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void Case2GetAndSetTest_Success()
        {
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                }
            );
            var setItem = "選択肢2";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceStart.Case2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Case2 = v,
                getter: x => x.Case2,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ChoiceStart>(target =>
                    {
                        Assert.AreEqual(setItem, target.ChoiceCaseList[1]);
                    }
                ),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     ChoiceCaseList の要素を直接編集したとき、対応する選択肢の変更が通知されること。
        /// </summary>
        [Test]
        public static void ChoiceCaseListItemChangedTest_Success()
        {
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.ChoiceCaseList[0] = "選択肢1",
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Case1),
                },
                instanceVerifier: new ValueVerifier<ChoiceStart>(target => { Assert.AreEqual("選択肢1", target.Case1); }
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
            IChoiceStartSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.CancelForkIndex;
            _ = settings.IsStopForce;
            _ = settings.IsForkLeftKey;
            _ = settings.IsForkRightKey;
            _ = settings.ChoiceCaseList;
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
            _ = dto.CancelForkIndex;
            _ = dto.IsStopForce;
            _ = dto.IsForkLeftKey;
            _ = dto.IsForkRightKey;
            _ = dto.ChoiceCaseList;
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
                factory: () => new ChoiceStart(),
                instanceVerifier: ValueVerifier<ChoiceStart>.AreItemEquals(new ChoiceStartSettings())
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
                factory: () => new ChoiceStart(settings),
                instanceVerifier: ValueVerifier<ChoiceStart>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IChoiceStartSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChoiceStart(settings),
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
        [TestCase(nameof(ChoiceStartSettings.CancelForkIndex))]
        [TestCase(nameof(ChoiceStartSettings.ChoiceCaseList))]
        [TestCase(nameof(ChoiceStart.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChoiceStart(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new ChoiceStart(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(102 /* EventCommandCode.ChoiceStart.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が意図した結果を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChoiceStart(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1)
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
                instance: new ChoiceStart(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が意図した結果を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChoiceStart(
                    new ChoiceStartSettings
                    {
                        ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("case1")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyStringVariable(1) が意図した結果を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChoiceStart(
                    new ChoiceStartSettings
                    {
                        ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("case2")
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
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new ChoiceStart(
                    new ChoiceStartSettings
                    {
                        ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) は選択肢数・各種フラグを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                    CancelForkIndex = ChoiceCancelForkType.Cannot,
                    IsForkRightKey = false,
                    IsStopForce = false,
                    IsForkLeftKey = false,
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0x07_57),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CancelForkIndex),
                    nameof(instance.CaseValue),
                    nameof(instance.StringVariableCount),
                    nameof(instance.Case3),
                    nameof(instance.Case4),
                    nameof(instance.Case5),
                    nameof(instance.Case6),
                    nameof(instance.Case7),
                    nameof(instance.IsStopForce),
                    nameof(instance.IsForkLeftKey),
                    nameof(instance.IsForkRightKey),
                },
                instanceVerifier: new ValueVerifier<ChoiceStart>(target =>
                    {
                        Assert.AreEqual(ChoiceCancelForkType.Case4, target.CancelForkIndex);
                        Assert.AreEqual(7, target.CaseValue);
                        Assert.AreEqual(true, target.IsForkRightKey);
                        Assert.AreEqual(true, target.IsStopForce);
                        Assert.AreEqual(true, target.IsForkLeftKey);
                        Assert.AreEqual("case1", target.ChoiceCaseList[0]);
                        Assert.AreEqual("case2", target.ChoiceCaseList[1]);
                        Assert.AreEqual("", target.ChoiceCaseList[2]);
                        Assert.AreEqual("", target.ChoiceCaseList[3]);
                        Assert.AreEqual("", target.ChoiceCaseList[4]);
                        Assert.AreEqual("", target.ChoiceCaseList[5]);
                        Assert.AreEqual("", target.ChoiceCaseList[6]);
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
        [TestCase(0)]
        [TestCase(2)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ChoiceStart(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     SetSafetyStringVariable(0) が選択肢1の文字列を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "選択肢1"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Case1),
                },
                instanceVerifier: new ValueVerifier<ChoiceStart>(target =>
                    {
                        Assert.AreEqual("選択肢1", target.ChoiceCaseList[0]);
                        Assert.AreEqual("case2", target.ChoiceCaseList[1]);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     SetSafetyStringVariable(1) が選択肢2の文字列を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Success()
        {
            var instance = new ChoiceStart(
                new ChoiceStartSettings
                {
                    ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "選択肢2"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Case2),
                },
                instanceVerifier: new ValueVerifier<ChoiceStart>(target =>
                    {
                        Assert.AreEqual("case1", target.ChoiceCaseList[0]);
                        Assert.AreEqual("選択肢2", target.ChoiceCaseList[1]);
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
        [TestCase(2)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ChoiceStart(
                    new ChoiceStartSettings
                    {
                        ChoiceCaseList = new ChoiceCaseListSettings(new List<string> { "case1", "case2" }),
                    }
                ),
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
            var left = new ChoiceStart(CreateSettingsDto());
            IChoiceStartSettings right = left;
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
            var left = new ChoiceStart(CreateSettingsDto());
            IChoiceStartSettings right = CreateSettingsDto();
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
            var left = new ChoiceStart(CreateSettingsDto());
            IChoiceStartSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ChoiceStartSettings.CancelForkIndex))]
        [TestCase(nameof(ChoiceStartSettings.IsStopForce))]
        [TestCase(nameof(ChoiceStartSettings.IsForkLeftKey))]
        [TestCase(nameof(ChoiceStartSettings.IsForkRightKey))]
        [TestCase(nameof(ChoiceStartSettings.ChoiceCaseList))]
        [TestCase(nameof(ChoiceStart.Indent))]
        [TestCase(nameof(ChoiceStart.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ChoiceStart(CreateSettingsDto());
            IChoiceStartSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new ChoiceStart(CreateSettingsDto());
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
            var left = new ChoiceStart(CreateSettingsDto());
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
            var left = new ChoiceStart(CreateSettingsDto());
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
            var instance = new ChoiceStart(CreateSettingsDto());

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
        private static ChoiceStartSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ChoiceStartSettings
            {
                CancelForkIndex = (nullProperty == nameof(ChoiceStartSettings.CancelForkIndex), replaceProperty == nameof(ChoiceStartSettings.CancelForkIndex)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => ChoiceCancelForkType.Case5,
                    (  false, true ) => ChoiceCancelForkType.Case7,
                    (  true,  _    ) => null!,
                },
                IsStopForce = replaceProperty != nameof(ChoiceStartSettings.IsStopForce)
                    ? true
                    : false,
                IsForkLeftKey = replaceProperty != nameof(ChoiceStartSettings.IsForkLeftKey)
                    ? true
                    : false,
                IsForkRightKey = replaceProperty != nameof(ChoiceStartSettings.IsForkRightKey)
                    ? true
                    : false,
                ChoiceCaseList = (nullProperty == nameof(ChoiceStartSettings.ChoiceCaseList), replaceProperty == nameof(ChoiceStartSettings.ChoiceCaseList)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => new ChoiceCaseListSettings(new [] {"case1", "case2"}),
                    (  false, true ) => new ChoiceCaseListSettings(new [] {"case1", "case2", "case3", "case4", "case5", "case6", "case7"}),
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(ChoiceStartSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(ChoiceStartSettings.ExpansionString), replaceProperty == nameof(ChoiceStartSettings.ExpansionString)) switch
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

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SetStringManualTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region RightSide

        /// <summary>
        ///     プロパティ RightSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSideGetAndSetTest_Success()
        {
            var instance = new SetStringManual();
            var setItem = "設定値";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringManual.RightSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide = v,
                getter: x => x.RightSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ RightSide に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void RightSideSetTest_Failure_PropertyNullException()
        {
            var instance = new SetStringManual();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.RightSide = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetStringManual.RightSide))
                )
            );
        }

        #endregion

        #region RightSideReplaceNewStr

        /// <summary>
        ///     プロパティ RightSideReplaceNewStr の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSideReplaceNewStrGetAndSetTest_Success()
        {
            var instance = new SetStringManual(
                new SetStringManualSettings
                {
                    AssignmentOperator = StringAssignmentOperator.Replace,
                }
            );
            var setItem = "Replace";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringManual.RightSideReplaceNewStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSideReplaceNewStr = v,
                getter: x => x.RightSideReplaceNewStr,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ RightSideReplaceNewStr に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void RightSideReplaceNewStrSetTest_Failure_PropertyNullException()
        {
            var instance = new SetStringManual();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.RightSideReplaceNewStr = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetStringManual.RightSideReplaceNewStr))
                )
            );
        }

        #endregion

        #region LeftSide

        /// <summary>
        ///     プロパティ LeftSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LeftSideGetAndSetTest_Success()
        {
            var instance = new SetStringManual();
            var setItem = 2000032;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringManual.LeftSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LeftSide = v,
                getter: x => x.LeftSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsIndicateNumberVariable

        /// <summary>
        ///     プロパティ IsIndicateNumberVariable の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsIndicateNumberVariableGetAndSetTest_Success()
        {
            var instance = new SetStringManual();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringManual.IsIndicateNumberVariable),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsIndicateNumberVariable = v,
                getter: x => x.IsIndicateNumberVariable,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region AssignmentOperator

        /// <summary>
        ///     プロパティ AssignmentOperator の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorGetAndSetTest_Success()
        {
            var instance = new SetStringManual();
            var setItem = StringAssignmentOperator.Replace;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringManual.AssignmentOperator),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.AssignmentOperator = v,
                getter: x => x.AssignmentOperator,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ AssignmentOperator に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorSetTest_Failure_PropertyNullException()
        {
            var instance = new SetStringManual();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (StringAssignmentOperator)null!,
                setter: (x, v) => x.AssignmentOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetStringManual.AssignmentOperator))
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
            ISetStringManualSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.RightSide;
            _ = settings.RightSideReplaceNewStr;
            _ = settings.LeftSide;
            _ = settings.IsIndicateNumberVariable;
            _ = settings.AssignmentOperator;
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
            _ = dto.RightSide;
            _ = dto.RightSideReplaceNewStr;
            _ = dto.LeftSide;
            _ = dto.IsIndicateNumberVariable;
            _ = dto.AssignmentOperator;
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
                factory: () => new SetStringManual(),
                instanceVerifier: ValueVerifier<SetStringManual>.AreItemEquals(new SetStringManualSettings())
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
                factory: () => new SetStringManual(settings),
                instanceVerifier: ValueVerifier<SetStringManual>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISetStringManualSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetStringManual(settings),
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
        [TestCase(nameof(SetStringManualSettings.RightSide))]
        [TestCase(nameof(SetStringManualSettings.RightSideReplaceNewStr))]
        [TestCase(nameof(SetStringManualSettings.AssignmentOperator))]
        [TestCase(nameof(SetStringManual.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetStringManual(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new SetStringManual(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(122 /* EventCommandCode.SetString.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が左辺アドレスを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringManual
                {
                    LeftSide = 2100000,
                },
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2100000)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(2) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringManual(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     各種フラグ・代入演算子を含む状態で、GetSafetyNumberVariable(2) が
        ///     エンコードされた数値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_WithFlags_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringManual
                {
                    IsIndicateNumberVariable = true,
                    AssignmentOperator = StringAssignmentOperator.Replace,
                },
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(16 + 2304)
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
                instance: new SetStringManual(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が代入文字列を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringManual
                {
                    RightSide = "代入文字列",
                },
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("代入文字列")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     文字列置換の場合、
        ///     GetSafetyStringVariable(1) が右辺置換先文字列を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_Replace_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringManual(
                    new SetStringManualSettings
                    {
                        AssignmentOperator = StringAssignmentOperator.Replace,
                        RightSideReplaceNewStr = "置換文字列",
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("置換文字列")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態の場合、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange_Default(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new SetStringManual(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     文字列置換の場合、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange_Replace(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new SetStringManual(
                    new SetStringManualSettings
                    {
                        AssignmentOperator = StringAssignmentOperator.Replace,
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
        ///     SetSafetyNumberVariable(1) は左辺アドレスを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = new SetStringManual();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1500000),
                expectedNotifyProperties: new[] { nameof(instance.LeftSide) },
                instanceVerifier: new ValueVerifier<SetStringManual>(target =>
                    {
                        Assert.AreEqual(1500000, target.LeftSide);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) は各種フラグ・代入演算子を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = new SetStringManual();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 16 + 2304),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsIndicateNumberVariable),
                    nameof(instance.AssignmentOperator),
                },
                instanceVerifier: new ValueVerifier<SetStringManual>(target =>
                    {
                        Assert.AreEqual(true, target.IsIndicateNumberVariable);
                        Assert.AreEqual(StringAssignmentOperator.Replace, target.AssignmentOperator);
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
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SetStringManual(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     SetSafetyStringVariable(0) は 代入文字列 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = new SetStringManual();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "新規代入文字列"),
                expectedNotifyProperties: new[] { nameof(instance.RightSide) },
                instanceVerifier: new ValueVerifier<SetStringManual>(target =>
                    {
                        Assert.AreEqual("新規代入文字列", target.RightSide);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     文字列置換の場合、
        ///     SetSafetyStringVariable(1) は 右辺置換先文字列 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Replace_Success()
        {
            var instance = new SetStringManual(
                new SetStringManualSettings
                {
                    AssignmentOperator = StringAssignmentOperator.Replace,
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "更新置換文字列"),
                expectedNotifyProperties: new[] { nameof(instance.RightSideReplaceNewStr) },
                instanceVerifier: new ValueVerifier<SetStringManual>(target =>
                    {
                        Assert.AreEqual("更新置換文字列", target.RightSideReplaceNewStr);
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
        [TestCase(-1)]
        [TestCase(1)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange_Default(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SetStringManual(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     文字列置換の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange_Replace(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SetStringManual(
                    new SetStringManualSettings
                    {
                        AssignmentOperator = StringAssignmentOperator.Replace,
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
            var left = new SetStringManual(CreateSettingsDto());
            ISetStringManualSettings right = left;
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
            var left = new SetStringManual(CreateSettingsDto());
            ISetStringManualSettings right = CreateSettingsDto();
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
            var left = new SetStringManual(CreateSettingsDto());
            ISetStringManualSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SetStringManualSettings.RightSide))]
        [TestCase(nameof(SetStringManualSettings.RightSideReplaceNewStr))]
        [TestCase(nameof(SetStringManualSettings.LeftSide))]
        [TestCase(nameof(SetStringManualSettings.IsIndicateNumberVariable))]
        [TestCase(nameof(SetStringManualSettings.AssignmentOperator))]
        [TestCase(nameof(SetStringManual.Indent))]
        [TestCase(nameof(SetStringManual.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SetStringManual(CreateSettingsDto());
            ISetStringManualSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new SetStringManual(CreateSettingsDto());
            IEventCommand right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるコードのイベントコマンドと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffObject()
        {
            var left = new SetStringManual(CreateSettingsDto());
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
            var left = new SetStringManual(CreateSettingsDto());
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
            var instance = new SetStringManual(CreateSettingsDto());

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
        private static SetStringManualSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SetStringManualSettings
            {
                RightSide = (nullProperty == nameof(SetStringManualSettings.RightSide), replaceProperty == nameof(SetStringManualSettings.RightSide)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "設定値",
                    (  false, true ) => "string",
                    (  true,  _    ) => null!,
                },
                RightSideReplaceNewStr = (nullProperty == nameof(SetStringManualSettings.RightSideReplaceNewStr), replaceProperty == nameof(SetStringManualSettings.RightSideReplaceNewStr)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "",
                    (  false, true ) => "New Value",
                    (  true,  _    ) => null!,
                },
                LeftSide = replaceProperty != nameof(SetStringManualSettings.LeftSide)
                    ? 2000000
                    : 1600000,
                IsIndicateNumberVariable = replaceProperty == nameof(SetStringManualSettings.IsIndicateNumberVariable),
                AssignmentOperator = (nullProperty == nameof(SetStringManualSettings.AssignmentOperator), replaceProperty == nameof(SetStringManualSettings.AssignmentOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => StringAssignmentOperator.Assign,
                    (  false, true ) => StringAssignmentOperator.Addition,
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(SetStringManualSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(SetStringManualSettings.ExpansionString), replaceProperty == nameof(SetStringManualSettings.ExpansionString)) switch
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

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SetStringStringVarTest : TestFixtureBase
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
            var instance = new SetStringStringVar();
            var setItem = 3000010;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringStringVar.RightSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide = v,
                getter: x => x.RightSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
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
            var instance = new SetStringStringVar();
            var setItem = 1234567;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringStringVar.LeftSide),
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
            var instance = new SetStringStringVar();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringStringVar.IsIndicateNumberVariable),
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
            var instance = new SetStringStringVar();
            var setItem = StringAssignmentOperator.Replace;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetStringStringVar.AssignmentOperator),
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
            var instance = new SetStringStringVar();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (StringAssignmentOperator)null!,
                setter: (x, v) => x.AssignmentOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetStringStringVar.AssignmentOperator))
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
            ISetStringStringVarSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.RightSide;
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
                factory: () => new SetStringStringVar(),
                instanceVerifier: ValueVerifier<SetStringStringVar>.AreItemEquals(new SetStringStringVarSettings())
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
                factory: () => new SetStringStringVar(settings),
                instanceVerifier: ValueVerifier<SetStringStringVar>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISetStringStringVarSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetStringStringVar(settings),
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
        [TestCase(nameof(SetStringStringVarSettings.AssignmentOperator))]
        [TestCase(nameof(SetStringStringVar.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetStringStringVar(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new SetStringStringVar(),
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
                instance: new SetStringStringVar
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
        ///     デフォルト状態で、GetSafetyNumberVariable(2) が 固定値(1) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringStringVar(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(1)
            );
        }

        /// <summary>
        ///     各種フラグ・代入演算子を含む状態で、GetSafetyNumberVariable(2) が
        ///     意図した値を返すこと
        /// </summary>
        /// <remarks>
        ///     byte0 = IsIndicateNumberVariable(0x10) + RightSidePropertyCode.StringVar(0x01) = 0x11
        ///     byte1 = AssignmentOperator.Replace(0x09) + RightSideSpecialSettingsCode(0x00) = 0x09
        ///     → 0x11 + 0x09 * 256 = 2321
        /// </remarks>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_WithFlags_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringStringVar
                {
                    IsIndicateNumberVariable = true,
                    AssignmentOperator = StringAssignmentOperator.Replace,
                },
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(16 + 2304 + 1)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が右辺オプションを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new SetStringStringVar
                {
                    RightSide = 3000010,
                },
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(3000010)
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
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new SetStringStringVar(),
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
                instance: new SetStringStringVar(),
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
            var instance = new SetStringStringVar();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1500000),
                expectedNotifyProperties: new[] { nameof(instance.LeftSide) },
                instanceVerifier: new ValueVerifier<SetStringStringVar>(target =>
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
            var instance = new SetStringStringVar();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 16 + 2304),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsIndicateNumberVariable),
                    nameof(instance.AssignmentOperator),
                },
                instanceVerifier: new ValueVerifier<SetStringStringVar>(target =>
                    {
                        Assert.AreEqual(true, target.IsIndicateNumberVariable);
                        Assert.AreEqual(StringAssignmentOperator.Replace, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は 右辺オプション を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = new SetStringStringVar();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 2500000),
                expectedNotifyProperties: new[] { nameof(instance.RightSide) },
                instanceVerifier: new ValueVerifier<SetStringStringVar>(target =>
                    {
                        Assert.AreEqual(2500000, target.RightSide);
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
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SetStringStringVar(),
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
                instance: new SetStringStringVar(),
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
            var left = new SetStringStringVar(CreateSettingsDto());
            ISetStringStringVarSettings right = left;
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
            var left = new SetStringStringVar(CreateSettingsDto());
            ISetStringStringVarSettings right = CreateSettingsDto();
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
            var left = new SetStringStringVar(CreateSettingsDto());
            ISetStringStringVarSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SetStringStringVarSettings.RightSide))]
        [TestCase(nameof(SetStringStringVarSettings.LeftSide))]
        [TestCase(nameof(SetStringStringVarSettings.IsIndicateNumberVariable))]
        [TestCase(nameof(SetStringStringVarSettings.AssignmentOperator))]
        [TestCase(nameof(SetStringStringVar.Indent))]
        [TestCase(nameof(SetStringStringVar.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SetStringStringVar(CreateSettingsDto());
            ISetStringStringVarSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new SetStringStringVar(CreateSettingsDto());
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
            var left = new SetStringStringVar(CreateSettingsDto());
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
            var left = new SetStringStringVar(CreateSettingsDto());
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
            var instance = new SetStringStringVar(CreateSettingsDto());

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
        private static SetStringStringVarSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SetStringStringVarSettings
            {
                RightSide = replaceProperty != nameof(SetStringStringVarSettings.RightSide)
                    ? 3000010
                    : 1600006,
                LeftSide = replaceProperty != nameof(SetStringStringVarSettings.LeftSide)
                    ? 2000000
                    : 1600000,
                IsIndicateNumberVariable = replaceProperty == nameof(SetStringStringVarSettings.IsIndicateNumberVariable),
                AssignmentOperator = (nullProperty == nameof(SetStringStringVarSettings.AssignmentOperator), replaceProperty == nameof(SetStringStringVarSettings.AssignmentOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => StringAssignmentOperator.Assign,
                    (  false, true ) => StringAssignmentOperator.Addition,
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(SetStringStringVarSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(SetStringStringVarSettings.ExpansionString), replaceProperty == nameof(SetStringStringVarSettings.ExpansionString)) switch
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

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ConditionStringDescTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region LeftSide

        /// <summary>
        ///     プロパティ LeftSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LeftSideGetAndSetTest_Success()
        {
            var instance = new ConditionStringDesc();
            var setItem = 3000002;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringDesc.LeftSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LeftSide = v,
                getter: x => x.LeftSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region RightSide

        /// <summary>
        ///     プロパティ RightSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSideGetAndSetTest_Success()
        {
            var instance = new ConditionStringDesc();
            IntOrStr setItem = "abc";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringDesc.RightSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide = v,
                getter: x => x.RightSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ RightSide に数値を設定すると、変数指定に切り替わること。
        /// </summary>
        [Test]
        public static void RightSideGetAndSetTest_Success_ChangeToNumberVariable()
        {
            var instance = new ConditionStringDesc();
            IntOrStr setItem = 1600030;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringDesc.RightSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide = v,
                getter: x => x.RightSide,
                expectedNotifyProperties: new[] { nameof(ConditionStringDesc.IsUseNumberVariable) },
                instanceVerifier: new ValueVerifier<ConditionStringDesc>(target =>
                    {
                        Assert.AreEqual(true, target.IsUseNumberVariable);
                    }
                ),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ RightSide に数値と文字列の両方を持つ値、または値を持たない値を設定した場合、
        ///     PropertyException が発生すること。
        /// </summary>
        [TestCase(true)]
        [TestCase(false)]
        public static void RightSideSetTest_Failure_PropertyException(bool isIntAndStr)
        {
            var instance = new ConditionStringDesc();
            var setItem = isIntAndStr
                ? new IntOrStr(1600030, "abc")
                : new IntOrStr();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem,
                setter: (x, v) => x.RightSide = v,
                exceptionVerifier: ExceptionVerifier.IsType(typeof(PropertyException))
            );
        }

        /// <summary>
        ///     プロパティ RightSide に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void RightSideSetTest_Failure_PropertyNullException()
        {
            var instance = new ConditionStringDesc();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.RightSide = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ConditionStringDesc.RightSide))
                )
            );
        }

        #endregion

        #region Condition

        /// <summary>
        ///     プロパティ Condition の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ConditionGetAndSetTest_Success()
        {
            var instance = new ConditionStringDesc();
            var setItem = StringConditionalOperator.Exists;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringDesc.Condition),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Condition = v,
                getter: x => x.Condition,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Condition に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConditionSetTest_Failure_PropertyNullException()
        {
            var instance = new ConditionStringDesc();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (StringConditionalOperator)null!,
                setter: (x, v) => x.Condition = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ConditionStringDesc.Condition))
                )
            );
        }

        #endregion

        #region IsUseNumberVariable

        /// <summary>
        ///     プロパティ IsUseNumberVariable の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseNumberVariableGetAndSetTest_Success()
        {
            var instance = new ConditionStringDesc();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringDesc.IsUseNumberVariable),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseNumberVariable = v,
                getter: x => x.IsUseNumberVariable,
                expectedNotifyProperties: new[] { nameof(ConditionStringDesc.RightSide) },
                instanceVerifier: new ValueVerifier<ConditionStringDesc>(target =>
                    {
                        // 変数指定の既定値
                        Assert.AreEqual(new IntOrStr(3000000), target.RightSide);
                    }
                ),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     変数指定の状態でプロパティ IsUseNumberVariable を false にすると、右辺が文字列指定の既定値になること。
        /// </summary>
        [Test]
        public static void IsUseNumberVariableGetAndSetTest_Success_ChangeToString()
        {
            var instance = new ConditionStringDesc(new ConditionStringDescSettings { RightSide = 1600030 });
            var setItem = false;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionStringDesc.IsUseNumberVariable),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseNumberVariable = v,
                getter: x => x.IsUseNumberVariable,
                expectedNotifyProperties: new[] { nameof(ConditionStringDesc.RightSide) },
                instanceVerifier: new ValueVerifier<ConditionStringDesc>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(""), target.RightSide);
                    }
                ),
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
            IConditionStringDescSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.LeftSide;
            _ = settings.RightSide;
            _ = settings.Condition;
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
            _ = dto.LeftSide;
            _ = dto.RightSide;
            _ = dto.Condition;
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
                factory: () => new ConditionStringDesc(),
                instanceVerifier: ValueVerifier<ConditionStringDesc>.AreItemEquals(new ConditionStringDescSettings())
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
                factory: () => new ConditionStringDesc(settings),
                instanceVerifier: ValueVerifier<ConditionStringDesc>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IConditionStringDescSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringDesc(settings),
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
        [TestCase(nameof(ConditionStringDescSettings.RightSide))]
        [TestCase(nameof(ConditionStringDescSettings.Condition))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringDesc(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        /// <summary>
        ///     設定DTOの右辺が数値と文字列の両方を持つ値、または値を持たない値の場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [TestCase(true)]
        [TestCase(false)]
        public static void ConstructorTest_SettingsDto_Failure_UnsuitableRightSide(bool isIntAndStr)
        {
            var settings = new ConditionStringDescSettings
            {
                RightSide = isIntAndStr
                    ? new IntOrStr(1600030, "abc")
                    : new IntOrStr(),
            };
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringDesc(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region GetRightSideString

        // TODO: GetRightSideString のテスト

        // メソッド名: GetRightSideStringTest_テスト条件_TrueFalse_パターン

        #endregion

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new ConditionStringDesc(CreateSettingsDto());
            IConditionStringDescSettings right = left;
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
            var left = new ConditionStringDesc(CreateSettingsDto());
            IConditionStringDescSettings right = CreateSettingsDto();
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
            var left = new ConditionStringDesc(CreateSettingsDto());
            IConditionStringDescSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ConditionStringDescSettings.LeftSide))]
        [TestCase(nameof(ConditionStringDescSettings.RightSide))]
        [TestCase(nameof(ConditionStringDescSettings.Condition))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ConditionStringDesc(CreateSettingsDto());
            IConditionStringDescSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var instance = new ConditionStringDesc(CreateSettingsDto());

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
        private static ConditionStringDescSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ConditionStringDescSettings
            {
                LeftSide = replaceProperty != nameof(ConditionStringDescSettings.LeftSide)
                    ? 3000002
                    : 3000003,
                RightSide = (nullProperty == nameof(ConditionStringDescSettings.RightSide), replaceProperty == nameof(ConditionStringDescSettings.RightSide)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "abc",
                    (  false, true ) => "あいうえお",
                    (  true,  _    ) => null!,
                },
                Condition = (nullProperty == nameof(ConditionStringDescSettings.Condition), replaceProperty == nameof(ConditionStringDescSettings.Condition)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => StringConditionalOperator.Exists,
                    (  false, true ) => StringConditionalOperator.StartWith,
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

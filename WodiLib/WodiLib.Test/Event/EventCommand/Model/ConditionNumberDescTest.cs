using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ConditionNumberDescTest : TestFixtureBase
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
            var instance = new ConditionNumberDesc();
            var setItem = 1100008;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionNumberDesc.LeftSide),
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
            var instance = new ConditionNumberDesc();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionNumberDesc.RightSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide = v,
                getter: x => x.RightSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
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
            var instance = new ConditionNumberDesc();
            var setItem = NumberConditionalOperator.Less;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionNumberDesc.Condition),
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
            var instance = new ConditionNumberDesc();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (NumberConditionalOperator)null!,
                setter: (x, v) => x.Condition = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ConditionNumberDesc.Condition))
                )
            );
        }

        #endregion

        #region IsNotReferX

        /// <summary>
        ///     プロパティ IsNotReferX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNotReferXGetAndSetTest_Success()
        {
            var instance = new ConditionNumberDesc();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ConditionNumberDesc.IsNotReferX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNotReferX = v,
                getter: x => x.IsNotReferX,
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
            IConditionNumberDescSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.LeftSide;
            _ = settings.RightSide;
            _ = settings.Condition;
            _ = settings.IsNotReferX;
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
            _ = dto.IsNotReferX;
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
                factory: () => new ConditionNumberDesc(),
                instanceVerifier: ValueVerifier<ConditionNumberDesc>.AreItemEquals(new ConditionNumberDescSettings())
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
                factory: () => new ConditionNumberDesc(settings),
                instanceVerifier: ValueVerifier<ConditionNumberDesc>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IConditionNumberDescSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionNumberDesc(settings),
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
        [TestCase(nameof(ConditionNumberDescSettings.Condition))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionNumberDesc(CreateSettingsDto(nullProperty: nullProperty)),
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

        #region SerializeConditionFlag

        /// <summary>
        ///     メソッド SerializeConditionFlag が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCase(false, 0x00, 0x00)]
        [TestCase(false, 0x02, 0x02)]
        [TestCase(true, 0x00, 0x10)]
        [TestCase(true, 0x02, 0x12)]
        public static void SerializeConditionFlagTest_Success(bool isNotReferX, byte conditionCode, byte expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ConditionNumberDesc(
                    new ConditionNumberDescSettings
                    {
                        IsNotReferX = isNotReferX,
                        Condition = NumberConditionalOperator.FromByte(conditionCode),
                    }
                ),
                execFunc: target => target.SerializeConditionFlag(),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new ConditionNumberDesc(CreateSettingsDto());
            IConditionNumberDescSettings right = left;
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
            var left = new ConditionNumberDesc(CreateSettingsDto());
            IConditionNumberDescSettings right = CreateSettingsDto();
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
            var left = new ConditionNumberDesc(CreateSettingsDto());
            IConditionNumberDescSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ConditionNumberDescSettings.LeftSide))]
        [TestCase(nameof(ConditionNumberDescSettings.RightSide))]
        [TestCase(nameof(ConditionNumberDescSettings.Condition))]
        [TestCase(nameof(ConditionNumberDescSettings.IsNotReferX))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ConditionNumberDesc(CreateSettingsDto());
            IConditionNumberDescSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var instance = new ConditionNumberDesc(CreateSettingsDto());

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
        private static ConditionNumberDescSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ConditionNumberDescSettings
            {
                LeftSide = replaceProperty != nameof(ConditionNumberDescSettings.LeftSide)
                    ? 1100008
                    : 1100004,
                RightSide = replaceProperty != nameof(ConditionNumberDescSettings.RightSide)
                    ? 20
                    : 55,
                Condition = (nullProperty == nameof(ConditionNumberDescSettings.Condition), replaceProperty == nameof(ConditionNumberDescSettings.Condition)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => NumberConditionalOperator.Less,
                    (  false, true ) => NumberConditionalOperator.Below,
                    (  true,  _    ) => null!,
                },
                IsNotReferX = replaceProperty != nameof(ConditionNumberDescSettings.IsNotReferX)
                    ? true
                    : false,
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

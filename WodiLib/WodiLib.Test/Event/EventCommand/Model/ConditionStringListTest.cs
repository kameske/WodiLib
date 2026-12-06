using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ConditionStringListTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Constants

        /// <summary>
        ///     最大容量が意図した値であること。
        /// </summary>
        [Test]
        public static void MaxCapacityTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ConditionStringList.MaxCapacity,
                resultValueVerifier: ValueVerifier.AreEquals(15)
            );
        }

        /// <summary>
        ///     最小容量が意図した値であること。
        /// </summary>
        [Test]
        public static void MinCapacityTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => ConditionStringList.MinCapacity,
                resultValueVerifier: ValueVerifier.AreEquals(1)
            );
        }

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
                factory: () => new ConditionStringList(),
                instanceVerifier: ValueVerifier<ConditionStringList>.AreItemEquals(new ConditionStringListSettings())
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
                factory: () => new ConditionStringList(settings),
                instanceVerifier: ValueVerifier<ConditionStringList>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IConditionStringListSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringList(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nameof(settings))
                )
            );
        }

        /// <summary>
        ///     設定DTOに null 要素が含まれる場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_HasNullItem()
        {
            var settings = CreateSettingsDto(hasNullItem: true);
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringList(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        /// <summary>
        ///     設定DTOの要素数が不足している場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_ItemsSizeUnderCapacity()
        {
            var settings = CreateSettingsDto(itemLength: 1 - 1);
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringList(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        /// <summary>
        ///     設定DTOの要素数が超過している場合、
        ///     ArgumentException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_ItemsSizeOverCapacity()
        {
            var settings = CreateSettingsDto(itemLength: 15 + 1);
            constructorTestHelper.ConstructorFailure(
                factory: () => new ConditionStringList(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        /// <summary>
        ///     メソッド SearchUseNumberVariableForRightSideMax が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void SearchUseNumberVariableForRightSideMaxTest_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ConditionStringList(
                    new ConditionStringListSettings(
                        new List<IConditionStringDescSettings>
                        {
                            new ConditionStringDescSettings(),
                            new ConditionStringDescSettings
                            {
                                RightSide = 3000000,
                            },
                            new ConditionStringDescSettings(),
                        }
                    )
                ),
                execFunc: target => target.SearchUseNumberVariableForRightSideMax(),
                resultValueVerifier: ValueVerifier.AreEquals(2)
            );
        }

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new ConditionStringList(CreateSettingsDto());
            IConditionStringListSettings right = left;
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
            var left = new ConditionStringList(CreateSettingsDto());
            IConditionStringListSettings right = CreateSettingsDto();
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
            var left = new ConditionStringList(CreateSettingsDto());
            IConditionStringListSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     null 要素を持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_False_NullItem()
        {
            var left = new ConditionStringList(CreateSettingsDto());
            IConditionStringListSettings right = CreateSettingsDto(hasNullItem: true);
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
            var instance = new ConditionStringList(CreateSettingsDto());

            deepCloneTestHelper.DeepClone(
                instance,
                resultValueVerifier: null
            );
        }

        #endregion

        #endregion

        #endregion

        #endregion

        #region SettingsDto

        #region Constructor

        /// <summary>
        ///     引数なしコンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void SettingsDtoConstructorTest_Success_NoParam()
        {
            constructorTestHelper.ConstructorSuccess(
                () => new ConditionStringListSettings(),
                instanceVerifier: new ValueVerifier<ConditionStringListSettings>(instance =>
                    {
                        // 要素数が最小であること
                        Assert.AreEqual(ConditionStringList.MinCapacity, instance.Settings.Count);
                    }
                )
            );
        }

        #endregion

        #endregion

        #region テスト用Settings作成

        /// <summary>
        ///     設定DTO作成
        /// </summary>
        /// <param name="itemLength">
        ///     Items に詰める要素数。
        /// </param>
        /// <param name="hasDiffItem">
        ///     Items に通常と異なる要素をもたせるかどうか<br/>
        ///     0番目の要素を置き換える
        /// </param>
        /// <param name="hasNullItem">
        ///     Items に null 要素をもたせるかどうか<br/>
        ///     0番目の要素を null にする
        /// </param>
        /// <returns></returns>
        private static ConditionStringListSettings CreateSettingsDto(
            int itemLength = 2,
            bool hasDiffItem = false,
            bool hasNullItem = false
        )
        {
            return new ConditionStringListSettings(
                itemLength.Iterate(i => CreateSettingsItem(i, hasDiffItem, hasNullItem)).ToArray()
            );
        }

        /// <summary>
        ///     設定DTOの要素作成
        /// </summary>
        /// <param name="index">要素番号</param>
        /// <param name="requestDiffItem">
        ///     Items に通常と異なる要素をもたせるかどうか<br/>
        ///     0番目の要素を置き換える
        /// </param>
        /// <param name="requestNullItem">
        ///     Items に null 要素をもたせるかどうか<br/>
        ///     0番目の要素を null にする
        /// </param>
        /// <returns></returns>
        private static IConditionStringDescSettings CreateSettingsItem(
            int index,
            bool requestDiffItem,
            bool requestNullItem
        )
        {
            if (index == 0 && requestDiffItem)
            {
                return new ConditionStringDescSettings
                {
                    LeftSide = 1600007,
                };
            }

            if (index == 0 && requestNullItem)
            {
                return null!;
            }

            return new ConditionStringDescSettings
            {
                RightSide = 10000 + index,
            };
        }

        #endregion
    }
}

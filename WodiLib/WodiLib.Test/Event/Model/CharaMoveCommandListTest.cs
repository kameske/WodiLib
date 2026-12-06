using System;
using System.Linq;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class CharaMoveCommandListTest : TestFixtureBase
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
                execFunc: () => CharaMoveCommandList.MaxCapacity,
                resultValueVerifier: ValueVerifier.AreEquals(int.MaxValue)
            );
        }

        /// <summary>
        ///     最小容量が意図した値であること。
        /// </summary>
        [Test]
        public static void MinCapacityTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CharaMoveCommandList.MinCapacity,
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region Properties

        #region internal

        #region Owner

        /// <summary>
        ///     プロパティ Owner の取得・編集に成功すること。
        /// </summary>
        /// <remarks>
        ///     Owner は設定DTO・ItemEquals の対象外である internal なプラミングプロパティで、
        ///     変更通知を行わない。セット時は保持下の各要素（AddValue/AssignValue）の Owner にも伝播する。
        /// </remarks>
        [Test]
        public static void OwnerGetAndSetTest_Success()
        {
            var instance = new CharaMoveCommandList(CreateSettingsDto());
            var setItem = TargetAddressOwner.MapEvent;

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = setItem,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CharaMoveCommandList>(target =>
                    {
                        Assert.AreEqual(setItem, target.Owner);
                        // 保持下の要素にも伝播していること
                        Assert.IsTrue(target[0].TryCastAddValue(out var element));
                        Assert.AreEqual(setItem, element!.Owner);
                    }
                )
            );
        }

        /// <summary>
        ///     Owner に null をセットしても例外が発生せず、保持下の要素の Owner にも伝播すること。
        /// </summary>
        [Test]
        public static void OwnerSetTest_Null_Success()
        {
            var instance = new CharaMoveCommandList(CreateSettingsDto())
            {
                Owner = TargetAddressOwner.MapEvent,
            };

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = null,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CharaMoveCommandList>(target =>
                    {
                        Assert.AreEqual(null, target.Owner);
                        Assert.IsTrue(target[0].TryCastAddValue(out var element));
                        Assert.AreEqual(null, element!.Owner);
                    }
                )
            );
        }

        #endregion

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
                factory: () => new CharaMoveCommandList(),
                instanceVerifier: ValueVerifier<CharaMoveCommandList>.AreItemEquals(new CharaMoveCommandListSettings())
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
                factory: () => new CharaMoveCommandList(settings),
                instanceVerifier: ValueVerifier<CharaMoveCommandList>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ICharaMoveCommandListSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharaMoveCommandList(settings),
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
                factory: () => new CharaMoveCommandList(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNullInList("settings.Settings")
                )
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new CharaMoveCommandList(CreateSettingsDto());
            ICharaMoveCommandListSettings right = left;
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
            var left = new CharaMoveCommandList(CreateSettingsDto());
            ICharaMoveCommandListSettings right = CreateSettingsDto();
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと同じ値を持つ別のリストと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_EqualityList()
        {
            var left = new CharaMoveCommandList(CreateSettingsDto());
            ICharaMoveCommandListSettings right = new CharaMoveCommandList(CreateSettingsDto());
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
            var left = new CharaMoveCommandList(CreateSettingsDto());
            ICharaMoveCommandListSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     異なる値を持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_False_DifferItem()
        {
            var left = new CharaMoveCommandList(CreateSettingsDto());
            ICharaMoveCommandListSettings right = CreateSettingsDto(hasDiffItem: true);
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
            var left = new CharaMoveCommandList(CreateSettingsDto());
            ICharaMoveCommandListSettings right = CreateSettingsDto(hasNullItem: true);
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
            var instance = new CharaMoveCommandList(CreateSettingsDto());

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
                () => new CharaMoveCommandListSettings(),
                instanceVerifier: new ValueVerifier<CharaMoveCommandListSettings>(instance =>
                    {
                        // 要素数が最小であること
                        Assert.AreEqual(CharaMoveCommandList.MinCapacity, instance.Settings.Count);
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
        private static CharaMoveCommandListSettings CreateSettingsDto(
            int itemLength = 3,
            bool hasDiffItem = false,
            bool hasNullItem = false
        )
        {
            return new CharaMoveCommandListSettings(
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
        private static ICharaMoveCommandSettings CreateSettingsItem(
            int index,
            bool requestDiffItem,
            bool requestNullItem
        )
        {
            if (index == 0 && requestDiffItem)
            {
                return new AddValueSettings { Value = new CharaMoveCommandValue(index + 10000) };
            }

            if (index == 0 && requestNullItem)
            {
                return null!;
            }

            return new AddValueSettings { Value = new CharaMoveCommandValue(index) };
        }

        #endregion
    }
}

using System;
using System.Linq;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class EventCommandListTest : TestFixtureBase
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
                execFunc: () => EventCommandList.MaxCapacity,
                resultValueVerifier: ValueVerifier.AreEquals(999999)
            );
        }

        /// <summary>
        ///     最小容量が意図した値であること。
        /// </summary>
        [Test]
        public static void MinCapacityTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => EventCommandList.MinCapacity,
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region Properties

        #region MutableClass

        #region internal

        #region Owner

        /// <summary>
        ///     プロパティ Owner の取得・編集に成功すること。
        ///     Owner は上位から伝播される内部の情報のため、変更通知は行わない。
        /// </summary>
        [Test]
        public static void OwnerGetAndSetTest_Success()
        {
            var instance = new EventCommandList();
            var setItem = TargetAddressOwner.CommonEvent;

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = setItem,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<EventCommandList>(target =>
                    {
                        Assert.AreEqual(setItem, target.Owner);
                    }
                )
            );
        }

        /// <summary>
        ///     Owner に null をセットしても例外が発生しないこと。
        /// </summary>
        [Test]
        public static void OwnerSetTest_Null_Success()
        {
            var instance = new EventCommandList { Owner = TargetAddressOwner.CommonEvent };

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = null,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<EventCommandList>(target => { Assert.AreEqual(null, target.Owner); }
                )
            );
        }

        #endregion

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
                factory: () => new EventCommandList(),
                instanceVerifier: ValueVerifier<EventCommandList>.AreItemEquals(new EventCommandListSettings())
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
                factory: () => new EventCommandList(settings),
                instanceVerifier: ValueVerifier<EventCommandList>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IEventCommandListSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new EventCommandList(settings),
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
                factory: () => new EventCommandList(settings),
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
            var settings = CreateSettingsDto(itemLength: 999999 + 1);
            constructorTestHelper.ConstructorFailure(
                factory: () => new EventCommandList(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        /// <summary>
        ///     設定DTOの要素数が超過している場合、
        ///     要素（イベントコマンド）を作る前に ArgumentException が発生すること。
        /// </summary>
        /// <remarks>
        ///     以前は全要素を作ってから要素数を検証していたため、
        ///     イベントコマンド 100 万個分（数 GB）のメモリを確保してから例外になっていた。
        ///     確保したメモリ量で、要素を作っていないことを確かめる。
        /// </remarks>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_ItemsSizeOverCapacity_DoesNotBuildItems()
        {
            // 同じ設定DTOを並べて、テスト自体のメモリ使用量を抑える
            var settings = new EventCommandListSettings(
                Enumerable.Repeat<IEventCommandSettings>(new BlankSettings(), EventCommandList.MaxCapacity + 1)
                    .ToArray()
            );

            var allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
            Assert.Throws<ArgumentException>(() => _ = new EventCommandList(settings));
            var allocated = GC.GetAllocatedBytesForCurrentThread() - allocatedBefore;

            // イベントコマンド 1 個で数 KB 確保するため、1 MB 未満なら要素を作っていない
            Assert.Less(allocated, 1024 * 1024, $"確保したメモリ：{allocated} バイト");
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region Validate

        /// <summary>
        ///     メソッド Validate が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void ValidateTest_Success_LastIsBlank()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new EventCommandList(
                    new EventCommandListSettings(
                        new IEventCommandSettings[]
                        {
                            new EventCommandSettings(new MessageSettings()),
                            new EventCommandSettings(new BlankSettings()),
                        }
                    )
                ),
                execFunc: target => target.Validate(),
                resultValueVerifier: ValueVerifier.AreEquals(true)
            );
        }

        /// <summary>
        ///     最後のコマンドが Blank ではない場合、
        ///     メソッド Validate が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void ValidateTest_Success_LastIsNotBlank()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new EventCommandList(
                    new EventCommandListSettings(
                        new IEventCommandSettings[]
                        {
                            new EventCommandSettings(new MessageSettings()),
                            new EventCommandSettings(new ClearDebugTextSettings()),
                        }
                    )
                ),
                execFunc: target => target.Validate(),
                resultValueVerifier: ValueVerifier.AreEquals(false)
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
            var left = new EventCommandList(CreateSettingsDto());
            IEventCommandListSettings right = left;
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
            var left = new EventCommandList(CreateSettingsDto());
            IEventCommandListSettings right = CreateSettingsDto();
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
            var left = new EventCommandList(CreateSettingsDto());
            IEventCommandListSettings? right = null;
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
            var left = new EventCommandList(CreateSettingsDto());
            IEventCommandListSettings right = CreateSettingsDto(hasNullItem: true);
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
            var instance = new EventCommandList(CreateSettingsDto());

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
                () => new EventCommandListSettings(),
                instanceVerifier: new ValueVerifier<EventCommandListSettings>(instance =>
                    {
                        // 要素数が最小であること
                        Assert.AreEqual(EventCommandList.MinCapacity, instance.Settings.Count);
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
        private static EventCommandListSettings CreateSettingsDto(
            int itemLength = 1,
            bool hasDiffItem = false,
            bool hasNullItem = false
        )
        {
            return new EventCommandListSettings(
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
        private static IEventCommandSettings CreateSettingsItem(
            int index,
            bool requestDiffItem,
            bool requestNullItem
        )
        {
            if (index == 0 && requestDiffItem)
            {
                return new MessageSettings();
            }

            if (index == 0 && requestNullItem)
            {
                return null!;
            }

            return new BlankSettings
            {
                Indent = index % 100,
            };
        }

        #endregion
    }
}

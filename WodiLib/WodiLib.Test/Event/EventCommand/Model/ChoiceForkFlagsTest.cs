using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ChoiceForkFlagsTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsStopForce

        /// <summary>
        ///     プロパティ IsStopForce の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsStopForceGetAndSetTest_Success()
        {
            var instance = new ChoiceForkFlags();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceForkFlags.IsStopForce),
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
            var instance = new ChoiceForkFlags();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceForkFlags.IsForkLeftKey),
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
            var instance = new ChoiceForkFlags();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChoiceForkFlags.IsForkRightKey),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsForkRightKey = v,
                getter: x => x.IsForkRightKey,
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
            IChoiceForkFlagsSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsStopForce;
            _ = settings.IsForkLeftKey;
            _ = settings.IsForkRightKey;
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
            _ = dto.IsStopForce;
            _ = dto.IsForkLeftKey;
            _ = dto.IsForkRightKey;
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
                factory: () => new ChoiceForkFlags(),
                instanceVerifier: ValueVerifier<ChoiceForkFlags>.AreItemEquals(new ChoiceForkFlagsSettings())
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
                factory: () => new ChoiceForkFlags(settings),
                instanceVerifier: ValueVerifier<ChoiceForkFlags>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IChoiceForkFlagsSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChoiceForkFlags(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nameof(settings))
                )
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region Reset

        /// <summary>
        ///     処理が正常に終了すること
        /// </summary>
        [Test]
        public static void ResetTest_Success()
        {
            impureActionTestHelper.ImpureActionSuccess(
                instance: new ChoiceForkFlags(
                    new ChoiceForkFlagsSettings
                    {
                        IsStopForce = true,
                        IsForkLeftKey = false,
                        IsForkRightKey = true,
                    }
                ),
                execAction: target => target.Reset(
                    new ChoiceForkFlagsSettings
                    {
                        IsStopForce = false,
                        IsForkLeftKey = true,
                        IsForkRightKey = false,
                    }
                ),
                expectedNotifyProperties: new[]
                {
                    nameof(ChoiceForkFlags.IsStopForce),
                    nameof(ChoiceForkFlags.IsForkLeftKey),
                    nameof(ChoiceForkFlags.IsForkRightKey),
                },
                instanceVerifier: new ValueVerifier<ChoiceForkFlags>(target =>
                    {
                        Assert.AreEqual(false, target.IsStopForce);
                        Assert.AreEqual(true, target.IsForkLeftKey);
                        Assert.AreEqual(false, target.IsForkRightKey);
                    }
                )
            );
        }

        /// <summary>
        ///     settings が null のとき、
        ///     ArgumentNullException が発生すること
        /// </summary>
        [Test]
        public static void ResetTest_Failure_XXX()
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ChoiceForkFlags(),
                execAction: target => target.Reset(null!),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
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
            var left = new ChoiceForkFlags(CreateSettingsDto());
            IChoiceForkFlagsSettings right = left;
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
            var left = new ChoiceForkFlags(CreateSettingsDto());
            IChoiceForkFlagsSettings right = CreateSettingsDto();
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
            var left = new ChoiceForkFlags(CreateSettingsDto());
            IChoiceForkFlagsSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ChoiceForkFlagsSettings.IsStopForce))]
        [TestCase(nameof(ChoiceForkFlagsSettings.IsForkLeftKey))]
        [TestCase(nameof(ChoiceForkFlagsSettings.IsForkRightKey))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ChoiceForkFlags(CreateSettingsDto());
            IChoiceForkFlagsSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var instance = new ChoiceForkFlags(CreateSettingsDto());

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
        /// <param name="replaceProperty">
        ///     この引数で指定したプロパティは、指定しなかった場合とは違う値を設定する。
        /// </param>
        /// <returns></returns>
        private static ChoiceForkFlagsSettings CreateSettingsDto(
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ChoiceForkFlagsSettings
            {
                IsStopForce = replaceProperty != nameof(ChoiceForkFlagsSettings.IsStopForce)
                    ? true
                    : false,
                IsForkLeftKey = replaceProperty != nameof(ChoiceForkFlagsSettings.IsForkLeftKey)
                    ? true
                    : false,
                IsForkRightKey = replaceProperty != nameof(ChoiceForkFlagsSettings.IsForkRightKey)
                    ? true
                    : false,
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

using System;
using System.Collections.Generic;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ControlStandardKeySetTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region Ok

        /// <summary>
        ///     プロパティ Ok の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void OkGetAndSetTest_Success()
        {
            var instance = new ControlStandardKeySet();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ControlStandardKeySet.Ok),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Ok = v,
                getter: x => x.Ok,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Cancel

        /// <summary>
        ///     プロパティ Cancel の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CancelGetAndSetTest_Success()
        {
            var instance = new ControlStandardKeySet();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ControlStandardKeySet.Cancel),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Cancel = v,
                getter: x => x.Cancel,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Sub

        /// <summary>
        ///     プロパティ Sub の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SubGetAndSetTest_Success()
        {
            var instance = new ControlStandardKeySet();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ControlStandardKeySet.Sub),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Sub = v,
                getter: x => x.Sub,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Down

        /// <summary>
        ///     プロパティ Down の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DownGetAndSetTest_Success()
        {
            var instance = new ControlStandardKeySet();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ControlStandardKeySet.Down),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Down = v,
                getter: x => x.Down,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Left

        /// <summary>
        ///     プロパティ Left の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LeftGetAndSetTest_Success()
        {
            var instance = new ControlStandardKeySet();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ControlStandardKeySet.Left),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Left = v,
                getter: x => x.Left,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Right

        /// <summary>
        ///     プロパティ Right の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightGetAndSetTest_Success()
        {
            var instance = new ControlStandardKeySet();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ControlStandardKeySet.Right),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Right = v,
                getter: x => x.Right,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Up

        /// <summary>
        ///     プロパティ Up の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void UpGetAndSetTest_Success()
        {
            var instance = new ControlStandardKeySet();
            const bool setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ControlStandardKeySet.Up),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Up = v,
                getter: x => x.Up,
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
            IControlStandardKeySetSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.Ok;
            _ = settings.Cancel;
            _ = settings.Sub;
            _ = settings.Down;
            _ = settings.Left;
            _ = settings.Right;
            _ = settings.Up;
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
            _ = dto.Ok;
            _ = dto.Cancel;
            _ = dto.Sub;
            _ = dto.Down;
            _ = dto.Left;
            _ = dto.Right;
            _ = dto.Up;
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
                factory: () => new ControlStandardKeySet(),
                instanceVerifier: ValueVerifier<ControlStandardKeySet>.AreItemEquals(
                    new ControlStandardKeySetSettings()
                )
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
                factory: () => new ControlStandardKeySet(settings),
                instanceVerifier: ValueVerifier<ControlStandardKeySet>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IControlStandardKeySetSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ControlStandardKeySet(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion

        #region FromByte

        /// <summary>
        ///     コンストラクタが正常に終了すること
        /// </summary>
        [TestCase((byte)0x00, false, false, false, false, false, false, false)]
        [TestCase((byte)0x01, true, false, false, false, false, false, false)]
        [TestCase((byte)0x02, false, true, false, false, false, false, false)]
        [TestCase((byte)0x04, false, false, true, false, false, false, false)]
        [TestCase((byte)0x10, false, false, false, true, false, false, false)]
        [TestCase((byte)0x20, false, false, false, false, true, false, false)]
        [TestCase((byte)0x40, false, false, false, false, false, true, false)]
        [TestCase((byte)0x80, false, false, false, false, false, false, true)]
        public static void ConstructorTest_FromByte_Success(
            byte src,
            bool expectedOk,
            bool expectedCancel,
            bool expectedSub,
            bool expectedDown,
            bool expectedLeft,
            bool expectedRight,
            bool expectedUp
        )
        {
            constructorTestHelper.ConstructorSuccess(
                factory: () => new ControlStandardKeySet(src),
                instanceVerifier: new ValueVerifier<ControlStandardKeySet>(instance =>
                    {
                        Assert.AreEqual(expectedOk, instance.Ok);
                        Assert.AreEqual(expectedCancel, instance.Cancel);
                        Assert.AreEqual(expectedSub, instance.Sub);
                        Assert.AreEqual(expectedDown, instance.Down);
                        Assert.AreEqual(expectedLeft, instance.Left);
                        Assert.AreEqual(expectedRight, instance.Right);
                        Assert.AreEqual(expectedUp, instance.Up);
                    }
                )
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region Reset

        #region SettingsDto

        /// <summary>
        ///     処理が正常に終了すること
        /// </summary>
        [Test]
        public static void ResetTest_SettingsDto_Success()
        {
            var settings = new ControlStandardKeySetSettings
            {
                Ok = true,
                Cancel = true,
                Sub = true,
                Down = false,
                Left = true,
                Right = false,
                Up = true,
            };

            impureActionTestHelper.ImpureActionSuccess(
                // 全キー false の状態から Reset する（true になるキーのみ変更通知される）
                instance: new ControlStandardKeySet(),
                execAction: target => target.Reset(settings),
                expectedNotifyProperties: new[]
                {
                    nameof(ControlStandardKeySet.Ok),
                    nameof(ControlStandardKeySet.Cancel),
                    nameof(ControlStandardKeySet.Sub),
                    nameof(ControlStandardKeySet.Left),
                    nameof(ControlStandardKeySet.Up),
                },
                instanceVerifier: new ValueVerifier<ControlStandardKeySet>(instance =>
                    {
                        Assert.AreEqual(settings.Ok, instance.Ok);
                        Assert.AreEqual(settings.Cancel, instance.Cancel);
                        Assert.AreEqual(settings.Sub, instance.Sub);
                        Assert.AreEqual(settings.Down, instance.Down);
                        Assert.AreEqual(settings.Left, instance.Left);
                        Assert.AreEqual(settings.Right, instance.Right);
                        Assert.AreEqual(settings.Up, instance.Up);
                    }
                )
            );
        }

        /// <summary>
        ///     引数 src が null のとき、
        ///     ArgumentNullException が発生すること
        /// </summary>
        [Test]
        public static void ResetTest_SettingsDto_Failure_NullArgs()
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ControlStandardKeySet(),
                execAction: target => target.Reset(null!),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion

        #region Byte

        /// <summary>
        ///     処理が正常に終了すること
        /// </summary>
        [TestCase((byte)0x00, false, false, false, false, false, false, false)]
        [TestCase((byte)0x01, true, false, false, false, false, false, false)]
        [TestCase((byte)0x02, false, true, false, false, false, false, false)]
        [TestCase((byte)0x04, false, false, true, false, false, false, false)]
        [TestCase((byte)0x10, false, false, false, true, false, false, false)]
        [TestCase((byte)0x20, false, false, false, false, true, false, false)]
        [TestCase((byte)0x40, false, false, false, false, false, true, false)]
        [TestCase((byte)0x80, false, false, false, false, false, false, true)]
        public static void ResetTest_Byte_Success(
            byte src,
            bool expectedOk,
            bool expectedCancel,
            bool expectedSub,
            bool expectedDown,
            bool expectedLeft,
            bool expectedRight,
            bool expectedUp
        )
        {
            impureActionTestHelper.ImpureActionSuccess(
                // 全キー false の状態から Reset する（true になるキーのみ変更通知される）
                instance: new ControlStandardKeySet(),
                execAction: target => target.Reset(src),
                expectedNotifyProperties: GetExpectedNotifyProperties(
                    expectedOk,
                    expectedCancel,
                    expectedSub,
                    expectedDown,
                    expectedLeft,
                    expectedRight,
                    expectedUp
                ),
                instanceVerifier: new ValueVerifier<ControlStandardKeySet>(instance =>
                    {
                        Assert.AreEqual(expectedOk, instance.Ok);
                        Assert.AreEqual(expectedCancel, instance.Cancel);
                        Assert.AreEqual(expectedSub, instance.Sub);
                        Assert.AreEqual(expectedDown, instance.Down);
                        Assert.AreEqual(expectedLeft, instance.Left);
                        Assert.AreEqual(expectedRight, instance.Right);
                        Assert.AreEqual(expectedUp, instance.Up);
                    }
                )
            );
        }

        private static IEnumerable<string> GetExpectedNotifyProperties(
            bool expectedOk,
            bool expectedCancel,
            bool expectedSub,
            bool expectedDown,
            bool expectedLeft,
            bool expectedRight,
            bool expectedUp
        )
        {
            if (expectedOk)
            {
                yield return nameof(ControlStandardKeySet.Ok);
            }

            if (expectedCancel)
            {
                yield return nameof(ControlStandardKeySet.Cancel);
            }

            if (expectedSub)
            {
                yield return nameof(ControlStandardKeySet.Sub);
            }

            if (expectedDown)
            {
                yield return nameof(ControlStandardKeySet.Down);
            }

            if (expectedLeft)
            {
                yield return nameof(ControlStandardKeySet.Left);
            }

            if (expectedRight)
            {
                yield return nameof(ControlStandardKeySet.Right);
            }

            if (expectedUp)
            {
                yield return nameof(ControlStandardKeySet.Up);
            }
        }

        #endregion

        #endregion

        #region Serialize

        /// <summary>
        ///     メソッド Serialize が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCase(false, false, false, false, false, false, false, (byte)0x00)]
        [TestCase(true, false, false, false, false, false, false, (byte)0x01)]
        [TestCase(false, true, false, false, false, false, false, (byte)0x02)]
        [TestCase(false, false, true, false, false, false, false, (byte)0x04)]
        [TestCase(false, false, false, true, false, false, false, (byte)0x10)]
        [TestCase(false, false, false, false, true, false, false, (byte)0x20)]
        [TestCase(false, false, false, false, false, true, false, (byte)0x40)]
        [TestCase(false, false, false, false, false, false, true, (byte)0x80)]
        public static void SerializeTest_Success(
            bool ok,
            bool cancel,
            bool sub,
            bool down,
            bool left,
            bool right,
            bool up,
            byte expected
        )
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ControlStandardKeySet(
                    new ControlStandardKeySetSettings
                    {
                        Ok = ok,
                        Cancel = cancel,
                        Sub = sub,
                        Down = down,
                        Left = left,
                        Right = right,
                        Up = up,
                    }
                ),
                execFunc: target => target.Serialize(),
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
            var left = new ControlStandardKeySet(CreateSettingsDto());
            IControlStandardKeySetSettings right = left;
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
            var left = new ControlStandardKeySet(CreateSettingsDto());
            IControlStandardKeySetSettings right = CreateSettingsDto();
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
            var left = new ControlStandardKeySet(CreateSettingsDto());
            IControlStandardKeySetSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ControlStandardKeySetSettings.Ok))]
        [TestCase(nameof(ControlStandardKeySetSettings.Cancel))]
        [TestCase(nameof(ControlStandardKeySetSettings.Sub))]
        [TestCase(nameof(ControlStandardKeySetSettings.Down))]
        [TestCase(nameof(ControlStandardKeySetSettings.Left))]
        [TestCase(nameof(ControlStandardKeySetSettings.Right))]
        [TestCase(nameof(ControlStandardKeySetSettings.Up))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ControlStandardKeySet(CreateSettingsDto());
            IControlStandardKeySetSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var instance = new ControlStandardKeySet(CreateSettingsDto());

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
        private static ControlStandardKeySetSettings CreateSettingsDto(
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ControlStandardKeySetSettings
            {
                Ok = replaceProperty != nameof(ControlStandardKeySetSettings.Ok),
                Cancel = replaceProperty != nameof(ControlStandardKeySetSettings.Cancel),
                Sub = replaceProperty != nameof(ControlStandardKeySetSettings.Sub),
                Down = replaceProperty != nameof(ControlStandardKeySetSettings.Down),
                Left = replaceProperty != nameof(ControlStandardKeySetSettings.Left),
                Right = replaceProperty != nameof(ControlStandardKeySetSettings.Right),
                Up = replaceProperty != nameof(ControlStandardKeySetSettings.Up),
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

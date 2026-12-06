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
    public class CommonEventStrArgListTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Constants

        /// <summary>
        ///     容量が意図した値であること。
        /// </summary>
        [Test]
        public static void CapacityTest()
        {
            staticFunctionTestHelper.StaticFuncSuccess(
                execFunc: () => CommonEventStrArgList.Capacity,
                resultValueVerifier: ValueVerifier.AreEquals(5)
            );
        }

        #endregion

        #region Properties

        #region MutableClass

        #region public

        #region NumberVariableReferenceFlagArg1～4

        /// <summary>
        ///     文字列引数1～4の種別が [数値, 文字列, 文字列, 数値] のインスタンスを生成する。
        /// </summary>
        private static CommonEventStrArgList CreateFlagTestInstance()
            => new(
                new CommonEventStrArgListSettings(
                    new List<IntOrStr>
                    {
                        new(1),
                        new("2"),
                        new("3"),
                        new(4),
                        new(5),
                    }
                )
            );

        private static readonly string[] FlagPropertyNames =
        {
            nameof(CommonEventStrArgList.NumberVariableReferenceFlagArg1),
            nameof(CommonEventStrArgList.NumberVariableReferenceFlagArg2),
            nameof(CommonEventStrArgList.NumberVariableReferenceFlagArg3),
            nameof(CommonEventStrArgList.NumberVariableReferenceFlagArg4),
        };

        private static bool GetFlag(CommonEventStrArgList target, int index)
            => index switch
            {
                0 => target.NumberVariableReferenceFlagArg1,
                1 => target.NumberVariableReferenceFlagArg2,
                2 => target.NumberVariableReferenceFlagArg3,
                3 => target.NumberVariableReferenceFlagArg4,
                _ => throw new ArgumentOutOfRangeException(nameof(index)),
            };

        private static void SetFlag(CommonEventStrArgList target, int index, bool value)
        {
            switch (index)
            {
                case 0:
                    target.NumberVariableReferenceFlagArg1 = value;
                    return;
                case 1:
                    target.NumberVariableReferenceFlagArg2 = value;
                    return;
                case 2:
                    target.NumberVariableReferenceFlagArg3 = value;
                    return;
                case 3:
                    target.NumberVariableReferenceFlagArg4 = value;
                    return;
                default:
                    throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        /// <summary>
        ///     数値変数参照フラグの値が、対応する文字列引数の種別（数値なら true）と一致すること。
        /// </summary>
        [TestCase(0, true)]
        [TestCase(1, false)]
        [TestCase(2, false)]
        [TestCase(3, true)]
        public static void NumberVariableReferenceFlagGetTest_Success(int index, bool expected)
        {
            var instance = CreateFlagTestInstance();
            Assert.AreEqual(expected, GetFlag(instance, index));
        }

        /// <summary>
        ///     数値変数参照フラグを変更した場合、対応する文字列引数が変更後の種別の既定値
        ///     （数値：3000000、文字列：空文字）になり、要素とフラグの変更が通知されること。
        /// </summary>
        [TestCase(0, false)]
        [TestCase(1, true)]
        [TestCase(2, true)]
        [TestCase(3, false)]
        public static void NumberVariableReferenceFlagSetTest_Success_Changed(int index, bool setItem)
        {
            var instance = CreateFlagTestInstance();
            var before = instance.ToArray();

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => SetFlag(target, index, setItem),
                expectedNotifyProperties: new[]
                {
                    "Item[]",
                    FlagPropertyNames[index],
                },
                instanceVerifier: new ValueVerifier<CommonEventStrArgList>(target =>
                    {
                        Assert.AreEqual(setItem, GetFlag(target, index));
                        Assert.AreEqual(
                            setItem
                                ? new IntOrStr(3000000)
                                : new IntOrStr(""),
                            target[index]
                        );
                        for (var i = 0; i < before.Length; i++)
                        {
                            if (i == index) continue;
                            Assert.AreEqual(before[i], target[i]);
                        }
                    }
                )
            );
        }

        /// <summary>
        ///     数値変数参照フラグに現在と同じ値を設定した場合、文字列引数は変更されず、変更通知も行われないこと。
        /// </summary>
        [TestCase(0, true)]
        [TestCase(1, false)]
        [TestCase(2, false)]
        [TestCase(3, true)]
        public static void NumberVariableReferenceFlagSetTest_Success_NotChanged(int index, bool setItem)
        {
            var instance = CreateFlagTestInstance();
            var before = instance.ToArray();

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => SetFlag(target, index, setItem),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CommonEventStrArgList>(target =>
                    {
                        CollectionAssert.AreEqual(before, target.ToArray());
                    }
                )
            );
        }

        /// <summary>
        ///     文字列引数に種別の異なる値を設定した場合、対応する数値変数参照フラグも変化し、変更が通知されること。
        /// </summary>
        [TestCase(0, "文字列")]
        [TestCase(1, 1100000)]
        public static void NumberVariableReferenceFlagTest_Success_ChangedByItem(int index, object setValue)
        {
            var instance = CreateFlagTestInstance();
            var setItem = setValue is int intValue
                ? new IntOrStr(intValue)
                : new IntOrStr((string)setValue);

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target[index] = setItem,
                expectedNotifyProperties: new[]
                {
                    "Item[]",
                    FlagPropertyNames[index],
                },
                instanceVerifier: new ValueVerifier<CommonEventStrArgList>(target =>
                    {
                        Assert.AreEqual(setItem, target[index]);
                        Assert.AreEqual(setItem.HasInt, GetFlag(target, index));
                    }
                )
            );
        }

        #endregion

        #endregion

        #endregion

        #region SettingsInterface

        // /// <summary>
        // ///     設定DTOインタフェースに意図したプロパティがすべて定義されていること。
        // /// </summary>
        // [Test]
        // public static void SettingInterfacePropertyTest()
        // {
        //     ICommonEventStrArgListSettings settings = CreateSettingsDto();
        //
        //     // 以下、ビルドエラーが発生しないこと
        //     Assert.Pass();
        // }

        #endregion

        #region SettingsDto

        // /// <summary>
        // ///     設定DTOに意図したプロパティがすべて実装されていること。
        // /// </summary>
        // [Test]
        // public static void SettingsDtoPropertyTest()
        // {
        //     var dto = CreateSettingsDto();
        //
        //     // 以下、ビルドエラーが発生しないこと
        //     Assert.Pass();
        // }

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
                factory: () => new CommonEventStrArgList(),
                instanceVerifier: ValueVerifier<CommonEventStrArgList>.AreItemEquals(
                    new CommonEventStrArgListSettings()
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
            settings.Settings[1] = new IntOrStr("2");
            settings.Settings[2] = new IntOrStr("3");
            constructorTestHelper.ConstructorSuccess(
                factory: () => new CommonEventStrArgList(settings),
                instanceVerifier: new ValueVerifier<CommonEventStrArgList>(target =>
                    {
                        Assert.IsTrue(target.ItemEquals(settings));
                        Assert.AreEqual(true, target.NumberVariableReferenceFlagArg1);
                        Assert.AreEqual(false, target.NumberVariableReferenceFlagArg2);
                        Assert.AreEqual(false, target.NumberVariableReferenceFlagArg3);
                        Assert.AreEqual(true, target.NumberVariableReferenceFlagArg4);
                        Assert.AreEqual(new IntOrStr(0), target[0]);
                        Assert.AreEqual(new IntOrStr("2"), target[1]);
                        Assert.AreEqual(new IntOrStr("3"), target[2]);
                        Assert.AreEqual(new IntOrStr(3), target[3]);
                        Assert.AreEqual(new IntOrStr(4), target[4]);
                    }
                )
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ICommonEventStrArgListSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new CommonEventStrArgList(settings),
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
                factory: () => new CommonEventStrArgList(settings),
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
            var settings = CreateSettingsDto(itemLength: 5 - 1);
            constructorTestHelper.ConstructorFailure(
                factory: () => new CommonEventStrArgList(settings),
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
            var settings = CreateSettingsDto(itemLength: 5 + 1);
            constructorTestHelper.ConstructorFailure(
                factory: () => new CommonEventStrArgList(settings),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentException))
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region HasStringParam

        /// <summary>
        ///     メソッド HasStringParam が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCase(0, true)]
        [TestCase(4, false)]
        public static void HasStringParamTest_Success(int index, bool expected)
        {
            var instance = new CommonEventStrArgList(
                new CommonEventStrArgListSettings(
                    new IntOrStr[]
                    {
                        new("1100000"),
                        new("1100001"),
                        new(1100002),
                        new(1100003),
                        new(1100004),
                    }
                )
            );
            pureFunctionTestHelper.PureFuncSuccess(
                instance,
                execFunc: target => target.HasStringParam(index),
                resultValueVerifier: ValueVerifier<bool>.AreEquals(expected)
            );
        }

        /// <summary>
        ///     index が指定範囲外とき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(5)]
        public static void HasStringParamTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new CommonEventStrArgList(CreateSettingsDto()),
                execFunc: target => target.HasStringParam(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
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
            var left = new CommonEventStrArgList(CreateSettingsDto());
            ICommonEventStrArgListSettings right = left;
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
            var left = new CommonEventStrArgList(CreateSettingsDto());
            ICommonEventStrArgListSettings right = CreateSettingsDto();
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
            var left = new CommonEventStrArgList(CreateSettingsDto());
            ICommonEventStrArgListSettings? right = null;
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
            var left = new CommonEventStrArgList(CreateSettingsDto());
            ICommonEventStrArgListSettings right = CreateSettingsDto(hasNullItem: true);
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
            var instance = new CommonEventStrArgList(CreateSettingsDto());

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
                () => new CommonEventStrArgListSettings(),
                instanceVerifier: new ValueVerifier<CommonEventStrArgListSettings>(instance =>
                    {
                        // 要素数が最小であること
                        Assert.AreEqual(CommonEventStrArgList.Capacity, instance.Settings.Count);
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
        private static CommonEventStrArgListSettings CreateSettingsDto(
            int itemLength = 5,
            bool hasDiffItem = false,
            bool hasNullItem = false
        )
        {
            return new CommonEventStrArgListSettings(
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
        private static IntOrStr CreateSettingsItem(
            int index,
            bool requestDiffItem,
            bool requestNullItem
        )
        {
            if (index == 0 && requestDiffItem)
            {
                return new IntOrStr(10000);
            }

            if (index == 0 && requestNullItem)
            {
                return null!;
            }

            return new IntOrStr(index);
        }

        #endregion
    }
}

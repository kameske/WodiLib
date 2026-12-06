using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class MoveRouteTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region ActionEntry

        /// <summary>
        ///     プロパティ ActionEntry の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ActionEntryGetAndSetTest_Success()
        {
            var instance = new MoveRoute();
            var setItem = new ActionEntry();

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MoveRoute.ActionEntry),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ActionEntry = v,
                getter: x => x.ActionEntry,
                instanceVerifier: new ValueVerifier<MoveRoute>(target =>
                    {
                        Assert.AreSame(setItem, target.ActionEntry);
                    }
                ),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ ActionEntry に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ActionEntrySetTest_Failure_PropertyNullException()
        {
            var instance = new MoveRoute();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (ActionEntry)null!,
                setter: (x, v) => x.ActionEntry = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(MoveRoute.ActionEntry))
                )
            );
        }

        #endregion

        #region Target

        /// <summary>
        ///     プロパティ Target の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TargetGetAndSetTest_Success()
        {
            var instance = new MoveRoute();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MoveRoute.Target),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Target = v,
                getter: x => x.Target,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #endregion

        #region internal

        #region Owner

        /// <summary>
        ///     プロパティ Owner の取得・編集に成功すること。
        ///     Owner は上位から伝播される内部の情報のため、変更通知は行わない。
        /// </summary>
        [Test]
        public static void OwnerGetAndSetTest_Success()
        {
            var instance = new MoveRoute();
            var setItem = TargetAddressOwner.MapEvent;

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = setItem,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<MoveRoute>(target =>
                    {
                        Assert.AreEqual(setItem, target.Owner);
                        Assert.AreEqual(setItem, target.ActionEntry.Owner);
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
            var instance = new MoveRoute { Owner = TargetAddressOwner.MapEvent };

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = null,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<MoveRoute>(target =>
                    {
                        Assert.AreEqual(null, target.Owner);
                        Assert.AreEqual(null, target.ActionEntry.Owner);
                    }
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
            IMoveRouteSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.ActionEntry;
            _ = settings.Target;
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
            _ = dto.ActionEntry;
            _ = dto.Target;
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
                factory: () => new MoveRoute(),
                instanceVerifier: ValueVerifier<MoveRoute>.AreItemEquals(new MoveRouteSettings())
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
                factory: () => new MoveRoute(settings),
                instanceVerifier: ValueVerifier<MoveRoute>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IMoveRouteSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new MoveRoute(settings),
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
        [TestCase(nameof(MoveRouteSettings.ActionEntry))]
        [TestCase(nameof(MoveRoute.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new MoveRoute(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new MoveRoute(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(201 /* EventCommandCode.MoveRoute.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new MoveRoute(
                    new MoveRouteSettings
                    {
                        Target = 3,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new MoveRoute(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new MoveRoute(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        #region index = 1

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = new MoveRoute(
                new MoveRouteSettings
                {
                    Target = 3,
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 5),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Target),
                },
                instanceVerifier: new ValueVerifier<MoveRoute>(target => { Assert.AreEqual(5, target.Target); }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(2)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new MoveRoute(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new MoveRoute(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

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
            var left = new MoveRoute(CreateSettingsDto());
            IMoveRouteSettings right = left;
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
            var left = new MoveRoute(CreateSettingsDto());
            IMoveRouteSettings right = CreateSettingsDto();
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
            var left = new MoveRoute(CreateSettingsDto());
            IMoveRouteSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(MoveRouteSettings.ActionEntry))]
        [TestCase(nameof(MoveRouteSettings.Target))]
        [TestCase(nameof(MoveRoute.Indent))]
        [TestCase(nameof(MoveRoute.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new MoveRoute(CreateSettingsDto());
            IMoveRouteSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new MoveRoute(CreateSettingsDto());
            IEventCommand right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるコードのイベントコマンドと比較した場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffObject()
        {
            var left = new MoveRoute(CreateSettingsDto());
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
            var left = new MoveRoute(CreateSettingsDto());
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
            var instance = new MoveRoute(CreateSettingsDto());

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
        private static MoveRouteSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new MoveRouteSettings
            {
                ActionEntry = (nullProperty == nameof(MoveRouteSettings.ActionEntry), replaceProperty == nameof(MoveRouteSettings.ActionEntry)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => new ActionEntry(new ActionEntrySettings {
                        IsRepeatAction = false,
                    }),
                    (  false, true ) => new ActionEntry(new ActionEntrySettings {
                        IsRepeatAction = true,
                    }),
                    (  true,  _    ) => null!,
                },
                Target = replaceProperty != nameof(MoveRouteSettings.Target)
                    ? 3
                    : 4,
                Indent = replaceProperty != nameof(MoveRouteSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(MoveRouteSettings.ExpansionString), replaceProperty == nameof(MoveRouteSettings.ExpansionString)) switch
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

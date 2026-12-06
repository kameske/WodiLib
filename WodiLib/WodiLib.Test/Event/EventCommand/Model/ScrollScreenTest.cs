using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ScrollScreenTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region ScrollType

        /// <summary>
        ///     プロパティ ScrollType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ScrollTypeGetAndSetTest_Success()
        {
            var instance = new ScrollScreen();
            var setItem = ScrollScreenType.MoveScreen;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ScrollScreen.ScrollType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ScrollType = v,
                getter: x => x.ScrollType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ ScrollType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ScrollTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new ScrollScreen();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (ScrollScreenType)null!,
                setter: (x, v) => x.ScrollType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ScrollScreen.ScrollType))
                )
            );
        }

        #endregion

        #region Speed

        /// <summary>
        ///     プロパティ Speed の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SpeedGetAndSetTest_Success()
        {
            var instance = new ScrollScreen();
            var setItem = ScrollSpeed.Speed2x;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ScrollScreen.Speed),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Speed = v,
                getter: x => x.Speed,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Speed に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void SpeedSetTest_Failure_PropertyNullException()
        {
            var instance = new ScrollScreen();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (ScrollSpeed)null!,
                setter: (x, v) => x.Speed = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ScrollScreen.Speed))
                )
            );
        }

        #endregion

        #region X

        /// <summary>
        ///     プロパティ X の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void XGetAndSetTest_Success()
        {
            var instance = new ScrollScreen();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ScrollScreen.X),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.X = v,
                getter: x => x.X,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Y

        /// <summary>
        ///     プロパティ Y の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void YGetAndSetTest_Success()
        {
            var instance = new ScrollScreen();
            var setItem = 40;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ScrollScreen.Y),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Y = v,
                getter: x => x.Y,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsWaitForComplete

        /// <summary>
        ///     プロパティ IsWaitForComplete の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsWaitForCompleteGetAndSetTest_Success()
        {
            var instance = new ScrollScreen();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ScrollScreen.IsWaitForComplete),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsWaitForComplete = v,
                getter: x => x.IsWaitForComplete,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsPixel

        /// <summary>
        ///     プロパティ IsPixel の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsPixelGetAndSetTest_Success()
        {
            var instance = new ScrollScreen();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ScrollScreen.IsPixel),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsPixel = v,
                getter: x => x.IsPixel,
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
            IScrollScreenSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.ScrollType;
            _ = settings.Speed;
            _ = settings.X;
            _ = settings.Y;
            _ = settings.IsWaitForComplete;
            _ = settings.IsPixel;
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
            _ = dto.ScrollType;
            _ = dto.Speed;
            _ = dto.X;
            _ = dto.Y;
            _ = dto.IsWaitForComplete;
            _ = dto.IsPixel;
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
                factory: () => new ScrollScreen(),
                instanceVerifier: ValueVerifier<ScrollScreen>.AreItemEquals(new ScrollScreenSettings())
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
                factory: () => new ScrollScreen(settings),
                instanceVerifier: ValueVerifier<ScrollScreen>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IScrollScreenSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ScrollScreen(settings),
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
        [TestCase(nameof(ScrollScreenSettings.ScrollType))]
        [TestCase(nameof(ScrollScreenSettings.Speed))]
        [TestCase(nameof(ScrollScreen.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ScrollScreen(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new ScrollScreen(
                    new ScrollScreenSettings
                    {
                        ScrollType = ScrollScreenType.UnlockScroll,
                        Speed = ScrollSpeed.Speed4x,
                        X = 12345,
                        Y = 6789,
                        IsWaitForComplete = true,
                        IsPixel = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(281 /* EventCommandCode.ScrollScreen.Code */)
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
                instance: new ScrollScreen(
                    new ScrollScreenSettings
                    {
                        ScrollType = ScrollScreenType.UnlockScroll,
                        Speed = ScrollSpeed.Speed4x,
                        X = 12345,
                        Y = 6789,
                        IsWaitForComplete = true,
                        IsPixel = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(3 + 80 + 256 + 512)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ScrollScreen(
                    new ScrollScreenSettings
                    {
                        ScrollType = ScrollScreenType.UnlockScroll,
                        Speed = ScrollSpeed.Speed4x,
                        X = 12345,
                        Y = 6789,
                        IsWaitForComplete = true,
                        IsPixel = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(12345)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ScrollScreen(
                    new ScrollScreenSettings
                    {
                        ScrollType = ScrollScreenType.UnlockScroll,
                        Speed = ScrollSpeed.Speed4x,
                        X = 12345,
                        Y = 6789,
                        IsWaitForComplete = true,
                        IsPixel = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(6789)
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
                instance: new ScrollScreen(),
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
                instance: new ScrollScreen(),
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
            // 初期値は書込後の値と全て異なる（ScrollType=LockScroll, Speed=Instant,
            // IsWaitForComplete=false, IsPixel=false）ので4プロパティ全てが変更・通知される。
            var instance = new ScrollScreen();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 3 + 64 + 768),
                expectedNotifyProperties: new[]
                {
                    nameof(ScrollScreen.Speed),
                    nameof(ScrollScreen.ScrollType),
                    nameof(ScrollScreen.IsWaitForComplete),
                    nameof(ScrollScreen.IsPixel),
                },
                instanceVerifier: new ValueVerifier<ScrollScreen>(target =>
                    {
                        Assert.AreEqual(ScrollSpeed.Speed2x, target.Speed);
                        Assert.AreEqual(ScrollScreenType.UnlockScroll, target.ScrollType);
                        Assert.AreEqual(true, target.IsWaitForComplete);
                        Assert.AreEqual(true, target.IsPixel);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = new ScrollScreen();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 999),
                expectedNotifyProperties: new[]
                {
                    nameof(ScrollScreen.X),
                },
                instanceVerifier: new ValueVerifier<ScrollScreen>(target => { Assert.AreEqual(999, target.X); }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = new ScrollScreen();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 888),
                expectedNotifyProperties: new[]
                {
                    nameof(ScrollScreen.Y),
                },
                instanceVerifier: new ValueVerifier<ScrollScreen>(target => { Assert.AreEqual(888, target.Y); }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ScrollScreen(),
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
                instance: new ScrollScreen(),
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
            var left = new ScrollScreen(CreateSettingsDto());
            IScrollScreenSettings right = left;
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
            var left = new ScrollScreen(CreateSettingsDto());
            IScrollScreenSettings right = CreateSettingsDto();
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
            var left = new ScrollScreen(CreateSettingsDto());
            IScrollScreenSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ScrollScreenSettings.ScrollType))]
        [TestCase(nameof(ScrollScreenSettings.Speed))]
        [TestCase(nameof(ScrollScreenSettings.X))]
        [TestCase(nameof(ScrollScreenSettings.Y))]
        [TestCase(nameof(ScrollScreenSettings.IsWaitForComplete))]
        [TestCase(nameof(ScrollScreenSettings.IsPixel))]
        [TestCase(nameof(ScrollScreen.Indent))]
        [TestCase(nameof(ScrollScreen.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ScrollScreen(CreateSettingsDto());
            IScrollScreenSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new ScrollScreen(CreateSettingsDto());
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
            var left = new ScrollScreen(CreateSettingsDto());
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
            var left = new ScrollScreen(CreateSettingsDto());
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
            var instance = new ScrollScreen(CreateSettingsDto());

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
        private static ScrollScreenSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ScrollScreenSettings
            {
                ScrollType = (nullProperty == nameof(ScrollScreenSettings.ScrollType), replaceProperty == nameof(ScrollScreenSettings.ScrollType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => ScrollScreenType.LockScroll,
                    (  false, true ) => ScrollScreenType.BackToHero,
                    (  true,  _    ) => null!,
                },
                Speed = (nullProperty == nameof(ScrollScreenSettings.Speed), replaceProperty == nameof(ScrollScreenSettings.Speed)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => ScrollSpeed.Speed2x,
                    (  false, true ) => ScrollSpeed.Instant,
                    (  true,  _    ) => null!,
                },
                X = replaceProperty != nameof(ScrollScreenSettings.X)
                    ? 20
                    : 30,
                Y = replaceProperty != nameof(ScrollScreenSettings.Y)
                    ? 40
                    : 50,
                IsWaitForComplete = replaceProperty != nameof(ScrollScreenSettings.IsWaitForComplete)
                    ? true
                    : false,
                IsPixel = replaceProperty != nameof(ScrollScreenSettings.IsPixel)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(ScrollScreenSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(ScrollScreenSettings.ExpansionString), replaceProperty == nameof(ScrollScreenSettings.ExpansionString)) switch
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

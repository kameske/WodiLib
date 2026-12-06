using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class MapEffectZoomTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region CenterX

        /// <summary>
        ///     プロパティ CenterX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CenterXGetAndSetTest_Success()
        {
            var instance = new MapEffectZoom();
            var setItem = 10;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectZoom.CenterX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CenterX = v,
                getter: x => x.CenterX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region CenterY

        /// <summary>
        ///     プロパティ CenterY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CenterYGetAndSetTest_Success()
        {
            var instance = new MapEffectZoom();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectZoom.CenterY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CenterY = v,
                getter: x => x.CenterY,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ZoomRate

        /// <summary>
        ///     プロパティ ZoomRate の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ZoomRateGetAndSetTest_Success()
        {
            var instance = new MapEffectZoom();
            var setItem = 150;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectZoom.ZoomRate),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ZoomRate = v,
                getter: x => x.ZoomRate,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Duration

        /// <summary>
        ///     プロパティ Duration の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DurationGetAndSetTest_Success()
        {
            var instance = new MapEffectZoom();
            var setItem = 6;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectZoom.Duration),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Duration = v,
                getter: x => x.Duration,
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
            IMapEffectZoomSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.CenterX;
            _ = settings.CenterY;
            _ = settings.ZoomRate;
            _ = settings.Duration;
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
            _ = dto.CenterX;
            _ = dto.CenterY;
            _ = dto.ZoomRate;
            _ = dto.Duration;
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
                factory: () => new MapEffectZoom(),
                instanceVerifier: ValueVerifier<MapEffectZoom>.AreItemEquals(new MapEffectZoomSettings())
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
                factory: () => new MapEffectZoom(settings),
                instanceVerifier: ValueVerifier<MapEffectZoom>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IMapEffectZoomSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new MapEffectZoom(settings),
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
        [TestCase(nameof(MapEffectZoom.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new MapEffectZoom(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static MapEffectZoom CreateGetNumberTestInstance()
            => new(
                new MapEffectZoomSettings
                {
                    CenterX = 20,
                    CenterY = 30,
                    ZoomRate = 150,
                    Duration = 30,
                }
            );

        #region index = 0

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(290 /* EventCommandCode.Effect.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、固定値(2) が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2)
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
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(30)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、固定値(0) が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、固定値(0) 結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(20)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(30)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(150)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(8)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberTestInstance(),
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
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        private static MapEffectZoom CreateSetNumberTestInstance()
            => new(
                new MapEffectZoomSettings
                {
                    CenterX = 20,
                    CenterY = 30,
                    ZoomRate = 150,
                    Duration = 30,
                }
            );

        #region index = 1

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 10),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<MapEffectZoom>(target =>
                    {
                        Assert.AreEqual(20, target.CenterX);
                        Assert.AreEqual(30, target.CenterY);
                        Assert.AreEqual(150, target.ZoomRate);
                        Assert.AreEqual(30, target.Duration);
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
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 60),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Duration),
                },
                instanceVerifier: new ValueVerifier<MapEffectZoom>(target =>
                    {
                        Assert.AreEqual(20, target.CenterX);
                        Assert.AreEqual(30, target.CenterY);
                        Assert.AreEqual(150, target.ZoomRate);
                        Assert.AreEqual(60, target.Duration);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 10),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<MapEffectZoom>(target =>
                    {
                        Assert.AreEqual(20, target.CenterX);
                        Assert.AreEqual(30, target.CenterY);
                        Assert.AreEqual(150, target.ZoomRate);
                        Assert.AreEqual(30, target.Duration);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 10),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<MapEffectZoom>(target =>
                    {
                        Assert.AreEqual(20, target.CenterX);
                        Assert.AreEqual(30, target.CenterY);
                        Assert.AreEqual(150, target.ZoomRate);
                        Assert.AreEqual(30, target.Duration);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 111),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CenterX),
                },
                instanceVerifier: new ValueVerifier<MapEffectZoom>(target =>
                    {
                        Assert.AreEqual(111, target.CenterX);
                        Assert.AreEqual(30, target.CenterY);
                        Assert.AreEqual(150, target.ZoomRate);
                        Assert.AreEqual(30, target.Duration);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 222),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CenterY),
                },
                instanceVerifier: new ValueVerifier<MapEffectZoom>(target =>
                    {
                        Assert.AreEqual(20, target.CenterX);
                        Assert.AreEqual(222, target.CenterY);
                        Assert.AreEqual(150, target.ZoomRate);
                        Assert.AreEqual(30, target.Duration);
                    }
                )
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index7_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(7, 123),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.ZoomRate),
                },
                instanceVerifier: new ValueVerifier<MapEffectZoom>(target =>
                    {
                        Assert.AreEqual(20, target.CenterX);
                        Assert.AreEqual(30, target.CenterY);
                        Assert.AreEqual(123, target.ZoomRate);
                        Assert.AreEqual(30, target.Duration);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(8)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberTestInstance(),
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
                instance: CreateSetNumberTestInstance(),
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
            var left = new MapEffectZoom(CreateSettingsDto());
            IMapEffectZoomSettings right = left;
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
            var left = new MapEffectZoom(CreateSettingsDto());
            IMapEffectZoomSettings right = CreateSettingsDto();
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
            var left = new MapEffectZoom(CreateSettingsDto());
            IMapEffectZoomSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(MapEffectZoomSettings.CenterX))]
        [TestCase(nameof(MapEffectZoomSettings.CenterY))]
        [TestCase(nameof(MapEffectZoomSettings.ZoomRate))]
        [TestCase(nameof(MapEffectZoomSettings.Duration))]
        [TestCase(nameof(MapEffectZoom.Indent))]
        [TestCase(nameof(MapEffectZoom.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new MapEffectZoom(CreateSettingsDto());
            IMapEffectZoomSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new MapEffectZoom(CreateSettingsDto());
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
            var left = new MapEffectZoom(CreateSettingsDto());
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
            var left = new MapEffectZoom(CreateSettingsDto());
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
            var instance = new MapEffectZoom(CreateSettingsDto());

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
        private static MapEffectZoomSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new MapEffectZoomSettings
            {
                CenterX = replaceProperty != nameof(MapEffectZoomSettings.CenterX)
                    ? 10
                    : 20,
                CenterY = replaceProperty != nameof(MapEffectZoomSettings.CenterY)
                    ? 5
                    : 15,
                ZoomRate = replaceProperty != nameof(MapEffectZoomSettings.ZoomRate)
                    ? 150
                    : 120,
                Duration = replaceProperty != nameof(MapEffectZoomSettings.Duration)
                    ? 6
                    : 30,
                Indent = replaceProperty != nameof(MapEffectZoomSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(MapEffectZoomSettings.ExpansionString), replaceProperty == nameof(MapEffectZoomSettings.ExpansionString)) switch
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

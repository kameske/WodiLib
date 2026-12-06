using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class MapEffectShakeTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region ShakeType

        /// <summary>
        ///     プロパティ ShakeType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ShakeTypeGetAndSetTest_Success()
        {
            var instance = new MapEffectShake();
            var setItem = MapEffectShakeType.Vertical;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectShake.ShakeType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ShakeType = v,
                getter: x => x.ShakeType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ ShakeType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ShakeTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new MapEffectShake();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (MapEffectShakeType)null!,
                setter: (x, v) => x.ShakeType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(MapEffectShake.ShakeType))
                )
            );
        }

        #endregion

        #region Power

        /// <summary>
        ///     プロパティ Power の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PowerGetAndSetTest_Success()
        {
            var instance = new MapEffectShake();
            var setItem = MapEffectShakePower.Power5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectShake.Power),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Power = v,
                getter: x => x.Power,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Power に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void PowerSetTest_Failure_PropertyNullException()
        {
            var instance = new MapEffectShake();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (MapEffectShakePower)null!,
                setter: (x, v) => x.Power = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(MapEffectShake.Power))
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
            var instance = new MapEffectShake();
            var setItem = MapEffectShakeSpeed.Speed3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectShake.Speed),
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
            var instance = new MapEffectShake();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (MapEffectShakeSpeed)null!,
                setter: (x, v) => x.Speed = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(MapEffectShake.Speed))
                )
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
            var instance = new MapEffectShake();
            var setItem = 8;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(MapEffectShake.Duration),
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
            IMapEffectShakeSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.ShakeType;
            _ = settings.Power;
            _ = settings.Speed;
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
            _ = dto.ShakeType;
            _ = dto.Power;
            _ = dto.Speed;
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
                factory: () => new MapEffectShake(),
                instanceVerifier: ValueVerifier<MapEffectShake>.AreItemEquals(new MapEffectShakeSettings())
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
                factory: () => new MapEffectShake(settings),
                instanceVerifier: ValueVerifier<MapEffectShake>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IMapEffectShakeSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new MapEffectShake(settings),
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
        [TestCase(nameof(MapEffectShakeSettings.ShakeType))]
        [TestCase(nameof(MapEffectShakeSettings.Power))]
        [TestCase(nameof(MapEffectShakeSettings.Speed))]
        [TestCase(nameof(MapEffectShake.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new MapEffectShake(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new MapEffectShake(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(280 /* EventCommandCode.MapEffectShake.Code */)
            );
        }

        #endregion

        #region index = 1

        private static readonly object[] GetSafetyNumberVariableTest_Index1_Success_TestCases =
        {
            new object[]
            {
                new MapEffectShakeSettings
                {
                    ShakeType = MapEffectShakeType.Stop,
                    Power = MapEffectShakePower.Power2,
                    Speed = MapEffectShakeSpeed.Speed3,
                },
                1 + 32 + 512,
            },
            new object[]
            {
                new MapEffectShakeSettings
                {
                    ShakeType = MapEffectShakeType.Vertical,
                    Power = MapEffectShakePower.Power7,
                    Speed = MapEffectShakeSpeed.Speed6,
                },
                6 + 80 + 0,
            },
        };

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index1_Success_TestCases))]
        public static void GetSafetyNumberVariableTest_Index1_Success(MapEffectShakeSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new MapEffectShake(settings),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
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
                instance: new MapEffectShake(
                    new MapEffectShakeSettings
                    {
                        Duration = 30,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(30)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new MapEffectShake(),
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
                instance: new MapEffectShake(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        private static MapEffectShake CreateSetNumberTestInstance()
            => new(
                new MapEffectShakeSettings
                {
                    ShakeType = MapEffectShakeType.Stop,
                    Power = MapEffectShakePower.Power2,
                    Speed = MapEffectShakeSpeed.Speed3,
                    Duration = 30,
                }
            );

        #region index = 1

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 4 + 48),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Speed),
                    nameof(instance.Power),
                    nameof(instance.ShakeType),
                },
                instanceVerifier: new ValueVerifier<MapEffectShake>(target =>
                    {
                        Assert.AreEqual(MapEffectShakeType.Vertical, target.ShakeType);
                        Assert.AreEqual(MapEffectShakePower.Power5, target.Power);
                        Assert.AreEqual(MapEffectShakeSpeed.Speed4, target.Speed);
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
                execAction: target => target.SetSafetyNumberVariable(2, 48),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Duration),
                },
                instanceVerifier: new ValueVerifier<MapEffectShake>(target =>
                    {
                        Assert.AreEqual(MapEffectShakeType.Stop, target.ShakeType);
                        Assert.AreEqual(MapEffectShakePower.Power2, target.Power);
                        Assert.AreEqual(MapEffectShakeSpeed.Speed3, target.Speed);
                        Assert.AreEqual(48, target.Duration);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new MapEffectShake(),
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
                instance: new MapEffectShake(),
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
            var left = new MapEffectShake(CreateSettingsDto());
            IMapEffectShakeSettings right = left;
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
            var left = new MapEffectShake(CreateSettingsDto());
            IMapEffectShakeSettings right = CreateSettingsDto();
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
            var left = new MapEffectShake(CreateSettingsDto());
            IMapEffectShakeSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(MapEffectShakeSettings.ShakeType))]
        [TestCase(nameof(MapEffectShakeSettings.Power))]
        [TestCase(nameof(MapEffectShakeSettings.Speed))]
        [TestCase(nameof(MapEffectShakeSettings.Duration))]
        [TestCase(nameof(MapEffectShake.Indent))]
        [TestCase(nameof(MapEffectShake.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new MapEffectShake(CreateSettingsDto());
            IMapEffectShakeSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new MapEffectShake(CreateSettingsDto());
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
            var left = new MapEffectShake(CreateSettingsDto());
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
            var left = new MapEffectShake(CreateSettingsDto());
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
            var instance = new MapEffectShake(CreateSettingsDto());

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
        private static MapEffectShakeSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new MapEffectShakeSettings
            {
                ShakeType = (nullProperty == nameof(MapEffectShakeSettings.ShakeType), replaceProperty == nameof(MapEffectShakeSettings.ShakeType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => MapEffectShakeType.Horizontal,
                    (  false, true ) => MapEffectShakeType.Stop,
                    (  true,  _    ) => null!,
                },
                Power = (nullProperty == nameof(MapEffectShakeSettings.Power), replaceProperty == nameof(MapEffectShakeSettings.Power)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => MapEffectShakePower.Power5,
                    (  false, true ) => MapEffectShakePower.Power7,
                    (  true,  _    ) => null!,
                },
                Speed = (nullProperty == nameof(MapEffectShakeSettings.Speed), replaceProperty == nameof(MapEffectShakeSettings.Speed)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => MapEffectShakeSpeed.Speed3,
                    (  false, true ) => MapEffectShakeSpeed.Speed6,
                    (  true,  _    ) => null!,
                },
                Duration = replaceProperty != nameof(MapEffectShakeSettings.Duration)
                    ? 8
                    : 60,
                Indent = replaceProperty != nameof(MapEffectShakeSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(MapEffectShakeSettings.ExpansionString), replaceProperty == nameof(MapEffectShakeSettings.ExpansionString)) switch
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

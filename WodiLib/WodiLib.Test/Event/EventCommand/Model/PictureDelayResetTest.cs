using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class PictureDelayResetTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region PictureNumber

        /// <summary>
        ///     プロパティ PictureNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PictureNumberGetAndSetTest_Success()
        {
            var instance = new PictureDelayReset();
            var setItem = 530;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureDelayReset.PictureNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PictureNumber = v,
                getter: x => x.PictureNumber,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsMultiTarget

        /// <summary>
        ///     プロパティ IsMultiTarget の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsMultiTargetGetAndSetTest_Success()
        {
            var instance = new PictureDelayReset();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureDelayReset.IsMultiTarget),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsMultiTarget = v,
                getter: x => x.IsMultiTarget,
                expectedNotifyProperties: new[] { nameof(PictureDelayReset.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region SequenceValue

        /// <summary>
        ///     プロパティ SequenceValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SequenceValueGetAndSetTest_Success()
        {
            var instance = new PictureDelayReset();
            var setItem = 100;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PictureDelayReset.SequenceValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SequenceValue = v,
                getter: x => x.SequenceValue,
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
            IPictureDelayResetSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.PictureNumber;
            _ = settings.IsMultiTarget;
            _ = settings.SequenceValue;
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
            _ = dto.PictureNumber;
            _ = dto.IsMultiTarget;
            _ = dto.SequenceValue;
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
                factory: () => new PictureDelayReset(),
                instanceVerifier: ValueVerifier<PictureDelayReset>.AreItemEquals(new PictureDelayResetSettings())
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
                factory: () => new PictureDelayReset(settings),
                instanceVerifier: ValueVerifier<PictureDelayReset>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IPictureDelayResetSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureDelayReset(settings),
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
        [TestCase(nameof(PictureDelayReset.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new PictureDelayReset(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureDelayReset(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(150 /* EventCommandCode.Picture.Code */)
            );
        }

        #endregion

        #region index = 1

        private static readonly object[] GetSafetyNumberVariableTest_Index1_Success_TestCases =
        {
            new object[]
            {
                new PictureDelayResetSettings
                {
                    IsMultiTarget = false,
                },
                3,
            },
            new object[]
            {
                new PictureDelayResetSettings
                {
                    IsMultiTarget = true,
                },
                16777216 + 3,
            },
        };

        /// <summary>
        ///     GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        [TestCaseSource(nameof(GetSafetyNumberVariableTest_Index1_Success_TestCases))]
        public static void GetSafetyNumberVariableTest_Index1_Success(
            PictureDelayResetSettings settings,
            int expected
        )
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureDelayReset(settings),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureDelayReset(
                    new PictureDelayResetSettings
                    {
                        PictureNumber = 5000,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(5000)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     IsMultiTarget=true の状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithMultiTarget_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PictureDelayReset(
                    new PictureDelayResetSettings
                    {
                        IsMultiTarget = true,
                        SequenceValue = 6,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(6)
            );
        }

        #endregion

        #region Failure_WithSingleTarget_ArgumentOutOfRange

        /// <summary>
        ///     IsMultiTarget=false の状態で、引数 index が指定範囲外のとき
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_WithSingleTarget_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureDelayReset(
                    new PictureDelayReset
                    {
                        IsMultiTarget = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithMultiTarget_ArgumentOutOfRange

        /// <summary>
        ///     IsMultiTarget=true の状態で、引数 index が指定範囲外のとき
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_WithMultiTarget_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureDelayReset(
                    new PictureDelayResetSettings
                    {
                        IsMultiTarget = true,
                        SequenceValue = 6,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PictureDelayReset(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static PictureDelayReset CreateSetNumberWithSingleTargetTestInstance()
            => new(
                new PictureDelayResetSettings
                {
                    IsMultiTarget = false,
                    PictureNumber = 5000,
                }
            );

        private static PictureDelayReset CreateSetNumberWithMultiTargetTestInstance()
            => new(
                new PictureDelayResetSettings
                {
                    IsMultiTarget = true,
                    PictureNumber = 5000,
                    SequenceValue = 3,
                }
            );

        #region index = 1

        /// <summary>
        ///     IsMultiTarget=falseで、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_WithSingleTarget_Success()
        {
            var instance = CreateSetNumberWithSingleTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 16777216),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsMultiTarget),
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureDelayReset>(target =>
                    {
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(5000, target.PictureNumber);
                        Assert.AreEqual(0, target.SequenceValue);
                    }
                )
            );
        }

        /// <summary>
        ///     IsMultiTarget=true の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsMultiTarget),
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<PictureDelayReset>(target =>
                    {
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(5000, target.PictureNumber);
                        Assert.AreEqual(3, target.SequenceValue);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberWithSingleTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 7000),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PictureNumber),
                },
                instanceVerifier: new ValueVerifier<PictureDelayReset>(target =>
                    {
                        Assert.AreEqual(false, target.IsMultiTarget);
                        Assert.AreEqual(7000, target.PictureNumber);
                        Assert.AreEqual(0, target.SequenceValue);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     IsMultiTarget=true の状態で、SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_WithMultiTarget_Success()
        {
            var instance = CreateSetNumberWithMultiTargetTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 5),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.SequenceValue),
                },
                instanceVerifier: new ValueVerifier<PictureDelayReset>(target =>
                    {
                        Assert.AreEqual(true, target.IsMultiTarget);
                        Assert.AreEqual(5000, target.PictureNumber);
                        Assert.AreEqual(5, target.SequenceValue);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     IsMultiTarget=falseで、引数 index が指定範囲外のとき
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new PictureDelayReset(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithMultiTarget_ArgumentOutOfRange

        /// <summary>
        ///     IsMultiTarget=true の状態で、引数 index が指定範囲外のとき
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_WithMultiTarget_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithMultiTargetTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new PictureDelayReset(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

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
            var left = new PictureDelayReset(CreateSettingsDto());
            IPictureDelayResetSettings right = left;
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
            var left = new PictureDelayReset(CreateSettingsDto());
            IPictureDelayResetSettings right = CreateSettingsDto();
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
            var left = new PictureDelayReset(CreateSettingsDto());
            IPictureDelayResetSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(PictureDelayResetSettings.PictureNumber))]
        [TestCase(nameof(PictureDelayResetSettings.IsMultiTarget))]
        [TestCase(nameof(PictureDelayResetSettings.SequenceValue))]
        [TestCase(nameof(PictureDelayReset.Indent))]
        [TestCase(nameof(PictureDelayReset.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new PictureDelayReset(CreateSettingsDto());
            IPictureDelayResetSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new PictureDelayReset(CreateSettingsDto());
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
            var left = new PictureDelayReset(CreateSettingsDto());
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
            var left = new PictureDelayReset(CreateSettingsDto());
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
            var instance = new PictureDelayReset(CreateSettingsDto());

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
        private static PictureDelayResetSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new PictureDelayResetSettings
            {
                PictureNumber = replaceProperty != nameof(PictureDelayResetSettings.PictureNumber)
                    ? 530
                    : -1000,
                IsMultiTarget = replaceProperty != nameof(PictureDelayResetSettings.IsMultiTarget)
                    ? true
                    : false,
                SequenceValue = replaceProperty != nameof(PictureDelayResetSettings.SequenceValue)
                    ? 100
                    : 4,
                Indent = replaceProperty != nameof(PictureDelayResetSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(PictureDelayResetSettings.ExpansionString), replaceProperty == nameof(PictureDelayResetSettings.ExpansionString)) switch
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

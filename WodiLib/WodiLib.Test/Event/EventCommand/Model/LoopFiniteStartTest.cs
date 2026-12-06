using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class LoopFiniteStartTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region LoopTimes

        /// <summary>
        ///     プロパティ LoopTimes の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LoopTimesGetAndSetTest_Success()
        {
            var instance = new LoopFiniteStart();
            var setItem = 16;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(LoopFiniteStart.LoopTimes),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LoopTimes = v,
                getter: x => x.LoopTimes,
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
            ILoopFiniteStartSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.LoopTimes;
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
            _ = dto.LoopTimes;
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
                factory: () => new LoopFiniteStart(),
                instanceVerifier: ValueVerifier<LoopFiniteStart>.AreItemEquals(new LoopFiniteStartSettings())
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
                factory: () => new LoopFiniteStart(settings),
                instanceVerifier: ValueVerifier<LoopFiniteStart>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ILoopFiniteStartSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new LoopFiniteStart(settings),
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
        [TestCase(nameof(LoopFiniteStart.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new LoopFiniteStart(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new LoopFiniteStart(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(179 /* EventCommandCode.LoopFiniteStart.Code */)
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
                instance: new LoopFiniteStart(
                    new LoopFiniteStartSettings
                    {
                        LoopTimes = 7,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(7)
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
                instance: new LoopFiniteStart(),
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
                instance: new LoopFiniteStart(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetSafetyNumberVariable

        private static LoopFiniteStart CreateSetNumberTestInstance()
            => new(
                new LoopFiniteStartSettings
                {
                    LoopTimes = 3,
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
                execAction: target => target.SetSafetyNumberVariable(1, 11),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LoopTimes),
                },
                instanceVerifier: new ValueVerifier<LoopFiniteStart>(target =>
                    {
                        Assert.AreEqual(11, target.LoopTimes);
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
        [TestCase(2)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new LoopFiniteStart(),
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
                instance: new LoopFiniteStart(),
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
            var left = new LoopFiniteStart(CreateSettingsDto());
            ILoopFiniteStartSettings right = left;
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
            var left = new LoopFiniteStart(CreateSettingsDto());
            ILoopFiniteStartSettings right = CreateSettingsDto();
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
            var left = new LoopFiniteStart(CreateSettingsDto());
            ILoopFiniteStartSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(LoopFiniteStartSettings.LoopTimes))]
        [TestCase(nameof(LoopFiniteStart.Indent))]
        [TestCase(nameof(LoopFiniteStart.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new LoopFiniteStart(CreateSettingsDto());
            ILoopFiniteStartSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new LoopFiniteStart(CreateSettingsDto());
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
            var left = new LoopFiniteStart(CreateSettingsDto());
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
            var left = new LoopFiniteStart(CreateSettingsDto());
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
            var instance = new LoopFiniteStart(CreateSettingsDto());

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
        private static LoopFiniteStartSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new LoopFiniteStartSettings
            {
                LoopTimes = replaceProperty != nameof(LoopFiniteStartSettings.LoopTimes)
                    ? 16
                    : 1600010,
                Indent = replaceProperty != nameof(LoopFiniteStartSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(LoopFiniteStartSettings.ExpansionString), replaceProperty == nameof(LoopFiniteStartSettings.ExpansionString)) switch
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

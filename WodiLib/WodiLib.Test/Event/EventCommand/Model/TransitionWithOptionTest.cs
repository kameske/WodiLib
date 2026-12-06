using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class TransitionWithOptionTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region TransitionId

        /// <summary>
        ///     プロパティ TransitionId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TransitionIdGetAndSetTest_Success()
        {
            var instance = new TransitionWithOption();
            var setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransitionWithOption.TransitionId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TransitionId = v,
                getter: x => x.TransitionId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region FadeTime

        /// <summary>
        ///     プロパティ FadeTime の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FadeTimeGetAndSetTest_Success()
        {
            var instance = new TransitionWithOption();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransitionWithOption.FadeTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FadeTime = v,
                getter: x => x.FadeTime,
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
            var instance = new TransitionWithOption();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransitionWithOption.IsWaitForComplete),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsWaitForComplete = v,
                getter: x => x.IsWaitForComplete,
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
            ITransitionWithOptionSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TransitionId;
            _ = settings.FadeTime;
            _ = settings.IsWaitForComplete;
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
            _ = dto.TransitionId;
            _ = dto.FadeTime;
            _ = dto.IsWaitForComplete;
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
                factory: () => new TransitionWithOption(),
                instanceVerifier: ValueVerifier<TransitionWithOption>.AreItemEquals(new TransitionWithOptionSettings())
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
                factory: () => new TransitionWithOption(settings),
                instanceVerifier: ValueVerifier<TransitionWithOption>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ITransitionWithOptionSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new TransitionWithOption(settings),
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
        [TestCase(nameof(TransitionWithOption.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new TransitionWithOption(CreateSettingsDto(nullProperty: nullProperty)),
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

        /// <summary>
        ///     GetSafetyNumberVariable 検証用インスタンス。全プロパティを既定値と異なる値に設定する。
        /// </summary>
        private static TransitionWithOption CreateGetNumberTestInstance()
            => new(
                new TransitionWithOptionSettings
                {
                    TransitionId = 555,
                    FadeTime = 300,
                    IsWaitForComplete = true,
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
                resultValueVerifier: ValueVerifier.AreEquals(160 /* EventCommandCode.TransitionWithOption.Code */)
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
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(555)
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
                // FadeTime(300) の byte2 に IsWaitForComplete フラグ(FlgWait=0x01)を立てた値
                // = 300 + 0x01 * 65536
                resultValueVerifier: ValueVerifier.AreEquals(300 + 0x10000)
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
                instance: new TransitionWithOption(),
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
                instance: new TransitionWithOption(),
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
            var instance = new TransitionWithOption();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1000),
                expectedNotifyProperties: new[]
                {
                    nameof(TransitionWithOption.TransitionId),
                },
                instanceVerifier: new ValueVerifier<TransitionWithOption>(target =>
                    {
                        Assert.AreEqual(1000, target.TransitionId);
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
            // 初期値は書込後の値と異なる（FadeTime=0, IsWaitForComplete=false）ため両プロパティが変更・通知される。
            var instance = new TransitionWithOption();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                // byte2 に FlgWait(0x01) を立てた FadeTime(300)。
                // = 300 + 0x01 * 65536 → デコードで IsWaitForComplete=true, FadeTime=300
                execAction: target => target.SetSafetyNumberVariable(2, 300 + 0x10000),
                expectedNotifyProperties: new[]
                {
                    nameof(TransitionWithOption.IsWaitForComplete),
                    nameof(TransitionWithOption.FadeTime),
                },
                instanceVerifier: new ValueVerifier<TransitionWithOption>(target =>
                    {
                        Assert.AreEqual(300, target.FadeTime);
                        Assert.AreEqual(true, target.IsWaitForComplete);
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
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new TransitionWithOption(),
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
                instance: new TransitionWithOption(),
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
            var left = new TransitionWithOption(CreateSettingsDto());
            ITransitionWithOptionSettings right = left;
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
            var left = new TransitionWithOption(CreateSettingsDto());
            ITransitionWithOptionSettings right = CreateSettingsDto();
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
            var left = new TransitionWithOption(CreateSettingsDto());
            ITransitionWithOptionSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(TransitionWithOptionSettings.TransitionId))]
        [TestCase(nameof(TransitionWithOptionSettings.FadeTime))]
        [TestCase(nameof(TransitionWithOptionSettings.IsWaitForComplete))]
        [TestCase(nameof(TransitionWithOption.Indent))]
        [TestCase(nameof(TransitionWithOption.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new TransitionWithOption(CreateSettingsDto());
            ITransitionWithOptionSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new TransitionWithOption(CreateSettingsDto());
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
            var left = new TransitionWithOption(CreateSettingsDto());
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
            var left = new TransitionWithOption(CreateSettingsDto());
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
            var instance = new TransitionWithOption(CreateSettingsDto());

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
        private static TransitionWithOptionSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new TransitionWithOptionSettings
            {
                TransitionId = replaceProperty != nameof(TransitionWithOptionSettings.TransitionId)
                    ? 2
                    : 3,
                FadeTime = replaceProperty != nameof(TransitionWithOptionSettings.FadeTime)
                    ? 20
                    : 40,
                IsWaitForComplete = replaceProperty != nameof(TransitionWithOptionSettings.IsWaitForComplete)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(TransitionWithOptionSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(TransitionWithOptionSettings.ExpansionString), replaceProperty == nameof(TransitionWithOptionSettings.ExpansionString)) switch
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

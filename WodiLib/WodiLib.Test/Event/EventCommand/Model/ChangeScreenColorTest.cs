using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ChangeScreenColorTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region IsFlush

        /// <summary>
        ///     プロパティ IsFlush の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsFlushGetAndSetTest_Success()
        {
            var instance = new ChangeScreenColor();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeScreenColor.IsFlush),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsFlush = v,
                getter: x => x.IsFlush,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ProcessTime

        /// <summary>
        ///     プロパティ ProcessTime の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ProcessTimeGetAndSetTest_Success()
        {
            var instance = new ChangeScreenColor();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeScreenColor.ProcessTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ProcessTime = v,
                getter: x => x.ProcessTime,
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
            IChangeScreenColorSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.IsFlush;
            _ = settings.ProcessTime;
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
            _ = dto.IsFlush;
            _ = dto.ProcessTime;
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
                factory: () => new ChangeScreenColor(),
                instanceVerifier: ValueVerifier<ChangeScreenColor>.AreItemEquals(new ChangeScreenColorSettings())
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
                factory: () => new ChangeScreenColor(settings),
                instanceVerifier: ValueVerifier<ChangeScreenColor>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IChangeScreenColorSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeScreenColor(settings),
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
        [TestCase(nameof(ChangeScreenColor.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeScreenColor(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static ChangeScreenColor CreateExpandedNumberTestInstance()
            => new(
                new ChangeScreenColorSettings
                {
                    Color = new ColorSettings
                    {
                        R = 201,
                        G = 100,
                        B = 50,
                    },
                    IsFlush = true,
                    ProcessTime = 45,
                }
            );

        #region index = 0

        /// <summary>
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChangeScreenColor(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(151 /* EventCommandCode.ChangeScreenColor.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     色の各値が200以下の状態で、GetSafetyNumberVariable(1) が色・フラッシュ合成値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChangeScreenColor(
                    new ChangeScreenColorSettings
                    {
                        Color = new ColorSettings { R = 80, G = 99, B = 150 },
                        IsFlush = true,
                        ProcessTime = 45,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(80 + 99 * 256 + 150 * 65536 + 16777216)
            );
        }

        /// <summary>
        ///     Color の R/G/B いずれかが 200 超（NeedExpandNumberArg=true）の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Expanded_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateExpandedNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(16777216)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が処理時間を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChangeScreenColor(
                    new ChangeScreenColorSettings
                    {
                        Color = new ColorSettings { R = 80, G = 99, B = 150 },
                        IsFlush = true,
                        ProcessTime = 45,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(45)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     Expanded 状態でのみ有効。GetSafetyNumberVariable(3) が R を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Expanded_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateExpandedNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(201)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     Expanded 状態でのみ有効。GetSafetyNumberVariable(4) が G を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Expanded_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateExpandedNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(100)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     Expanded 状態でのみ有効。GetSafetyNumberVariable(5) が B を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Expanded_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateExpandedNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(50)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new ChangeScreenColor(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_Expanded_ArgumentOutOfRange

        /// <summary>
        ///     Expanded 状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(6)]
        public static void GetSafetyNumberVariableTest_Expanded_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateExpandedNumberTestInstance(),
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
                instance: new ChangeScreenColor(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static ChangeScreenColor CreateSetNumberTestInstance()
            => new(
                new ChangeScreenColorSettings
                {
                    Color = new ColorSettings
                    {
                        R = 50,
                        G = 200,
                        B = 100,
                    },
                    IsFlush = true,
                    ProcessTime = 60,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) は色・フラッシュを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0),
                expectedNotifyProperties: new[] { nameof(instance.IsFlush) },
                instanceVerifier: new ValueVerifier<ChangeScreenColor>(target =>
                    {
                        Assert.AreEqual(0, target.Color.R);
                        Assert.AreEqual(0, target.Color.G);
                        Assert.AreEqual(0, target.Color.B);
                        Assert.AreEqual(false, target.IsFlush);
                        Assert.AreEqual(60, target.ProcessTime);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) は処理時間を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 21),
                expectedNotifyProperties: new[] { nameof(instance.ProcessTime) },
                instanceVerifier: new ValueVerifier<ChangeScreenColor>(target =>
                    {
                        Assert.AreEqual(50, target.Color.R);
                        Assert.AreEqual(200, target.Color.G);
                        Assert.AreEqual(100, target.Color.B);
                        Assert.AreEqual(true, target.IsFlush);
                        Assert.AreEqual(21, target.ProcessTime);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は色(R)を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 2000123),
                expectedNotifyProperties: new[] { nameof(instance.NumberVariableCount) },
                instanceVerifier: new ValueVerifier<ChangeScreenColor>(target =>
                    {
                        Assert.AreEqual(2000123, target.Color.R);
                        Assert.AreEqual(200, target.Color.G);
                        Assert.AreEqual(100, target.Color.B);
                        Assert.AreEqual(true, target.IsFlush);
                        Assert.AreEqual(60, target.ProcessTime);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) は色(G)を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 5),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ChangeScreenColor>(target =>
                    {
                        Assert.AreEqual(50, target.Color.R);
                        Assert.AreEqual(5, target.Color.G);
                        Assert.AreEqual(100, target.Color.B);
                        Assert.AreEqual(true, target.IsFlush);
                        Assert.AreEqual(60, target.ProcessTime);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は色(B)を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 6),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<ChangeScreenColor>(target =>
                    {
                        Assert.AreEqual(50, target.Color.R);
                        Assert.AreEqual(200, target.Color.G);
                        Assert.AreEqual(6, target.Color.B);
                        Assert.AreEqual(true, target.IsFlush);
                        Assert.AreEqual(60, target.ProcessTime);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(6)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ChangeScreenColor(),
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
                instance: new ChangeScreenColor(),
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
            var left = new ChangeScreenColor(CreateSettingsDto());
            IChangeScreenColorSettings right = left;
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
            var left = new ChangeScreenColor(CreateSettingsDto());
            IChangeScreenColorSettings right = CreateSettingsDto();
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
            var left = new ChangeScreenColor(CreateSettingsDto());
            IChangeScreenColorSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ChangeScreenColorSettings.IsFlush))]
        [TestCase(nameof(ChangeScreenColorSettings.ProcessTime))]
        [TestCase(nameof(ChangeScreenColor.Indent))]
        [TestCase(nameof(ChangeScreenColor.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ChangeScreenColor(CreateSettingsDto());
            IChangeScreenColorSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new ChangeScreenColor(CreateSettingsDto());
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
            var left = new ChangeScreenColor(CreateSettingsDto());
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
            var left = new ChangeScreenColor(CreateSettingsDto());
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
            var instance = new ChangeScreenColor(CreateSettingsDto());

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
        private static ChangeScreenColorSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ChangeScreenColorSettings
            {
                IsFlush = replaceProperty != nameof(ChangeScreenColorSettings.IsFlush)
                    ? true
                    : false,
                ProcessTime = replaceProperty != nameof(ChangeScreenColorSettings.ProcessTime)
                    ? 20
                    : 10,
                Indent = replaceProperty != nameof(ChangeScreenColorSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(ChangeScreenColorSettings.ExpansionString), replaceProperty == nameof(ChangeScreenColorSettings.ExpansionString)) switch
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

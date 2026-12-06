using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class OverwriteMapChipsTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region Layer

        /// <summary>
        ///     プロパティ Layer の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LayerGetAndSetTest_Success()
        {
            var instance = new OverwriteMapChips();
            var setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(OverwriteMapChips.Layer),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Layer = v,
                getter: x => x.Layer,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region PositionX

        /// <summary>
        ///     プロパティ PositionX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PositionXGetAndSetTest_Success()
        {
            var instance = new OverwriteMapChips();
            var setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(OverwriteMapChips.PositionX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PositionX = v,
                getter: x => x.PositionX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region PositionY

        /// <summary>
        ///     プロパティ PositionY の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PositionYGetAndSetTest_Success()
        {
            var instance = new OverwriteMapChips();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(OverwriteMapChips.PositionY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PositionY = v,
                getter: x => x.PositionY,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ChipId

        /// <summary>
        ///     プロパティ ChipId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ChipIdGetAndSetTest_Success()
        {
            var instance = new OverwriteMapChips();
            var setItem = 32;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(OverwriteMapChips.ChipId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ChipId = v,
                getter: x => x.ChipId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region RangeWidth

        /// <summary>
        ///     プロパティ RangeWidth の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RangeWidthGetAndSetTest_Success()
        {
            var instance = new OverwriteMapChips();
            var setItem = 10;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(OverwriteMapChips.RangeWidth),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RangeWidth = v,
                getter: x => x.RangeWidth,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region RangeHeight

        /// <summary>
        ///     プロパティ RangeHeight の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RangeHeightGetAndSetTest_Success()
        {
            var instance = new OverwriteMapChips();
            var setItem = 11;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(OverwriteMapChips.RangeHeight),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RangeHeight = v,
                getter: x => x.RangeHeight,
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
            IOverwriteMapChipsSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.Layer;
            _ = settings.PositionX;
            _ = settings.PositionY;
            _ = settings.ChipId;
            _ = settings.RangeWidth;
            _ = settings.RangeHeight;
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
            _ = dto.Layer;
            _ = dto.PositionX;
            _ = dto.PositionY;
            _ = dto.ChipId;
            _ = dto.RangeWidth;
            _ = dto.RangeHeight;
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
                factory: () => new OverwriteMapChips(),
                instanceVerifier: ValueVerifier<OverwriteMapChips>.AreItemEquals(new OverwriteMapChipsSettings())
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
                factory: () => new OverwriteMapChips(settings),
                instanceVerifier: ValueVerifier<OverwriteMapChips>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IOverwriteMapChipsSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new OverwriteMapChips(settings),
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
        [TestCase(nameof(OverwriteMapChips.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new OverwriteMapChips(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static OverwriteMapChips CreateGetNumberTestInstance()
            => new(
                new OverwriteMapChipsSettings
                {
                    Layer = 2,
                    PositionX = 20,
                    PositionY = 30,
                    RangeWidth = 5,
                    RangeHeight = 6,
                    ChipId = 13,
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
                resultValueVerifier: ValueVerifier.AreEquals(242 /* EventCommandCode.OverwriteMapChips.Code */)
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
                resultValueVerifier: ValueVerifier.AreEquals(20)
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
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(30)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(5)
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
                resultValueVerifier: ValueVerifier.AreEquals(6)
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
                resultValueVerifier: ValueVerifier.AreEquals(13)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(7)]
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

        private static OverwriteMapChips CreateSetNumberTestInstance()
            => new(
                new OverwriteMapChipsSettings
                {
                    Layer = 1,
                    PositionX = 2,
                    PositionY = 3,
                    ChipId = 4,
                    RangeWidth = 5,
                    RangeHeight = 6,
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
                execAction: target => target.SetSafetyNumberVariable(1, 2),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Layer),
                },
                instanceVerifier: new ValueVerifier<OverwriteMapChips>(target =>
                    {
                        Assert.AreEqual(2, target.Layer);
                        Assert.AreEqual(2, target.PositionX);
                        Assert.AreEqual(3, target.PositionY);
                        Assert.AreEqual(4, target.ChipId);
                        Assert.AreEqual(5, target.RangeWidth);
                        Assert.AreEqual(6, target.RangeHeight);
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
                execAction: target => target.SetSafetyNumberVariable(2, 10),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PositionX),
                },
                instanceVerifier: new ValueVerifier<OverwriteMapChips>(target =>
                    {
                        Assert.AreEqual(1, target.Layer);
                        Assert.AreEqual(10, target.PositionX);
                        Assert.AreEqual(3, target.PositionY);
                        Assert.AreEqual(4, target.ChipId);
                        Assert.AreEqual(5, target.RangeWidth);
                        Assert.AreEqual(6, target.RangeHeight);
                    }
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
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 10),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PositionY),
                },
                instanceVerifier: new ValueVerifier<OverwriteMapChips>(target =>
                    {
                        Assert.AreEqual(1, target.Layer);
                        Assert.AreEqual(2, target.PositionX);
                        Assert.AreEqual(10, target.PositionY);
                        Assert.AreEqual(4, target.ChipId);
                        Assert.AreEqual(5, target.RangeWidth);
                        Assert.AreEqual(6, target.RangeHeight);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     メソッド SetSafetyNumberVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 7),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RangeWidth),
                },
                instanceVerifier: new ValueVerifier<OverwriteMapChips>(target =>
                    {
                        Assert.AreEqual(1, target.Layer);
                        Assert.AreEqual(2, target.PositionX);
                        Assert.AreEqual(3, target.PositionY);
                        Assert.AreEqual(4, target.ChipId);
                        Assert.AreEqual(7, target.RangeWidth);
                        Assert.AreEqual(6, target.RangeHeight);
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
                execAction: target => target.SetSafetyNumberVariable(5, 11),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RangeHeight),
                },
                instanceVerifier: new ValueVerifier<OverwriteMapChips>(target =>
                    {
                        Assert.AreEqual(1, target.Layer);
                        Assert.AreEqual(2, target.PositionX);
                        Assert.AreEqual(3, target.PositionY);
                        Assert.AreEqual(4, target.ChipId);
                        Assert.AreEqual(5, target.RangeWidth);
                        Assert.AreEqual(11, target.RangeHeight);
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
                execAction: target => target.SetSafetyNumberVariable(6, 40),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.ChipId),
                },
                instanceVerifier: new ValueVerifier<OverwriteMapChips>(target =>
                    {
                        Assert.AreEqual(1, target.Layer);
                        Assert.AreEqual(2, target.PositionX);
                        Assert.AreEqual(3, target.PositionY);
                        Assert.AreEqual(40, target.ChipId);
                        Assert.AreEqual(5, target.RangeWidth);
                        Assert.AreEqual(6, target.RangeHeight);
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
        [TestCase(7)]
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
            var left = new OverwriteMapChips(CreateSettingsDto());
            IOverwriteMapChipsSettings right = left;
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
            var left = new OverwriteMapChips(CreateSettingsDto());
            IOverwriteMapChipsSettings right = CreateSettingsDto();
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
            var left = new OverwriteMapChips(CreateSettingsDto());
            IOverwriteMapChipsSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(OverwriteMapChipsSettings.Layer))]
        [TestCase(nameof(OverwriteMapChipsSettings.PositionX))]
        [TestCase(nameof(OverwriteMapChipsSettings.PositionY))]
        [TestCase(nameof(OverwriteMapChipsSettings.ChipId))]
        [TestCase(nameof(OverwriteMapChipsSettings.RangeWidth))]
        [TestCase(nameof(OverwriteMapChipsSettings.RangeHeight))]
        [TestCase(nameof(OverwriteMapChips.Indent))]
        [TestCase(nameof(OverwriteMapChips.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new OverwriteMapChips(CreateSettingsDto());
            IOverwriteMapChipsSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new OverwriteMapChips(CreateSettingsDto());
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
            var left = new OverwriteMapChips(CreateSettingsDto());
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
            var left = new OverwriteMapChips(CreateSettingsDto());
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
            var instance = new OverwriteMapChips(CreateSettingsDto());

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
        private static OverwriteMapChipsSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new OverwriteMapChipsSettings
            {
                Layer = replaceProperty != nameof(OverwriteMapChipsSettings.Layer)
                    ? 2
                    : 3,
                PositionX = replaceProperty != nameof(OverwriteMapChipsSettings.PositionX)
                    ? 4
                    : 6,
                PositionY = replaceProperty != nameof(OverwriteMapChipsSettings.PositionY)
                    ? 5
                    : 7,
                ChipId = replaceProperty != nameof(OverwriteMapChipsSettings.ChipId)
                    ? 32
                    : 48,
                RangeWidth = replaceProperty != nameof(OverwriteMapChipsSettings.RangeWidth)
                    ? 10
                    : 12,
                RangeHeight = replaceProperty != nameof(OverwriteMapChipsSettings.RangeHeight)
                    ? 11
                    : 13,
                Indent = replaceProperty != nameof(OverwriteMapChipsSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(OverwriteMapChipsSettings.ExpansionString), replaceProperty == nameof(OverwriteMapChipsSettings.ExpansionString)) switch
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

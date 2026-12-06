using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SetVariablePlusCharaTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region EventId

        /// <summary>
        ///     プロパティ EventId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void EventIdGetAndSetTest_Success()
        {
            var instance = new SetVariablePlusChara();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariablePlusChara.EventId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.EventId = v,
                getter: x => x.EventId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region InfoType

        /// <summary>
        ///     プロパティ InfoType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void InfoTypeGetAndSetTest_Success()
        {
            var instance = new SetVariablePlusChara();
            var setItem = NumberPlusCharaInfoType.Elevation;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariablePlusChara.InfoType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.InfoType = v,
                getter: x => x.InfoType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ InfoType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void InfoTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new SetVariablePlusChara();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (NumberPlusCharaInfoType)null!,
                setter: (x, v) => x.InfoType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetVariablePlusChara.InfoType))
                )
            );
        }

        #endregion

        #region LeftSide

        /// <summary>
        ///     プロパティ LeftSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LeftSideGetAndSetTest_Success()
        {
            var instance = new SetVariablePlusChara();
            var setItem = 1234567;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariablePlusChara.LeftSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LeftSide = v,
                getter: x => x.LeftSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableXLeft

        /// <summary>
        ///     プロパティ IsUseVariableXLeft の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXLeftGetAndSetTest_Success()
        {
            var instance = new SetVariablePlusChara();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariablePlusChara.IsUseVariableXLeft),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableXLeft = v,
                getter: x => x.IsUseVariableXLeft,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsRoundMillion

        /// <summary>
        ///     プロパティ IsRoundMillion の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsRoundMillionGetAndSetTest_Success()
        {
            var instance = new SetVariablePlusChara();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariablePlusChara.IsRoundMillion),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsRoundMillion = v,
                getter: x => x.IsRoundMillion,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region AssignmentOperator

        /// <summary>
        ///     プロパティ AssignmentOperator の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorGetAndSetTest_Success()
        {
            var instance = new SetVariablePlusChara();
            var setItem = NumberPlusAssignmentOperator.Addition;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariablePlusChara.AssignmentOperator),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.AssignmentOperator = v,
                getter: x => x.AssignmentOperator,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ AssignmentOperator に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorSetTest_Failure_PropertyNullException()
        {
            var instance = new SetVariablePlusChara();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (NumberPlusAssignmentOperator)null!,
                setter: (x, v) => x.AssignmentOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetVariablePlusChara.AssignmentOperator))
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
            ISetVariablePlusCharaSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.EventId;
            _ = settings.InfoType;
            _ = settings.LeftSide;
            _ = settings.IsUseVariableXLeft;
            _ = settings.IsRoundMillion;
            _ = settings.AssignmentOperator;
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
            _ = dto.EventId;
            _ = dto.InfoType;
            _ = dto.LeftSide;
            _ = dto.IsUseVariableXLeft;
            _ = dto.IsRoundMillion;
            _ = dto.AssignmentOperator;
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
                factory: () => new SetVariablePlusChara(),
                instanceVerifier: ValueVerifier<SetVariablePlusChara>.AreItemEquals(new SetVariablePlusCharaSettings())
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
                factory: () => new SetVariablePlusChara(settings),
                instanceVerifier: ValueVerifier<SetVariablePlusChara>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISetVariablePlusCharaSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetVariablePlusChara(settings),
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
        [TestCase(nameof(SetVariablePlusCharaSettings.InfoType))]
        [TestCase(nameof(SetVariablePlusCharaSettings.AssignmentOperator))]
        [TestCase(nameof(SetVariablePlusChara.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetVariablePlusChara(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     GetSafetyNumberVariable 検証用インスタンスを生成する。
        /// </summary>
        private static SetVariablePlusChara CreateGetNumberTestInstance()
            => new(
                new SetVariablePlusCharaSettings
                {
                    LeftSide = 1600009,
                    IsUseVariableXLeft = true,
                    IsRoundMillion = true,
                    AssignmentOperator = NumberPlusAssignmentOperator.Modulo,
                    EventId = 12345,
                    InfoType = NumberPlusCharaInfoType.Elevation,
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
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(124 /* EventCommandCode.SetVariablePlus.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が左辺を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1600009)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が各種フラグ・実行コード・代入演算子をエンコードした数値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(1 + 16 + 1280 + 4096)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が対象イベントIDを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(12345)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     GetSafetyNumberVariable(4) が取得情報種別コードを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(NumberPlusCharaInfoType.Elevation.Code /* = 4 */)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(5)]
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
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        /// <summary>
        ///     SetSafetyNumberVariable 検証用インスタンスを生成する。
        /// </summary>
        private static SetVariablePlusChara CreateSetNumberTestInstance()
            => new(
                new SetVariablePlusCharaSettings
                {
                    LeftSide = 2000000,
                    IsUseVariableXLeft = false,
                    IsRoundMillion = false,
                    AssignmentOperator = NumberPlusAssignmentOperator.Assign,
                    EventId = 999,
                    InfoType = NumberPlusCharaInfoType.ScreenY,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) は 左辺（代入先）を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1500000),
                expectedNotifyProperties: new[] { nameof(instance.LeftSide) },
                instanceVerifier: new ValueVerifier<SetVariablePlusChara>(target =>
                    {
                        Assert.AreEqual(1500000, target.LeftSide);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) は各種フラグ・代入演算子を更新すること
        /// </summary>
        /// <remarks>
        ///     value = 0x11 + 0x02 * 256 = 529
        ///     bytes[0] = 0x11 → IsUseVariableXLeft = true, IsRoundMillion = true
        ///     bytes[1] = 0x02 → AssignmentOperator = Subtraction（下位ニブル）
        ///     ExecCode は上書きされない。
        /// </remarks>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 1 + 16 + 512),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsUseVariableXLeft),
                    nameof(instance.IsRoundMillion),
                    nameof(instance.AssignmentOperator),
                },
                instanceVerifier: new ValueVerifier<SetVariablePlusChara>(target =>
                    {
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(NumberPlusAssignmentOperator.Subtraction, target.AssignmentOperator);
                    }
                )
            );
        }

        /// <summary>
        ///     SetSafetyNumberVariable(2) に精密座標フラグ（0x20）を含む値を指定しても、フラグは保持されないこと
        /// </summary>
        /// <remarks>
        ///     精密座標フラグを保持するのは <see cref="SetVariablePlusPosition"/> のみである。
        /// </remarks>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_PreciseFlagIgnored()
        {
            var instance = CreateSetNumberTestInstance();
            var before = instance.GetSafetyNumberVariable(2);
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, before | 0x20),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<SetVariablePlusChara>(target =>
                    {
                        Assert.AreEqual(before, target.GetSafetyNumberVariable(2));
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は 対象イベントID を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 55),
                expectedNotifyProperties: new[] { nameof(instance.EventId) },
                instanceVerifier: new ValueVerifier<SetVariablePlusChara>(target =>
                    {
                        Assert.AreEqual(55, target.EventId);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) は 取得情報種別 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, NumberPlusCharaInfoType.Elevation.Code),
                expectedNotifyProperties: new[] { nameof(instance.InfoType) },
                instanceVerifier: new ValueVerifier<SetVariablePlusChara>(target =>
                    {
                        Assert.AreEqual(NumberPlusCharaInfoType.Elevation, target.InfoType);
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
        [TestCase(5)]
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
                instance: CreateSetNumberTestInstance(),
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
            var left = new SetVariablePlusChara(CreateSettingsDto());
            ISetVariablePlusCharaSettings right = left;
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
            var left = new SetVariablePlusChara(CreateSettingsDto());
            ISetVariablePlusCharaSettings right = CreateSettingsDto();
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
            var left = new SetVariablePlusChara(CreateSettingsDto());
            ISetVariablePlusCharaSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SetVariablePlusCharaSettings.EventId))]
        [TestCase(nameof(SetVariablePlusCharaSettings.InfoType))]
        [TestCase(nameof(SetVariablePlusCharaSettings.LeftSide))]
        [TestCase(nameof(SetVariablePlusCharaSettings.IsUseVariableXLeft))]
        [TestCase(nameof(SetVariablePlusCharaSettings.IsRoundMillion))]
        [TestCase(nameof(SetVariablePlusCharaSettings.AssignmentOperator))]
        [TestCase(nameof(SetVariablePlusChara.Indent))]
        [TestCase(nameof(SetVariablePlusChara.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SetVariablePlusChara(CreateSettingsDto());
            ISetVariablePlusCharaSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new SetVariablePlusChara(CreateSettingsDto());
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
            var left = new SetVariablePlusChara(CreateSettingsDto());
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
            var left = new SetVariablePlusChara(CreateSettingsDto());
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
            var instance = new SetVariablePlusChara(CreateSettingsDto());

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
        private static SetVariablePlusCharaSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SetVariablePlusCharaSettings
            {
                EventId = replaceProperty != nameof(SetVariablePlusCharaSettings.EventId)
                    ? 5
                    : 6,
                InfoType = (nullProperty == nameof(SetVariablePlusCharaSettings.InfoType), replaceProperty == nameof(SetVariablePlusCharaSettings.InfoType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => NumberPlusCharaInfoType.Elevation,
                    (  false, true ) => NumberPlusCharaInfoType.ScreenY,
                    (  true,  _    ) => null!,
                },
                LeftSide = replaceProperty != nameof(SetVariablePlusCharaSettings.LeftSide)
                    ? 2000000
                    : 1600000,
                IsUseVariableXLeft = replaceProperty == nameof(SetVariablePlusCharaSettings.IsUseVariableXLeft),
                IsRoundMillion = replaceProperty == nameof(SetVariablePlusCharaSettings.IsRoundMillion),
                AssignmentOperator = (nullProperty == nameof(SetVariablePlusCharaSettings.AssignmentOperator), replaceProperty == nameof(SetVariablePlusCharaSettings.AssignmentOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => NumberPlusAssignmentOperator.Assign,
                    (  false, true ) => NumberPlusAssignmentOperator.Addition,
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(SetVariablePlusCharaSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(SetVariablePlusCharaSettings.ExpansionString), replaceProperty == nameof(SetVariablePlusCharaSettings.ExpansionString)) switch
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

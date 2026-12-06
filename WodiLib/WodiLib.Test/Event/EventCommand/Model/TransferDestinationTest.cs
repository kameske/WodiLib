using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class TransferDestinationTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region Target

        /// <summary>
        ///     プロパティ Target の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TargetGetAndSetTest_Success()
        {
            var instance = new TransferDestination();
            var setItem = 100;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferDestination.Target),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Target = v,
                getter: x => x.Target,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region DestinationMapId

        /// <summary>
        ///     プロパティ DestinationMapId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DestinationMapIdGetAndSetTest_Success()
        {
            var instance = new TransferDestination();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferDestination.DestinationMapId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DestinationMapId = v,
                getter: x => x.DestinationMapId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsSameMap

        /// <summary>
        ///     プロパティ IsSameMap の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsSameMapGetAndSetTest_Success()
        {
            var instance = new TransferDestination();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferDestination.IsSameMap),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsSameMap = v,
                getter: x => x.IsSameMap,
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
            var instance = new TransferDestination();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferDestination.PositionX),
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
            var instance = new TransferDestination();
            var setItem = 30;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferDestination.PositionY),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PositionY = v,
                getter: x => x.PositionY,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsPreciseCoordinates

        /// <summary>
        ///     プロパティ IsPreciseCoordinates の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsPreciseCoordinatesGetAndSetTest_Success()
        {
            var instance = new TransferDestination();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferDestination.IsPreciseCoordinates),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsPreciseCoordinates = v,
                getter: x => x.IsPreciseCoordinates,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region TransferOption

        /// <summary>
        ///     プロパティ TransferOption の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TransferOptionGetAndSetTest_Success()
        {
            var instance = new TransferDestination();
            var setItem = TransferOption.TransitionNoFade;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferDestination.TransferOption),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TransferOption = v,
                getter: x => x.TransferOption,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ TransferOption に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void TransferOptionSetTest_Failure_PropertyNullException()
        {
            var instance = new TransferDestination();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (TransferOption)null!,
                setter: (x, v) => x.TransferOption = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(TransferDestination.TransferOption))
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
            ITransferDestinationSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.Target;
            _ = settings.DestinationMapId;
            _ = settings.IsSameMap;
            _ = settings.PositionX;
            _ = settings.PositionY;
            _ = settings.IsPreciseCoordinates;
            _ = settings.TransferOption;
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
            _ = dto.Target;
            _ = dto.DestinationMapId;
            _ = dto.IsSameMap;
            _ = dto.PositionX;
            _ = dto.PositionY;
            _ = dto.IsPreciseCoordinates;
            _ = dto.TransferOption;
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
                factory: () => new TransferDestination(),
                instanceVerifier: ValueVerifier<TransferDestination>.AreItemEquals(new TransferDestinationSettings())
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
                factory: () => new TransferDestination(settings),
                instanceVerifier: ValueVerifier<TransferDestination>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ITransferDestinationSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new TransferDestination(settings),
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
        [TestCase(nameof(TransferDestinationSettings.TransferOption))]
        [TestCase(nameof(TransferDestination.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new TransferDestination(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     GetSafetyNumberVariable 検証用インスタンス。
        ///     全ての読取プロパティを既定値と異なる値に設定する。
        /// </summary>
        private static TransferDestination CreateGetNumberTestInstance()
            => new(
                new TransferDestinationSettings
                {
                    Target = 111,
                    DestinationMapId = 222,
                    IsSameMap = false,
                    PositionX = 333,
                    PositionY = 444,
                    IsPreciseCoordinates = true,
                    TransferOption = TransferOption.NoTransitionFade,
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
                resultValueVerifier: ValueVerifier.AreEquals(130 /* EventCommandCode.Transfer.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が Target を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(111)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が PositionX を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(333)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が PositionY を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(444)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     GetSafetyNumberVariable(4) が IsSameMap = false のとき DestinationMapId を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_NotSameMap_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(222)
            );
        }

        /// <summary>
        ///     GetSafetyNumberVariable(4) が IsSameMap = true のとき 固定値(-1) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_SameMap_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new TransferDestination(
                    new TransferDestinationSettings
                    {
                        DestinationMapId = 222,
                        IsSameMap = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(-1)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が TransferOption と精密座標フラグを合成した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                // byte0 = FlgPreciseCoordinates(0x01) + TransferOption.Code(NoTransitionFade=0x20) = 0x21
                resultValueVerifier: ValueVerifier.AreEquals(0x21)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(6)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new TransferDestination(),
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
                instance: new TransferDestination(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        /// <summary>
        ///     SetSafetyNumberVariable 検証用インスタンス。
        ///     各書込プロパティの初期値を書込後の値と異なる値に設定する。
        /// </summary>
        private static TransferDestination CreateSetNumberTestInstance()
            => new(
                new TransferDestinationSettings
                {
                    Target = 1,
                    DestinationMapId = 2,
                    IsSameMap = false,
                    PositionX = 3,
                    PositionY = 4,
                    IsPreciseCoordinates = false,
                    TransferOption = TransferOption.NoTransition,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) が Target を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1000),
                expectedNotifyProperties: new[]
                {
                    nameof(TransferDestination.Target),
                },
                instanceVerifier: new ValueVerifier<TransferDestination>(target =>
                    {
                        Assert.AreEqual(1000, target.Target);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) が PositionX を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 2000),
                expectedNotifyProperties: new[]
                {
                    nameof(TransferDestination.PositionX),
                },
                instanceVerifier: new ValueVerifier<TransferDestination>(target =>
                    {
                        Assert.AreEqual(2000, target.PositionX);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) が PositionY を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 3000),
                expectedNotifyProperties: new[]
                {
                    nameof(TransferDestination.PositionY),
                },
                instanceVerifier: new ValueVerifier<TransferDestination>(target =>
                    {
                        Assert.AreEqual(3000, target.PositionY);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) に -1 を指定すると DestinationMapId を更新し
        ///     IsSameMap を true にすること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                // value == FlgSameMap(-1) のとき DestinationMapId=-1 かつ IsSameMap=true に変化する
                execAction: target => target.SetSafetyNumberVariable(4, -1),
                expectedNotifyProperties: new[]
                {
                    nameof(TransferDestination.DestinationMapId),
                    nameof(TransferDestination.IsSameMap),
                },
                instanceVerifier: new ValueVerifier<TransferDestination>(target =>
                    {
                        Assert.AreEqual(-1, target.DestinationMapId);
                        Assert.AreEqual(true, target.IsSameMap);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) が TransferOption と精密座標フラグを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                // byte0 = FlgPreciseCoordinates(0x01) + TransferOption.Code(NoTransitionFade=0x20) = 0x21
                execAction: target => target.SetSafetyNumberVariable(5, 0x21),
                expectedNotifyProperties: new[]
                {
                    nameof(TransferDestination.TransferOption),
                    nameof(TransferDestination.IsPreciseCoordinates),
                },
                instanceVerifier: new ValueVerifier<TransferDestination>(target =>
                    {
                        Assert.AreEqual(TransferOption.NoTransitionFade, target.TransferOption);
                        Assert.AreEqual(true, target.IsPreciseCoordinates);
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
                instance: new TransferDestination(),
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
                instance: new TransferDestination(),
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
            var left = new TransferDestination(CreateSettingsDto());
            ITransferDestinationSettings right = left;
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
            var left = new TransferDestination(CreateSettingsDto());
            ITransferDestinationSettings right = CreateSettingsDto();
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
            var left = new TransferDestination(CreateSettingsDto());
            ITransferDestinationSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(TransferDestinationSettings.Target))]
        [TestCase(nameof(TransferDestinationSettings.DestinationMapId))]
        [TestCase(nameof(TransferDestinationSettings.IsSameMap))]
        [TestCase(nameof(TransferDestinationSettings.PositionX))]
        [TestCase(nameof(TransferDestinationSettings.PositionY))]
        [TestCase(nameof(TransferDestinationSettings.IsPreciseCoordinates))]
        [TestCase(nameof(TransferDestinationSettings.TransferOption))]
        [TestCase(nameof(TransferDestination.Indent))]
        [TestCase(nameof(TransferDestination.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new TransferDestination(CreateSettingsDto());
            ITransferDestinationSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new TransferDestination(CreateSettingsDto());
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
            var left = new TransferDestination(CreateSettingsDto());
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
            var left = new TransferDestination(CreateSettingsDto());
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
            var instance = new TransferDestination(CreateSettingsDto());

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
        private static TransferDestinationSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new TransferDestinationSettings
            {
                Target = replaceProperty != nameof(TransferDestinationSettings.Target)
                    ? 2
                    : 3,
                DestinationMapId = replaceProperty != nameof(TransferDestinationSettings.DestinationMapId)
                    ? 5
                    : 6,
                IsSameMap = replaceProperty != nameof(TransferDestinationSettings.IsSameMap)
                    ? true
                    : false,
                PositionX = replaceProperty != nameof(TransferDestinationSettings.PositionX)
                    ? 20
                    : 21,
                PositionY = replaceProperty != nameof(TransferDestinationSettings.PositionY)
                    ? 30
                    : 31,
                IsPreciseCoordinates = replaceProperty != nameof(TransferDestinationSettings.IsPreciseCoordinates)
                    ? true
                    : false,
                TransferOption = (nullProperty == nameof(TransferDestinationSettings.TransferOption), replaceProperty == nameof(TransferDestinationSettings.TransferOption)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => TransferOption.TransitionNoFade,
                    (  false, true ) => TransferOption.NoTransitionFade,
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(TransferDestinationSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(TransferDestinationSettings.ExpansionString), replaceProperty == nameof(TransferDestinationSettings.ExpansionString)) switch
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

using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class TransferSavedPositionTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region SavedPositionId

        /// <summary>
        ///     プロパティ SavedPositionId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SavedPositionIdGetAndSetTest_Success()
        {
            var instance = new TransferSavedPosition();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferSavedPosition.SavedPositionId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SavedPositionId = v,
                getter: x => x.SavedPositionId,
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
            var instance = new TransferSavedPosition();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferSavedPosition.IsPreciseCoordinates),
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
            var instance = new TransferSavedPosition();
            var setItem = TransferOption.TransitionNoFade;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(TransferSavedPosition.TransferOption),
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
            var instance = new TransferSavedPosition();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (TransferOption)null!,
                setter: (x, v) => x.TransferOption = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(TransferSavedPosition.TransferOption))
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
            ITransferSavedPositionSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.SavedPositionId;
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
            _ = dto.SavedPositionId;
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
                factory: () => new TransferSavedPosition(),
                instanceVerifier: ValueVerifier<TransferSavedPosition>.AreItemEquals(
                    new TransferSavedPositionSettings()
                )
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
                factory: () => new TransferSavedPosition(settings),
                instanceVerifier: ValueVerifier<TransferSavedPosition>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ITransferSavedPositionSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new TransferSavedPosition(settings),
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
        [TestCase(nameof(TransferSavedPositionSettings.TransferOption))]
        [TestCase(nameof(TransferSavedPosition.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new TransferSavedPosition(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     このコマンドが公開する SavedPositionId, IsPreciseCoordinates, TransferOption を既定値と
        ///     異なる値に設定する。
        /// </summary>
        private static TransferSavedPosition CreateGetNumberTestInstance()
            => new(
                new TransferSavedPositionSettings
                {
                    SavedPositionId = 333,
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
        ///     GetSafetyNumberVariable(1) が 固定値(-10001) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(-10001)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が 位置登録ID を返すこと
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
        ///     GetSafetyNumberVariable(3) が 固定値(0) を返すこと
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
        ///     GetSafetyNumberVariable(4) が 固定値(0) を返すこと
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
        ///     GetSafetyNumberVariable(5) が 場所移動時トランジションオプション と 精密座標フラグ を合成した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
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
                instance: new TransferSavedPosition(),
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
                instance: new TransferSavedPosition(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        /// <summary>
        ///     SetSafetyNumberVariable 検証用インスタンス。
        /// </summary>
        private static TransferSavedPosition CreateSetNumberTestInstance()
            => new(
                new TransferSavedPositionSettings
                {
                    SavedPositionId = 3,
                    IsPreciseCoordinates = false,
                    TransferOption = TransferOption.NoTransition,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1000),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<TransferSavedPosition>(target =>
                    {
                        Assert.AreEqual(-10001, target.GetSafetyNumberVariable(1));
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) が 位置登録ID を更新すること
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
                    nameof(TransferSavedPosition.SavedPositionId),
                },
                instanceVerifier: new ValueVerifier<TransferSavedPosition>(target =>
                    {
                        Assert.AreEqual(2000, target.SavedPositionId);
                        Assert.AreEqual(2000, target.GetSafetyNumberVariable(2));
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 3000),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<TransferSavedPosition>(target =>
                    {
                        Assert.AreEqual(0, target.GetSafetyNumberVariable(3));
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, -1),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<TransferSavedPosition>(target =>
                    {
                        Assert.AreEqual(0, target.GetSafetyNumberVariable(4));
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) が 場所移動時トランジションオプション と 精密座標フラグ を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 0x21),
                expectedNotifyProperties: new[]
                {
                    nameof(TransferSavedPosition.TransferOption),
                    nameof(TransferSavedPosition.IsPreciseCoordinates),
                },
                instanceVerifier: new ValueVerifier<TransferSavedPosition>(target =>
                    {
                        Assert.AreEqual(TransferOption.NoTransitionFade, target.TransferOption);
                        Assert.IsTrue(target.IsPreciseCoordinates);
                        Assert.AreEqual(0x21, target.GetSafetyNumberVariable(5));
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
                instance: new TransferSavedPosition(),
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
                instance: new TransferSavedPosition(),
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
            var left = new TransferSavedPosition(CreateSettingsDto());
            ITransferSavedPositionSettings right = left;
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
            var left = new TransferSavedPosition(CreateSettingsDto());
            ITransferSavedPositionSettings right = CreateSettingsDto();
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
            var left = new TransferSavedPosition(CreateSettingsDto());
            ITransferSavedPositionSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(TransferSavedPositionSettings.SavedPositionId))]
        [TestCase(nameof(TransferSavedPositionSettings.IsPreciseCoordinates))]
        [TestCase(nameof(TransferSavedPositionSettings.TransferOption))]
        [TestCase(nameof(TransferSavedPosition.Indent))]
        [TestCase(nameof(TransferSavedPosition.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new TransferSavedPosition(CreateSettingsDto());
            ITransferSavedPositionSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new TransferSavedPosition(CreateSettingsDto());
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
            var left = new TransferSavedPosition(CreateSettingsDto());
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
            var left = new TransferSavedPosition(CreateSettingsDto());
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
            var instance = new TransferSavedPosition(CreateSettingsDto());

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
        private static TransferSavedPositionSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new TransferSavedPositionSettings
            {
                SavedPositionId = replaceProperty != nameof(TransferSavedPositionSettings.SavedPositionId)
                    ? 3
                    : 4,
                IsPreciseCoordinates = replaceProperty != nameof(TransferSavedPositionSettings.IsPreciseCoordinates)
                    ? true
                    : false,
                TransferOption = (nullProperty == nameof(TransferSavedPositionSettings.TransferOption), replaceProperty == nameof(TransferSavedPositionSettings.TransferOption)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => TransferOption.TransitionNoFade,
                    (  false, true ) => TransferOption.NoTransitionFade,
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(TransferSavedPositionSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(TransferSavedPositionSettings.ExpansionString), replaceProperty == nameof(TransferSavedPositionSettings.ExpansionString)) switch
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

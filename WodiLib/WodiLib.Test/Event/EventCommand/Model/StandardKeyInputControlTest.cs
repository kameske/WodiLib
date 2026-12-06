using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class StandardKeyInputControlTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region KeyType

        /// <summary>
        ///     プロパティ KeyType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void KeyTypeGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = StandardKeyInputControlType.NgMoveOkInput;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.KeyType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.KeyType = v,
                getter: x => x.KeyType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ KeyType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void KeyTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new StandardKeyInputControl();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (StandardKeyInputControlType)null!,
                setter: (x, v) => x.KeyType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(StandardKeyInputControl.KeyType))
                )
            );
        }

        #endregion

        #region IsControlOk

        /// <summary>
        ///     プロパティ IsControlOk の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsControlOkGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.IsControlOk),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsControlOk = v,
                getter: x => x.IsControlOk,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsControlCancel

        /// <summary>
        ///     プロパティ IsControlCancel の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsControlCancelGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.IsControlCancel),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsControlCancel = v,
                getter: x => x.IsControlCancel,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsControlSub

        /// <summary>
        ///     プロパティ IsControlSub の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsControlSubGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.IsControlSub),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsControlSub = v,
                getter: x => x.IsControlSub,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsControlUp

        /// <summary>
        ///     プロパティ IsControlUp の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsControlUpGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.IsControlUp),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsControlUp = v,
                getter: x => x.IsControlUp,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsControlLeft

        /// <summary>
        ///     プロパティ IsControlLeft の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsControlLeftGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.IsControlLeft),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsControlLeft = v,
                getter: x => x.IsControlLeft,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsControlRight

        /// <summary>
        ///     プロパティ IsControlRight の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsControlRightGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.IsControlRight),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsControlRight = v,
                getter: x => x.IsControlRight,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsControlDown

        /// <summary>
        ///     プロパティ IsControlDown の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsControlDownGetAndSetTest_Success()
        {
            var instance = new StandardKeyInputControl();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(StandardKeyInputControl.IsControlDown),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsControlDown = v,
                getter: x => x.IsControlDown,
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
            IStandardKeyInputControlSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.KeyType;
            _ = settings.IsControlOk;
            _ = settings.IsControlCancel;
            _ = settings.IsControlSub;
            _ = settings.IsControlUp;
            _ = settings.IsControlLeft;
            _ = settings.IsControlRight;
            _ = settings.IsControlDown;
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
            _ = dto.KeyType;
            _ = dto.IsControlOk;
            _ = dto.IsControlCancel;
            _ = dto.IsControlSub;
            _ = dto.IsControlUp;
            _ = dto.IsControlLeft;
            _ = dto.IsControlRight;
            _ = dto.IsControlDown;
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
                factory: () => new StandardKeyInputControl(),
                instanceVerifier: ValueVerifier<StandardKeyInputControl>.AreItemEquals(
                    new StandardKeyInputControlSettings()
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
                factory: () => new StandardKeyInputControl(settings),
                instanceVerifier: ValueVerifier<StandardKeyInputControl>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IStandardKeyInputControlSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new StandardKeyInputControl(settings),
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
        [TestCase(nameof(StandardKeyInputControlSettings.KeyType))]
        [TestCase(nameof(StandardKeyInputControl.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new StandardKeyInputControl(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new StandardKeyInputControl(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(126 /* EventCommandCode.StandardKeyInputControl.Code */)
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
                instance: new StandardKeyInputControl(
                    new StandardKeyInputControlSettings
                    {
                        KeyType = StandardKeyInputControlType.NgMoveNgInput,
                        IsControlOk = true,
                        IsControlCancel = true,
                        IsControlSub = true,
                        IsControlDown = true,
                        IsControlLeft = true,
                        IsControlRight = true,
                        IsControlUp = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1 + 2 + 4 + 16 + 32 + 64 + 128 + 512)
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
                instance: new StandardKeyInputControl(),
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
                instance: new StandardKeyInputControl(),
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
            var instance = new StandardKeyInputControl(
                new StandardKeyInputControlSettings
                {
                    KeyType = StandardKeyInputControlType.NgMoveOkInput,
                    IsControlOk = false,
                    IsControlCancel = true,
                    IsControlSub = false,
                    IsControlDown = true,
                    IsControlLeft = false,
                    IsControlRight = true,
                    IsControlUp = false,
                }
            );
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 1 + 4 + 32 + 128 + 512),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsControlOk),
                    nameof(instance.IsControlCancel),
                    nameof(instance.IsControlSub),
                    nameof(instance.IsControlDown),
                    nameof(instance.IsControlLeft),
                    nameof(instance.IsControlRight),
                    nameof(instance.IsControlUp),
                    nameof(instance.KeyType),
                },
                instanceVerifier: new ValueVerifier<StandardKeyInputControl>(target =>
                    {
                        Assert.AreEqual(StandardKeyInputControlType.NgMoveNgInput, target.KeyType);
                        Assert.AreEqual(true, target.IsControlOk);
                        Assert.AreEqual(false, target.IsControlCancel);
                        Assert.AreEqual(true, target.IsControlSub);
                        Assert.AreEqual(false, target.IsControlDown);
                        Assert.AreEqual(true, target.IsControlLeft);
                        Assert.AreEqual(false, target.IsControlRight);
                        Assert.AreEqual(true, target.IsControlUp);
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
                instance: new StandardKeyInputControl(),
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
                instance: new StandardKeyInputControl(),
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
            var left = new StandardKeyInputControl(CreateSettingsDto());
            IStandardKeyInputControlSettings right = left;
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
            var left = new StandardKeyInputControl(CreateSettingsDto());
            IStandardKeyInputControlSettings right = CreateSettingsDto();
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
            var left = new StandardKeyInputControl(CreateSettingsDto());
            IStandardKeyInputControlSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(StandardKeyInputControlSettings.KeyType))]
        [TestCase(nameof(StandardKeyInputControlSettings.IsControlOk))]
        [TestCase(nameof(StandardKeyInputControlSettings.IsControlCancel))]
        [TestCase(nameof(StandardKeyInputControlSettings.IsControlSub))]
        [TestCase(nameof(StandardKeyInputControlSettings.IsControlUp))]
        [TestCase(nameof(StandardKeyInputControlSettings.IsControlLeft))]
        [TestCase(nameof(StandardKeyInputControlSettings.IsControlRight))]
        [TestCase(nameof(StandardKeyInputControlSettings.IsControlDown))]
        [TestCase(nameof(StandardKeyInputControl.Indent))]
        [TestCase(nameof(StandardKeyInputControl.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new StandardKeyInputControl(CreateSettingsDto());
            IStandardKeyInputControlSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new StandardKeyInputControl(CreateSettingsDto());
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
            var left = new StandardKeyInputControl(CreateSettingsDto());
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
            var left = new StandardKeyInputControl(CreateSettingsDto());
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
            var instance = new StandardKeyInputControl(CreateSettingsDto());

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
        private static StandardKeyInputControlSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new StandardKeyInputControlSettings
            {
                KeyType = (nullProperty == nameof(StandardKeyInputControlSettings.KeyType), replaceProperty == nameof(StandardKeyInputControlSettings.KeyType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => StandardKeyInputControlType.NgMoveOkInput,
                    (  false, true ) => StandardKeyInputControlType.NgMoveNgInput,
                    (  true,  _    ) => null!,
                },
                IsControlOk = replaceProperty != nameof(StandardKeyInputControlSettings.IsControlOk)
                    ? true
                    : false,
                IsControlCancel = replaceProperty != nameof(StandardKeyInputControlSettings.IsControlCancel)
                    ? true
                    : false,
                IsControlSub = replaceProperty != nameof(StandardKeyInputControlSettings.IsControlSub)
                    ? true
                    : false,
                IsControlUp = replaceProperty != nameof(StandardKeyInputControlSettings.IsControlUp)
                    ? true
                    : false,
                IsControlLeft = replaceProperty != nameof(StandardKeyInputControlSettings.IsControlLeft)
                    ? true
                    : false,
                IsControlRight = replaceProperty != nameof(StandardKeyInputControlSettings.IsControlRight)
                    ? true
                    : false,
                IsControlDown = replaceProperty != nameof(StandardKeyInputControlSettings.IsControlDown)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(StandardKeyInputControlSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(StandardKeyInputControlSettings.ExpansionString), replaceProperty == nameof(StandardKeyInputControlSettings.ExpansionString)) switch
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

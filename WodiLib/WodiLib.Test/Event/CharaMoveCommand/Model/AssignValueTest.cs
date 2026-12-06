using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using WodiLib.Cmn;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;
using WodiLib.Test.Tools.TestData;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class AssignValueTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region ValueLengthByte

        /// <summary>
        ///     プロパティ ValueLengthByte の取得に成功すること。
        /// </summary>
        [Test]
        public static void ValueLengthByteGetTest_Success()
        {
            propertyTestHelper.PropertyGetSuccess(
                instance: new AssignValue(CreateSettingsDto()),
                getter: target => target.ValueLengthByte,
                getValueVerifier: ValueVerifier<byte>.AreEquals(2)
            );
        }

        #endregion

        #region ValueLength

        /// <summary>
        ///     プロパティ ValueLength の取得に成功すること。
        /// </summary>
        [Test]
        public static void ValueLengthGetTest_Success()
        {
            propertyTestHelper.PropertyGetSuccess(
                instance: new AssignValue(CreateSettingsDto()),
                getter: target => target.ValueLength,
                getValueVerifier: ValueVerifier<int>.AreEquals(2)
            );
        }

        #endregion

        #region ListCommandValues

        /// <summary>
        ///     プロパティ ListCommandValues の取得に成功すること。
        /// </summary>
        [Test]
        public static void ListCommandValuesGetTest_Success()
        {
            VariableAddress targetAddress = new CalledEventVariableAddress(1100003);
            CharaMoveCommandValue value = 21;
            propertyTestHelper.PropertyGetSuccess(
                instance: new AssignValue(
                    new AssignValueSettings
                    {
                        TargetAddress = targetAddress,
                        Value = value,
                    }
                ),
                getter: target => target.ListCommandValues,
                getValueVerifier: new ValueVerifier<IReadOnlyList<CharaMoveCommandValue>>(actual =>
                    {
                        Assert.AreEqual(2, actual.Count);
                        Assert.AreEqual(targetAddress.RawValue, actual[0].RawValue);
                        Assert.AreEqual(value.RawValue, actual[1].RawValue);
                    }
                )
            );
        }

        #endregion

        #region CommandCode

        /// <summary>
        ///     プロパティ CommandCode の取得に成功すること。
        /// </summary>
        [Test]
        public static void CommandCodeGetTest_Success()
        {
            var instance = new AssignValue(
                new AssignValueSettings()
            );
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.CommandCode,
                getValueVerifier: ValueVerifier<CharaMoveCommandCode>.AreEquals(CharaMoveCommandCode.SubstituteValue)
            );
        }

        #endregion

        #region TargetAddress

        /// <summary>
        ///     プロパティ TargetAddress の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TargetAddressGetAndSetTest_Success()
        {
            var instance = new AssignValue();
            VariableAddress setItem = NormalNumberVariableAddress.MaxValue;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(AssignValue.TargetAddress),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TargetAddress = v,
                getter: x => x.TargetAddress,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ TargetAddress に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void TargetAddressSetTest_Failure_PropertyNullException()
        {
            var instance = new AssignValue();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (VariableAddress)null!,
                setter: (x, v) => x.TargetAddress = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(AssignValue.TargetAddress))
                )
            );
        }

        #endregion

        #region Value

        /// <summary>
        ///     プロパティ Value の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ValueGetAndSetTest_Success()
        {
            var instance = new AssignValue();
            CharaMoveCommandValue setItem = CharaMoveCommandValue.SafetyMaxValue;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(AssignValue.Value),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Value = v,
                getter: x => x.Value,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Value に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void ValueSetTest_Failure_PropertyNullException()
        {
            var instance = new AssignValue();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (CharaMoveCommandValue)null!,
                setter: (x, v) => x.Value = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(AssignValue.Value))
                )
            );
        }

        #endregion

        #endregion

        #region internal

        #region Owner

        /// <summary>
        ///     プロパティ Owner の取得・編集に成功すること。
        /// </summary>
        /// <remarks>
        ///     Owner 自体の変更は通知しない。TargetAddress が通常の変数のため、TargetAddress の値も変わらない。
        /// </remarks>
        [Test]
        public static void OwnerGetAndSetTest_Success()
        {
            var instance = new AssignValue();
            var setItem = TargetAddressOwner.CommonEvent;

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = setItem,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<AssignValue>(target => { Assert.AreEqual(setItem, target.Owner); }
                )
            );
        }

        /// <summary>
        ///     プロパティ Owner に null を設定しても例外が発生せず、値が null になること。
        /// </summary>
        [Test]
        public static void OwnerSetTest_Success_SetNullValue()
        {
            var instance = new AssignValue { Owner = TargetAddressOwner.MapEvent };

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = null,
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<AssignValue>(target => { Assert.AreEqual(null, target.Owner); }
                )
            );
        }

        /// <summary>
        ///     呼び出し元イベントの変数を指定しているときに Owner を変更すると、
        ///     値が変わる TargetAddress の変更が通知されること。
        /// </summary>
        [Test]
        public static void OwnerSetTest_Success_TargetAddressChanged()
        {
            var instance = new AssignValue(new AssignValueSettings { TargetAddress = 1100000 });

            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.Owner = TargetAddressOwner.CommonEvent,
                expectedNotifyProperties: new[] { nameof(AssignValue.TargetAddress) },
                instanceVerifier: new ValueVerifier<AssignValue>(target =>
                    Assert.AreEqual(1600000, target.TargetAddress.RawValue)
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
            IAssignValueSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TargetAddress;
            _ = settings.Value;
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
            _ = dto.TargetAddress;
            _ = dto.Value;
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
                factory: () => new AssignValue(),
                instanceVerifier: ValueVerifier<AssignValue>.AreItemEquals(new AssignValueSettings())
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
                factory: () => new AssignValue(settings),
                instanceVerifier: ValueVerifier<AssignValue>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IAssignValueSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new AssignValue(settings),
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
        [TestCase(nameof(AssignValueSettings.TargetAddress))]
        [TestCase(nameof(AssignValueSettings.Value))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new AssignValue(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        #endregion

        #region Value

        /// <summary>
        ///     コンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_Value_Success()
        {
            CharaMoveCommandValue value = 30;
            constructorTestHelper.ConstructorSuccess(
                factory: () => new AssignValue(value),
                instanceVerifier: new ValueVerifier<AssignValue>(instance =>
                    {
                        Assert.AreEqual(value, instance.Value);
                        Assert.AreEqual(NormalNumberVariableAddress.MinValue, instance.TargetAddress.RawValue);
                        Assert.AreEqual(null, instance.Owner);
                    }
                )
            );
        }

        /// <summary>
        ///     value が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_Value_Failure_NullArgs()
        {
            CharaMoveCommandValue value = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new AddValue(value),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        #endregion

        #endregion

        #region Methods

        #region EditableClass

        #region public

        #region GetNumberValue

        /// <summary>
        ///     メソッド GetNumberValue が正常に処理され、意図した結果が取得されること
        /// </summary>
        [TestCase(0)]
        [TestCase(1)]
        public static void GetNumberValueTest_Success(int index)
        {
            var instance = new AssignValue(
                new AssignValueSettings
                {
                    TargetAddress = 2000123,
                    Value = 230,
                }
            );
            pureFunctionTestHelper.PureFuncSuccess(
                instance,
                execFunc: target => target.GetNumberValue(index),
                resultValueVerifier: new ValueVerifier<CharaMoveCommandValue>(actual =>
                    {
                        switch (index)
                        {
                            case 0:
                                Assert.AreEqual(instance.TargetAddress.RawValue, actual.RawValue);
                                break;
                            case 1:
                                Assert.AreEqual(instance.Value, actual);
                                break;
                            default:
                                Assert.Fail();
                                break;
                        }
                    }
                )
            );
        }

        /// <summary>
        ///     index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void GetNumberValueTest_Failure_OutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new AssignValue(CreateSettingsDto()),
                execFunc: target => target.GetNumberValue(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetNumberValue

        /// <summary>
        ///     処理が正常に終了すること
        /// </summary>
        [TestCase(0, 2012345)]
        [TestCase(1, 54321)]
        public static void SetNumberValueTest_Success(int index, int rawValue)
        {
            CharaMoveCommandValue value = rawValue;
            VariableAddress beforeTargetAddress = 2000123;
            CharaMoveCommandValue beforeValue = 230;

            var expectedNotifyProperties = new List<string>();
            switch (index)
            {
                case 0:
                    expectedNotifyProperties.Add(nameof(AssignValue.TargetAddress));
                    break;
                case 1:
                    expectedNotifyProperties.Add(nameof(AssignValue.Value));
                    break;
            }

            impureActionTestHelper.ImpureActionSuccess(
                instance: new AssignValue(
                    new AssignValueSettings
                    {
                        TargetAddress = beforeTargetAddress,
                        Value = beforeValue,
                    }
                ),
                execAction: target => target.SetNumberValue(index, value),
                expectedNotifyProperties,
                instanceVerifier: new ValueVerifier<AssignValue>(instance =>
                    {
                        // TargetAddress
                        Assert.AreEqual(
                            instance.TargetAddress.RawValue,
                            index == 0
                                ? value.RawValue
                                : beforeTargetAddress.RawValue
                        );

                        // Value
                        Assert.AreEqual(
                            instance.Value.RawValue,
                            index == 1
                                ? value.RawValue
                                : beforeValue.RawValue
                        );
                    }
                )
            );
        }

        /// <summary>
        ///     value が null のとき、
        ///     ArgumentNullException が発生すること
        /// </summary>
        [Test]
        public static void SetNumberValueTest_Failure_NullArgs()
        {
            const int index = 0;
            CharaMoveCommandValue value = null!;

            impureActionTestHelper.ImpureActionFailure(
                instance: new AssignValue(CreateSettingsDto()),
                execAction: target => target.SetNumberValue(index, value),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        /// <summary>
        ///     index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void SetNumberValueTest_Failure_OutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new AssignValue(CreateSettingsDto()),
                execAction: target => target.SetNumberValue(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region ItemEquals

        #region Settings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_Settings_True_SameObject()
        {
            var left = new AssignValue(CreateSettingsDto());
            IAssignValueSettings right = left;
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
            var left = new AssignValue(CreateSettingsDto());
            IAssignValueSettings right = CreateSettingsDto();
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
            var left = new AssignValue(CreateSettingsDto());
            IAssignValueSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(AssignValueSettings.TargetAddress))]
        [TestCase(nameof(AssignValueSettings.Value))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new AssignValue(CreateSettingsDto());
            IAssignValueSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        #endregion

        #region ICharaMoveCommandSettings

        /// <summary>
        ///     対象インスタンスと other が同じインスタンスの場合 true が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_ICharaMoveCommandSettings_True_SameObject()
        {
            var left = new AssignValue(CreateSettingsDto());
            ICharaMoveCommandSettings right = left;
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
        public static void ItemEqualsTest_ICharaMoveCommandSettings_True_EqualityObject()
        {
            var left = new AssignValue(CreateSettingsDto());
            ICharaMoveCommandSettings right = CreateSettingsDto();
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
        public static void ItemEqualsTest_ICharaMoveCommandSettings_False_NullObject()
        {
            var left = new AssignValue(CreateSettingsDto());
            ICharaMoveCommandSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(AssignValueSettings.TargetAddress))]
        [TestCase(nameof(AssignValueSettings.Value))]
        public static void ItemEqualsTest_ICharaMoveCommandSettings_False_DifferProperty(string replaceProperty)
        {
            var left = new AssignValue(CreateSettingsDto());
            ICharaMoveCommandSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        private static readonly object[][]
            ItemEqualsTest_ICharaMoveCommandSettings_False_DifferenceCommand_TestCaseSource =
                CharaMoveCommandTestData.CreateAllCharaMoveCommandList(nameof(AssignValue))
                    .Select(command => new object[] { command })
                    .ToArray();

        /// <summary>
        ///     異なるキャラ動作指定コマンドの設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCaseSource(nameof(ItemEqualsTest_ICharaMoveCommandSettings_False_DifferenceCommand_TestCaseSource))]
        public static void ItemEqualsTest_ICharaMoveCommandSettings_False_DifferenceCommand(
            IReadOnlyCharaMoveCommand right
        )
        {
            var left = new AssignValue(CreateSettingsDto());
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        #endregion

        #endregion

        #region TryCastXXX

        /// <summary>
        ///     自クラスへの TryCast が成功すること。
        /// </summary>
        [Test]
        public static void TryCastAssignValueTest_True()
        {
            AssignValue? casted = null;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: new AssignValue(CreateSettingsDto()),
                execFunc: target => target.TryCastAssignValue(out casted),
                resultValueVerifier: ValueVerifier<bool>.AreEquals(true)
            );

            Assert.NotNull(casted);
        }

        /// <summary>
        ///     異なるクラスへの TryCast が失敗すること。
        /// </summary>
        [Test]
        public static void TryCastMoveDownTest_False()
        {
            MoveDown? casted = null;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: new AssignValue(CreateSettingsDto()),
                execFunc: target => target.TryCastMoveDown(out casted),
                resultValueVerifier: ValueVerifier<bool>.AreEquals(false)
            );

            Assert.Null(casted);
        }

        #endregion

        #region DeepClone

        /// <summary>
        ///     ディープコピーがコピー元と同一値であること。
        /// </summary>
        [Test]
        public static void DeepCloneTest()
        {
            var instance = new AssignValue(CreateSettingsDto());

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
        private static AssignValueSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new AssignValueSettings
            {
                TargetAddress = (nullProperty == nameof(AssignValueSettings.TargetAddress), replaceProperty == nameof(AssignValueSettings.TargetAddress)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => NormalNumberVariableAddress.MinValue,
                    (  false, true ) => CalledEventVariableAddress.MaxValue,
                    (  true,  _    ) => null!,
                },
                Value = (nullProperty == nameof(AssignValueSettings.Value), replaceProperty == nameof(AssignValueSettings.Value)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => CharaMoveCommandValue.SafetyMinValue,
                    (  false, true ) => CharaMoveCommandValue.MaxValue,
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

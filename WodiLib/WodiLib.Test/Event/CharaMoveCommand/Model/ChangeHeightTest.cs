using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;
using WodiLib.Test.Tools.TestData;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class ChangeHeightTest : TestFixtureBase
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
                instance: new ChangeHeight(CreateSettingsDto()),
                getter: target => target.ValueLengthByte,
                getValueVerifier: ValueVerifier<byte>.AreEquals(1)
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
                instance: new ChangeHeight(CreateSettingsDto()),
                getter: target => target.ValueLength,
                getValueVerifier: ValueVerifier<int>.AreEquals(1)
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
            CharaMoveCommandValue height = 3;
            propertyTestHelper.PropertyGetSuccess(
                instance: new ChangeHeight(
                    new ChangeHeightSettings
                    {
                        Height = height,
                    }
                ),
                getter: target => target.ListCommandValues,
                getValueVerifier: new ValueVerifier<IReadOnlyList<CharaMoveCommandValue>>(actual =>
                    {
                        Assert.AreEqual(1, actual.Count);
                        Assert.AreEqual(height.RawValue, actual[0].RawValue);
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
            var instance = new ChangeHeight(
                new ChangeHeightSettings()
            );
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.CommandCode,
                getValueVerifier: ValueVerifier<CharaMoveCommandCode>.AreEquals(CharaMoveCommandCode.ChangeHeight)
            );
        }

        #endregion

        #region Height

        /// <summary>
        ///     プロパティ Height の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void HeightGetAndSetTest_Success()
        {
            var instance = new ChangeHeight();
            CharaMoveCommandValue setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(ChangeHeight.Height),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Height = v,
                getter: x => x.Height,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Height に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void HeightSetTest_Failure_PropertyNullException()
        {
            var instance = new ChangeHeight();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (CharaMoveCommandValue)null!,
                setter: (x, v) => x.Height = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(ChangeHeight.Height))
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
            IChangeHeightSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.Height;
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
            _ = dto.Height;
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
                factory: () => new ChangeHeight(),
                instanceVerifier: ValueVerifier<ChangeHeight>.AreItemEquals(new ChangeHeightSettings())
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
                factory: () => new ChangeHeight(settings),
                instanceVerifier: ValueVerifier<ChangeHeight>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IChangeHeightSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeHeight(settings),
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
        [TestCase(nameof(ChangeHeightSettings.Height))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeHeight(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        #endregion

        #region Height

        /// <summary>
        ///     コンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_Height_Success()
        {
            CharaMoveCommandValue height = 2;
            constructorTestHelper.ConstructorSuccess(
                factory: () => new ChangeHeight(height),
                instanceVerifier: new ValueVerifier<ChangeHeight>(instance =>
                    {
                        Assert.AreEqual(height, instance.Height);
                    }
                )
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_Height_Failure_NullArgs()
        {
            CharaMoveCommandValue height = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new ChangeHeight(height),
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
        public static void GetNumberValueTest_Success(int index)
        {
            var instance = new ChangeHeight(
                new ChangeHeightSettings
                {
                    Height = 4,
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
                                Assert.AreEqual(instance.Height, actual);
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
        [TestCase(1)]
        public static void GetNumberValueTest_Failure_OutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new ChangeHeight(CreateSettingsDto()),
                execFunc: target => target.GetNumberValue(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region SetNumberValue

        /// <summary>
        ///     処理が正常に終了すること
        /// </summary>
        [TestCase(0, 10)]
        public static void SetNumberValueTest_Success(int index, int rawValue)
        {
            CharaMoveCommandValue value = rawValue;
            CharaMoveCommandValue beforeHeight = 4;

            var expectedNotifyProperties = new List<string>();
            switch (index)
            {
                case 0:
                    expectedNotifyProperties.Add(nameof(ChangeHeight.Height));
                    break;
            }

            impureActionTestHelper.ImpureActionSuccess(
                instance: new ChangeHeight(
                    new ChangeHeightSettings
                    {
                        Height = beforeHeight,
                    }
                ),
                execAction: target => target.SetNumberValue(index, value),
                expectedNotifyProperties,
                instanceVerifier: new ValueVerifier<ChangeHeight>(instance =>
                    {
                        // Height
                        Assert.AreEqual(
                            instance.Height.RawValue,
                            index == 0
                                ? value.RawValue
                                : beforeHeight.RawValue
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
                instance: new ChangeHeight(CreateSettingsDto()),
                execAction: target => target.SetNumberValue(index, value),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentNullException))
            );
        }

        /// <summary>
        ///     index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void SetNumberValueTest_Failure_OutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new ChangeHeight(CreateSettingsDto()),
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
            var left = new ChangeHeight(CreateSettingsDto());
            IChangeHeightSettings right = left;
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
            var left = new ChangeHeight(CreateSettingsDto());
            IChangeHeightSettings right = CreateSettingsDto();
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
            var left = new ChangeHeight(CreateSettingsDto());
            IChangeHeightSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(ChangeHeightSettings.Height))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new ChangeHeight(CreateSettingsDto());
            IChangeHeightSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new ChangeHeight(CreateSettingsDto());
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
            var left = new ChangeHeight(CreateSettingsDto());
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
            var left = new ChangeHeight(CreateSettingsDto());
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
        [TestCase(nameof(ChangeHeightSettings.Height))]
        public static void ItemEqualsTest_ICharaMoveCommandSettings_False_DifferProperty(string replaceProperty)
        {
            var left = new ChangeHeight(CreateSettingsDto());
            ICharaMoveCommandSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        private static readonly object[][]
            ItemEqualsTest_ICharaMoveCommandSettings_False_DifferenceCommand_TestCaseSource =
                CharaMoveCommandTestData.CreateAllCharaMoveCommandList(nameof(ChangeHeight))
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
            var left = new ChangeHeight(CreateSettingsDto());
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
        public static void TryCastChangeHeightTest_True()
        {
            ChangeHeight? casted = null;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: new ChangeHeight(CreateSettingsDto()),
                execFunc: target => target.TryCastChangeHeight(out casted),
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
                instance: new ChangeHeight(CreateSettingsDto()),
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
            var instance = new ChangeHeight(CreateSettingsDto());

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
        private static ChangeHeightSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new ChangeHeightSettings
            {
                Height = (nullProperty == nameof(ChangeHeightSettings.Height), replaceProperty == nameof(ChangeHeightSettings.Height)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => 4,
                    (  false, true ) => 5,
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

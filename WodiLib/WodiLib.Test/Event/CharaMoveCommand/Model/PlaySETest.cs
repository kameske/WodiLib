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
    public class PlaySETest : TestFixtureBase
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
                instance: new PlaySE(CreateSettingsDto()),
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
                instance: new PlaySE(CreateSettingsDto()),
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
            CharaMoveCommandValue soundId = 6;
            propertyTestHelper.PropertyGetSuccess(
                instance: new PlaySE(
                    new PlaySESettings
                    {
                        SoundId = soundId,
                    }
                ),
                getter: target => target.ListCommandValues,
                getValueVerifier: new ValueVerifier<IReadOnlyList<CharaMoveCommandValue>>(actual =>
                    {
                        Assert.AreEqual(1, actual.Count);
                        Assert.AreEqual(soundId.RawValue, actual[0].RawValue);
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
            var instance = new PlaySE(
                new PlaySESettings()
            );
            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: target => target.CommandCode,
                getValueVerifier: ValueVerifier<CharaMoveCommandCode>.AreEquals(CharaMoveCommandCode.PlaySE)
            );
        }

        #endregion

        #region SoundId

        /// <summary>
        ///     プロパティ SoundId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SoundIdGetAndSetTest_Success()
        {
            var instance = new PlaySE();
            CharaMoveCommandValue setItem = 1;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PlaySE.SoundId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SoundId = v,
                getter: x => x.SoundId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ SoundId に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void SoundIdSetTest_Failure_PropertyNullException()
        {
            var instance = new PlaySE();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (CharaMoveCommandValue)null!,
                setter: (x, v) => x.SoundId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(PlaySE.SoundId))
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
            IPlaySESettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.SoundId;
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
            _ = dto.SoundId;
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
                factory: () => new PlaySE(),
                instanceVerifier: ValueVerifier<PlaySE>.AreItemEquals(new PlaySESettings())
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
                factory: () => new PlaySE(settings),
                instanceVerifier: ValueVerifier<PlaySE>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IPlaySESettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new PlaySE(settings),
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
        [TestCase(nameof(PlaySESettings.SoundId))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new PlaySE(CreateSettingsDto(nullProperty: nullProperty)),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentException),
                    ErrorMessage.NotNull($"settings.{nullProperty}")
                )
            );
        }

        #endregion

        #region SoundId

        /// <summary>
        ///     コンストラクタが正常に終了すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SoundId_Success()
        {
            CharaMoveCommandValue soundId = 1;
            constructorTestHelper.ConstructorSuccess(
                factory: () => new PlaySE(soundId),
                instanceVerifier: new ValueVerifier<PlaySE>(instance => { Assert.AreEqual(soundId, instance.SoundId); })
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SoundId_Failure_NullArgs()
        {
            IPlaySESettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new PlaySE(settings),
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(ArgumentNullException),
                    ErrorMessage.NotNull(nameof(settings))
                )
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
            var instance = new PlaySE(
                new PlaySESettings
                {
                    SoundId = 1,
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
                                Assert.AreEqual(instance.SoundId, actual);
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
                instance: new PlaySE(CreateSettingsDto()),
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
            CharaMoveCommandValue beforeSoundId = 1;

            var expectedNotifyProperties = new List<string>();
            switch (index)
            {
                case 0:
                    expectedNotifyProperties.Add(nameof(PlaySE.SoundId));
                    break;
            }

            impureActionTestHelper.ImpureActionSuccess(
                instance: new PlaySE(
                    new PlaySESettings
                    {
                        SoundId = beforeSoundId,
                    }
                ),
                execAction: target => target.SetNumberValue(index, value),
                expectedNotifyProperties,
                instanceVerifier: new ValueVerifier<PlaySE>(instance =>
                    {
                        // SoundId
                        Assert.AreEqual(
                            instance.SoundId.RawValue,
                            index == 0
                                ? value.RawValue
                                : beforeSoundId.RawValue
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
                instance: new PlaySE(CreateSettingsDto()),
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
                instance: new PlaySE(CreateSettingsDto()),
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
            var left = new PlaySE(CreateSettingsDto());
            IPlaySESettings right = left;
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
            var left = new PlaySE(CreateSettingsDto());
            IPlaySESettings right = CreateSettingsDto();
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
            var left = new PlaySE(CreateSettingsDto());
            IPlaySESettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(PlaySESettings.SoundId))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new PlaySE(CreateSettingsDto());
            IPlaySESettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new PlaySE(CreateSettingsDto());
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
            var left = new PlaySE(CreateSettingsDto());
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
            var left = new PlaySE(CreateSettingsDto());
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
        [TestCase(nameof(PlaySESettings.SoundId))]
        public static void ItemEqualsTest_ICharaMoveCommandSettings_False_DifferProperty(string replaceProperty)
        {
            var left = new PlaySE(CreateSettingsDto());
            ICharaMoveCommandSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        private static readonly object[][]
            ItemEqualsTest_ICharaMoveCommandSettings_False_DifferenceCommand_TestCaseSource =
                CharaMoveCommandTestData.CreateAllCharaMoveCommandList(nameof(PlaySE))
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
            var left = new PlaySE(CreateSettingsDto());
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
        public static void TryCastPlaySETest_True()
        {
            PlaySE? casted = null;

            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PlaySE(CreateSettingsDto()),
                execFunc: target => target.TryCastPlaySE(out casted),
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
                instance: new PlaySE(CreateSettingsDto()),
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
            var instance = new PlaySE(CreateSettingsDto());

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
        private static PlaySESettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new PlaySESettings
            {
                SoundId = (nullProperty == nameof(PlaySESettings.SoundId), replaceProperty == nameof(PlaySESettings.SoundId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => 1,
                    (  false, true ) => 2,
                    (  true,  _    ) => null!,
                },
            };
 // ReSharper restore RedundantTernaryExpression
            // @formatter:on
        }

        #endregion
    }
}

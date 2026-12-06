using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SyntheticVoiceTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region PlaybackSpeed

        /// <summary>
        ///     プロパティ PlaybackSpeed の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PlaybackSpeedGetAndSetTest_Success()
        {
            var instance = new SyntheticVoice();
            var setItem = 110;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SyntheticVoice.PlaybackSpeed),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PlaybackSpeed = v,
                getter: x => x.PlaybackSpeed,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Volume

        /// <summary>
        ///     プロパティ Volume の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void VolumeGetAndSetTest_Success()
        {
            var instance = new SyntheticVoice();
            var setItem = 99;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SyntheticVoice.Volume),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Volume = v,
                getter: x => x.Volume,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region VoiceTone

        /// <summary>
        ///     プロパティ VoiceTone の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void VoiceToneGetAndSetTest_Success()
        {
            var instance = new SyntheticVoice();
            var setItem = 1;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SyntheticVoice.VoiceTone),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.VoiceTone = v,
                getter: x => x.VoiceTone,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Delay

        /// <summary>
        ///     プロパティ Delay の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DelayGetAndSetTest_Success()
        {
            var instance = new SyntheticVoice();
            var setItem = 10;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SyntheticVoice.Delay),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Delay = v,
                getter: x => x.Delay,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region PlaybackText

        /// <summary>
        ///     プロパティ PlaybackText の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PlaybackTextGetAndSetTest_Success()
        {
            var instance = new SyntheticVoice();
            var setItem = "Text";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SyntheticVoice.PlaybackText),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.PlaybackText = v,
                getter: x => x.PlaybackText,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ PlaybackText に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void PlaybackTextSetTest_Failure_PropertyNullException()
        {
            var instance = new SyntheticVoice();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.PlaybackText = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SyntheticVoice.PlaybackText))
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
            ISyntheticVoiceSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.PlaybackSpeed;
            _ = settings.Volume;
            _ = settings.VoiceTone;
            _ = settings.Delay;
            _ = settings.PlaybackText;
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
            _ = dto.PlaybackSpeed;
            _ = dto.Volume;
            _ = dto.VoiceTone;
            _ = dto.Delay;
            _ = dto.PlaybackText;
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
                factory: () => new SyntheticVoice(),
                instanceVerifier: ValueVerifier<SyntheticVoice>.AreItemEquals(new SyntheticVoiceSettings())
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
                factory: () => new SyntheticVoice(settings),
                instanceVerifier: ValueVerifier<SyntheticVoice>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISyntheticVoiceSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SyntheticVoice(settings),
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
        [TestCase(nameof(SyntheticVoiceSettings.PlaybackText))]
        [TestCase(nameof(SyntheticVoice.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SyntheticVoice(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static SyntheticVoice CreateGetNumberTestInstance()
            => new(
                new SyntheticVoiceSettings
                {
                    PlaybackSpeed = 110,
                    Volume = 120,
                    VoiceTone = 130,
                    Delay = 8,
                    PlaybackText = "発声テキスト",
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
                resultValueVerifier: ValueVerifier.AreEquals(141 /* EventCommandCode.SyntheticVoice.Code */)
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
                resultValueVerifier: ValueVerifier.AreEquals(110)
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
                resultValueVerifier: ValueVerifier.AreEquals(120)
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
                resultValueVerifier: ValueVerifier.AreEquals(130)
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
                resultValueVerifier: ValueVerifier.AreEquals(8)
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
                instance: new SyntheticVoice(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     メソッド GetSafetyStringVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("発声テキスト")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new SyntheticVoice(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static SyntheticVoice CreateSetNumberTestInstance()
            => new(
                new SyntheticVoiceSettings
                {
                    PlaybackSpeed = 90,
                    Volume = 110,
                    VoiceTone = 120,
                    Delay = 8,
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
                execAction: target => target.SetSafetyNumberVariable(1, 98),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PlaybackSpeed),
                },
                instanceVerifier: new ValueVerifier<SyntheticVoice>(target =>
                    {
                        Assert.AreEqual(98, target.PlaybackSpeed);
                        Assert.AreEqual(110, target.Volume);
                        Assert.AreEqual(120, target.VoiceTone);
                        Assert.AreEqual(8, target.Delay);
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
                execAction: target => target.SetSafetyNumberVariable(2, 150),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Volume),
                },
                instanceVerifier: new ValueVerifier<SyntheticVoice>(target =>
                    {
                        Assert.AreEqual(90, target.PlaybackSpeed);
                        Assert.AreEqual(150, target.Volume);
                        Assert.AreEqual(120, target.VoiceTone);
                        Assert.AreEqual(8, target.Delay);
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
                execAction: target => target.SetSafetyNumberVariable(3, 200),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.VoiceTone),
                },
                instanceVerifier: new ValueVerifier<SyntheticVoice>(target =>
                    {
                        Assert.AreEqual(90, target.PlaybackSpeed);
                        Assert.AreEqual(110, target.Volume);
                        Assert.AreEqual(200, target.VoiceTone);
                        Assert.AreEqual(8, target.Delay);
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
                execAction: target => target.SetSafetyNumberVariable(4, 17),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.Delay),
                },
                instanceVerifier: new ValueVerifier<SyntheticVoice>(target =>
                    {
                        Assert.AreEqual(90, target.PlaybackSpeed);
                        Assert.AreEqual(110, target.Volume);
                        Assert.AreEqual(120, target.VoiceTone);
                        Assert.AreEqual(17, target.Delay);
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
        [TestCase(5)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SyntheticVoice(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static SyntheticVoice CreateSetStringTestInstance()
            => new(
                new SyntheticVoiceSettings
                {
                    PlaybackText = "発話",
                }
            );

        #region index = 0

        /// <summary>
        ///     メソッド SetSafetyStringVariable が正常に処理されること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "Playback Text"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.PlaybackText),
                },
                instanceVerifier: new ValueVerifier<SyntheticVoice>(target =>
                    {
                        Assert.AreEqual("Playback Text", target.PlaybackText);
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
        [TestCase(1)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SyntheticVoice(),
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
            var left = new SyntheticVoice(CreateSettingsDto());
            ISyntheticVoiceSettings right = left;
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
            var left = new SyntheticVoice(CreateSettingsDto());
            ISyntheticVoiceSettings right = CreateSettingsDto();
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
            var left = new SyntheticVoice(CreateSettingsDto());
            ISyntheticVoiceSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SyntheticVoiceSettings.PlaybackSpeed))]
        [TestCase(nameof(SyntheticVoiceSettings.Volume))]
        [TestCase(nameof(SyntheticVoiceSettings.VoiceTone))]
        [TestCase(nameof(SyntheticVoiceSettings.Delay))]
        [TestCase(nameof(SyntheticVoiceSettings.PlaybackText))]
        [TestCase(nameof(SyntheticVoice.Indent))]
        [TestCase(nameof(SyntheticVoice.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SyntheticVoice(CreateSettingsDto());
            ISyntheticVoiceSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new SyntheticVoice(CreateSettingsDto());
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
            var left = new SyntheticVoice(CreateSettingsDto());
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
            var left = new SyntheticVoice(CreateSettingsDto());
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
            var instance = new SyntheticVoice(CreateSettingsDto());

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
        private static SyntheticVoiceSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SyntheticVoiceSettings
            {
                PlaybackSpeed = replaceProperty != nameof(SyntheticVoiceSettings.PlaybackSpeed)
                    ? 100
                    : 110,
                Volume = replaceProperty != nameof(SyntheticVoiceSettings.Volume)
                    ? 99
                    : 98,
                VoiceTone = replaceProperty != nameof(SyntheticVoiceSettings.VoiceTone)
                    ? 1
                    : 2,
                Delay = replaceProperty != nameof(SyntheticVoiceSettings.Delay)
                    ? 10
                    : 11,
                PlaybackText = (nullProperty == nameof(SyntheticVoiceSettings.PlaybackText), replaceProperty == nameof(SyntheticVoiceSettings.PlaybackText)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "Text",
                    (  false, true ) => "音声テキスト",
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(SyntheticVoiceSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(SyntheticVoiceSettings.ExpansionString), replaceProperty == nameof(SyntheticVoiceSettings.ExpansionString)) switch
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

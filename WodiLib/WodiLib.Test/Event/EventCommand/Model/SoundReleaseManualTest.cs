using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SoundReleaseManualTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region AudioType

        /// <summary>
        ///     プロパティ AudioType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void AudioTypeGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = AudioType.Bgs;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.AudioType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.AudioType = v,
                getter: x => x.AudioType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ AudioType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void AudioTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new SoundReleaseManual();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (AudioType)null!,
                setter: (x, v) => x.AudioType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SoundReleaseManual.AudioType))
                )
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
            var instance = new SoundReleaseManual();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.SoundId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SoundId = v,
                getter: x => x.SoundId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Specification

        /// <summary>
        ///     プロパティ Specification の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SpecificationGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = AudioSpecification.SdbDirect;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.Specification),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Specification = v,
                getter: x => x.Specification,
                expectedNotifyProperties: new[]
                {
                    nameof(instance.NumberVariableCount),
                    nameof(instance.StringVariableCount),
                },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ Specification に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void SpecificationSetTest_Failure_PropertyNullException()
        {
            var instance = new SoundReleaseManual();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (AudioSpecification)null!,
                setter: (x, v) => x.Specification = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SoundReleaseManual.Specification))
                )
            );
        }

        #endregion

        #region FadeTime

        /// <summary>
        ///     プロパティ FadeTime の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FadeTimeGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = 100;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.FadeTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FadeTime = v,
                getter: x => x.FadeTime,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region NumberVariable

        /// <summary>
        ///     プロパティ NumberVariable の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NumberVariableGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = 50;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.NumberVariable),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NumberVariable = v,
                getter: x => x.NumberVariable,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region StartTime

        /// <summary>
        ///     プロパティ StartTime の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StartTimeGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = 60;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.StartTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StartTime = v,
                getter: x => x.StartTime,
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
            var instance = new SoundReleaseManual();
            var setItem = 50;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.Volume),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Volume = v,
                getter: x => x.Volume,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region Frequency

        /// <summary>
        ///     プロパティ Frequency の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FrequencyGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = 50;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.Frequency),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Frequency = v,
                getter: x => x.Frequency,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region LoopPoint

        /// <summary>
        ///     プロパティ LoopPoint の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LoopPointGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.LoopPoint),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LoopPoint = v,
                getter: x => x.LoopPoint,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region AudioFileName

        /// <summary>
        ///     プロパティ AudioFileName の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void AudioFileNameGetAndSetTest_Success()
        {
            var instance = new SoundReleaseManual();
            var setItem = "sound.ogg";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SoundReleaseManual.AudioFileName),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.AudioFileName = v,
                getter: x => x.AudioFileName,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ AudioFileName に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void AudioFileNameSetTest_Failure_PropertyNullException()
        {
            var instance = new SoundReleaseManual();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.AudioFileName = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SoundReleaseManual.AudioFileName))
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
            ISoundReleaseManualSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.ExecType;
            _ = settings.AudioType;
            _ = settings.SoundId;
            _ = settings.Specification;
            _ = settings.FadeTime;
            _ = settings.NumberVariable;
            _ = settings.StartTime;
            _ = settings.Volume;
            _ = settings.Frequency;
            _ = settings.LoopPoint;
            _ = settings.AudioFileName;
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
            _ = dto.ExecType;
            _ = dto.AudioType;
            _ = dto.SoundId;
            _ = dto.Specification;
            _ = dto.FadeTime;
            _ = dto.NumberVariable;
            _ = dto.StartTime;
            _ = dto.Volume;
            _ = dto.Frequency;
            _ = dto.LoopPoint;
            _ = dto.AudioFileName;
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
                factory: () => new SoundReleaseManual(),
                instanceVerifier: ValueVerifier<SoundReleaseManual>.AreItemEquals(new SoundReleaseManualSettings())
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
                factory: () => new SoundReleaseManual(settings),
                instanceVerifier: ValueVerifier<SoundReleaseManual>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISoundReleaseManualSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SoundReleaseManual(settings),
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
        [TestCase(nameof(SoundReleaseManualSettings.AudioType))]
        [TestCase(nameof(SoundReleaseManualSettings.AudioFileName))]
        [TestCase(nameof(SoundReleaseManual.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SoundReleaseManual(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static SoundReleaseManual CreateGetNumberDefaultTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.FileName,
                    FadeTime = 11,
                    NumberVariable = 22,
                    StartTime = 33,
                    Volume = 44,
                    Frequency = 55,
                    LoopPoint = 66,
                    AudioFileName = "bgm.ogg",
                }
            );

        private static SoundReleaseManual CreateGetNumberSdbDirectTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.SdbDirect,
                    FadeTime = 11,
                    NumberVariable = 22,
                    StartTime = 33,
                    Volume = 44,
                    Frequency = 55,
                    LoopPoint = 66,
                    AudioFileName = "bgm.ogg",
                }
            );

        private static SoundReleaseManual CreateGetNumberSdbReferTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.SdbRefer,
                    FadeTime = 11,
                    NumberVariable = 22,
                    StartTime = 33,
                    Volume = 44,
                    Frequency = 55,
                    LoopPoint = 66,
                    AudioFileName = "bgm.ogg",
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
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(140 /* EventCommandCode.Sound.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2 + 1280 + 33554432)
            );
        }

        /// <summary>
        ///     指定方法がSDB直接指定 の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_SdbDirect_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberSdbDirectTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(2 + 1280)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(2) が FadeTime を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(11)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     デフォルト状態（FileName）で、GetSafetyNumberVariable(3) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(4) が StartTime を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(33)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(5) が Volume を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(44)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(6) が Frequency を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(55)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(7) が LoopPoint を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(66)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(8)]
        public static void GetSafetyNumberVariableTest_Failure_Default_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB直接指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(2)]
        public static void GetSafetyNumberVariableTest_SdbDirect_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberSdbDirectTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB変数指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_Failure_SdbRefer_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberSdbReferTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_WithAudioFileName_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberDefaultTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("bgm.ogg")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void GetSafetyStringVariableTest_Failure_Default_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new SoundReleaseManual(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB直接指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_SdbDirect_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberSdbDirectTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB変数指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_SdbRefer_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateGetNumberSdbReferTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static SoundReleaseManual CreateSetNumberDefaultTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.FileName,
                    FadeTime = 10,
                    NumberVariable = 20,
                    StartTime = 30,
                    Volume = 80,
                    Frequency = 90,
                    LoopPoint = 40,
                    AudioFileName = "test.ogg",
                }
            );

        private static SoundReleaseManual CreateSetNumberSdbDirectTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.SdbDirect,
                    FadeTime = 11,
                    NumberVariable = 22,
                    StartTime = 33,
                    Volume = 44,
                    Frequency = 55,
                    LoopPoint = 66,
                    AudioFileName = "bgm.ogg",
                }
            );

        private static SoundReleaseManual CreateSetNumberSdbReferTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.SdbRefer,
                    FadeTime = 11,
                    NumberVariable = 22,
                    StartTime = 33,
                    Volume = 44,
                    Frequency = 55,
                    LoopPoint = 66,
                    AudioFileName = "bgm.ogg",
                }
            );

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(1) は AudioType・SoundId・Specification を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 32 + 1792 + 33554432),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.AudioType),
                    nameof(instance.NumberVariableCount),
                    nameof(instance.SoundId),
                },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual(AudioType.Se, target.AudioType);
                        Assert.AreEqual(7, target.SoundId);
                        Assert.AreEqual(AudioSpecification.FileName, target.Specification);
                        Assert.AreEqual(10, target.FadeTime);
                        Assert.AreEqual(20, target.NumberVariable);
                        Assert.AreEqual(30, target.StartTime);
                        Assert.AreEqual(80, target.Volume);
                        Assert.AreEqual(90, target.Frequency);
                        Assert.AreEqual(40, target.LoopPoint);
                        Assert.AreEqual("test.ogg", target.AudioFileName);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(2) は フェード時間 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 111),
                expectedNotifyProperties: new[] { nameof(instance.FadeTime) },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual(111, target.FadeTime);
                        Assert.AreEqual(AudioType.Bgm, target.AudioType);
                        Assert.AreEqual(AudioSpecification.FileName, target.Specification);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(3) は 参照変数 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 222),
                expectedNotifyProperties: new[] { nameof(instance.NumberVariable) },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual(222, target.NumberVariable);
                        Assert.AreEqual(AudioType.Bgm, target.AudioType);
                        Assert.AreEqual(AudioSpecification.FileName, target.Specification);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(4) は 再生箇所 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 333),
                expectedNotifyProperties: new[] { nameof(instance.StartTime) },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual(333, target.StartTime);
                        Assert.AreEqual(AudioType.Bgm, target.AudioType);
                        Assert.AreEqual(AudioSpecification.FileName, target.Specification);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(5) は 音量 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 444),
                expectedNotifyProperties: new[] { nameof(instance.Volume) },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual(444, target.Volume);
                        Assert.AreEqual(AudioType.Bgm, target.AudioType);
                        Assert.AreEqual(AudioSpecification.FileName, target.Specification);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(6) は 周波数 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 555),
                expectedNotifyProperties: new[] { nameof(instance.Frequency) },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual(555, target.Frequency);
                        Assert.AreEqual(AudioType.Bgm, target.AudioType);
                        Assert.AreEqual(AudioSpecification.FileName, target.Specification);
                    }
                )
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(7) は ループ位置 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index7_Success()
        {
            var instance = CreateSetNumberDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(7, 666),
                expectedNotifyProperties: new[] { nameof(instance.LoopPoint) },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual(666, target.LoopPoint);
                        Assert.AreEqual(AudioType.Bgm, target.AudioType);
                        Assert.AreEqual(AudioSpecification.FileName, target.Specification);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(8)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberDefaultTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB直接指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(2)]
        public static void SetSafetyNumberVariableTest_Failure_SdbDirect_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberSdbDirectTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB変数指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_Failure_SdbRefer_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberSdbReferTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static SoundReleaseManual CreateSetStringDefaultTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    Specification = AudioSpecification.FileName,
                    AudioFileName = "test.ogg",
                }
            );

        private static SoundReleaseManual CreateSetStringSdbDirectTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.SdbDirect,
                    FadeTime = 11,
                    NumberVariable = 22,
                    StartTime = 33,
                    Volume = 44,
                    Frequency = 55,
                    LoopPoint = 66,
                    AudioFileName = "bgm.ogg",
                }
            );

        private static SoundReleaseManual CreateSetStringSdbReferTestInstance()
            => new(
                new SoundReleaseManualSettings
                {
                    AudioType = AudioType.Bgm,
                    SoundId = 5,
                    Specification = AudioSpecification.SdbRefer,
                    FadeTime = 11,
                    NumberVariable = 22,
                    StartTime = 33,
                    Volume = 44,
                    Frequency = 55,
                    LoopPoint = 66,
                    AudioFileName = "bgm.ogg",
                }
            );

        #region index = 0

        /// <summary>
        ///     デフォルト状態で、SetSafetyStringVariable(0) は AudioFileName を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = CreateSetStringDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "changed.ogg"),
                expectedNotifyProperties: new[] { nameof(instance.AudioFileName) },
                instanceVerifier: new ValueVerifier<SoundReleaseManual>(target =>
                    {
                        Assert.AreEqual("changed.ogg", target.AudioFileName);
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
        [TestCase(-1)]
        [TestCase(1)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetStringDefaultTestInstance(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB直接指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_SdbDirect_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetStringSdbDirectTestInstance(),
                execAction: target => target.SetSafetyStringVariable(index, ""),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     指定方法がSDB変数指定の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_SdbRefer_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetStringSdbReferTestInstance(),
                execAction: target => target.SetSafetyStringVariable(index, ""),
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
            var left = new SoundReleaseManual(CreateSettingsDto());
            ISoundReleaseManualSettings right = left;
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
            var left = new SoundReleaseManual(CreateSettingsDto());
            ISoundReleaseManualSettings right = CreateSettingsDto();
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
            var left = new SoundReleaseManual(CreateSettingsDto());
            ISoundReleaseManualSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SoundReleaseManualSettings.AudioType))]
        [TestCase(nameof(SoundReleaseManualSettings.SoundId))]
        [TestCase(nameof(SoundReleaseManualSettings.Specification))]
        [TestCase(nameof(SoundReleaseManualSettings.FadeTime))]
        [TestCase(nameof(SoundReleaseManualSettings.NumberVariable))]
        [TestCase(nameof(SoundReleaseManualSettings.StartTime))]
        [TestCase(nameof(SoundReleaseManualSettings.Volume))]
        [TestCase(nameof(SoundReleaseManualSettings.Frequency))]
        [TestCase(nameof(SoundReleaseManualSettings.LoopPoint))]
        [TestCase(nameof(SoundReleaseManualSettings.AudioFileName))]
        [TestCase(nameof(SoundReleaseManual.Indent))]
        [TestCase(nameof(SoundReleaseManual.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SoundReleaseManual(CreateSettingsDto());
            ISoundReleaseManualSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new SoundReleaseManual(CreateSettingsDto());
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
            var left = new SoundReleaseManual(CreateSettingsDto());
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
            var left = new SoundReleaseManual(CreateSettingsDto());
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
            var instance = new SoundReleaseManual(CreateSettingsDto());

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
        private static SoundReleaseManualSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SoundReleaseManualSettings
            {
                AudioType = (nullProperty == nameof(SoundReleaseManualSettings.AudioType), replaceProperty == nameof(SoundReleaseManualSettings.AudioType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => AudioType.Bgm,
                    (  false, true ) => AudioType.Se,
                    (  true,  _    ) => null!,
                },
                SoundId = replaceProperty != nameof(SoundReleaseManualSettings.SoundId)
                    ? 5
                    : 6,
                Specification = replaceProperty != nameof(SoundReleaseManualSettings.Specification)
                    ? AudioSpecification.FileName
                    : AudioSpecification.SdbRefer,
                FadeTime = replaceProperty != nameof(SoundReleaseManualSettings.FadeTime)
                    ? 10
                    : 11,
                NumberVariable = replaceProperty != nameof(SoundReleaseManualSettings.NumberVariable)
                    ? 20
                    : 21,
                StartTime = replaceProperty != nameof(SoundReleaseManualSettings.StartTime)
                    ? 30
                    : 31,
                Volume = replaceProperty != nameof(SoundReleaseManualSettings.Volume)
                    ? 80
                    : 81,
                Frequency = replaceProperty != nameof(SoundReleaseManualSettings.Frequency)
                    ? 90
                    : 91,
                LoopPoint = replaceProperty != nameof(SoundReleaseManualSettings.LoopPoint)
                    ? 40
                    : 41,
                AudioFileName = (nullProperty == nameof(SoundReleaseManualSettings.AudioFileName), replaceProperty == nameof(SoundReleaseManualSettings.AudioFileName)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "file.ogg",
                    (  false, true ) => "other.ogg",
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(SoundReleaseManualSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(SoundReleaseManualSettings.ExpansionString), replaceProperty == nameof(SoundReleaseManualSettings.ExpansionString)) switch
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

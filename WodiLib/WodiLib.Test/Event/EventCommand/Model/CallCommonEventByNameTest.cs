using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class CallCommonEventByNameTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region Page

        /// <summary>
        ///     プロパティ Page の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void PageGetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.Page),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.Page = v,
                getter: x => x.Page,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsGetReturnValue

        /// <summary>
        ///     プロパティ IsGetReturnValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsGetReturnValueGetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.IsGetReturnValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsGetReturnValue = v,
                getter: x => x.IsGetReturnValue,
                expectedNotifyProperties: new[] { nameof(CallCommonEventByName.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ResultOutputAddress

        /// <summary>
        ///     プロパティ ResultOutputAddress の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ResultOutputAddressGetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 1600032;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.ResultOutputAddress),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ResultOutputAddress = v,
                getter: x => x.ResultOutputAddress,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IntArgValue

        /// <summary>
        ///     プロパティ IntArgValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IntArgValueGetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.IntArgValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IntArgValue = v,
                getter: x => x.IntArgValue,
                expectedNotifyProperties: new[] { nameof(CallCommonEventByName.NumberVariableCount) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region StrArgValue

        /// <summary>
        ///     プロパティ StrArgValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StrArgValueGetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.StrArgValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StrArgValue = v,
                getter: x => x.StrArgValue,
                expectedNotifyProperties: new[]
                {
                    nameof(CallCommonEventByName.NumberVariableCount),
                    nameof(CallCommonEventByName.StringVariableCount),
                },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IntArgList

        /// <summary>
        ///     プロパティ IntArgList の取得に成功すること。
        /// </summary>
        [Test]
        public static void IntArgListGetTest_Success()
        {
            var instance = new CallCommonEventByName();

            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: x => x.IntArgList,
                getValueVerifier: ValueVerifier<CommonEventIntArgList>.IsType(typeof(CommonEventIntArgList))
            );
        }

        #endregion

        #region IntArg1

        /// <summary>
        ///     プロパティ IntArg1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IntArg1GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 100;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.IntArg1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IntArg1 = v,
                getter: x => x.IntArg1,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IntArg2

        /// <summary>
        ///     プロパティ IntArg2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IntArg2GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 200;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.IntArg2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IntArg2 = v,
                getter: x => x.IntArg2,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IntArg3

        /// <summary>
        ///     プロパティ IntArg3 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IntArg3GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 300;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.IntArg3),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IntArg3 = v,
                getter: x => x.IntArg3,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IntArg4

        /// <summary>
        ///     プロパティ IntArg4 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IntArg4GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 400;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.IntArg4),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IntArg4 = v,
                getter: x => x.IntArg4,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IntArg5

        /// <summary>
        ///     プロパティ IntArg5 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IntArg5GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 500;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.IntArg5),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IntArg5 = v,
                getter: x => x.IntArg5,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region StrArgList

        /// <summary>
        ///     プロパティ StrArgList の取得に成功すること。
        /// </summary>
        [Test]
        public static void StrArgListGetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();

            propertyTestHelper.PropertyGetSuccess(
                instance,
                getter: x => x.StrArgList,
                getValueVerifier: ValueVerifier<CommonEventStrArgList>.IsType(typeof(CommonEventStrArgList))
            );
        }

        #endregion

        #region StringArg1

        /// <summary>
        ///     プロパティ StringArg1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StringArg1GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            IntOrStr setItem = "a";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.StringArg1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StringArg1 = v,
                getter: x => x.StringArg1,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ StringArg1 に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void StringArg1SetTest_Failure_PropertyNullException()
        {
            var instance = new CallCommonEventByName();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.StringArg1 = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CallCommonEventByName.StringArg1))
                )
            );
        }

        #endregion

        #region StringArg2

        /// <summary>
        ///     プロパティ StringArg2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StringArg2GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            IntOrStr setItem = "b";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.StringArg2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StringArg2 = v,
                getter: x => x.StringArg2,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ StringArg2 に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void StringArg2SetTest_Failure_PropertyNullException()
        {
            var instance = new CallCommonEventByName();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.StringArg2 = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CallCommonEventByName.StringArg2))
                )
            );
        }

        #endregion

        #region StringArg3

        /// <summary>
        ///     プロパティ StringArg3 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StringArg3GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            IntOrStr setItem = "c";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.StringArg3),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StringArg3 = v,
                getter: x => x.StringArg3,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ StringArg3 に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void StringArg3SetTest_Failure_PropertyNullException()
        {
            var instance = new CallCommonEventByName();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.StringArg3 = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CallCommonEventByName.StringArg3))
                )
            );
        }

        #endregion

        #region StringArg4

        /// <summary>
        ///     プロパティ StringArg4 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StringArg4GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            IntOrStr setItem = "d";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.StringArg4),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StringArg4 = v,
                getter: x => x.StringArg4,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ StringArg4 に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void StringArg4SetTest_Failure_PropertyNullException()
        {
            var instance = new CallCommonEventByName();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.StringArg4 = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CallCommonEventByName.StringArg4))
                )
            );
        }

        #endregion

        #region StringArg5

        /// <summary>
        ///     プロパティ StringArg5 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void StringArg5GetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = 3000002;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.StringArg5),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.StringArg5 = v,
                getter: x => x.StringArg5,
                expectedNotifyProperties: Array.Empty<string>(),
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region EventName

        /// <summary>
        ///     プロパティ EventName の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void EventNameGetAndSetTest_Success()
        {
            var instance = new CallCommonEventByName();
            var setItem = "Event1";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CallCommonEventByName.EventName),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.EventName = v,
                getter: x => x.EventName,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ EventName に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void EventNameSetTest_Failure_PropertyNullException()
        {
            var instance = new CallCommonEventByName();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.EventName = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CallCommonEventByName.EventName))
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
            ICallCommonEventByNameSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.Page;
            _ = settings.IsGetReturnValue;
            _ = settings.ResultOutputAddress;
            _ = settings.IntArgValue;
            _ = settings.StrArgValue;
            _ = settings.IntArg1;
            _ = settings.IntArg2;
            _ = settings.IntArg3;
            _ = settings.IntArg4;
            _ = settings.IntArg5;
            _ = settings.StringArg1;
            _ = settings.StringArg2;
            _ = settings.StringArg3;
            _ = settings.StringArg4;
            _ = settings.StringArg5;
            _ = settings.EventName;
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
            _ = dto.Page;
            _ = dto.IsGetReturnValue;
            _ = dto.ResultOutputAddress;
            _ = dto.IntArgValue;
            _ = dto.StrArgValue;
            _ = dto.IntArg1;
            _ = dto.IntArg2;
            _ = dto.IntArg3;
            _ = dto.IntArg4;
            _ = dto.IntArg5;
            _ = dto.StringArg1;
            _ = dto.StringArg2;
            _ = dto.StringArg3;
            _ = dto.StringArg4;
            _ = dto.StringArg5;
            _ = dto.EventName;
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
                factory: () => new CallCommonEventByName(),
                instanceVerifier: ValueVerifier<CallCommonEventByName>.AreItemEquals(
                    new CallCommonEventByNameSettings()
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
                factory: () => new CallCommonEventByName(settings),
                instanceVerifier: ValueVerifier<CallCommonEventByName>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ICallCommonEventByNameSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new CallCommonEventByName(settings),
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
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg1))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg2))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg3))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg4))]
        [TestCase(nameof(CallCommonEventByNameSettings.EventName))]
        [TestCase(nameof(CallCommonEventByNameSettings.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CallCommonEventByName(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static CallCommonEventByName CreateDefaultTestInstance()
            => new(
                new CallCommonEventByNameSettings
                {
                    EventName = "イベント名",
                }
            );

        private static CallCommonEventByName CreateWithReturnValueTestInstance()
            => new(
                new CallCommonEventByNameSettings
                {
                    IsGetReturnValue = true,
                    ResultOutputAddress = 1600099,
                }
            );

        private static CallCommonEventByName CreateWithIntArgsTestInstance()
            => new(
                new CallCommonEventByNameSettings
                {
                    IntArgValue = 2,
                    IntArg1 = 20,
                    IntArg2 = 21,
                }
            );

        private static CallCommonEventByName CreateWithStrArgsTestInstance()
            => new(
                new CallCommonEventByNameSettings
                {
                    StrArgValue = 2,
                    StringArg1 = 2800032,
                    StringArg2 = "引数2",
                }
            );

        private static CallCommonEventByName CreateAllArgsTestInstance()
            => new(
                new CallCommonEventByNameSettings
                {
                    IsGetReturnValue = true,
                    ResultOutputAddress = 1600099,
                    IntArgValue = 2,
                    IntArg1 = 20,
                    IntArg2 = 21,
                    StrArgValue = 2,
                    StringArg1 = 2800032,
                    StringArg2 = "引数2",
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
                instance: new CallCommonEventByName(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(300 /* EventCommandCode.CallCommonEventByName.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(1) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、GetSafetyNumberVariable(2) が各フラグの合成値(全0)を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateDefaultTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     IsGetReturnValue=true の状態で、GetSafetyNumberVariable(2) が各フラグの合成値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_WithReturnValue_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithReturnValueTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(16777216)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     IsGetReturnValue=true の状態で、GetSafetyNumberVariable(3) が戻り値格納アドレスを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithReturnValue_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithReturnValueTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(1600099)
            );
        }

        /// <summary>
        ///     IntArgValue&gt;0 の状態で、GetSafetyNumberVariable(3) が数値引数1を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithIntArgs_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithIntArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(20)
            );
        }

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、GetSafetyNumberVariable(3) が文字列引数1（アドレス指定）を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithStrArgs_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithStrArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(2800032)
            );
        }

        /// <summary>
        ///     全引数を設定した状態で、GetSafetyNumberVariable(3) が数値引数1を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_AllArgs_OrderCheck_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateAllArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(20)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     IntArgValue&gt;0 の状態で、GetSafetyNumberVariable(4) が数値引数2を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_WithIntArgs_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithIntArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(21)
            );
        }

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、GetSafetyNumberVariable(4) が文字列引数2（文字列直接指定）に対し 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_WithStrArgs_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithStrArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        /// <summary>
        ///     全引数を設定した状態で、GetSafetyNumberVariable(4) が数値引数2を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_AllArgs_OrderCheck_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateAllArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(21)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     全引数を設定した状態で、GetSafetyNumberVariable(5) が文字列引数1（アドレス指定）を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_AllArgs_OrderCheck_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateAllArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(2800032)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     全引数を設定した状態で、GetSafetyNumberVariable(6) が文字列引数2（文字列直接指定）に対し 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_AllArgs_OrderCheck_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateAllArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     全引数を設定した状態で、GetSafetyNumberVariable(7) が戻り値格納アドレスを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_AllArgs_OrderCheck_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateAllArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(1600099)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new CallCommonEventByName(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     WithReturnValue 状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_WithReturnValue_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateWithReturnValueTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     WithIntArgs 状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(5)]
        public static void GetSafetyNumberVariableTest_WithIntArgs_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateWithIntArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     WithStrArgs 状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(5)]
        public static void GetSafetyNumberVariableTest_WithStrArgs_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateWithStrArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     全引数を設定した状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(8)]
        public static void GetSafetyNumberVariableTest_AllArgs_OrderCheck_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateAllArgsTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     デフォルト状態で、GetSafetyStringVariable(0) がイベント名を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Default_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateDefaultTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("イベント名")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、GetSafetyStringVariable(1) が文字列引数1（アドレス指定）に対し空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_WithStrArgs_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithStrArgsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("" /* 文字列アドレス指定 */)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、GetSafetyStringVariable(2) が文字列引数2（文字列直接指定）を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_WithStrArgs_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateWithStrArgsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("引数2" /* 文字列直接指定 */)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateDefaultTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyStringVariableTest_WithStrArgs_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: CreateWithStrArgsTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        #region index = 1

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(1) が何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Default_Success()
        {
            var instance = CreateDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 99),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(0, target.IntArgValue);
                        Assert.AreEqual(0, target.StrArgValue);
                        Assert.AreEqual(false, target.IsGetReturnValue);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     デフォルト状態で、SetSafetyNumberVariable(2) が各フラグを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Default_Success()
        {
            var instance = CreateDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(
                    2,
                    2 * 16 + 3 + 4096 + 0 + 16777216
                ),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.StrArgValue),
                    nameof(instance.NumberVariableCount),
                    nameof(instance.StringVariableCount),
                    nameof(instance.IntArgValue),
                    nameof(instance.NumberVariableCount),
                    nameof(instance.StringArg2),
                    nameof(instance.IsGetReturnValue),
                    nameof(instance.NumberVariableCount),
                },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(3, target.IntArgValue);
                        Assert.AreEqual(2, target.StrArgValue);
                        Assert.AreEqual(new IntOrStr(""), target.StringArg1);
                        Assert.AreEqual(new IntOrStr(3000000), target.StringArg2);
                        Assert.AreEqual(true, target.IsGetReturnValue);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     WithReturnValue 状態で、SetSafetyNumberVariable(3) が戻り値格納アドレスを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_WithReturnValue_Success()
        {
            var instance = CreateWithReturnValueTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 1600088),
                expectedNotifyProperties: new[] { nameof(instance.ResultOutputAddress) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(1600088, target.ResultOutputAddress);
                    }
                )
            );
        }

        /// <summary>
        ///     WithIntArgs 状態で、SetSafetyNumberVariable(3) が数値引数1を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_WithIntArgs_Success()
        {
            var instance = CreateWithIntArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 321),
                expectedNotifyProperties: new[] { nameof(instance.IntArg1) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(321, target.IntArg1);
                        Assert.AreEqual(21, target.IntArg2);
                    }
                )
            );
        }

        /// <summary>
        ///     WithStrArgs 状態で、SetSafetyNumberVariable(3) が文字列引数1（アドレス指定）を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_WithStrArgs_Success()
        {
            var instance = CreateWithStrArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 2600123),
                expectedNotifyProperties: new[] { nameof(instance.StringArg1) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(2600123), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                    }
                )
            );
        }

        /// <summary>
        ///     全引数を設定した状態で、SetSafetyNumberVariable(3) が数値引数1を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_AllArgs_OrderCheck_Success()
        {
            var instance = CreateAllArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 123),
                expectedNotifyProperties: new[] { nameof(instance.IntArg1) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(123, target.IntArg1);
                        Assert.AreEqual(21, target.IntArg2);
                        Assert.AreEqual(new IntOrStr(2800032), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                        Assert.AreEqual(1600099, target.ResultOutputAddress);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     WithIntArgs 状態で、SetSafetyNumberVariable(4) が数値引数2を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_WithIntArgs_Success()
        {
            var instance = CreateWithIntArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 234),
                expectedNotifyProperties: new[] { nameof(instance.IntArg2) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(20, target.IntArg1);
                        Assert.AreEqual(234, target.IntArg2);
                    }
                )
            );
        }

        /// <summary>
        ///     WithStrArgs 状態で、SetSafetyNumberVariable(4) が文字列引数2を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_WithStrArgs_Success()
        {
            var instance = CreateWithStrArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 2700123),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(2800032), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                    }
                )
            );
        }

        /// <summary>
        ///     全引数を設定した状態で、SetSafetyNumberVariable(4) が数値引数2を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_AllArgs_OrderCheck_Success()
        {
            var instance = CreateAllArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 345),
                expectedNotifyProperties: new[] { nameof(instance.IntArg2) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(20, target.IntArg1);
                        Assert.AreEqual(345, target.IntArg2);
                        Assert.AreEqual(new IntOrStr(2800032), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                        Assert.AreEqual(1600099, target.ResultOutputAddress);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     全引数を設定した状態で、SetSafetyNumberVariable(5) が文字列引数1（アドレス指定）を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_AllArgs_OrderCheck_Success()
        {
            var instance = CreateAllArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 2600123),
                expectedNotifyProperties: new[] { nameof(instance.StringArg1) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(20, target.IntArg1);
                        Assert.AreEqual(21, target.IntArg2);
                        Assert.AreEqual(new IntOrStr(2600123), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                        Assert.AreEqual(1600099, target.ResultOutputAddress);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     全引数を設定した状態で、SetSafetyNumberVariable(6) が文字列引数2を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_AllArgs_OrderCheck_Success()
        {
            var instance = CreateAllArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 2700123),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(20, target.IntArg1);
                        Assert.AreEqual(21, target.IntArg2);
                        Assert.AreEqual(new IntOrStr(2800032), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                        Assert.AreEqual(1600099, target.ResultOutputAddress);
                    }
                )
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     全引数を設定した状態で、SetSafetyNumberVariable(7) が戻り値格納アドレスを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index7_AllArgs_OrderCheck_Success()
        {
            var instance = CreateAllArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(7, 1600009),
                expectedNotifyProperties: new[] { nameof(instance.ResultOutputAddress) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(20, target.IntArg1);
                        Assert.AreEqual(21, target.IntArg2);
                        Assert.AreEqual(new IntOrStr(2800032), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                        Assert.AreEqual(1600009, target.ResultOutputAddress);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new CallCommonEventByName(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     WithReturnValue 状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_WithReturnValue_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateWithReturnValueTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     WithIntArgs 状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(5)]
        public static void SetSafetyNumberVariableTest_WithIntArgs_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateWithIntArgsTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     WithStrArgs 状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(5)]
        public static void SetSafetyNumberVariableTest_WithStrArgs_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateWithStrArgsTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     全引数を設定した状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(8)]
        public static void SetSafetyNumberVariableTest_AllArgs_OrderCheck_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateAllArgsTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     デフォルト状態で、SetSafetyStringVariable(0) がイベント名を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Default_Success()
        {
            var instance = CreateDefaultTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "イベント名更新"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.EventName),
                },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual("イベント名更新", target.EventName);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、SetSafetyStringVariable(1) が文字列引数1を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_WithStrArgs_Success()
        {
            var instance = CreateWithStrArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "引数1"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(2800032), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2"), target.StringArg2);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、SetSafetyStringVariable(2) が文字列引数2を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index2_WithStrArgs_Success()
        {
            var instance = CreateWithStrArgsTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(2, "引数2-update"),
                expectedNotifyProperties: new[] { nameof(instance.StringArg2) },
                instanceVerifier: new ValueVerifier<CallCommonEventByName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(2800032), target.StringArg1);
                        Assert.AreEqual(new IntOrStr("引数2-update"), target.StringArg2);
                    }
                )
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     デフォルト状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new CallCommonEventByName(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        /// <summary>
        ///     StrArgValue&gt;0 の状態で、引数 index が指定範囲外のとき ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void SetSafetyStringVariableTest_WithStrArgs_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateWithStrArgsTestInstance(),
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
            var left = new CallCommonEventByName(CreateSettingsDto());
            ICallCommonEventByNameSettings right = left;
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
            var left = new CallCommonEventByName(CreateSettingsDto());
            ICallCommonEventByNameSettings right = CreateSettingsDto();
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
            var left = new CallCommonEventByName(CreateSettingsDto());
            ICallCommonEventByNameSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(CallCommonEventByNameSettings.Page))]
        [TestCase(nameof(CallCommonEventByNameSettings.IsGetReturnValue))]
        [TestCase(nameof(CallCommonEventByNameSettings.ResultOutputAddress))]
        [TestCase(nameof(CallCommonEventByNameSettings.IntArgValue))]
        [TestCase(nameof(CallCommonEventByNameSettings.StrArgValue))]
        [TestCase(nameof(CallCommonEventByNameSettings.IntArg1))]
        [TestCase(nameof(CallCommonEventByNameSettings.IntArg2))]
        [TestCase(nameof(CallCommonEventByNameSettings.IntArg3))]
        [TestCase(nameof(CallCommonEventByNameSettings.IntArg4))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg1))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg2))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg3))]
        [TestCase(nameof(CallCommonEventByNameSettings.EventName))]
        [TestCase(nameof(CallCommonEventByNameSettings.Indent))]
        [TestCase(nameof(CallCommonEventByNameSettings.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new CallCommonEventByName(CreateSettingsDto());
            ICallCommonEventByNameSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     使用しない引数（IntArgValue, StrArgValue を超える引数）の値のみが異なる設定DTOと比較した場合 true が返却されること。
        /// </summary>
        [TestCase(nameof(CallCommonEventByNameSettings.IntArg5))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg4))]
        [TestCase(nameof(CallCommonEventByNameSettings.StringArg5))]
        public static void ItemEqualsTest_Settings_True_DifferUnusedArg(string replaceProperty)
        {
            var left = new CallCommonEventByName(CreateSettingsDto());
            ICallCommonEventByNameSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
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
            var left = new CallCommonEventByName(CreateSettingsDto());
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
            var left = new CallCommonEventByName(CreateSettingsDto());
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
            var left = new CallCommonEventByName(CreateSettingsDto());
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
            var instance = new CallCommonEventByName(CreateSettingsDto());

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
        private static CallCommonEventByNameSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new CallCommonEventByNameSettings
            {
                Page = replaceProperty != nameof(CallCommonEventByNameSettings.Page)
                    ? 2
                    : 3,
                IsGetReturnValue = replaceProperty != nameof(CallCommonEventByNameSettings.IsGetReturnValue)
                    ? true
                    : false,
                ResultOutputAddress = replaceProperty != nameof(CallCommonEventByNameSettings.ResultOutputAddress)
                    ? 1600032
                    : 1600004,
                IntArgValue = replaceProperty != nameof(CallCommonEventByNameSettings.IntArgValue)
                    ? 4
                    : 3,
                StrArgValue = replaceProperty != nameof(CallCommonEventByNameSettings.StrArgValue)
                    ? 3
                    : 2,
                IntArg1 = replaceProperty != nameof(CallCommonEventByNameSettings.IntArg1)
                    ? 100
                    : 101,
                IntArg2 = replaceProperty != nameof(CallCommonEventByNameSettings.IntArg2)
                    ? 200
                    : 201,
                IntArg3 = replaceProperty != nameof(CallCommonEventByNameSettings.IntArg3)
                    ? 300
                    : 301,
                IntArg4 = replaceProperty != nameof(CallCommonEventByNameSettings.IntArg4)
                    ? 400
                    : 401,
                IntArg5 = replaceProperty != nameof(CallCommonEventByNameSettings.IntArg5)
                    ? 500
                    : 501,
                StringArg1 = (nullProperty == nameof(CallCommonEventByNameSettings.StringArg1), replaceProperty == nameof(CallCommonEventByNameSettings.StringArg1)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "a",
                    (  false, true ) => "A",
                    (  true,  _    ) => null!,
                },
                StringArg2 = (nullProperty == nameof(CallCommonEventByNameSettings.StringArg2), replaceProperty == nameof(CallCommonEventByNameSettings.StringArg2)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "b",
                    (  false, true ) => "B",
                    (  true,  _    ) => null!,
                },
                StringArg3 = (nullProperty == nameof(CallCommonEventByNameSettings.StringArg3), replaceProperty == nameof(CallCommonEventByNameSettings.StringArg3)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "c",
                    (  false, true ) => "C",
                    (  true,  _    ) => null!,
                },
                StringArg4 = (nullProperty == nameof(CallCommonEventByNameSettings.StringArg4), replaceProperty == nameof(CallCommonEventByNameSettings.StringArg4)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "d",
                    (  false, true ) => "D",
                    (  true,  _    ) => null!,
                },
                StringArg5 = replaceProperty != nameof(CallCommonEventByNameSettings.StringArg5)
                    ? 3000002
                    : 3000021,
                EventName = (nullProperty == nameof(CallCommonEventByNameSettings.EventName), replaceProperty == nameof(CallCommonEventByNameSettings.EventName)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "Event1",
                    (  false, true ) => "イベント２",
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(CallCommonEventByNameSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(CallCommonEventByNameSettings.ExpansionString), replaceProperty == nameof(CallCommonEventByNameSettings.ExpansionString)) switch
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

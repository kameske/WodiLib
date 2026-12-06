using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class CharacterEffectTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region TargetCharacterId

        /// <summary>
        ///     プロパティ TargetCharacterId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TargetCharacterIdGetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.TargetCharacterId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TargetCharacterId = v,
                getter: x => x.TargetCharacterId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsMultiTarget

        /// <summary>
        ///     プロパティ IsMultiTarget の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsMultiTargetGetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.IsMultiTarget),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsMultiTarget = v,
                getter: x => x.IsMultiTarget,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region SequenceValue

        /// <summary>
        ///     プロパティ SequenceValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SequenceValueGetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.SequenceValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SequenceValue = v,
                getter: x => x.SequenceValue,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region EffectType

        /// <summary>
        ///     プロパティ EffectType の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void EffectTypeGetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = CharaEffectType.Shake;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.EffectType),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.EffectType = v,
                getter: x => x.EffectType,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ EffectType に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void EffectTypeSetTest_Failure_PropertyNullException()
        {
            var instance = new CharacterEffect();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (CharaEffectType)null!,
                setter: (x, v) => x.EffectType = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(CharacterEffect.EffectType))
                )
            );
        }

        #endregion

        #region NumberArg1

        /// <summary>
        ///     プロパティ NumberArg1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NumberArg1GetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = 10;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.NumberArg1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NumberArg1 = v,
                getter: x => x.NumberArg1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region NumberArg2

        /// <summary>
        ///     プロパティ NumberArg2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NumberArg2GetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.NumberArg2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NumberArg2 = v,
                getter: x => x.NumberArg2,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region NumberArg3

        /// <summary>
        ///     プロパティ NumberArg3 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void NumberArg3GetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = 30;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.NumberArg3),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.NumberArg3 = v,
                getter: x => x.NumberArg3,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region ProcessTime

        /// <summary>
        ///     プロパティ ProcessTime の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void ProcessTimeGetAndSetTest_Success()
        {
            var instance = new CharacterEffect();
            var setItem = 40;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(CharacterEffect.ProcessTime),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.ProcessTime = v,
                getter: x => x.ProcessTime,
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
            ICharacterEffectSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TargetCharacterId;
            _ = settings.IsMultiTarget;
            _ = settings.SequenceValue;
            _ = settings.EffectType;
            _ = settings.NumberArg1;
            _ = settings.NumberArg2;
            _ = settings.NumberArg3;
            _ = settings.ProcessTime;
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
            _ = dto.TargetCharacterId;
            _ = dto.IsMultiTarget;
            _ = dto.SequenceValue;
            _ = dto.EffectType;
            _ = dto.NumberArg1;
            _ = dto.NumberArg2;
            _ = dto.NumberArg3;
            _ = dto.ProcessTime;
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
                factory: () => new CharacterEffect(),
                instanceVerifier: ValueVerifier<CharacterEffect>.AreItemEquals(new CharacterEffectSettings())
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
                factory: () => new CharacterEffect(settings),
                instanceVerifier: ValueVerifier<CharacterEffect>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ICharacterEffectSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharacterEffect(settings),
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
        [TestCase(nameof(CharacterEffectSettings.EffectType))]
        [TestCase(nameof(CharacterEffect.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new CharacterEffect(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static CharacterEffect CreateGetNumberTestInstance()
            => new(
                new CharacterEffectSettings
                {
                    EffectType = CharaEffectType.Shake,
                    ProcessTime = 100,
                    TargetCharacterId = 1,
                    NumberArg1 = 10,
                    NumberArg2 = 15,
                    NumberArg3 = 20,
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
                resultValueVerifier: ValueVerifier.AreEquals(290 /* EventCommandCode.Effect.Code */)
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
                resultValueVerifier: ValueVerifier.AreEquals(0x01 + 0x10)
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
                resultValueVerifier: ValueVerifier.AreEquals(100)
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
                resultValueVerifier: ValueVerifier.AreEquals(1)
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
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(10)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(15)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     メソッド GetSafetyNumberVariable が正常に処理され、意図した結果が取得されること
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(20)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(8)]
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

        #region SetSafetyNumberVariable

        private static CharacterEffect CreateSetNumberTestInstance()
            => new(
                new CharacterEffectSettings
                {
                    EffectType = CharaEffectType.Shake,
                    ProcessTime = 100,
                    TargetCharacterId = 1,
                    NumberArg1 = 10,
                    NumberArg2 = 15,
                    NumberArg3 = 20,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0x30),
                expectedNotifyProperties: new[] { nameof(CharacterEffect.EffectType) },
                instanceVerifier: new ValueVerifier<CharacterEffect>(target =>
                    {
                        Assert.AreEqual(CharaEffectType.AutoFlush, target.EffectType);
                        Assert.AreEqual(100, target.ProcessTime);
                        Assert.AreEqual(1, target.TargetCharacterId);
                        Assert.AreEqual(10, target.NumberArg1);
                        Assert.AreEqual(15, target.NumberArg2);
                        Assert.AreEqual(20, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 25),
                expectedNotifyProperties: new[] { nameof(CharacterEffect.ProcessTime) },
                instanceVerifier: new ValueVerifier<CharacterEffect>(target =>
                    {
                        Assert.AreEqual(CharaEffectType.Shake, target.EffectType);
                        Assert.AreEqual(25, target.ProcessTime);
                        Assert.AreEqual(1, target.TargetCharacterId);
                        Assert.AreEqual(10, target.NumberArg1);
                        Assert.AreEqual(15, target.NumberArg2);
                        Assert.AreEqual(20, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 10),
                expectedNotifyProperties: new[] { nameof(CharacterEffect.TargetCharacterId) },
                instanceVerifier: new ValueVerifier<CharacterEffect>(target =>
                    {
                        Assert.AreEqual(CharaEffectType.Shake, target.EffectType);
                        Assert.AreEqual(100, target.ProcessTime);
                        Assert.AreEqual(10, target.TargetCharacterId);
                        Assert.AreEqual(10, target.NumberArg1);
                        Assert.AreEqual(15, target.NumberArg2);
                        Assert.AreEqual(20, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 99),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<CharacterEffect>(target =>
                    {
                        Assert.AreEqual(CharaEffectType.Shake, target.EffectType);
                        Assert.AreEqual(100, target.ProcessTime);
                        Assert.AreEqual(1, target.TargetCharacterId);
                        Assert.AreEqual(10, target.NumberArg1);
                        Assert.AreEqual(15, target.NumberArg2);
                        Assert.AreEqual(20, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 101),
                expectedNotifyProperties: new[] { nameof(CharacterEffect.NumberArg1) },
                instanceVerifier: new ValueVerifier<CharacterEffect>(target =>
                    {
                        Assert.AreEqual(CharaEffectType.Shake, target.EffectType);
                        Assert.AreEqual(100, target.ProcessTime);
                        Assert.AreEqual(1, target.TargetCharacterId);
                        Assert.AreEqual(101, target.NumberArg1);
                        Assert.AreEqual(15, target.NumberArg2);
                        Assert.AreEqual(20, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     SetSafetyNumberVariable(6) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 111),
                expectedNotifyProperties: new[] { nameof(CharacterEffect.NumberArg2) },
                instanceVerifier: new ValueVerifier<CharacterEffect>(target =>
                    {
                        Assert.AreEqual(CharaEffectType.Shake, target.EffectType);
                        Assert.AreEqual(100, target.ProcessTime);
                        Assert.AreEqual(1, target.TargetCharacterId);
                        Assert.AreEqual(10, target.NumberArg1);
                        Assert.AreEqual(111, target.NumberArg2);
                        Assert.AreEqual(20, target.NumberArg3);
                    }
                )
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     SetSafetyNumberVariable(7) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index7_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(7, 121),
                expectedNotifyProperties: new[] { nameof(CharacterEffect.NumberArg3) },
                instanceVerifier: new ValueVerifier<CharacterEffect>(target =>
                    {
                        Assert.AreEqual(CharaEffectType.Shake, target.EffectType);
                        Assert.AreEqual(100, target.ProcessTime);
                        Assert.AreEqual(1, target.TargetCharacterId);
                        Assert.AreEqual(10, target.NumberArg1);
                        Assert.AreEqual(15, target.NumberArg2);
                        Assert.AreEqual(121, target.NumberArg3);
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
        [TestCase(8)]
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
            var left = new CharacterEffect(CreateSettingsDto());
            ICharacterEffectSettings right = left;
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
            var left = new CharacterEffect(CreateSettingsDto());
            ICharacterEffectSettings right = CreateSettingsDto();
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
            var left = new CharacterEffect(CreateSettingsDto());
            ICharacterEffectSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(CharacterEffectSettings.TargetCharacterId))]
        [TestCase(nameof(CharacterEffectSettings.IsMultiTarget))]
        [TestCase(nameof(CharacterEffectSettings.SequenceValue))]
        [TestCase(nameof(CharacterEffectSettings.EffectType))]
        [TestCase(nameof(CharacterEffectSettings.NumberArg1))]
        [TestCase(nameof(CharacterEffectSettings.NumberArg2))]
        [TestCase(nameof(CharacterEffectSettings.NumberArg3))]
        [TestCase(nameof(CharacterEffectSettings.ProcessTime))]
        [TestCase(nameof(CharacterEffect.Indent))]
        [TestCase(nameof(CharacterEffect.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new CharacterEffect(CreateSettingsDto());
            ICharacterEffectSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new CharacterEffect(CreateSettingsDto());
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
            var left = new CharacterEffect(CreateSettingsDto());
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
            var left = new CharacterEffect(CreateSettingsDto());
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
            var instance = new CharacterEffect(CreateSettingsDto());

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
        private static CharacterEffectSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new CharacterEffectSettings
            {
                TargetCharacterId = replaceProperty != nameof(CharacterEffectSettings.TargetCharacterId)
                    ? 3
                    : 5,
                IsMultiTarget = replaceProperty != nameof(CharacterEffectSettings.IsMultiTarget)
                    ? true
                    : false,
                SequenceValue = replaceProperty != nameof(CharacterEffectSettings.SequenceValue)
                    ? 5
                    : 6,
                EffectType = (nullProperty == nameof(CharacterEffectSettings.EffectType), replaceProperty == nameof(CharacterEffectSettings.EffectType)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => CharaEffectType.Shake,
                    (  false, true ) => CharaEffectType.AutoFlush,
                    (  true,  _    ) => null!,
                },
                NumberArg1 = replaceProperty != nameof(CharacterEffectSettings.NumberArg1)
                    ? 10
                    : 11,
                NumberArg2 = replaceProperty != nameof(CharacterEffectSettings.NumberArg2)
                    ? 20
                    : 21,
                NumberArg3 = replaceProperty != nameof(CharacterEffectSettings.NumberArg3)
                    ? 30
                    : 31,
                ProcessTime = replaceProperty != nameof(CharacterEffectSettings.ProcessTime)
                    ? 40
                    : 41,
                Indent = replaceProperty != nameof(CharacterEffectSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(CharacterEffectSettings.ExpansionString), replaceProperty == nameof(CharacterEffectSettings.ExpansionString)) switch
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

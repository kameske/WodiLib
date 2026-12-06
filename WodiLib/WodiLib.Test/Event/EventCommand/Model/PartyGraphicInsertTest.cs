using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class PartyGraphicInsertTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region MemberId

        /// <summary>
        ///     プロパティ MemberId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void MemberIdGetAndSetTest_Success()
        {
            var instance = new PartyGraphicInsert();
            var setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PartyGraphicInsert.MemberId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.MemberId = v,
                getter: x => x.MemberId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsTargetingValue

        /// <summary>
        ///     プロパティ IsTargetingValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsTargetingValueGetAndSetTest_Success()
        {
            var instance = new PartyGraphicInsert();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PartyGraphicInsert.IsTargetingValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsTargetingValue = v,
                getter: x => x.IsTargetingValue,
                expectedNotifyProperties: new[]
                {
                    nameof(PartyGraphicInsert.NumberVariableCount),
                    nameof(PartyGraphicInsert.StringVariableCount),
                    nameof(PartyGraphicInsert.LoadGraphic),
                },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region LoadGraphic

        /// <summary>
        ///     プロパティ LoadGraphic の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LoadGraphicGetAndSetTest_Success()
        {
            var instance = new PartyGraphicInsert();
            IntOrStr setItem = 3000009;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(PartyGraphicInsert.LoadGraphic),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LoadGraphic = v,
                getter: x => x.LoadGraphic,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ LoadGraphic に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void LoadGraphicSetTest_Failure_PropertyNullException()
        {
            var instance = new PartyGraphicInsert();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.LoadGraphic = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(PartyGraphicInsert.LoadGraphic))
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
            IPartyGraphicInsertSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.MemberId;
            _ = settings.IsTargetingValue;
            _ = settings.LoadGraphic;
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
            _ = dto.MemberId;
            _ = dto.IsTargetingValue;
            _ = dto.LoadGraphic;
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
                factory: () => new PartyGraphicInsert(),
                instanceVerifier: ValueVerifier<PartyGraphicInsert>.AreItemEquals(new PartyGraphicInsertSettings())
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
                factory: () => new PartyGraphicInsert(settings),
                instanceVerifier: ValueVerifier<PartyGraphicInsert>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IPartyGraphicInsertSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new PartyGraphicInsert(settings),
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
        [TestCase(nameof(PartyGraphicInsertSettings.LoadGraphic))]
        [TestCase(nameof(PartyGraphicInsert.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new PartyGraphicInsert(CreateSettingsDto(nullProperty: nullProperty)),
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
        ///     GetSafetyNumberVariable(0) が イベントコマンドコード を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PartyGraphicInsert(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(270 /* EventCommandCode.PartyGraphic.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     WithLoadGraphic の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_WithLoadGraphic_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = false,
                        LoadGraphic = "Chara/Healer.png",
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1)
            );
        }

        /// <summary>
        ///     WithTargetingValue の状態で、GetSafetyNumberVariable(1) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_WithTargetingValue_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = true,
                        LoadGraphic = 3000000,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(257)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        MemberId = 3,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     WithTargetingValue の状態で、GetSafetyNumberVariable(3) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_WithTargetingValue_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = true,
                        LoadGraphic = 3000000,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(3000000)
            );
        }

        #endregion

        #region Failure_WithLoadGraphic_ArgumentOutOfRange

        /// <summary>
        ///     WithLoadGraphic の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(3)]
        public static void GetSafetyNumberVariableTest_WithLoadGraphic_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = false,
                        LoadGraphic = "Chara/Healer.png",
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithTargetingValue_ArgumentOutOfRange

        /// <summary>
        ///     WithTargetingValue の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyNumberVariableTest_WithTargetingValue_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = true,
                        LoadGraphic = 3000000,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     WithLoadGraphic の状態で、GetSafetyStringVariable(0) が意図した値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_WithLoadGraphic_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = false,
                        LoadGraphic = "Chara/Healer.png",
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("Chara/Healer.png")
            );
        }

        #endregion

        #region Failure_WithLoadGraphic_ArgumentOutOfRange

        /// <summary>
        ///     WithLoadGraphic の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void GetSafetyStringVariableTest_WithLoadGraphic_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = false,
                        LoadGraphic = "Chara/Healer.png",
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithTargetingValue_ArgumentOutOfRange

        /// <summary>
        ///     WithTargetingValue の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_WithTargetingValue_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new PartyGraphicInsert(
                    new PartyGraphicInsertSettings
                    {
                        IsTargetingValue = true,
                        LoadGraphic = 3000000,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static PartyGraphicInsert CreateSetNumberWithLoadGraphicTestInstance()
            => new(
                new PartyGraphicInsertSettings
                {
                    MemberId = 3,
                    IsTargetingValue = false,
                    LoadGraphic = "Chara/Healer.png",
                }
            );

        private static PartyGraphicInsert CreateSetNumberWithTargetingValueTestInstance()
            => new(
                new PartyGraphicInsertSettings
                {
                    MemberId = 3,
                    IsTargetingValue = true,
                    LoadGraphic = 3000000,
                }
            );

        #region index = 1

        /// <summary>
        ///     WithLoadGraphic の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_WithLoadGraphic_Success()
        {
            var instance = CreateSetNumberWithLoadGraphicTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 256),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsTargetingValue),
                    nameof(instance.NumberVariableCount),
                    nameof(instance.StringVariableCount),
                    nameof(instance.LoadGraphic),
                },
                instanceVerifier: new ValueVerifier<PartyGraphicInsert>(target =>
                    {
                        Assert.AreEqual(3, target.MemberId);
                        Assert.AreEqual(true, target.IsTargetingValue);
                        Assert.AreEqual(new IntOrStr(3000000), target.LoadGraphic);
                    }
                )
            );
        }

        /// <summary>
        ///     WithTargetingValue の状態で、SetSafetyNumberVariable(1) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_WithTargetingValue_Success()
        {
            var instance = CreateSetNumberWithTargetingValueTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 0),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsTargetingValue),
                    nameof(instance.NumberVariableCount),
                    nameof(instance.StringVariableCount),
                    nameof(instance.LoadGraphic),
                },
                instanceVerifier: new ValueVerifier<PartyGraphicInsert>(target =>
                    {
                        Assert.AreEqual(3, target.MemberId);
                        Assert.AreEqual(false, target.IsTargetingValue);
                        Assert.AreEqual(new IntOrStr(""), target.LoadGraphic);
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
            var instance = CreateSetNumberWithLoadGraphicTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 5),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.MemberId),
                },
                instanceVerifier: new ValueVerifier<PartyGraphicInsert>(target =>
                    {
                        Assert.AreEqual(5, target.MemberId);
                        Assert.AreEqual(false, target.IsTargetingValue);
                        Assert.AreEqual(new IntOrStr("Chara/Healer.png"), target.LoadGraphic);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     WithTargetingValue の状態で、SetSafetyNumberVariable(3) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_WithTargetingValue_Success()
        {
            var instance = CreateSetNumberWithTargetingValueTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 1600038),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LoadGraphic),
                },
                instanceVerifier: new ValueVerifier<PartyGraphicInsert>(target =>
                    {
                        Assert.AreEqual(3, target.MemberId);
                        Assert.AreEqual(true, target.IsTargetingValue);
                        Assert.AreEqual(new IntOrStr(1600038), target.LoadGraphic);
                    }
                )
            );
        }

        #endregion

        #region Failure_WithLoadGraphic_ArgumentOutOfRange

        /// <summary>
        ///     WithLoadGraphic の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(3)]
        public static void SetSafetyNumberVariableTest_WithLoadGraphic_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithLoadGraphicTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithTargetingValue_ArgumentOutOfRange

        /// <summary>
        ///     WithTargetingValue の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(0)]
        [TestCase(4)]
        public static void SetSafetyNumberVariableTest_WithTargetingValue_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetNumberWithTargetingValueTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static PartyGraphicInsert CreateSetStringWithTargetingValueTestInstance()
            => new(
                new PartyGraphicInsertSettings
                {
                    MemberId = 3,
                    IsTargetingValue = true,
                    LoadGraphic = 3000000,
                }
            );

        private static PartyGraphicInsert CreateSetStringWithLoadGraphicTestInstance()
            => new(
                new PartyGraphicInsertSettings
                {
                    MemberId = 3,
                    IsTargetingValue = false,
                    LoadGraphic = "Chara/Healer.png",
                }
            );

        #region index = 0

        /// <summary>
        ///     WithLoadGraphic の状態で、SetSafetyStringVariable(0) が対象の状態を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_WithLoadGraphic_Success()
        {
            var instance = CreateSetStringWithLoadGraphicTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "Chara/Soldier.png"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LoadGraphic),
                },
                instanceVerifier: new ValueVerifier<PartyGraphicInsert>(target =>
                    {
                        Assert.AreEqual(3, target.MemberId);
                        Assert.AreEqual(false, target.IsTargetingValue);
                        Assert.AreEqual(new IntOrStr("Chara/Soldier.png"), target.LoadGraphic);
                    }
                )
            );
        }

        #endregion

        #region Failure_WithLoadGraphic_ArgumentOutOfRange

        /// <summary>
        ///     WithLoadGraphic の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(1)]
        public static void SetSafetyStringVariableTest_WithLoadGraphic_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetStringWithLoadGraphicTestInstance(),
                execAction: target => target.SetSafetyStringVariable(index, "arg"),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #region Failure_WithTargetingValue_ArgumentOutOfRange

        /// <summary>
        ///     WithTargetingValue の状態で、引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_WithTargetingValue_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetStringWithTargetingValueTestInstance(),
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
            var left = new PartyGraphicInsert(CreateSettingsDto());
            IPartyGraphicInsertSettings right = left;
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
            var left = new PartyGraphicInsert(CreateSettingsDto());
            IPartyGraphicInsertSettings right = CreateSettingsDto();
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
            var left = new PartyGraphicInsert(CreateSettingsDto());
            IPartyGraphicInsertSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(PartyGraphicInsertSettings.MemberId))]
        [TestCase(nameof(PartyGraphicInsertSettings.IsTargetingValue))]
        [TestCase(nameof(PartyGraphicInsertSettings.LoadGraphic))]
        [TestCase(nameof(PartyGraphicInsert.Indent))]
        [TestCase(nameof(PartyGraphicInsert.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new PartyGraphicInsert(CreateSettingsDto());
            IPartyGraphicInsertSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new PartyGraphicInsert(CreateSettingsDto());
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
            var left = new PartyGraphicInsert(CreateSettingsDto());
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
            var left = new PartyGraphicInsert(CreateSettingsDto());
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
            var instance = new PartyGraphicInsert(CreateSettingsDto());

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
        private static PartyGraphicInsertSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new PartyGraphicInsertSettings
            {
                MemberId = replaceProperty != nameof(PartyGraphicInsertSettings.MemberId)
                    ? 2
                    : 3,
                IsTargetingValue = replaceProperty != nameof(PartyGraphicInsertSettings.IsTargetingValue)
                    ? true
                    : false,
                LoadGraphic = (nullProperty == nameof(PartyGraphicInsertSettings.LoadGraphic), replaceProperty == nameof(PartyGraphicInsertSettings.LoadGraphic)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => 3000009,
                    (  false, true ) => "Knight.png",
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(PartyGraphicInsertSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(PartyGraphicInsertSettings.ExpansionString), replaceProperty == nameof(PartyGraphicInsertSettings.ExpansionString)) switch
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

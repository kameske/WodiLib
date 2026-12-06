using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SaveSpecificSaveDataTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region SaveNumber

        /// <summary>
        ///     プロパティ SaveNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SaveNumberGetAndSetTest_Success()
        {
            var instance = new SaveSpecificSaveData();
            var setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SaveSpecificSaveData.SaveNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SaveNumber = v,
                getter: x => x.SaveNumber,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region SaveAddress

        /// <summary>
        ///     プロパティ SaveAddress の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SaveAddressGetAndSetTest_Success()
        {
            var instance = new SaveSpecificSaveData();
            var setItem = 2200043;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SaveSpecificSaveData.SaveAddress),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SaveAddress = v,
                getter: x => x.SaveAddress,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableX

        /// <summary>
        ///     プロパティ IsUseVariableX の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXGetAndSetTest_Success()
        {
            var instance = new SaveSpecificSaveData();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SaveSpecificSaveData.IsUseVariableX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableX = v,
                getter: x => x.IsUseVariableX,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region SaveData

        /// <summary>
        ///     プロパティ SaveData の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SaveDataGetAndSetTest_Success()
        {
            var instance = new SaveSpecificSaveData();
            var setItem = 20;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SaveSpecificSaveData.SaveData),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SaveData = v,
                getter: x => x.SaveData,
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
            ISaveSpecificSaveDataSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.SaveNumber;
            _ = settings.SaveAddress;
            _ = settings.IsUseVariableX;
            _ = settings.SaveData;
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
            _ = dto.SaveNumber;
            _ = dto.SaveAddress;
            _ = dto.IsUseVariableX;
            _ = dto.SaveData;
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
                factory: () => new SaveSpecificSaveData(),
                instanceVerifier: ValueVerifier<SaveSpecificSaveData>.AreItemEquals(new SaveSpecificSaveDataSettings())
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
                factory: () => new SaveSpecificSaveData(settings),
                instanceVerifier: ValueVerifier<SaveSpecificSaveData>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISaveSpecificSaveDataSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SaveSpecificSaveData(settings),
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
        [TestCase(nameof(SaveSpecificSaveData.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SaveSpecificSaveData(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static SaveSpecificSaveData CreateGetNumberTestInstance()
            => new(
                new SaveSpecificSaveDataSettings
                {
                    SaveData = 3,
                    SaveNumber = 5,
                    SaveAddress = 2800021,
                    IsUseVariableX = true,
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
                resultValueVerifier: ValueVerifier.AreEquals(222 /* EventCommandCode.SaveVariable.Code */)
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
                resultValueVerifier: ValueVerifier.AreEquals(3)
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
                resultValueVerifier: ValueVerifier.AreEquals(5)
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
                resultValueVerifier: ValueVerifier.AreEquals(2800021)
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
                resultValueVerifier: ValueVerifier.AreEquals(1)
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

        private static SaveSpecificSaveData CreateSetNumberTestInstance()
            => new(
                new SaveSpecificSaveDataSettings
                {
                    SaveData = 3,
                    SaveNumber = 7,
                    SaveAddress = 2600078,
                    IsUseVariableX = false,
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
                execAction: target => target.SetSafetyNumberVariable(1, 11),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.SaveData),
                },
                instanceVerifier: new ValueVerifier<SaveSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(11, target.SaveData);
                        Assert.AreEqual(7, target.SaveNumber);
                        Assert.AreEqual(2600078, target.SaveAddress);
                        Assert.AreEqual(false, target.IsUseVariableX);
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
                execAction: target => target.SetSafetyNumberVariable(2, 13),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.SaveNumber),
                },
                instanceVerifier: new ValueVerifier<SaveSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(3, target.SaveData);
                        Assert.AreEqual(13, target.SaveNumber);
                        Assert.AreEqual(2600078, target.SaveAddress);
                        Assert.AreEqual(false, target.IsUseVariableX);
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
                execAction: target => target.SetSafetyNumberVariable(3, 2100123),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.SaveAddress),
                },
                instanceVerifier: new ValueVerifier<SaveSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(3, target.SaveData);
                        Assert.AreEqual(7, target.SaveNumber);
                        Assert.AreEqual(2100123, target.SaveAddress);
                        Assert.AreEqual(false, target.IsUseVariableX);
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
                execAction: target => target.SetSafetyNumberVariable(4, 1),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsUseVariableX),
                },
                instanceVerifier: new ValueVerifier<SaveSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(3, target.SaveData);
                        Assert.AreEqual(7, target.SaveNumber);
                        Assert.AreEqual(2600078, target.SaveAddress);
                        Assert.AreEqual(true, target.IsUseVariableX);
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
            var left = new SaveSpecificSaveData(CreateSettingsDto());
            ISaveSpecificSaveDataSettings right = left;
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
            var left = new SaveSpecificSaveData(CreateSettingsDto());
            ISaveSpecificSaveDataSettings right = CreateSettingsDto();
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
            var left = new SaveSpecificSaveData(CreateSettingsDto());
            ISaveSpecificSaveDataSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SaveSpecificSaveDataSettings.SaveNumber))]
        [TestCase(nameof(SaveSpecificSaveDataSettings.SaveAddress))]
        [TestCase(nameof(SaveSpecificSaveDataSettings.IsUseVariableX))]
        [TestCase(nameof(SaveSpecificSaveDataSettings.SaveData))]
        [TestCase(nameof(SaveSpecificSaveData.Indent))]
        [TestCase(nameof(SaveSpecificSaveData.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SaveSpecificSaveData(CreateSettingsDto());
            ISaveSpecificSaveDataSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new SaveSpecificSaveData(CreateSettingsDto());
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
            var left = new SaveSpecificSaveData(CreateSettingsDto());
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
            var left = new SaveSpecificSaveData(CreateSettingsDto());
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
            var instance = new SaveSpecificSaveData(CreateSettingsDto());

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
        private static SaveSpecificSaveDataSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SaveSpecificSaveDataSettings
            {
                SaveNumber = replaceProperty != nameof(SaveSpecificSaveDataSettings.SaveNumber)
                    ? 1
                    : 2,
                SaveAddress = replaceProperty != nameof(SaveSpecificSaveDataSettings.SaveAddress)
                    ? 2200043
                    : 1101000203,
                IsUseVariableX = replaceProperty != nameof(SaveSpecificSaveDataSettings.IsUseVariableX)
                    ? true
                    : false,
                SaveData = replaceProperty != nameof(SaveSpecificSaveDataSettings.SaveData)
                    ? 20
                    : 100,
                Indent = replaceProperty != nameof(SaveSpecificSaveDataSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(SaveSpecificSaveDataSettings.ExpansionString), replaceProperty == nameof(SaveSpecificSaveDataSettings.ExpansionString)) switch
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

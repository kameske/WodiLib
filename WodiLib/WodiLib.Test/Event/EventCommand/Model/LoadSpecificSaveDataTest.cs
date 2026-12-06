using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class LoadSpecificSaveDataTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region LeftSide

        /// <summary>
        ///     プロパティ LeftSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LeftSideGetAndSetTest_Success()
        {
            var instance = new LoadSpecificSaveData();
            var setItem = 1103002341;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(LoadSpecificSaveData.LeftSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LeftSide = v,
                getter: x => x.LeftSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region SaveNumber

        /// <summary>
        ///     プロパティ SaveNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void SaveNumberGetAndSetTest_Success()
        {
            var instance = new LoadSpecificSaveData();
            var setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(LoadSpecificSaveData.SaveNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.SaveNumber = v,
                getter: x => x.SaveNumber,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region LoadVariable

        /// <summary>
        ///     プロパティ LoadVariable の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void LoadVariableGetAndSetTest_Success()
        {
            var instance = new LoadSpecificSaveData();
            var setItem = 1122333344;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(LoadSpecificSaveData.LoadVariable),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.LoadVariable = v,
                getter: x => x.LoadVariable,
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
            var instance = new LoadSpecificSaveData();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(LoadSpecificSaveData.IsUseVariableX),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableX = v,
                getter: x => x.IsUseVariableX,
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
            ILoadSpecificSaveDataSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.LeftSide;
            _ = settings.SaveNumber;
            _ = settings.LoadVariable;
            _ = settings.IsUseVariableX;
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
            _ = dto.LeftSide;
            _ = dto.SaveNumber;
            _ = dto.LoadVariable;
            _ = dto.IsUseVariableX;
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
                factory: () => new LoadSpecificSaveData(),
                instanceVerifier: ValueVerifier<LoadSpecificSaveData>.AreItemEquals(new LoadSpecificSaveDataSettings())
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
                factory: () => new LoadSpecificSaveData(settings),
                instanceVerifier: ValueVerifier<LoadSpecificSaveData>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ILoadSpecificSaveDataSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new LoadSpecificSaveData(settings),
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
        [TestCase(nameof(LoadSpecificSaveData.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new LoadSpecificSaveData(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static LoadSpecificSaveData CreateGetNumberTestInstance()
            => new(
                new LoadSpecificSaveDataSettings
                {
                    LeftSide = 2100023,
                    SaveNumber = 3,
                    LoadVariable = 1103001234,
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
                resultValueVerifier: ValueVerifier.AreEquals(221 /* EventCommandCode.LoadVariable.Code */)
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
                resultValueVerifier: ValueVerifier.AreEquals(2100023)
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
                resultValueVerifier: ValueVerifier.AreEquals(3)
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
                resultValueVerifier: ValueVerifier.AreEquals(1103001234)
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

        private static LoadSpecificSaveData CreateSetNumberTestInstance()
            => new(
                new LoadSpecificSaveDataSettings
                {
                    LeftSide = 2600098,
                    SaveNumber = 3,
                    LoadVariable = 1123123412,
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
                execAction: target => target.SetSafetyNumberVariable(1, 1600021),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<LoadSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(1600021, target.LeftSide);
                        Assert.AreEqual(3, target.SaveNumber);
                        Assert.AreEqual(1123123412, target.LoadVariable);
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
                execAction: target => target.SetSafetyNumberVariable(2, 5),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.SaveNumber),
                },
                instanceVerifier: new ValueVerifier<LoadSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(2600098, target.LeftSide);
                        Assert.AreEqual(5, target.SaveNumber);
                        Assert.AreEqual(1123123412, target.LoadVariable);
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
                execAction: target => target.SetSafetyNumberVariable(3, 1101012301),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LoadVariable),
                },
                instanceVerifier: new ValueVerifier<LoadSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(2600098, target.LeftSide);
                        Assert.AreEqual(3, target.SaveNumber);
                        Assert.AreEqual(1101012301, target.LoadVariable);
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
                instanceVerifier: new ValueVerifier<LoadSpecificSaveData>(target =>
                    {
                        Assert.AreEqual(2600098, target.LeftSide);
                        Assert.AreEqual(3, target.SaveNumber);
                        Assert.AreEqual(1123123412, target.LoadVariable);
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
        [TestCase(-1)]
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
            var left = new LoadSpecificSaveData(CreateSettingsDto());
            ILoadSpecificSaveDataSettings right = left;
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
            var left = new LoadSpecificSaveData(CreateSettingsDto());
            ILoadSpecificSaveDataSettings right = CreateSettingsDto();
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
            var left = new LoadSpecificSaveData(CreateSettingsDto());
            ILoadSpecificSaveDataSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(LoadSpecificSaveDataSettings.LeftSide))]
        [TestCase(nameof(LoadSpecificSaveDataSettings.SaveNumber))]
        [TestCase(nameof(LoadSpecificSaveDataSettings.LoadVariable))]
        [TestCase(nameof(LoadSpecificSaveDataSettings.IsUseVariableX))]
        [TestCase(nameof(LoadSpecificSaveData.Indent))]
        [TestCase(nameof(LoadSpecificSaveData.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new LoadSpecificSaveData(CreateSettingsDto());
            ILoadSpecificSaveDataSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new LoadSpecificSaveData(CreateSettingsDto());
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
            var left = new LoadSpecificSaveData(CreateSettingsDto());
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
            var left = new LoadSpecificSaveData(CreateSettingsDto());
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
            var instance = new LoadSpecificSaveData(CreateSettingsDto());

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
        private static LoadSpecificSaveDataSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new LoadSpecificSaveDataSettings
            {
                LeftSide = replaceProperty != nameof(LoadSpecificSaveDataSettings.LeftSide)
                    ? 1103002341
                    : 1600032,
                SaveNumber = replaceProperty != nameof(LoadSpecificSaveDataSettings.SaveNumber)
                    ? 3
                    : 1000043,
                LoadVariable = replaceProperty != nameof(LoadSpecificSaveDataSettings.LoadVariable)
                    ? 1122333344
                    : 1001232,
                IsUseVariableX = replaceProperty != nameof(LoadSpecificSaveDataSettings.IsUseVariableX)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(LoadSpecificSaveDataSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(LoadSpecificSaveDataSettings.ExpansionString), replaceProperty == nameof(LoadSpecificSaveDataSettings.ExpansionString)) switch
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

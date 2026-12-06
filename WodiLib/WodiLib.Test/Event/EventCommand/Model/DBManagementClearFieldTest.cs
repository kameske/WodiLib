using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DBManagementClearFieldTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region TypeId

        /// <summary>
        ///     プロパティ TypeId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TypeIdGetAndSetTest_Success()
        {
            var instance = new DBManagementClearField();
            IntOrStr setItem = 21;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementClearField.TypeId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TypeId = v,
                getter: x => x.TypeId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ TypeId に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void TypeIdSetTest_Failure_PropertyNullException()
        {
            var instance = new DBManagementClearField();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.TypeId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementClearField.TypeId))
                )
            );
        }

        #endregion

        #region DataId

        /// <summary>
        ///     プロパティ DataId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DataIdGetAndSetTest_Success()
        {
            var instance = new DBManagementClearField();
            IntOrStr setItem = 1000;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementClearField.DataId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DataId = v,
                getter: x => x.DataId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ DataId に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void DataIdSetTest_Failure_PropertyNullException()
        {
            var instance = new DBManagementClearField();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.DataId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementClearField.DataId))
                )
            );
        }

        #endregion

        #region IsTypeIdUseStr

        /// <summary>
        ///     プロパティ IsTypeIdUseStr の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsTypeIdUseStrGetAndSetTest_Success()
        {
            var instance = new DBManagementClearField();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementClearField.IsTypeIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsTypeIdUseStr = v,
                getter: x => x.IsTypeIdUseStr,
                expectedNotifyProperties: new[] { nameof(DBManagementClearField.TypeId) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsDataIdUseStr

        /// <summary>
        ///     プロパティ IsDataIdUseStr の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsDataIdUseStrGetAndSetTest_Success()
        {
            var instance = new DBManagementClearField();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementClearField.IsDataIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsDataIdUseStr = v,
                getter: x => x.IsDataIdUseStr,
                expectedNotifyProperties: new[] { nameof(DBManagementClearField.DataId) },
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
            IDBManagementClearFieldSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TypeId;
            _ = settings.DataId;
            _ = settings.IsTypeIdUseStr;
            _ = settings.IsDataIdUseStr;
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
            _ = dto.TypeId;
            _ = dto.DataId;
            _ = dto.IsTypeIdUseStr;
            _ = dto.IsDataIdUseStr;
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
                factory: () => new DBManagementClearField(),
                instanceVerifier: ValueVerifier<DBManagementClearField>.AreItemEquals(
                    new DBManagementClearFieldSettings()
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
                factory: () => new DBManagementClearField(settings),
                instanceVerifier: ValueVerifier<DBManagementClearField>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDBManagementClearFieldSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementClearField(settings),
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
        [TestCase(nameof(DBManagementClearFieldSettings.TypeId))]
        [TestCase(nameof(DBManagementClearFieldSettings.DataId))]
        [TestCase(nameof(DBManagementClearField.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementClearField(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new DBManagementClearField(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(250 /* EventCommandCode.DBManagement.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     タイプIDが数値指定のとき、GetSafetyNumberVariable(1) が タイプID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_TypeIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        TypeId = 3,
                        IsTypeIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        /// <summary>
        ///     タイプIDが文字列指定のとき、GetSafetyNumberVariable(1) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_TypeIdIsStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        TypeId = "Type",
                        IsTypeIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     データIDが数値指定のとき、GetSafetyNumberVariable(2) がデータIDを返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_DataIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        DataId = 5,
                        IsDataIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(5)
            );
        }

        /// <summary>
        ///     データIDが文字列指定のとき、GetSafetyNumberVariable(2) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_DataIdIsStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        DataId = "Data",
                        IsDataIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が 固定値 (-2) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(-2)
            );
        }

        #endregion

        #region index = 4

        private static readonly object[] GetSafetyNumberVariableIndex4TestCaseSource =
        {
            new object[]
            {
                new DBManagementClearFieldSettings
                {
                    TypeId = 3,
                    DataId = 5,
                    IsTypeIdUseStr = false,
                    IsDataIdUseStr = false,
                },
                0,
            },
            new object[]
            {
                new DBManagementClearFieldSettings
                {
                    TypeId = "Type",
                    DataId = "Data",
                    IsTypeIdUseStr = true,
                    IsDataIdUseStr = true,
                },
                65536 + 131072,
            },
        };

        /// <summary>
        ///     GetSafetyNumberVariable(4) が各フラグ・コードを正しく返すこと
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableIndex4TestCaseSource))]
        public static void GetSafetyNumberVariableTest_Index4_Success(
            DBManagementClearFieldSettings settings,
            int expected
        )
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(settings),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        TypeId = 3,
                        DataId = 5,
                        IsTypeIdUseStr = false,
                        IsDataIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(6)]
        public static void GetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new DBManagementClearField(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     タイプIDが文字列指定のとき、GetSafetyStringVariable(1) がタイプ名を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIdUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        TypeId = "Type",
                        IsTypeIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("Type")
            );
        }

        /// <summary>
        ///     タイプIDが数値指定のとき、GetSafetyStringVariable(1) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIdNotUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        TypeId = 3,
                        IsTypeIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     データIDが文字列指定のとき、GetSafetyStringVariable(2) がデータ名を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_DataIdUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        DataId = "Data",
                        IsDataIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("Data")
            );
        }

        /// <summary>
        ///     データIDが数値指定のとき、GetSafetyStringVariable(2) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_DataIdNotUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(
                    new DBManagementClearFieldSettings
                    {
                        DataId = 5,
                        IsDataIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyStringVariable(3) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementClearField(),
                execFunc: target => target.GetSafetyStringVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(4)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new DBManagementClearField(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static DBManagementClearField CreateSetNumberTestInstance()
            => new(
                new DBManagementClearFieldSettings
                {
                    TypeId = new IntOrStr(3, ""),
                    DataId = new IntOrStr(5, ""),
                    IsTypeIdUseStr = false,
                    IsDataIdUseStr = false,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) はタイプIDを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 7),
                expectedNotifyProperties: new[] { nameof(instance.TypeId) },
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(7), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) はデータIDを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 11),
                expectedNotifyProperties: new[] { nameof(instance.DataId) },
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(new IntOrStr(11), target.DataId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 17),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) は 各種フラグを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 65536 + 131072),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                    nameof(instance.IsDataIdUseStr),
                    nameof(instance.DataId),
                },
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3, ""), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5, ""), target.DataId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 6),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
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
        [TestCase(0)]
        [TestCase(6)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new DBManagementClearField(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static DBManagementClearField CreateSetStringTestInstance()
            => new(
                new DBManagementClearFieldSettings
                {
                    TypeId = "Type",
                    DataId = "Data",
                    IsTypeIdUseStr = true,
                    IsDataIdUseStr = true,
                }
            );

        #region index = 0

        /// <summary>
        ///     SetSafetyStringVariable(0) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index0_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(0, "Result"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "Data"), target.DataId);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     SetSafetyStringVariable(1) はタイプ名を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "Type X"),
                expectedNotifyProperties: new[] { nameof(instance.TypeId) },
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type X"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "Data"), target.DataId);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyStringVariable(2) はデータ名を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index2_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(2, "Data X"),
                expectedNotifyProperties: new[] { nameof(instance.DataId) },
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "Data X"), target.DataId);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyStringVariable(3) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index3_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(3, "Field X"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementClearField>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type"), target.TypeId);
                        Assert.AreEqual(new IntOrStr(0, "Data"), target.DataId);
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
        [TestCase(4)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new DBManagementClearField(),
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
            var left = new DBManagementClearField(CreateSettingsDto());
            IDBManagementClearFieldSettings right = left;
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
            var left = new DBManagementClearField(CreateSettingsDto());
            IDBManagementClearFieldSettings right = CreateSettingsDto();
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
            var left = new DBManagementClearField(CreateSettingsDto());
            IDBManagementClearFieldSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DBManagementClearFieldSettings.TypeId))]
        [TestCase(nameof(DBManagementClearFieldSettings.DataId))]
        [TestCase(nameof(DBManagementClearFieldSettings.IsTypeIdUseStr))]
        [TestCase(nameof(DBManagementClearFieldSettings.IsDataIdUseStr))]
        [TestCase(nameof(DBManagementClearField.Indent))]
        [TestCase(nameof(DBManagementClearField.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new DBManagementClearField(CreateSettingsDto());
            IDBManagementClearFieldSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new DBManagementClearField(CreateSettingsDto());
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
            var left = new DBManagementClearField(CreateSettingsDto());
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
            var left = new DBManagementClearField(CreateSettingsDto());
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
            var instance = new DBManagementClearField(CreateSettingsDto());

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
        private static DBManagementClearFieldSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DBManagementClearFieldSettings
            {
                TypeId = (nullProperty == nameof(DBManagementClearFieldSettings.TypeId), replaceProperty == nameof(DBManagementClearFieldSettings.TypeId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "タイプ21",
                    (  false, true ) => "タイプ12",
                    (  true,  _    ) => null!,
                },
                DataId = (nullProperty == nameof(DBManagementClearFieldSettings.DataId), replaceProperty == nameof(DBManagementClearFieldSettings.DataId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "データ1000",
                    (  false, true ) => "データ2000",
                    (  true,  _    ) => null!,
                },
                IsTypeIdUseStr = replaceProperty != nameof(DBManagementClearFieldSettings.IsTypeIdUseStr)
                    ? true
                    : false,
                IsDataIdUseStr = replaceProperty != nameof(DBManagementClearFieldSettings.IsDataIdUseStr)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(DBManagementClearFieldSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DBManagementClearFieldSettings.ExpansionString), replaceProperty == nameof(DBManagementClearFieldSettings.ExpansionString)) switch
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

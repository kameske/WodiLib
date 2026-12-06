using System;
using NUnit.Framework;
using WodiLib.Database;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DBManagementOutputTest : TestFixtureBase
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
            var instance = new DBManagementOutput();
            IntOrStr setItem = 3;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementOutput.TypeId),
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
            var instance = new DBManagementOutput();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.TypeId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementOutput.TypeId))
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
            var instance = new DBManagementOutput();
            IntOrStr setItem = 4;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementOutput.DataId),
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
            var instance = new DBManagementOutput();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.DataId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementOutput.DataId))
                )
            );
        }

        #endregion

        #region FieldId

        /// <summary>
        ///     プロパティ FieldId の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void FieldIdGetAndSetTest_Success()
        {
            var instance = new DBManagementOutput();
            IntOrStr setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementOutput.FieldId),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.FieldId = v,
                getter: x => x.FieldId,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ FieldId に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void FieldIdSetTest_Failure_PropertyNullException()
        {
            var instance = new DBManagementOutput();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.FieldId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementOutput.FieldId))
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
            var instance = new DBManagementOutput();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementOutput.IsTypeIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsTypeIdUseStr = v,
                getter: x => x.IsTypeIdUseStr,
                expectedNotifyProperties: new[] { nameof(DBManagementOutput.TypeId) },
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
            var instance = new DBManagementOutput();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementOutput.IsDataIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsDataIdUseStr = v,
                getter: x => x.IsDataIdUseStr,
                expectedNotifyProperties: new[] { nameof(DBManagementOutput.DataId) },
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsFieldIdUseStr

        /// <summary>
        ///     プロパティ IsFieldIdUseStr の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsFieldIdUseStrGetAndSetTest_Success()
        {
            var instance = new DBManagementOutput();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementOutput.IsFieldIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsFieldIdUseStr = v,
                getter: x => x.IsFieldIdUseStr,
                expectedNotifyProperties: new[] { nameof(DBManagementOutput.FieldId) },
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
            IDBManagementOutputSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TypeId;
            _ = settings.DataId;
            _ = settings.FieldId;
            _ = settings.IsTypeIdUseStr;
            _ = settings.IsDataIdUseStr;
            _ = settings.IsFieldIdUseStr;
            _ = settings.DatabaseKind;
            _ = settings.LeftSide;
            _ = settings.IsLeftSideReferX;
            _ = settings.AssignmentOperator;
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
            _ = dto.FieldId;
            _ = dto.IsTypeIdUseStr;
            _ = dto.IsDataIdUseStr;
            _ = dto.IsFieldIdUseStr;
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
                factory: () => new DBManagementOutput(),
                instanceVerifier: ValueVerifier<DBManagementOutput>.AreItemEquals(new DBManagementOutputSettings())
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
                factory: () => new DBManagementOutput(settings),
                instanceVerifier: ValueVerifier<DBManagementOutput>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDBManagementOutputSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementOutput(settings),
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
        [TestCase(nameof(DBManagementOutputSettings.TypeId))]
        [TestCase(nameof(DBManagementOutputSettings.DataId))]
        [TestCase(nameof(DBManagementOutputSettings.FieldId))]
        [TestCase(nameof(DBManagementOutput.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementOutput(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new DBManagementOutput(),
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
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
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
        public static void GetSafetyNumberVariableTest_Index1_TypeIdIsString_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        TypeId = "3",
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
        ///     データIDが数値指定のとき、GetSafetyNumberVariable(2) が データID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_DataIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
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
        ///     データIDが文字列指定のとき、GetSafetyNumberVariable(2) が データID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_DataIdIsString_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        DataId = "5",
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
        ///     項目IDが数値指定のとき、GetSafetyNumberVariable(3) が 項目ID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_FieldIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        FieldId = 7,
                        IsFieldIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(7)
            );
        }

        /// <summary>
        ///     項目IDが文字列指定のとき、GetSafetyNumberVariable(3) が 項目ID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_FieldIdIsString_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        FieldId = "7",
                        IsFieldIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 4

        private static readonly object[] GetSafetyNumberVariableIndex4TestCaseSource =
        {
            new object[]
            {
                new DBManagementOutputSettings
                {
                    TypeId = 3,
                    DataId = 5,
                    FieldId = 7,
                    IsTypeIdUseStr = false,
                    IsDataIdUseStr = false,
                    IsFieldIdUseStr = false,
                    DatabaseKind = DatabaseKind.Changeable,
                    LeftSide = 2600078,
                    IsLeftSideReferX = false,
                    AssignmentOperator = DBNumberAssignmentOperator.Addition,
                },
                16 + 4096,
            },
            new object[]
            {
                new DBManagementOutputSettings
                {
                    TypeId = "Type3",
                    DataId = "Data5",
                    FieldId = "Field7",
                    IsTypeIdUseStr = true,
                    IsDataIdUseStr = true,
                    IsFieldIdUseStr = true,
                    DatabaseKind = DatabaseKind.User,
                    LeftSide = 1600004,
                    IsLeftSideReferX = true,
                    AssignmentOperator = DBNumberAssignmentOperator.Assign,
                },
                1 + 512 + 65536 + 131072 + 262144 + 4096,
            },
        };

        /// <summary>
        ///     GetSafetyNumberVariable(4) が各フラグ・コードを正しく返すこと
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableIndex4TestCaseSource))]
        public static void GetSafetyNumberVariableTest_Index4_Success(DBManagementOutputSettings settings, int expected)
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(settings),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が 数値または代入先 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        LeftSide = 1600004,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(1600004)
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
                instance: new DBManagementOutput(),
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
                instance: new DBManagementOutput(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     タイプIDが文字列指定のとき、GetSafetyStringVariable(1) が タイプ名 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIdIsString_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        TypeId = "Type3",
                        IsTypeIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("Type3")
            );
        }

        /// <summary>
        ///     タイプIDが数値指定のとき、GetSafetyStringVariable(1) が 空文字 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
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
        ///     データIDが文字列指定のとき、GetSafetyStringVariable(2) が タイプ名 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_DataIdIsString_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        DataId = "Type5",
                        IsDataIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("Type5")
            );
        }

        /// <summary>
        ///     データIDが数値指定のとき、GetSafetyStringVariable(2) が 空文字 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_DataIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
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
        ///     項目IDが文字列指定のとき、GetSafetyStringVariable(3) が タイプ名 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index3_FieldIdIsString_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        FieldId = "Type7",
                        IsFieldIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals("Type7")
            );
        }

        /// <summary>
        ///     項目IDが数値指定のとき、GetSafetyStringVariable(3) が 空文字 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index3_FieldIdIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementOutput(
                    new DBManagementOutputSettings
                    {
                        FieldId = 7,
                        IsFieldIdUseStr = false,
                    }
                ),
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
                instance: new DBManagementOutput(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static DBManagementOutput CreateSetNumberTestInstance()
            => new(
                new DBManagementOutputSettings
                {
                    TypeId = new IntOrStr(3, ""),
                    DataId = new IntOrStr(5, ""),
                    FieldId = new IntOrStr(7, ""),
                    IsTypeIdUseStr = false,
                    IsDataIdUseStr = false,
                    IsFieldIdUseStr = false,
                    DatabaseKind = DatabaseKind.Changeable,
                    LeftSide = 2600078,
                    IsLeftSideReferX = false,
                    AssignmentOperator = DBNumberAssignmentOperator.Addition,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) は タイプID を更新すること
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
                    nameof(instance.TypeId),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(11), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(2600078, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) は データID を更新すること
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
                    nameof(instance.DataId),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(13), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(2600078, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は 項目ID を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 17),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.FieldId),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(17), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(2600078, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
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
                execAction: target => target.SetSafetyNumberVariable(4, 2 + 512 + 65536 + 131072 + 262144),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.AssignmentOperator),
                    nameof(instance.DatabaseKind),
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                    nameof(instance.IsDataIdUseStr),
                    nameof(instance.DataId),
                    nameof(instance.IsFieldIdUseStr),
                    nameof(instance.FieldId),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.User, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(3, ""), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5, ""), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7, ""), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(2600078, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Assign, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は 代入先 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 1600004),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(1600004, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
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
                instance: new DBManagementOutput(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static DBManagementOutput CreateSetStringTestInstance()
            => new(
                new DBManagementOutputSettings
                {
                    TypeId = "Type3",
                    DataId = "Data5",
                    FieldId = "Field7",
                    IsTypeIdUseStr = true,
                    IsDataIdUseStr = true,
                    IsFieldIdUseStr = true,
                    DatabaseKind = DatabaseKind.Changeable,
                    LeftSide = 1600004,
                    IsLeftSideReferX = true,
                    AssignmentOperator = DBNumberAssignmentOperator.Assign,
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
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(0, "Type3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Data5"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Field7"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(1600004, target.LeftSide);
                        Assert.AreEqual(true, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Assign, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     SetSafetyStringVariable(1) は タイプ名 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "TypeX"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.TypeId),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(0, "TypeX"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Data5"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Field7"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(1600004, target.LeftSide);
                        Assert.AreEqual(true, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Assign, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyStringVariable(2) は データ名 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index2_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(2, "DataX"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.DataId),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(0, "Type3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "DataX"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Field7"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(1600004, target.LeftSide);
                        Assert.AreEqual(true, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Assign, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyStringVariable(3) は 項目名 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index3_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(3, "FieldX"),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.FieldId),
                },
                instanceVerifier: new ValueVerifier<DBManagementOutput>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(new IntOrStr(0, "Type3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Data5"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "FieldX"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(1600004, target.LeftSide);
                        Assert.AreEqual(true, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Assign, target.AssignmentOperator);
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
                instance: new DBManagementOutput(),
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
            var left = new DBManagementOutput(CreateSettingsDto());
            IDBManagementOutputSettings right = left;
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
            var left = new DBManagementOutput(CreateSettingsDto());
            IDBManagementOutputSettings right = CreateSettingsDto();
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
            var left = new DBManagementOutput(CreateSettingsDto());
            IDBManagementOutputSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DBManagementOutputSettings.TypeId))]
        [TestCase(nameof(DBManagementOutputSettings.DataId))]
        [TestCase(nameof(DBManagementOutputSettings.FieldId))]
        [TestCase(nameof(DBManagementOutputSettings.IsTypeIdUseStr))]
        [TestCase(nameof(DBManagementOutputSettings.IsDataIdUseStr))]
        [TestCase(nameof(DBManagementOutputSettings.IsFieldIdUseStr))]
        [TestCase(nameof(DBManagementOutput.Indent))]
        [TestCase(nameof(DBManagementOutput.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new DBManagementOutput(CreateSettingsDto());
            IDBManagementOutputSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     ID の文字列指定フラグを false から true に変更したインスタンスと、
        ///     同じ数値と空文字の名前を持つ設定DTOを比較した場合 true が返却されること。
        /// </summary>
        [TestCase(nameof(DBManagementOutput.IsTypeIdUseStr))]
        [TestCase(nameof(DBManagementOutput.IsDataIdUseStr))]
        [TestCase(nameof(DBManagementOutput.IsFieldIdUseStr))]
        public static void ItemEqualsTest_Settings_True_AfterUseStrChangedToTrue(string flagName)
        {
            var left = CreateUseStrChangedToTrueInstance(flagName);
            var defaultSettings = new DBManagementOutputSettings();
            IDBManagementOutputSettings right = flagName switch
            {
                nameof(DBManagementOutput.IsTypeIdUseStr)
                    => defaultSettings with { IsTypeIdUseStr = true, TypeId = new IntOrStr(0, "") },
                nameof(DBManagementOutput.IsDataIdUseStr)
                    => defaultSettings with { IsDataIdUseStr = true, DataId = new IntOrStr(0, "") },
                nameof(DBManagementOutput.IsFieldIdUseStr)
                    => defaultSettings with { IsFieldIdUseStr = true, FieldId = new IntOrStr(0, "") },
                _ => throw new ArgumentException(flagName),
            };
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
            var left = new DBManagementOutput(CreateSettingsDto());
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
            var left = new DBManagementOutput(CreateSettingsDto());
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
            var left = new DBManagementOutput(CreateSettingsDto());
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
            var instance = new DBManagementOutput(CreateSettingsDto());

            deepCloneTestHelper.DeepClone(
                instance,
                resultValueVerifier: null
            );
        }

        /// <summary>
        ///     ID の文字列指定フラグを false から true に変更した後も、ディープコピーがコピー元と同一値であること。
        /// </summary>
        [TestCase(nameof(DBManagementOutput.IsTypeIdUseStr))]
        [TestCase(nameof(DBManagementOutput.IsDataIdUseStr))]
        [TestCase(nameof(DBManagementOutput.IsFieldIdUseStr))]
        public static void DeepCloneTest_AfterUseStrChangedToTrue(string flagName)
        {
            deepCloneTestHelper.DeepClone(
                CreateUseStrChangedToTrueInstance(flagName),
                resultValueVerifier: null
            );
        }

        #endregion

        #endregion

        #endregion

        #endregion

        #region テスト用インスタンス作成

        /// <summary>
        ///     既定のインスタンスを作成し、指定した ID の文字列指定フラグを false から true に変更する。
        /// </summary>
        /// <param name="flagName">変更するフラグのプロパティ名</param>
        /// <returns>インスタンス</returns>
        private static DBManagementOutput CreateUseStrChangedToTrueInstance(string flagName)
        {
            var instance = new DBManagementOutput();
            switch (flagName)
            {
                case nameof(DBManagementOutput.IsTypeIdUseStr):
                    instance.IsTypeIdUseStr = true;
                    break;
                case nameof(DBManagementOutput.IsDataIdUseStr):
                    instance.IsDataIdUseStr = true;
                    break;
                case nameof(DBManagementOutput.IsFieldIdUseStr):
                    instance.IsFieldIdUseStr = true;
                    break;
                default:
                    throw new ArgumentException(flagName);
            }

            return instance;
        }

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
        private static DBManagementOutputSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DBManagementOutputSettings
            {
                TypeId = (nullProperty == nameof(DBManagementOutputSettings.TypeId), replaceProperty == nameof(DBManagementOutputSettings.TypeId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "タイプ3",
                    (  false, true ) => "タイプ33",
                    (  true,  _    ) => null!,
                },
                DataId = (nullProperty == nameof(DBManagementOutputSettings.DataId), replaceProperty == nameof(DBManagementOutputSettings.DataId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "データ4",
                    (  false, true ) => "データ44",
                    (  true,  _    ) => null!,
                },
                FieldId = (nullProperty == nameof(DBManagementOutputSettings.FieldId), replaceProperty == nameof(DBManagementOutputSettings.FieldId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "項目5",
                    (  false, true ) => "項目55",
                    (  true,  _    ) => null!,
                },
                IsTypeIdUseStr = replaceProperty != nameof(DBManagementOutputSettings.IsTypeIdUseStr)
                    ? true
                    : false,
                IsDataIdUseStr = replaceProperty != nameof(DBManagementOutputSettings.IsDataIdUseStr)
                    ? true
                    : false,
                IsFieldIdUseStr = replaceProperty != nameof(DBManagementOutputSettings.IsFieldIdUseStr)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(DBManagementOutputSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DBManagementOutputSettings.ExpansionString), replaceProperty == nameof(DBManagementOutputSettings.ExpansionString)) switch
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

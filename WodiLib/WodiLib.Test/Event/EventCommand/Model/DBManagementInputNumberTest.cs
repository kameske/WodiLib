using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DBManagementInputNumberTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region RightSide

        /// <summary>
        ///     プロパティ RightSide の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSideGetAndSetTest_Success()
        {
            var instance = new DBManagementInputNumber();
            var setItem = 7;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementInputNumber.RightSide),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide = v,
                getter: x => x.RightSide,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region AssignmentOperator

        /// <summary>
        ///     プロパティ AssignmentOperator の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorGetAndSetTest_Success()
        {
            var instance = new DBManagementInputNumber();
            var setItem = DBNumberAssignmentOperator.Modulo;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementInputNumber.AssignmentOperator),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.AssignmentOperator = v,
                getter: x => x.AssignmentOperator,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ AssignmentOperator に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorSetTest_Failure_PropertyNullException()
        {
            var instance = new DBManagementInputNumber();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (DBNumberAssignmentOperator)null!,
                setter: (x, v) => x.AssignmentOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementInputNumber.AssignmentOperator))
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
            IDBManagementInputNumberSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TypeId;
            _ = settings.DataId;
            _ = settings.FieldId;
            _ = settings.IsRightSideReferX;
            _ = settings.IsTypeIdUseStr;
            _ = settings.IsDataIdUseStr;
            _ = settings.IsFieldIdUseStr;
            _ = settings.RightSide;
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
            _ = dto.IsRightSideReferX;
            _ = dto.IsTypeIdUseStr;
            _ = dto.IsDataIdUseStr;
            _ = dto.IsFieldIdUseStr;
            _ = dto.RightSide;
            _ = dto.AssignmentOperator;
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
                factory: () => new DBManagementInputNumber(),
                instanceVerifier: ValueVerifier<DBManagementInputNumber>.AreItemEquals(
                    new DBManagementInputNumberSettings()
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
                factory: () => new DBManagementInputNumber(settings),
                instanceVerifier: ValueVerifier<DBManagementInputNumber>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDBManagementInputNumberSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementInputNumber(settings),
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
        [TestCase(nameof(DBManagementInputNumberSettings.AssignmentOperator))]
        [TestCase(nameof(DBManagementInputNumber.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementInputNumber(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new DBManagementInputNumber(),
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                new DBManagementInputNumberSettings
                {
                    TypeId = 3,
                    IsTypeIdUseStr = false,
                    DataId = 5,
                    IsDataIdUseStr = false,
                    FieldId = 7,
                    IsFieldIdUseStr = false,
                    RightSide = 2000000,
                    IsRightSideReferX = false,
                    AssignmentOperator = DBNumberAssignmentOperator.Addition,
                },
                16,
            },
            new object[]
            {
                new DBManagementInputNumberSettings
                {
                    TypeId = "Type3",
                    IsTypeIdUseStr = true,
                    DataId = "Data5",
                    IsDataIdUseStr = true,
                    FieldId = "Field7",
                    IsFieldIdUseStr = true,
                    RightSide = 1600099,
                    IsRightSideReferX = true,
                    AssignmentOperator = DBNumberAssignmentOperator.Subtraction,
                },
                1 + 32 + 65536 + 131072 + 262144,
            },
        };

        /// <summary>
        ///     GetSafetyNumberVariable(4) が各フラグ・コードを正しく返すこと
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableIndex4TestCaseSource))]
        public static void GetSafetyNumberVariableTest_Index4_Success(
            DBManagementInputNumberSettings settings,
            int expected
        )
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementInputNumber(settings),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(expected)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が 代入先 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
                    {
                        RightSide = 2100234,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(2100234)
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
                instance: new DBManagementInputNumber(),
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
                instance: new DBManagementInputNumber(),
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(
                    new DBManagementInputNumberSettings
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
                instance: new DBManagementInputNumber(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static DBManagementInputNumber CreateSetNumberTestInstance()
            => new(
                new DBManagementInputNumberSettings
                {
                    TypeId = new IntOrStr(3, ""),
                    IsTypeIdUseStr = false,
                    DataId = new IntOrStr(5, ""),
                    IsDataIdUseStr = false,
                    FieldId = new IntOrStr(7, ""),
                    IsFieldIdUseStr = false,
                    RightSide = 2000000,
                    IsRightSideReferX = false,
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
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(11), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(false, target.IsRightSideReferX);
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
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(13), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(false, target.IsRightSideReferX);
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
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(17), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(false, target.IsRightSideReferX);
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
                execAction: target => target.SetSafetyNumberVariable(4, 1 + 32 + 65536 + 131072 + 262144),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.AssignmentOperator),
                    nameof(instance.IsRightSideReferX),
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                    nameof(instance.IsDataIdUseStr),
                    nameof(instance.DataId),
                    nameof(instance.IsFieldIdUseStr),
                    nameof(instance.FieldId),
                },
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3, ""), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5, ""), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7, ""), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(true, target.IsRightSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Subtraction, target.AssignmentOperator);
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
                execAction: target => target.SetSafetyNumberVariable(5, 1600032),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RightSide),
                },
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(5), target.DataId);
                        Assert.AreEqual(false, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(7), target.FieldId);
                        Assert.AreEqual(false, target.IsFieldIdUseStr);
                        Assert.AreEqual(1600032, target.RightSide);
                        Assert.AreEqual(false, target.IsRightSideReferX);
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
                instance: new DBManagementInputNumber(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static DBManagementInputNumber CreateSetStringTestInstance()
            => new(
                new DBManagementInputNumberSettings
                {
                    TypeId = "Type3",
                    IsTypeIdUseStr = true,
                    DataId = "Data5",
                    IsDataIdUseStr = true,
                    FieldId = "Field7",
                    IsFieldIdUseStr = true,
                    RightSide = 2000000,
                    IsRightSideReferX = true,
                    AssignmentOperator = DBNumberAssignmentOperator.Subtraction,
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
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Data5"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Field7"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(true, target.IsRightSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Subtraction, target.AssignmentOperator);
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
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "TypeX"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Data5"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Field7"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(true, target.IsRightSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Subtraction, target.AssignmentOperator);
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
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "DataX"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Field7"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(true, target.IsRightSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Subtraction, target.AssignmentOperator);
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
                instanceVerifier: new ValueVerifier<DBManagementInputNumber>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "Data5"), target.DataId);
                        Assert.AreEqual(true, target.IsDataIdUseStr);
                        Assert.AreEqual(new IntOrStr(0, "FieldX"), target.FieldId);
                        Assert.AreEqual(true, target.IsFieldIdUseStr);
                        Assert.AreEqual(2000000, target.RightSide);
                        Assert.AreEqual(true, target.IsRightSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Subtraction, target.AssignmentOperator);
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
                instance: new DBManagementInputNumber(),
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
            var left = new DBManagementInputNumber(CreateSettingsDto());
            IDBManagementInputNumberSettings right = left;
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
            var left = new DBManagementInputNumber(CreateSettingsDto());
            IDBManagementInputNumberSettings right = CreateSettingsDto();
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
            var left = new DBManagementInputNumber(CreateSettingsDto());
            IDBManagementInputNumberSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DBManagementInputNumberSettings.RightSide))]
        [TestCase(nameof(DBManagementInputNumberSettings.AssignmentOperator))]
        [TestCase(nameof(DBManagementInputNumber.Indent))]
        [TestCase(nameof(DBManagementInputNumber.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new DBManagementInputNumber(CreateSettingsDto());
            IDBManagementInputNumberSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new DBManagementInputNumber(CreateSettingsDto());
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
            var left = new DBManagementInputNumber(CreateSettingsDto());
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
            var left = new DBManagementInputNumber(CreateSettingsDto());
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
            var instance = new DBManagementInputNumber(CreateSettingsDto());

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
        private static DBManagementInputNumberSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DBManagementInputNumberSettings
            {
                RightSide = replaceProperty != nameof(DBManagementInputNumberSettings.RightSide)
                    ? 7
                    : 5,
                AssignmentOperator = (nullProperty == nameof(DBManagementInputNumberSettings.AssignmentOperator), replaceProperty == nameof(DBManagementInputNumberSettings.AssignmentOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => DBNumberAssignmentOperator.Modulo,
                    (  false, true ) => DBNumberAssignmentOperator.UpperBound,
                    (  true,  _    ) => null!,
                },
                Indent = replaceProperty != nameof(DBManagementInputNumberSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DBManagementInputNumberSettings.ExpansionString), replaceProperty == nameof(DBManagementInputNumberSettings.ExpansionString)) switch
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

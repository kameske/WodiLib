using System;
using NUnit.Framework;
using WodiLib.Database;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DBManagementGetDataIdTest : TestFixtureBase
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
            var instance = new DBManagementGetDataId();
            IntOrStr setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementGetDataId.TypeId),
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
            var instance = new DBManagementGetDataId();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.TypeId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementGetDataId.TypeId))
                )
            );
        }

        #endregion

        #region DataName

        /// <summary>
        ///     プロパティ DataName の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DataNameGetAndSetTest_Success()
        {
            var instance = new DBManagementGetDataId();
            var setItem = "データ1";

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementGetDataId.DataName),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DataName = v,
                getter: x => x.DataName,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ DataName に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void DataNameSetTest_Failure_PropertyNullException()
        {
            var instance = new DBManagementGetDataId();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (string)null!,
                setter: (x, v) => x.DataName = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementGetDataId.DataName))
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
            var instance = new DBManagementGetDataId();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementGetDataId.IsTypeIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsTypeIdUseStr = v,
                getter: x => x.IsTypeIdUseStr,
                expectedNotifyProperties: new[] { nameof(DBManagementGetDataId.TypeId) },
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
            IDBManagementGetDataIdSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TypeId;
            _ = settings.DataName;
            _ = settings.IsTypeIdUseStr;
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
            _ = dto.DataName;
            _ = dto.IsTypeIdUseStr;
            _ = dto.DatabaseKind;
            _ = dto.LeftSide;
            _ = dto.IsLeftSideReferX;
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
                factory: () => new DBManagementGetDataId(),
                instanceVerifier: ValueVerifier<DBManagementGetDataId>.AreItemEquals(
                    new DBManagementGetDataIdSettings()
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
                factory: () => new DBManagementGetDataId(settings),
                instanceVerifier: ValueVerifier<DBManagementGetDataId>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDBManagementGetDataIdSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementGetDataId(settings),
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
        [TestCase(nameof(DBManagementGetDataIdSettings.TypeId))]
        [TestCase(nameof(DBManagementGetDataIdSettings.DataName))]
        [TestCase(nameof(DBManagementGetDataId.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementGetDataId(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new DBManagementGetDataId(),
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
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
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
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
                    {
                        TypeId = "Type0",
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
        ///     GetSafetyNumberVariable(2) が常に 0 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
                    {
                        DataName = "Data3",
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が 固定値 (-3) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetDataId(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(-3)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     GetSafetyNumberVariable(4) が各フラグ・コードを正しく返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
                    {
                        DatabaseKind = DatabaseKind.Changeable,
                        AssignmentOperator = DBNumberAssignmentOperator.Addition,
                        IsLeftSideReferX = false,
                        TypeId = 3,
                        IsTypeIdUseStr = false,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(16 + 135168)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が代入先を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
                    {
                        LeftSide = 1600029,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(1600029)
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
                instance: new DBManagementGetDataId(),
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
                instance: new DBManagementGetDataId(),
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
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
                    {
                        TypeId = "Type0",
                        IsTypeIdUseStr = true,
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("Type0")
            );
        }

        /// <summary>
        ///     タイプIDが数値指定のとき、GetSafetyStringVariable(1) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIdNotUseStr_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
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
        ///     GetSafetyStringVariable(2) がデータ名を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetDataId(
                    new DBManagementGetDataIdSettings
                    {
                        DataName = "データ 5",
                    }
                ),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("データ 5")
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
                instance: new DBManagementGetDataId(),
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
                instance: new DBManagementGetDataId(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static DBManagementGetDataId CreateSetNumberTestInstance()
            => new(
                new DBManagementGetDataIdSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    LeftSide = 1600029,
                    IsLeftSideReferX = false,
                    AssignmentOperator = DBNumberAssignmentOperator.Addition,
                    TypeId = new IntOrStr(3, ""),
                    DataName = "Data3",
                    IsTypeIdUseStr = false,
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
                execAction: target => target.SetSafetyNumberVariable(1, 31),
                expectedNotifyProperties: new[] { nameof(instance.TypeId) },
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(31), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual("Data3", target.DataName);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(1600029, target.LeftSide);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 23),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual("Data3", target.DataName);
                        Assert.AreEqual(1600029, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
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
                execAction: target => target.SetSafetyNumberVariable(3, 11),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual("Data3", target.DataName);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(1600029, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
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
                execAction: target => target.SetSafetyNumberVariable(4, 1 + 112 + 256 + 3 * 65536),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.AssignmentOperator),
                    nameof(instance.IsLeftSideReferX),
                    nameof(instance.DatabaseKind),
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                },
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3, ""), target.TypeId);
                        Assert.AreEqual("Data3", target.DataName);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(1600029, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.System, target.DatabaseKind);
                        Assert.AreEqual(true, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.UpperBound, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は代入先(LeftSide)を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 1120123200),
                expectedNotifyProperties: new[] { nameof(instance.LeftSide) },
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual("Data3", target.DataName);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(1120123200, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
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
                instance: CreateSetNumberTestInstance(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static DBManagementGetDataId CreateSetStringTestInstance()
            => new(
                new DBManagementGetDataIdSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    LeftSide = 1600045,
                    IsLeftSideReferX = false,
                    AssignmentOperator = DBNumberAssignmentOperator.Addition,
                    TypeId = "Type 0",
                    DataName = "Data 3",
                    IsTypeIdUseStr = true,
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
                execAction: target => target.SetSafetyStringVariable(0, "result.csv"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type 0"), target.TypeId);
                        Assert.AreEqual("Data 3", target.DataName);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(1600045, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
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
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type X"), target.TypeId);
                        Assert.AreEqual("Data 3", target.DataName);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(1600045, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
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
                expectedNotifyProperties: new[] { nameof(instance.DataName) },
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type 0"), target.TypeId);
                        Assert.AreEqual("Data X", target.DataName);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(1600045, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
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
                instanceVerifier: new ValueVerifier<DBManagementGetDataId>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type 0"), target.TypeId);
                        Assert.AreEqual("Data 3", target.DataName);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(1600045, target.LeftSide);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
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
        [TestCase(-1)]
        [TestCase(4)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: CreateSetStringTestInstance(),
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
            var left = new DBManagementGetDataId(CreateSettingsDto());
            IDBManagementGetDataIdSettings right = left;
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
            var left = new DBManagementGetDataId(CreateSettingsDto());
            IDBManagementGetDataIdSettings right = CreateSettingsDto();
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
            var left = new DBManagementGetDataId(CreateSettingsDto());
            IDBManagementGetDataIdSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DBManagementGetDataIdSettings.TypeId))]
        [TestCase(nameof(DBManagementGetDataIdSettings.DataName))]
        [TestCase(nameof(DBManagementGetDataIdSettings.IsTypeIdUseStr))]
        [TestCase(nameof(DBManagementGetDataId.Indent))]
        [TestCase(nameof(DBManagementGetDataId.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new DBManagementGetDataId(CreateSettingsDto());
            IDBManagementGetDataIdSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new DBManagementGetDataId(CreateSettingsDto());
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
            var left = new DBManagementGetDataId(CreateSettingsDto());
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
            var left = new DBManagementGetDataId(CreateSettingsDto());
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
            var instance = new DBManagementGetDataId(CreateSettingsDto());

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
        private static DBManagementGetDataIdSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DBManagementGetDataIdSettings
            {
                TypeId = (nullProperty == nameof(DBManagementGetDataIdSettings.TypeId), replaceProperty == nameof(DBManagementGetDataIdSettings.TypeId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "タイプ3",
                    (  false, true ) => "タイプ4",
                    (  true,  _    ) => null!,
                },
                DataName = (nullProperty == nameof(DBManagementGetDataIdSettings.DataName), replaceProperty == nameof(DBManagementGetDataIdSettings.DataName)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "データ1",
                    (  false, true ) => "データ2",
                    (  true,  _    ) => null!,
                },
                IsTypeIdUseStr = replaceProperty != nameof(DBManagementGetDataIdSettings.IsTypeIdUseStr)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(DBManagementGetDataIdSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DBManagementGetDataIdSettings.ExpansionString), replaceProperty == nameof(DBManagementGetDataIdSettings.ExpansionString)) switch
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

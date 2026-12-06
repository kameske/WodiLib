using System;
using NUnit.Framework;
using WodiLib.Database;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DBManagementGetDataNameTest : TestFixtureBase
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
            var instance = new DBManagementGetDataName();
            IntOrStr setItem = 2;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementGetDataName.TypeId),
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
            var instance = new DBManagementGetDataName();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (IntOrStr)null!,
                setter: (x, v) => x.TypeId = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(DBManagementGetDataName.TypeId))
                )
            );
        }

        #endregion

        #region DataNumber

        /// <summary>
        ///     プロパティ DataNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void DataNumberGetAndSetTest_Success()
        {
            var instance = new DBManagementGetDataName();
            var setItem = 10;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementGetDataName.DataNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.DataNumber = v,
                getter: x => x.DataNumber,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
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
            var instance = new DBManagementGetDataName();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementGetDataName.IsTypeIdUseStr),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsTypeIdUseStr = v,
                getter: x => x.IsTypeIdUseStr,
                expectedNotifyProperties: new[] { nameof(DBManagementGetDataName.TypeId) },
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
            IDBManagementGetDataNameSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TypeId;
            _ = settings.DataNumber;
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
            _ = dto.DataNumber;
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
                factory: () => new DBManagementGetDataName(),
                instanceVerifier: ValueVerifier<DBManagementGetDataName>.AreItemEquals(
                    new DBManagementGetDataNameSettings()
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
                factory: () => new DBManagementGetDataName(settings),
                instanceVerifier: ValueVerifier<DBManagementGetDataName>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDBManagementGetDataNameSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementGetDataName(settings),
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
        [TestCase(nameof(DBManagementGetDataNameSettings.TypeId))]
        [TestCase(nameof(DBManagementGetDataName.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementGetDataName(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static DBManagementGetDataName CreateGetNumberTypeIdIsIntTestInstance()
            => new(
                new DBManagementGetDataNameSettings
                {
                    TypeId = 3,
                    IsTypeIdUseStr = false,
                    DataNumber = 5,
                    AssignmentOperator = DBNumberAssignmentOperator.Division,
                    DatabaseKind = DatabaseKind.Changeable,
                    IsLeftSideReferX = false,
                    LeftSide = 1600009,
                }
            );

        private static DBManagementGetDataName CreateGetNumberTypeIdIsStrTestInstance()
            => new(
                new DBManagementGetDataNameSettings
                {
                    TypeId = "タイプ0",
                    IsTypeIdUseStr = true,
                    DataNumber = 5,
                    AssignmentOperator = DBNumberAssignmentOperator.Division,
                    DatabaseKind = DatabaseKind.Changeable,
                    IsLeftSideReferX = false,
                    LeftSide = 1600009,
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
                instance: CreateGetNumberTypeIdIsIntTestInstance(),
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
                instance: CreateGetNumberTypeIdIsIntTestInstance(),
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
                instance: CreateGetNumberTypeIdIsStrTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(0)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が データID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTypeIdIsIntTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(5)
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
                instance: CreateGetNumberTypeIdIsIntTestInstance(),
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
                instance: CreateGetNumberTypeIdIsIntTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(64 + 4096)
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
                instance: CreateGetNumberTypeIdIsIntTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(1600009)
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
                instance: CreateGetNumberTypeIdIsIntTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        private static DBManagementGetDataName CreateGetStringTypeIdIsStrTestInstance()
            => new(
                new DBManagementGetDataNameSettings
                {
                    TypeId = "Type 3",
                    IsTypeIdUseStr = true,
                }
            );

        private static DBManagementGetDataName CreateGetStringTypeIdIsIntTestInstance()
            => new(
                new DBManagementGetDataNameSettings
                {
                    TypeId = 3,
                    IsTypeIdUseStr = false,
                }
            );

        #region index = 0

        /// <summary>
        ///     GetSafetyStringVariable(0) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index0_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetStringTypeIdIsStrTestInstance(),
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
        public static void GetSafetyStringVariableTest_Index1_TypeIsString_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetStringTypeIdIsStrTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("Type 3")
            );
        }

        /// <summary>
        ///     タイプIDが数値指定のとき、GetSafetyStringVariable(1) が空文字を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_TypeIsInt_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetStringTypeIdIsIntTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyStringVariable(2) が 空文字 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetStringTypeIdIsStrTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyStringVariable(3) が 空文字 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetStringTypeIdIsStrTestInstance(),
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
                instance: CreateGetStringTypeIdIsStrTestInstance(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static DBManagementGetDataName CreateSetNumberTestInstance()
            => new(
                new DBManagementGetDataNameSettings
                {
                    TypeId = new IntOrStr(3, ""),
                    IsTypeIdUseStr = false,
                    DataNumber = 5,
                    DatabaseKind = DatabaseKind.Changeable,
                    LeftSide = 3000021,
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
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(11), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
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
                execAction: target => target.SetSafetyNumberVariable(2, 11),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.DataNumber),
                },
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(11, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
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
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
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
                execAction: target => target.SetSafetyNumberVariable(4, 1 + 112 + 256 + 65536),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.AssignmentOperator),
                    nameof(instance.IsLeftSideReferX),
                    nameof(instance.DatabaseKind),
                    nameof(instance.IsTypeIdUseStr),
                    nameof(instance.TypeId),
                },
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3, ""), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.System, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
                        Assert.AreEqual(true, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.UpperBound, target.AssignmentOperator);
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
                execAction: target => target.SetSafetyNumberVariable(5, 1121012345),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(3), target.TypeId);
                        Assert.AreEqual(false, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(1121012345, target.LeftSide);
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

        private static DBManagementGetDataName CreateSetStringTestInstance()
            => new(
                new DBManagementGetDataNameSettings
                {
                    TypeId = "Type 3",
                    IsTypeIdUseStr = true,
                    DataNumber = 5,
                    DatabaseKind = DatabaseKind.Changeable,
                    LeftSide = 3000021,
                    IsLeftSideReferX = false,
                    AssignmentOperator = DBNumberAssignmentOperator.Addition,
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
                execAction: target => target.SetSafetyStringVariable(0, "Update String"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type 3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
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
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "TypeX"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyStringVariable(2) はは何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index2_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(2, "Update String"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type 3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyStringVariable(3) はは何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index3_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(3, "Update String"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetDataName>(target =>
                    {
                        Assert.AreEqual(new IntOrStr(0, "Type 3"), target.TypeId);
                        Assert.AreEqual(true, target.IsTypeIdUseStr);
                        Assert.AreEqual(5, target.DataNumber);
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3000021, target.LeftSide);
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
            var left = new DBManagementGetDataName(CreateSettingsDto());
            IDBManagementGetDataNameSettings right = left;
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
            var left = new DBManagementGetDataName(CreateSettingsDto());
            IDBManagementGetDataNameSettings right = CreateSettingsDto();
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
            var left = new DBManagementGetDataName(CreateSettingsDto());
            IDBManagementGetDataNameSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DBManagementGetDataNameSettings.TypeId))]
        [TestCase(nameof(DBManagementGetDataNameSettings.DataNumber))]
        [TestCase(nameof(DBManagementGetDataNameSettings.IsTypeIdUseStr))]
        [TestCase(nameof(DBManagementGetDataName.Indent))]
        [TestCase(nameof(DBManagementGetDataName.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new DBManagementGetDataName(CreateSettingsDto());
            IDBManagementGetDataNameSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new DBManagementGetDataName(CreateSettingsDto());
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
            var left = new DBManagementGetDataName(CreateSettingsDto());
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
            var left = new DBManagementGetDataName(CreateSettingsDto());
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
            var instance = new DBManagementGetDataName(CreateSettingsDto());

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
        private static DBManagementGetDataNameSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DBManagementGetDataNameSettings
            {
                TypeId = (nullProperty == nameof(DBManagementGetDataNameSettings.TypeId), replaceProperty == nameof(DBManagementGetDataNameSettings.TypeId)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => "タイプ2",
                    (  false, true ) => "タイプ22",
                    (  true,  _    ) => null!,
                },
                DataNumber = replaceProperty != nameof(DBManagementGetDataNameSettings.DataNumber)
                    ? 10
                    : 20,
                IsTypeIdUseStr = replaceProperty != nameof(DBManagementGetDataNameSettings.IsTypeIdUseStr)
                    ? true
                    : false,
                Indent = replaceProperty != nameof(DBManagementGetDataNameSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DBManagementGetDataNameSettings.ExpansionString), replaceProperty == nameof(DBManagementGetDataNameSettings.ExpansionString)) switch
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

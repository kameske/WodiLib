using System;
using NUnit.Framework;
using WodiLib.Database;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class DBManagementGetTypeNameTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region TypeNumber

        /// <summary>
        ///     プロパティ TypeNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void TypeNumberGetAndSetTest_Success()
        {
            var instance = new DBManagementGetTypeName();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(DBManagementGetTypeName.TypeNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.TypeNumber = v,
                getter: x => x.TypeNumber,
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
            IDBManagementGetTypeNameSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.TypeNumber;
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
            _ = dto.TypeNumber;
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
                factory: () => new DBManagementGetTypeName(),
                instanceVerifier: ValueVerifier<DBManagementGetTypeName>.AreItemEquals(
                    new DBManagementGetTypeNameSettings()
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
                factory: () => new DBManagementGetTypeName(settings),
                instanceVerifier: ValueVerifier<DBManagementGetTypeName>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            IDBManagementGetTypeNameSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementGetTypeName(settings),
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
        [TestCase(nameof(DBManagementGetTypeName.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new DBManagementGetTypeName(CreateSettingsDto(nullProperty: nullProperty)),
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
                instance: new DBManagementGetTypeName(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(250 /* EventCommandCode.DBManagement.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が タイプID を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetTypeName(
                    new DBManagementGetTypeNameSettings
                    {
                        TypeNumber = 3,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が 固定値(-3) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetTypeName(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(-3)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が 固定値(-3) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetTypeName(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(-3)
            );
        }

        #endregion

        #region index = 4

        private static readonly object[] GetSafetyNumberVariableIndex4TestCaseSource =
        {
            new object[]
            {
                new DBManagementGetTypeNameSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeNumber = 3,
                    LeftSide = 2000000,
                    IsLeftSideReferX = false,
                    AssignmentOperator = DBNumberAssignmentOperator.Addition,
                },
                16 + 4096,
            },
            new object[]
            {
                new DBManagementGetTypeNameSettings
                {
                    DatabaseKind = DatabaseKind.System,
                    TypeNumber = 5,
                    LeftSide = 2000021,
                    IsLeftSideReferX = true,
                    AssignmentOperator = DBNumberAssignmentOperator.Multiplication,
                },
                1 + 48 + 256 + 4096,
            },
        };

        /// <summary>
        ///     GetSafetyNumberVariable(4) が各フラグ・コードを正しく返すこと
        /// </summary>
        [TestCaseSource(nameof(GetSafetyNumberVariableIndex4TestCaseSource))]
        public static void GetSafetyNumberVariableTest_Index4_Success(
            DBManagementGetTypeNameSettings settings,
            int expected
        )
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetTypeName(settings),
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
                instance: new DBManagementGetTypeName(
                    new DBManagementGetTypeNameSettings
                    {
                        LeftSide = 2900054,
                    }
                ),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(2900054)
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
                instance: new DBManagementGetTypeName(),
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
                instance: new DBManagementGetTypeName(),
                execFunc: target => target.GetSafetyStringVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals("")
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyStringVariable(1) が 空文字 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyStringVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: new DBManagementGetTypeName(),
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
                instance: new DBManagementGetTypeName(),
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
                instance: new DBManagementGetTypeName(),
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
                instance: new DBManagementGetTypeName(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static DBManagementGetTypeName CreateSetNumberTestInstance()
            => new(
                new DBManagementGetTypeNameSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeNumber = 3,
                    LeftSide = 2000000,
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
                execAction: target => target.SetSafetyNumberVariable(1, 7),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.TypeNumber),
                },
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(7, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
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
                execAction: target => target.SetSafetyNumberVariable(2, 11),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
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
                execAction: target => target.SetSafetyNumberVariable(3, 13),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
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
                execAction: target => target.SetSafetyNumberVariable(4, 1 + 96 + 512),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.AssignmentOperator),
                    nameof(instance.IsLeftSideReferX),
                    nameof(instance.DatabaseKind),
                },
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.User, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
                        Assert.AreEqual(true, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.LowerBound, target.AssignmentOperator);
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
                execAction: target => target.SetSafetyNumberVariable(5, 2100123),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.LeftSide),
                },
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2100123, target.LeftSide);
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
                instance: new DBManagementGetTypeName(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        private static DBManagementGetTypeName CreateSetStringTestInstance()
            => new(
                new DBManagementGetTypeNameSettings
                {
                    DatabaseKind = DatabaseKind.Changeable,
                    TypeNumber = 3,
                    LeftSide = 2000000,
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
                execAction: target => target.SetSafetyStringVariable(0, "Result"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     SetSafetyStringVariable(1) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index1_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(1, "TypeX"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
                        Assert.AreEqual(false, target.IsLeftSideReferX);
                        Assert.AreEqual(DBNumberAssignmentOperator.Addition, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyStringVariable(2) は何も更新しないこと
        /// </summary>
        [Test]
        public static void SetSafetyStringVariableTest_Index2_Success()
        {
            var instance = CreateSetStringTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyStringVariable(2, "DataX"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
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
                execAction: target => target.SetSafetyStringVariable(3, "FieldX"),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<DBManagementGetTypeName>(target =>
                    {
                        Assert.AreEqual(DatabaseKind.Changeable, target.DatabaseKind);
                        Assert.AreEqual(3, target.TypeNumber);
                        Assert.AreEqual(2000000, target.LeftSide);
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
                instance: new DBManagementGetTypeName(),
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
            var left = new DBManagementGetTypeName(CreateSettingsDto());
            IDBManagementGetTypeNameSettings right = left;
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
            var left = new DBManagementGetTypeName(CreateSettingsDto());
            IDBManagementGetTypeNameSettings right = CreateSettingsDto();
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
            var left = new DBManagementGetTypeName(CreateSettingsDto());
            IDBManagementGetTypeNameSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(DBManagementGetTypeNameSettings.TypeNumber))]
        [TestCase(nameof(DBManagementGetTypeName.Indent))]
        [TestCase(nameof(DBManagementGetTypeName.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new DBManagementGetTypeName(CreateSettingsDto());
            IDBManagementGetTypeNameSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new DBManagementGetTypeName(CreateSettingsDto());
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
            var left = new DBManagementGetTypeName(CreateSettingsDto());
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
            var left = new DBManagementGetTypeName(CreateSettingsDto());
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
            var instance = new DBManagementGetTypeName(CreateSettingsDto());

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
        private static DBManagementGetTypeNameSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new DBManagementGetTypeNameSettings
            {
                TypeNumber = replaceProperty != nameof(DBManagementGetTypeNameSettings.TypeNumber)
                    ? 5
                    : 6,
                Indent = replaceProperty != nameof(DBManagementGetTypeNameSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(DBManagementGetTypeNameSettings.ExpansionString), replaceProperty == nameof(DBManagementGetTypeNameSettings.ExpansionString)) switch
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

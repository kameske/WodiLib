using System;
using NUnit.Framework;
using WodiLib.Event;
using WodiLib.Sys;
using WodiLib.Test.Tools;

namespace WodiLib.Test.Event.Model
{
    [TestFixture]
    public class SetVariableChangeableDBTest : TestFixtureBase
    {
        [SetUp]
        public static void Setup()
        {
            InitializeTestHelpers();
        }

        #region Properties

        #region MutableClass

        #region public

        #region AssignmentOperator

        /// <summary>
        ///     プロパティ AssignmentOperator の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void AssignmentOperatorGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = NumberAssignmentOperator.Addition;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.AssignmentOperator),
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
            var instance = new SetVariableChangeableDB();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (NumberAssignmentOperator)null!,
                setter: (x, v) => x.AssignmentOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetVariableChangeableDB.AssignmentOperator))
                )
            );
        }

        #endregion

        #region RightSide1

        /// <summary>
        ///     プロパティ RightSide1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSide1GetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = 1234;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.RightSide1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide1 = v,
                getter: x => x.RightSide1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region CalculateOperator

        /// <summary>
        ///     プロパティ CalculateOperator の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CalculateOperatorGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = CalculateOperator.Subtraction;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.CalculateOperator),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CalculateOperator = v,
                getter: x => x.CalculateOperator,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        /// <summary>
        ///     プロパティ CalculateOperator に null を設定した場合、
        ///     PropertyNullException が発生すること。
        /// </summary>
        [Test]
        public static void CalculateOperatorSetTest_Failure_PropertyNullException()
        {
            var instance = new SetVariableChangeableDB();

            propertyTestHelper.PropertySetFailure(
                instance,
                setItem: (CalculateOperator)null!,
                setter: (x, v) => x.CalculateOperator = v,
                exceptionVerifier: ExceptionVerifier.IsTypeAndMessage(
                    typeof(PropertyNullException),
                    ErrorMessage.NotNull(nameof(SetVariableChangeableDB.CalculateOperator))
                )
            );
        }

        #endregion

        #region RightSide2

        /// <summary>
        ///     プロパティ RightSide2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void RightSide2GetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = 5678;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.RightSide2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.RightSide2 = v,
                getter: x => x.RightSide2,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsRoundMillion

        /// <summary>
        ///     プロパティ IsRoundMillion の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsRoundMillionGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsRoundMillion),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsRoundMillion = v,
                getter: x => x.IsRoundMillion,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsCalcReal

        /// <summary>
        ///     プロパティ IsCalcReal の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsCalcRealGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsCalcReal),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsCalcReal = v,
                getter: x => x.IsCalcReal,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableXLeft

        /// <summary>
        ///     プロパティ IsUseVariableXLeft の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXLeftGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsUseVariableXLeft),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableXLeft = v,
                getter: x => x.IsUseVariableXLeft,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNotReferRight1

        /// <summary>
        ///     プロパティ IsNotReferRight1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNotReferRight1GetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsNotReferRight1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNotReferRight1 = v,
                getter: x => x.IsNotReferRight1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableXRight1

        /// <summary>
        ///     プロパティ IsUseVariableXRight1 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXRight1GetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsUseVariableXRight1),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableXRight1 = v,
                getter: x => x.IsUseVariableXRight1,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsNotReferRight2

        /// <summary>
        ///     プロパティ IsNotReferRight2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsNotReferRight2GetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsNotReferRight2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsNotReferRight2 = v,
                getter: x => x.IsNotReferRight2,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region IsUseVariableXRight2

        /// <summary>
        ///     プロパティ IsUseVariableXRight2 の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void IsUseVariableXRight2GetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsUseVariableXRight2),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsUseVariableXRight2 = v,
                getter: x => x.IsUseVariableXRight2,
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
            var instance = new SetVariableChangeableDB();
            var setItem = true;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.IsMultiTarget),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.IsMultiTarget = v,
                getter: x => x.IsMultiTarget,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region OperationSeqValue

        /// <summary>
        ///     プロパティ OperationSeqValue の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void OperationSeqValueGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = 5;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.OperationSeqValue),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.OperationSeqValue = v,
                getter: x => x.OperationSeqValue,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region CDBTypeNumber

        /// <summary>
        ///     プロパティ CDBTypeNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CDBTypeNumberGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = 111;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.CDBTypeNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CDBTypeNumber = v,
                getter: x => x.CDBTypeNumber,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region CDBDataNumber

        /// <summary>
        ///     プロパティ CDBDataNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CDBDataNumberGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = 222;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.CDBDataNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CDBDataNumber = v,
                getter: x => x.CDBDataNumber,
                getValueVerifier: ValueVerifier.AreEquals(setItem)
            );
        }

        #endregion

        #region CDBFieldNumber

        /// <summary>
        ///     プロパティ CDBFieldNumber の取得・編集に成功すること。
        /// </summary>
        [Test]
        public static void CDBFieldNumberGetAndSetTest_Success()
        {
            var instance = new SetVariableChangeableDB();
            var setItem = 333;

            propertyTestHelper.PropertyGetAndSetSuccess(
                instance,
                propertyName: nameof(SetVariableChangeableDB.CDBFieldNumber),
                setItem,
                isValueEqualsBefore: false,
                setter: (x, v) => x.CDBFieldNumber = v,
                getter: x => x.CDBFieldNumber,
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
            ISetVariableChangeableDBSettings settings = CreateSettingsDto();

            // 以下、ビルドエラーが発生しないこと
            _ = settings.AssignmentOperator;
            _ = settings.RightSide1;
            _ = settings.CalculateOperator;
            _ = settings.RightSide2;
            _ = settings.IsRoundMillion;
            _ = settings.IsCalcReal;
            _ = settings.IsUseVariableXLeft;
            _ = settings.IsNotReferRight1;
            _ = settings.IsUseVariableXRight1;
            _ = settings.IsNotReferRight2;
            _ = settings.IsUseVariableXRight2;
            _ = settings.IsMultiTarget;
            _ = settings.OperationSeqValue;
            _ = settings.CDBTypeNumber;
            _ = settings.CDBDataNumber;
            _ = settings.CDBFieldNumber;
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
            _ = dto.AssignmentOperator;
            _ = dto.RightSide1;
            _ = dto.CalculateOperator;
            _ = dto.RightSide2;
            _ = dto.IsRoundMillion;
            _ = dto.IsCalcReal;
            _ = dto.IsUseVariableXLeft;
            _ = dto.IsNotReferRight1;
            _ = dto.IsUseVariableXRight1;
            _ = dto.IsNotReferRight2;
            _ = dto.IsUseVariableXRight2;
            _ = dto.IsMultiTarget;
            _ = dto.OperationSeqValue;
            _ = dto.CDBTypeNumber;
            _ = dto.CDBDataNumber;
            _ = dto.CDBFieldNumber;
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
                factory: () => new SetVariableChangeableDB(),
                instanceVerifier: ValueVerifier<SetVariableChangeableDB>.AreItemEquals(
                    new SetVariableChangeableDBSettings()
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
                factory: () => new SetVariableChangeableDB(settings),
                instanceVerifier: ValueVerifier<SetVariableChangeableDB>.AreItemEquals(settings)
            );
        }

        /// <summary>
        ///     settings が null の場合、
        ///     ArgumentNullException が発生すること。
        /// </summary>
        [Test]
        public static void ConstructorTest_SettingsDto_Failure_NullArgs()
        {
            ISetVariableChangeableDBSettings settings = null!;
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetVariableChangeableDB(settings),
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
        [TestCase(nameof(SetVariableChangeableDBSettings.AssignmentOperator))]
        [TestCase(nameof(SetVariableChangeableDBSettings.CalculateOperator))]
        [TestCase(nameof(SetVariableChangeableDB.ExpansionString))]
        public static void ConstructorTest_SettingsDto_Failure_NullPropertyRecord(string nullProperty)
        {
            constructorTestHelper.ConstructorFailure(
                factory: () => new SetVariableChangeableDB(CreateSettingsDto(nullProperty: nullProperty)),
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

        private static SetVariableChangeableDB CreateGetNumberTestInstance()
            => new(
                new SetVariableChangeableDBSettings
                {
                    AssignmentOperator = NumberAssignmentOperator.Modulo,
                    RightSide1 = 111,
                    CalculateOperator = CalculateOperator.Division,
                    RightSide2 = 222,
                    IsRoundMillion = true,
                    IsCalcReal = true,
                    IsUseVariableXLeft = true,
                    IsNotReferRight1 = true,
                    IsUseVariableXRight1 = true,
                    IsNotReferRight2 = true,
                    IsUseVariableXRight2 = true,
                    IsMultiTarget = true,
                    OperationSeqValue = 9,
                    CDBTypeNumber = 1,
                    CDBDataNumber = 3,
                    CDBFieldNumber = 5,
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
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(0),
                resultValueVerifier: ValueVerifier.AreEquals(121 /* EventCommandCode.SetVariable.Code */)
            );
        }

        #endregion

        #region index = 1

        /// <summary>
        ///     GetSafetyNumberVariable(1) が 固定値(1100000000) を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index1_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(1),
                resultValueVerifier: ValueVerifier.AreEquals(1100000000)
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     GetSafetyNumberVariable(2) が RightSide1 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index2_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(2),
                resultValueVerifier: ValueVerifier.AreEquals(111)
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     GetSafetyNumberVariable(3) が RightSide2 を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index3_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(3),
                resultValueVerifier: ValueVerifier.AreEquals(222)
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     GetSafetyNumberVariable(4) がフラグ・演算子をパックした値を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index4_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(4),
                resultValueVerifier: ValueVerifier.AreEquals(1 + 2 + 4 + 8 + 16 + 32 + 64 + (48 + 5) * 256)
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     GetSafetyNumberVariable(5) が CDBTypeNumber を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index5_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(5),
                resultValueVerifier: ValueVerifier.AreEquals(1)
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     GetSafetyNumberVariable(6) が CDBDataNumber を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index6_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(6),
                resultValueVerifier: ValueVerifier.AreEquals(3)
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     GetSafetyNumberVariable(7) が CDBFieldNumber を返すこと
        /// </summary>
        [Test]
        public static void GetSafetyNumberVariableTest_Index7_Success()
        {
            pureFunctionTestHelper.PureFuncSuccess(
                instance: CreateGetNumberTestInstance(),
                execFunc: target => target.GetSafetyNumberVariable(7),
                resultValueVerifier: ValueVerifier.AreEquals(5)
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
                instance: new SetVariableChangeableDB(),
                execFunc: target => target.GetSafetyNumberVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region GetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     引数 index が指定範囲外のとき、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void GetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            pureFunctionTestHelper.PureFuncFailure(
                instance: new SetVariableChangeableDB(),
                execFunc: target => target.GetSafetyStringVariable(index),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyNumberVariable

        private static SetVariableChangeableDB CreateSetNumberTestInstance()
            => new(
                new SetVariableChangeableDBSettings
                {
                    AssignmentOperator = NumberAssignmentOperator.Assign,
                    RightSide1 = 10,
                    CalculateOperator = CalculateOperator.Addition,
                    RightSide2 = 20,
                    IsRoundMillion = false,
                    IsCalcReal = false,
                    IsUseVariableXLeft = false,
                    IsNotReferRight1 = false,
                    IsUseVariableXRight1 = false,
                    IsNotReferRight2 = false,
                    IsUseVariableXRight2 = false,
                    IsMultiTarget = false,
                    OperationSeqValue = 1,
                    CDBTypeNumber = 30,
                    CDBDataNumber = 40,
                    CDBFieldNumber = 50,
                }
            );

        #region index = 1

        /// <summary>
        ///     SetSafetyNumberVariable(1) は何も更新しないこと（左辺は固定値）
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index1_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(1, 999999),
                expectedNotifyProperties: Array.Empty<string>(),
                instanceVerifier: new ValueVerifier<SetVariableChangeableDB>(target =>
                    {
                        Assert.AreEqual(1100000000, target.GetSafetyNumberVariable(1));
                        Assert.AreEqual(10, target.RightSide1);
                    }
                )
            );
        }

        #endregion

        #region index = 2

        /// <summary>
        ///     SetSafetyNumberVariable(2) は RightSide1 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index2_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(2, 999),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RightSide1),
                },
                instanceVerifier: new ValueVerifier<SetVariableChangeableDB>(target =>
                    {
                        Assert.AreEqual(999, target.RightSide1);
                        Assert.AreEqual(20, target.RightSide2);
                    }
                )
            );
        }

        #endregion

        #region index = 3

        /// <summary>
        ///     SetSafetyNumberVariable(3) は RightSide2 を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index3_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(3, 888),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.RightSide2),
                },
                instanceVerifier: new ValueVerifier<SetVariableChangeableDB>(target =>
                    {
                        Assert.AreEqual(10, target.RightSide1);
                        Assert.AreEqual(888, target.RightSide2);
                    }
                )
            );
        }

        #endregion

        #region index = 4

        /// <summary>
        ///     SetSafetyNumberVariable(4) はフラグ・演算子を分解して各プロパティを更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index4_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(4, 1 + 2 + 4 + 8 + 16 + 32 + 64 + 16384 + 512),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.IsRoundMillion),
                    nameof(instance.IsCalcReal),
                    nameof(instance.IsUseVariableXLeft),
                    nameof(instance.IsNotReferRight1),
                    nameof(instance.IsUseVariableXRight1),
                    nameof(instance.IsNotReferRight2),
                    nameof(instance.IsUseVariableXRight2),
                    nameof(instance.CalculateOperator),
                    nameof(instance.AssignmentOperator),
                },
                instanceVerifier: new ValueVerifier<SetVariableChangeableDB>(target =>
                    {
                        Assert.AreEqual(true, target.IsRoundMillion);
                        Assert.AreEqual(true, target.IsCalcReal);
                        Assert.AreEqual(true, target.IsUseVariableXLeft);
                        Assert.AreEqual(true, target.IsNotReferRight1);
                        Assert.AreEqual(true, target.IsUseVariableXRight1);
                        Assert.AreEqual(true, target.IsNotReferRight2);
                        Assert.AreEqual(true, target.IsUseVariableXRight2);
                        Assert.AreEqual(CalculateOperator.Modulo, target.CalculateOperator);
                        Assert.AreEqual(NumberAssignmentOperator.Subtraction, target.AssignmentOperator);
                    }
                )
            );
        }

        #endregion

        #region index = 5

        /// <summary>
        ///     SetSafetyNumberVariable(5) は CDBTypeNumber を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index5_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(5, 4),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CDBTypeNumber),
                },
                instanceVerifier: new ValueVerifier<SetVariableChangeableDB>(target =>
                    {
                        Assert.AreEqual(4, target.CDBTypeNumber);
                        Assert.AreEqual(40, target.CDBDataNumber);
                        Assert.AreEqual(50, target.CDBFieldNumber);
                    }
                )
            );
        }

        #endregion

        #region index = 6

        /// <summary>
        ///     SetSafetyNumberVariable(6) は CDBDataNumber を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index6_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(6, 7),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CDBDataNumber),
                },
                instanceVerifier: new ValueVerifier<SetVariableChangeableDB>(target =>
                    {
                        Assert.AreEqual(30, target.CDBTypeNumber);
                        Assert.AreEqual(7, target.CDBDataNumber);
                        Assert.AreEqual(50, target.CDBFieldNumber);
                    }
                )
            );
        }

        #endregion

        #region index = 7

        /// <summary>
        ///     SetSafetyNumberVariable(7) は CDBFieldNumber を更新すること
        /// </summary>
        [Test]
        public static void SetSafetyNumberVariableTest_Index7_Success()
        {
            var instance = CreateSetNumberTestInstance();
            impureActionTestHelper.ImpureActionSuccess(
                instance,
                execAction: target => target.SetSafetyNumberVariable(7, 9),
                expectedNotifyProperties: new[]
                {
                    nameof(instance.CDBFieldNumber),
                },
                instanceVerifier: new ValueVerifier<SetVariableChangeableDB>(target =>
                    {
                        Assert.AreEqual(30, target.CDBTypeNumber);
                        Assert.AreEqual(40, target.CDBDataNumber);
                        Assert.AreEqual(9, target.CDBFieldNumber);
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
        [TestCase(8)]
        public static void SetSafetyNumberVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SetVariableChangeableDB(),
                execAction: target => target.SetSafetyNumberVariable(index, 0),
                exceptionVerifier: ExceptionVerifier.IsType(typeof(ArgumentOutOfRangeException))
            );
        }

        #endregion

        #endregion

        #region SetSafetyStringVariable

        #region Failure_ArgumentOutOfRange

        /// <summary>
        ///     文字列変数は常に非対応のため、
        ///     ArgumentOutOfRangeException が発生すること
        /// </summary>
        [TestCase(-1)]
        [TestCase(0)]
        public static void SetSafetyStringVariableTest_Failure_ArgumentOutOfRange(int index)
        {
            impureActionTestHelper.ImpureActionFailure(
                instance: new SetVariableChangeableDB(),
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
            var left = new SetVariableChangeableDB(CreateSettingsDto());
            ISetVariableChangeableDBSettings right = left;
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
            var left = new SetVariableChangeableDB(CreateSettingsDto());
            ISetVariableChangeableDBSettings right = CreateSettingsDto();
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
            var left = new SetVariableChangeableDB(CreateSettingsDto());
            ISetVariableChangeableDBSettings? right = null;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: false
            );
        }

        /// <summary>
        ///     値が異なるプロパティを持つ設定DTOと比較した場合 false が返却されること。
        /// </summary>
        [TestCase(nameof(SetVariableChangeableDBSettings.AssignmentOperator))]
        [TestCase(nameof(SetVariableChangeableDBSettings.RightSide1))]
        [TestCase(nameof(SetVariableChangeableDBSettings.CalculateOperator))]
        [TestCase(nameof(SetVariableChangeableDBSettings.RightSide2))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsRoundMillion))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsCalcReal))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsUseVariableXLeft))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsNotReferRight1))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsUseVariableXRight1))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsNotReferRight2))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsUseVariableXRight2))]
        [TestCase(nameof(SetVariableChangeableDBSettings.IsMultiTarget))]
        [TestCase(nameof(SetVariableChangeableDBSettings.OperationSeqValue))]
        [TestCase(nameof(SetVariableChangeableDBSettings.CDBTypeNumber))]
        [TestCase(nameof(SetVariableChangeableDBSettings.CDBDataNumber))]
        [TestCase(nameof(SetVariableChangeableDBSettings.CDBFieldNumber))]
        [TestCase(nameof(SetVariableChangeableDB.Indent))]
        [TestCase(nameof(SetVariableChangeableDB.ExpansionString))]
        public static void ItemEqualsTest_Settings_False_DifferProperty(string replaceProperty)
        {
            var left = new SetVariableChangeableDB(CreateSettingsDto());
            ISetVariableChangeableDBSettings right = CreateSettingsDto(replaceProperty: replaceProperty);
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
            var left = new SetVariableChangeableDB(CreateSettingsDto());
            IEventCommand right = left;
            itemEqualsTestHelper.ItemEquals(
                left,
                right,
                expected: true
            );
        }

        /// <summary>
        ///     対象インスタンスと異なるコードのイベントコマンドと比較した場合 false が返却されること。
        /// </summary>
        [Test]
        public static void ItemEqualsTest_IEventCommand_False_DiffObject()
        {
            var left = new SetVariableChangeableDB(CreateSettingsDto());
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
            var left = new SetVariableChangeableDB(CreateSettingsDto());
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
            var instance = new SetVariableChangeableDB(CreateSettingsDto());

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
        private static SetVariableChangeableDBSettings CreateSettingsDto(
            string? nullProperty = null,
            string? replaceProperty = null
        )
        {
            // @formatter:off
 // ReSharper disable RedundantTernaryExpression
            return new SetVariableChangeableDBSettings {
                AssignmentOperator = (nullProperty == nameof(SetVariableChangeableDBSettings.AssignmentOperator), replaceProperty == nameof(SetVariableChangeableDBSettings.AssignmentOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => NumberAssignmentOperator.Addition,
                    (  false, true ) => NumberAssignmentOperator.Subtraction,
                    (  true,  _    ) => null!,
                },
                RightSide1 = replaceProperty != nameof(SetVariableChangeableDBSettings.RightSide1)
                    ? 1234
                    : 4321,
                CalculateOperator = (nullProperty == nameof(SetVariableChangeableDBSettings.CalculateOperator), replaceProperty == nameof(SetVariableChangeableDBSettings.CalculateOperator)) switch
                {
                    // null?  replace?  setValue
                    (  false, false) => CalculateOperator.Subtraction,
                    (  false, true ) => CalculateOperator.Multiplication,
                    (  true,  _    ) => null!,
                },
                RightSide2 = replaceProperty != nameof(SetVariableChangeableDBSettings.RightSide2)
                    ? 5678
                    : 8765,
                IsRoundMillion = replaceProperty != nameof(SetVariableChangeableDBSettings.IsRoundMillion)
                    ? true
                    : false,
                IsCalcReal = replaceProperty != nameof(SetVariableChangeableDBSettings.IsCalcReal)
                    ? true
                    : false,
                IsUseVariableXLeft = replaceProperty != nameof(SetVariableChangeableDBSettings.IsUseVariableXLeft)
                    ? true
                    : false,
                IsNotReferRight1 = replaceProperty != nameof(SetVariableChangeableDBSettings.IsNotReferRight1)
                    ? true
                    : false,
                IsUseVariableXRight1 = replaceProperty != nameof(SetVariableChangeableDBSettings.IsUseVariableXRight1)
                    ? true
                    : false,
                IsNotReferRight2 = replaceProperty != nameof(SetVariableChangeableDBSettings.IsNotReferRight2)
                    ? true
                    : false,
                IsUseVariableXRight2 = replaceProperty != nameof(SetVariableChangeableDBSettings.IsUseVariableXRight2)
                    ? true
                    : false,
                IsMultiTarget = replaceProperty != nameof(SetVariableChangeableDBSettings.IsMultiTarget)
                    ? true
                    : false,
                OperationSeqValue = replaceProperty != nameof(SetVariableChangeableDBSettings.OperationSeqValue)
                    ? 3
                    : 4,
                CDBTypeNumber = replaceProperty != nameof(SetVariableChangeableDBSettings.CDBTypeNumber)
                    ? 100
                    : 101,
                CDBDataNumber = replaceProperty != nameof(SetVariableChangeableDBSettings.CDBDataNumber)
                    ? 200
                    : 201,
                CDBFieldNumber = replaceProperty != nameof(SetVariableChangeableDBSettings.CDBFieldNumber)
                    ? 300
                    : 301,
                Indent = replaceProperty != nameof(SetVariableChangeableDBSettings.Indent)
                    ? 0
                    : 1,
                ExpansionString = (nullProperty == nameof(SetVariableChangeableDBSettings.ExpansionString), replaceProperty == nameof(SetVariableChangeableDBSettings.ExpansionString)) switch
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
